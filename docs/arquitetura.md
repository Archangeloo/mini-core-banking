[Início](../README.md) · [Começar](comecar.md) · [API](api.md) · **Arquitetura** · [Decisões](adr/README.md)

# Arquitetura

Quatro camadas, com a regra de negócio no centro. O banco de dados participa das garantias: lock, transação e índices `UNIQUE`.

**Nesta página:** [O que o sistema faz](#o-que-o-sistema-faz) · [Um saque por dentro](#um-saque-por-dentro) · [Camadas](#camadas) · [Modelo de domínio](#modelo-de-domínio) · [Garantias](#garantias) · [Testes](#testes) · [Limites conhecidos](#limites-conhecidos)

## O que o sistema faz

```mermaid
flowchart LR
    visitante([Visitante])
    cliente([Cliente logado])
    monitor([Monitoramento])

    subgraph core [Mini Core Banking]
        cadastrar(Cadastrar pessoa)
        abrir(Abrir conta)
        entrar(Fazer login)
        eu(Consultar o próprio id)
        saldo(Consultar saldo)
        depositar(Depositar)
        sacar(Sacar)
        idem(Validar Idempotency-Key)
        saude(Verificar API e banco)
    end

    visitante --- cadastrar
    visitante --- entrar
    cliente --- eu
    cliente --- saldo
    cliente --- depositar
    cliente --- sacar
    monitor --- saude

    cadastrar -. inclui .-> abrir
    depositar -. inclui .-> idem
    sacar -. inclui .-> idem
```

O visitante vira cliente logado quando recebe o token. Abrir conta não é uma ação separada: ela nasce junto com a pessoa.

## Um saque por dentro

O caminho de `POST /accounts/me/withdrawals`, dentro de uma única transação SQL:

1. A rota lê a pessoa no token e exige a `Idempotency-Key`.
2. O `WithdrawService` abre a transação e trava a conta com `SELECT ... FOR UPDATE`.
3. Com a conta travada, busca a chave. Se o pedido já foi atendido, devolve o saldo guardado e para aqui.
4. `Account.Debit` confere o saldo, debita e cria o lançamento.
5. Lançamento, saldo e chave são gravados, e o commit libera a conta.

A ordem importa. A chave só é consultada **depois** do lock, então dois envios simultâneos do mesmo pedido também entram em fila: o segundo já encontra a chave gravada pelo primeiro.

### Dois saques ao mesmo tempo

A conta tem 1000 centavos e chegam dois saques de 1000, com chaves diferentes.

```mermaid
sequenceDiagram
    participant A as Saque A
    participant DB as PostgreSQL
    participant B as Saque B

    A->>DB: BEGIN
    B->>DB: BEGIN
    A->>DB: SELECT conta FOR UPDATE
    DB-->>A: saldo 1000, conta travada
    B->>DB: SELECT conta FOR UPDATE
    Note over B,DB: B espera na fila
    A->>DB: Busca a chave A
    DB-->>A: não existe
    Note over A: Account.Debit(1000), saldo 0
    A->>DB: Grava lançamento e saldo
    A->>DB: Grava IdempotencyRecord
    A->>DB: COMMIT
    Note over A: 200, saldo 0
    DB-->>B: saldo 0, conta travada
    B->>DB: Busca a chave B
    DB-->>B: não existe
    Note over B: Account.Debit(1000) lança InsufficientFundsException
    B->>DB: ROLLBACK
    Note over B: 422, saldo insuficiente
```

Sem o `FOR UPDATE`, B leria saldo 1000 e a conta entregaria 2000 centavos tendo só 1000.

Código: [`WithdrawService`](../src/MiniCore.Application/Accounts/WithdrawService.cs) · [`Account`](../src/MiniCore.Domain/Accounts/Account.cs) · [`AccountRepository`](../src/MiniCore.Infrastructure/Persistence/AccountRepository.cs)

## Camadas

```
Api → Application → Domain ← Infrastructure
```

| Camada | Responsabilidade |
| --- | --- |
| [Domain](../src/MiniCore.Domain) | Entidades e regras. Não depende de outra camada nem de framework. |
| [Application](../src/MiniCore.Application) | Casos de uso e as interfaces de que eles precisam. |
| [Infrastructure](../src/MiniCore.Infrastructure) | Implementa as interfaces: EF Core, hash de senha e JWT. |
| [Api](../src/MiniCore.Api) | Rotas, autenticação, tradução de erros para HTTP e injeção de dependência. |

A Infrastructure também referencia a Application, porque é lá que ficam as interfaces. O porquê está no [ADR 0001](adr/0001-arquitetura-em-camadas.md).

## Modelo de domínio

```mermaid
classDiagram
    direction LR

    class Person {
        +int Id
        +string Name
        +DateOnly BirthDate
        +string Cpf
        +string Email
        +string PasswordHash
    }
    class Account {
        +int Id
        +int PersonId
        +long BalanceCents
        +DateTime CreatedAt
        +DateTime UpdatedAt
        +Credit(long amountCents) Transaction
        +Debit(long amountCents) Transaction
    }
    class Transaction {
        +int Id
        +int AccountId
        +TransactionType Type
        +TransactionStatus Status
        +long AmountCents
        +DateTime CreatedAt
    }
    class IdempotencyRecord {
        +int Id
        +int AccountId
        +string Key
        +long AmountCents
        +long BalanceCents
        +TransactionType Type
        +DateTime CreatedAt
    }
    class TransactionType {
        <<enumeration>>
        Credit
        Debit
    }
    class TransactionStatus {
        <<enumeration>>
        Pending
        Posted
        Reversed
    }

    Person "1" -- "1" Account : PersonId
    Account "1" -- "0..*" Transaction : AccountId
    Account "1" -- "0..*" IdempotencyRecord : AccountId
    Transaction --> TransactionType
    Transaction --> TransactionStatus
    IdempotencyRecord --> TransactionType
```

As regras que cada entidade protege:

- **`Person`:** nome preenchido, CPF e e-mail válidos, 18 anos ou mais.
- **`Account`:** o saldo só muda por `Credit` e `Debit`, e `Debit` nunca o deixa negativo.
- **`Transaction`:** valor sempre maior que zero, e nenhum método altera um lançamento criado.
- **`IdempotencyRecord`:** guarda valor, tipo e saldo resultante, para reconhecer e responder um reenvio.

As entidades se referenciam por id, sem propriedades de navegação.

## Garantias

| O que não pode acontecer | O que impede | Decisão |
| --- | --- | --- |
| Dois saques gastarem o mesmo saldo | `FOR UPDATE` na conta | [ADR 0007](adr/0007-lock-e-idempotencia.md) |
| Reenvio movimentar dinheiro de novo | Chave gravada na mesma transação, com `UNIQUE (AccountId, Key)` | [ADR 0007](adr/0007-lock-e-idempotencia.md) |
| Saldo mudar sem lançamento | `Credit` e `Debit` devolvem o lançamento, e o serviço grava tudo em uma transação | |
| Centavo sumir em arredondamento | Valores em `long` | [ADR 0002](adr/0002-dinheiro-em-centavos.md) |
| CPF ou e-mail duplicado | Índice `UNIQUE` | [ADR 0004](adr/0004-unicidade-no-banco.md) |
| Pessoa existir sem conta | Cadastro cria as duas na mesma transação | |
| Alguém mexer na conta de outro | A conta vem do token, nunca da URL | [ADR 0006](adr/0006-jwt-com-chave-simetrica.md) |

## Testes

[`WithdrawConcurrencyTests`](../tests/MiniCore.IntegrationTests/WithdrawConcurrencyTests.cs) sobe um PostgreSQL 17 com Testcontainers, dispara dois saques de 1000 centavos numa conta com 1000 e confere que só um passa e que o saldo final é 0. Banco em memória não serviria: o lock é do PostgreSQL.

Depósito, idempotência e as regras do Domain ainda não têm teste automatizado.

## Limites conhecidos

- **Cadastro simultâneo:** o índice `UNIQUE` barra a duplicata, mas quem perde a corrida recebe `500` em vez de `409`.
- **Sessão:** ainda não há refresh token, e um token emitido não pode ser revogado antes dos 15 minutos.
- **Enumeração:** o `409` do cadastro revela se um CPF ou e-mail já existe.
- **Estorno:** `Pending` e `Reversed` existem no modelo, mas nenhum fluxo usa ainda.
- **Integridade referencial:** as ligações por id ainda não têm `FOREIGN KEY` no banco.
- **Redis:** sobe no Docker Compose, mas a API ainda não usa.

---

[← Referência da API](api.md) · Próximo: [Decisões →](adr/README.md)
