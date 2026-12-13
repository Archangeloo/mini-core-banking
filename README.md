# Mini Core Banking 🏦

O "coração" de um banco digital em versão reduzida: pessoas, contas com saldo em tempo real, ledger imutável, Pix, boleto e TED, construído do zero em .NET 10.

Projeto pessoal de portfólio backend. O foco é um domínio em que bug custa dinheiro, então cada regra vem com validação, teste e decisão documentada.

## Stack

| Área | Tecnologia |
| --- | --- |
| Linguagem e API | C# · .NET 10 · ASP.NET Core Web API |
| Banco de dados | PostgreSQL 17 · EF Core 10 (Npgsql) |
| Cache | Redis 8 |
| Segurança | Hash de senha PBKDF2 (`PasswordHasher` do ASP.NET Identity) |
| Infra local | Docker Compose |

## Arquitetura

```
Api → Application → Domain ← Infrastructure
```

| Camada | Responsabilidade |
| --- | --- |
| **Domain** | Entidades e regras de negócio. Não depende de nenhuma outra camada nem de framework. |
| **Application** | Casos de uso (ex: `RegisterPersonService`) e as interfaces que eles precisam (`IPersonRepository`, `IPasswordHasher`). |
| **Infrastructure** | Implementa essas interfaces: EF Core, PostgreSQL, hash de senha. |
| **Api** | Rotas HTTP, injeção de dependência e configuração. |

A Application depende de interfaces, não de implementações (Inversão de Dependência). Trocar o banco ou o algoritmo de hash não mexe na regra de negócio.

## Como rodar

Pré-requisitos: [.NET 10 SDK](https://dotnet.microsoft.com/download), [Docker Desktop](https://www.docker.com/products/docker-desktop) e a ferramenta do EF Core (`dotnet tool install --global dotnet-ef`).

```bash
# 1. Sobe PostgreSQL e Redis
docker compose up -d

# 2. Cria as tabelas no banco
dotnet ef database update --project src/MiniCore.Infrastructure --startup-project src/MiniCore.Api

# 3. Roda a API
dotnet run --project src/MiniCore.Api
```

Depois confira:

| Rota | O que faz |
| --- | --- |
| `GET http://localhost:5104/healthz` | A API está de pé |
| `GET http://localhost:5104/readyz` | A API consegue falar com o PostgreSQL (`503` se o banco estiver fora) |

## O que já está pronto

**Fundação**
- Solution em 4 camadas com as referências na direção certa
- `docker compose` com PostgreSQL 17 e Redis 8 (volume persistente)
- EF Core + Npgsql com connection string no `appsettings`
- Health checks: `/healthz` (liveness) e `/readyz` (readiness com `CanConnectAsync`)

**Módulo Pessoas (em andamento)**
- Entidade `Person` com invariantes no construtor: nome obrigatório, maior de 18 anos, data de nascimento como `DateOnly`, propriedades com `private set`
- `CpfValidator`: normaliza o CPF e confere os dígitos verificadores
- `EmailValidator`: normaliza (trim + minúsculas), limita a 254 caracteres e valida o domínio
- `RegisterPersonService`: barra CPF e e-mail duplicados e salva só o hash da senha, nunca a senha
- `IdentityPasswordHasher`: adapter sobre o `PasswordHasher` do ASP.NET Identity (PBKDF2 com salt)
- `PersonRepository` com EF Core e migration `CreatePeople` com índices `UNIQUE` em CPF e e-mail (proteção contra cadastro duplicado mesmo em requisições simultâneas)
- Pacotes auditados com `dotnet list package --vulnerable`

## Roadmap

| Módulo | Status |
| --- | --- |
| Setup: solution em 4 camadas, `/healthz` | ✅ |
| Docker Compose, PostgreSQL, Redis, EF Core, `/readyz` | ✅ |
| Pessoas: entidade, validações, hash de senha, repositório, `POST /people` | 🚧 |
| Autenticação JWT e ownership (cada um só mexe na própria conta) | ⏳ |
| Contas & Ledger: saldo em centavos (`long`), lançamentos imutáveis | ⏳ |
| Concorrência & Idempotência: locks, `Idempotency-Key`, `409` | ⏳ |
| Pix: cobrança com txid, BR Code, expiração e webhook com HMAC-SHA256 | ⏳ |
| Pix: pagamento em dois estágios (reserva e liquidação) | ⏳ |
| Boleto: emissão, webhook e job de expiração | ⏳ |
| TED: `202 Accepted`, cut-off das 17h e compensação | ⏳ |
| Segurança: rate limiting, dados sensíveis, modelo de ameaças | ⏳ |
| Observabilidade: Serilog, OpenTelemetry, Prometheus, Grafana | ⏳ |
| Testes de integração com Testcontainers e pipeline de CI | ⏳ |
| Documentação publicada | ⏳ |

✅ pronto · 🚧 em andamento · ⏳ planejado

## Decisões de arquitetura (ADRs)

Cada decisão importante tem um registro com contexto, alternativas e consequências:

- [ADR 0001: Arquitetura em camadas com Domain no centro](docs/adr/0001-arquitetura-em-camadas.md)
- [ADR 0002: Dinheiro em centavos com `long`](docs/adr/0002-dinheiro-em-centavos.md)
- [ADR 0003: Hash de senha com `PasswordHasher` do ASP.NET Identity](docs/adr/0003-hash-de-senha-pbkdf2.md)
- [ADR 0004: Unicidade de CPF e e-mail garantida no banco](docs/adr/0004-unicidade-no-banco.md)
- [ADR 0005: `DateOnly` na data de nascimento](docs/adr/0005-dateonly-na-data-de-nascimento.md)
