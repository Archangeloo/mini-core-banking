# ADR 0001: Arquitetura em camadas com Domain no centro

**Status:** Aceito · 2026-12-08

## Contexto
Um core bancário concentra regras que não podem quebrar (CPF válido, saldo nunca negativo, ledger imutável). Se essas regras ficarem espalhadas em controllers e repositórios, fica difícil testar e qualquer troca de framework ou banco arrasta a regra junto.

## Decisão
Separar a solution em 4 projetos com dependências numa direção só:

```
Api → Application → Domain ← Infrastructure
```

- **Domain:** entidades e regras de negócio, sem depender de nenhuma camada nem de framework.
- **Application:** casos de uso e as interfaces que eles precisam (`IPersonRepository`, `IPasswordHasher`).
- **Infrastructure:** implementa essas interfaces (EF Core, PostgreSQL, hash de senha).
- **Api:** rotas HTTP, injeção de dependência e configuração.

## Alternativas consideradas
- **Projeto único:** mais rápido no começo, mas nada impede a regra de vazar pro controller.
- **Pastas em vez de projetos:** organiza, mas o compilador não barra uma referência errada.

## Consequências
- O compilador garante a direção das dependências.
- A regra de negócio é testável sem banco e sem HTTP.
- Mais arquivos e uma camada de interfaces pra manter.
