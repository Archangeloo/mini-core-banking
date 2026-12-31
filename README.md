# Mini Core Banking 🏦

O "coração" de um banco digital em versão reduzida: pessoas, contas com saldo em tempo real, ledger imutável, Pix, boleto e TED, construído do zero em .NET 10.

Projeto pessoal de portfólio backend. O foco é um domínio em que bug custa dinheiro, então cada regra vem com validação no Domain e decisão documentada em ADR. As regras críticas de concorrência têm teste de integração contra um PostgreSQL real.

## Stack

| Área | Tecnologia |
| --- | --- |
| Linguagem e API | C# · .NET 10 · ASP.NET Core Web API |
| Banco de dados | PostgreSQL 17 · EF Core 10 (Npgsql) |
| Cache | Redis 8 (sobe no Docker, reservado para os próximos módulos) |
| Segurança | Hash de senha PBKDF2 (`PasswordHasher` do ASP.NET Identity) · JWT (HS256) com JwtBearer |
| Erros | `ProblemDetails` (RFC 9457) |
| Testes | xUnit · Testcontainers (PostgreSQL 17) |
| Infra local | Docker Compose |

## Arquitetura

```
Api → Application → Domain ← Infrastructure
```

| Camada | Responsabilidade |
| --- | --- |
| **Domain** | Entidades e regras de negócio. Não depende de nenhuma outra camada nem de framework. |
| **Application** | Casos de uso (ex: `RegisterPersonService`) e as interfaces que eles precisam (`IPersonRepository`, `IPasswordHasher`, `IUnitOfWork`). |
| **Infrastructure** | Implementa essas interfaces: EF Core, PostgreSQL, hash de senha. |
| **Api** | Rotas HTTP, autenticação, tratamento de erros, injeção de dependência e configuração. |

A Application depende de interfaces, não de implementações (Inversão de Dependência). Trocar o banco ou o algoritmo de hash não mexe na regra de negócio.

## Como rodar

Pré-requisitos: [.NET 10 SDK](https://dotnet.microsoft.com/download), [Docker Desktop](https://www.docker.com/products/docker-desktop) e a ferramenta do EF Core (`dotnet tool install --global dotnet-ef`).

```bash
# 1. Sobe PostgreSQL e Redis
docker compose up -d

# 2. Cria as tabelas no banco
dotnet ef database update --project src/MiniCore.Infrastructure --startup-project src/MiniCore.Api

# 3. Define a chave de assinatura do JWT (fica só na sua máquina, nunca no repositório)
dotnet user-secrets set "Jwt:Key" "<sua-chave-base64>" --project src/MiniCore.Api

# 4. Roda a API
dotnet run --project src/MiniCore.Api
```

Para rodar os testes (precisa do Docker ligado):

```bash
dotnet test
```

A chave precisa ser aleatória e longa (48 bytes em base64). Para gerar uma no PowerShell 7:

```powershell
[Convert]::ToBase64String([System.Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
```

## Endpoints

A API sobe em `http://localhost:5104`.

| Método e rota | O que faz | Respostas |
| --- | --- | --- |
| `GET /healthz` | A API está de pé | `200` |
| `GET /readyz` | A API consegue falar com o PostgreSQL | `200` · `503` banco fora |
| `POST /people` | Cadastra uma pessoa | `201` com `Location` · `400` dados inválidos · `409` CPF ou e-mail já cadastrado |
| `POST /auth/login` | Confere e-mail e senha e devolve um JWT válido por 15 minutos | `200` · `401` |
| `GET /people/me` | Dados da pessoa logada | `200` · `401` sem token |
| `GET /accounts/me/balance` | Saldo da conta da pessoa logada, em centavos | `200` · `401` · `404` conta não encontrada |
| `POST /accounts/me/deposits` | Deposita `amountCents` na própria conta (exige header `Idempotency-Key`) | `200` · `400` valor inválido ou sem chave · `401` · `404` · `422` chave reutilizada com outro valor ou outra operação |
| `POST /accounts/me/withdrawals` | Saca `amountCents` da própria conta (exige header `Idempotency-Key`) | `200` · `400` valor inválido ou sem chave · `401` · `404` · `422` saldo insuficiente, ou chave reutilizada com outro valor ou outra operação |

As rotas de `/people/me` e `/accounts/me` exigem `Authorization: Bearer <token>`. A conta é sempre a do dono do token: não existe id de conta na URL para trocar (proteção contra BOLA/IDOR).

Exemplo de saque:

```http
POST /accounts/me/withdrawals
Authorization: Bearer <token>
Idempotency-Key: 6f1c2a9e-0b7d-4c3e-9a51-2d8e7f4b1c60
Content-Type: application/json

{ "amountCents": 1050 }
```

Todo erro volta no formato `ProblemDetails` (RFC 9457). Erros inesperados viram `500` com `traceId`, sem stack trace exposto.

## O que já está pronto

**Fundação**
- Solution em 4 camadas com as referências na direção certa
- `docker compose` com PostgreSQL 17 e Redis 8 (volume persistente)
- EF Core + Npgsql com connection string no `appsettings`
- Health checks: `/healthz` (liveness) e `/readyz` (readiness com `CanConnectAsync`)

**Módulo Pessoas**
- Entidade `Person` com invariantes no construtor: nome obrigatório, maior de 18 anos, data de nascimento como `DateOnly`, propriedades com `private set`
- `CpfValidator`: normaliza o CPF e confere os dígitos verificadores
- `EmailValidator`: normaliza (trim + minúsculas), limita a 254 caracteres e valida o domínio
- `RegisterPersonService`: barra CPF e e-mail duplicados e salva só o hash da senha, nunca a senha
- `IdentityPasswordHasher`: adapter sobre o `PasswordHasher` do ASP.NET Identity (PBKDF2 com salt)
- `PersonRepository` com EF Core e migration `CreatePeople` com índices `UNIQUE` em CPF e e-mail (proteção contra cadastro duplicado mesmo em requisições simultâneas)
- `POST /people` com `201 Created` + `Location`, `409` para duplicidade (`DuplicatePersonException`) e `400` para dados inválidos
- Pacotes auditados com `dotnet list package --vulnerable`

**Autenticação**
- `POST /auth/login` verifica a senha contra o hash PBKDF2 e emite um JWT HS256 de 15 minutos
- Login errado devolve `401` com mensagem genérica, sem revelar se o e-mail existe (proteção contra enumeração de usuários)
- Chave de assinatura em User Secrets, fora do repositório
- `JwtBearer` valida o token; rotas protegidas com `RequireAuthorization`

**Tratamento de erros**
- `UseExceptionHandler` global devolvendo `ProblemDetails`, com `traceId` para rastrear e sem vazar detalhes internos

**Módulo Contas & Ledger**
- Entidade `Account` com saldo em centavos (`long`) que só muda por `Credit` e `Debit` e nunca fica negativo (`InsufficientFundsException`, `422`)
- Entidade `Transaction` imutável, com tipo (`Credit`/`Debit`) e status (`Pending`/`Posted`/`Reversed`)
- Pessoa e conta criadas na mesma transação (`IUnitOfWork`): ou nascem as duas, ou nenhuma
- Depósito e saque gravam o lançamento e atualizam o saldo na mesma transação SQL

**Concorrência & Idempotência**
- `SELECT ... FOR UPDATE` na conta durante depósito e saque: duas operações na mesma conta entram em fila em vez de ler o mesmo saldo (testado à mão com dois saques simultâneos: um `200`, outro `422`)
- Saque e depósito idempotentes: header `Idempotency-Key` obrigatório, tabela `IdempotencyRecords` com índice `UNIQUE (AccountId, Key)` gravada na mesma transação do lançamento
- Reenviar o mesmo pedido devolve o saldo guardado sem debitar nem creditar de novo
- O registro guarda valor e tipo da operação: a mesma chave com outro valor, ou usada antes num saque e agora num depósito (ou o contrário), devolve `422`

**Testes**
- Projeto `tests/MiniCore.IntegrationTests` com xUnit e Testcontainers: cada execução sobe um PostgreSQL 17 descartável
- Teste de concorrência: dois saques simultâneos de 1000 centavos numa conta com saldo 1000 resultam em só um aprovado e saldo final 0

## Roadmap

| Módulo | Status |
| --- | --- |
| Setup: solution em 4 camadas, `/healthz` | ✅ |
| Docker Compose, PostgreSQL, Redis, EF Core, `/readyz` | ✅ |
| Pessoas: entidade, validações, hash de senha, repositório, `POST /people` | ✅ |
| Autenticação: login com JWT, rotas protegidas | ✅ |
| Contas & Ledger: saldo em centavos (`long`), lançamentos imutáveis, depósito, saque, ownership | ✅ |
| Concorrência & Idempotência: `FOR UPDATE`, `Idempotency-Key` em saque e depósito, teste de concorrência | ✅ |
| Pix: cobrança com txid, BR Code, expiração e webhook com HMAC-SHA256 | ⏳ |
| Pix: pagamento em dois estágios (reserva e liquidação) | ⏳ |
| Boleto: emissão, webhook e job de expiração | ⏳ |
| TED: `202 Accepted`, cut-off das 17h e compensação | ⏳ |
| Segurança: rate limiting, dados sensíveis, modelo de ameaças | ⏳ |
| Observabilidade: Serilog, OpenTelemetry, Prometheus, Grafana | ⏳ |
| Testes de integração com Testcontainers: base e teste de concorrência ✅, cobertura dos demais fluxos ⏳ | 🚧 |
| Pipeline de CI | ⏳ |
| Documentação publicada | ⏳ |

✅ pronto · 🚧 em andamento · ⏳ planejado

## Decisões de arquitetura (ADRs)

Cada decisão importante tem um registro com contexto, alternativas e consequências:

- [ADR 0001: Arquitetura em camadas com Domain no centro](docs/adr/0001-arquitetura-em-camadas.md)
- [ADR 0002: Dinheiro em centavos com `long`](docs/adr/0002-dinheiro-em-centavos.md)
- [ADR 0003: Hash de senha com `PasswordHasher` do ASP.NET Identity](docs/adr/0003-hash-de-senha-pbkdf2.md)
- [ADR 0004: Unicidade de CPF e e-mail garantida no banco](docs/adr/0004-unicidade-no-banco.md)
- [ADR 0005: `DateOnly` na data de nascimento](docs/adr/0005-dateonly-na-data-de-nascimento.md)
- [ADR 0006: JWT com chave simétrica em User Secrets](docs/adr/0006-jwt-com-chave-simetrica.md)
- [ADR 0007: Lock pessimista e idempotência em saque e depósito](docs/adr/0007-lock-e-idempotencia.md)
