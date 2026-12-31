[Início](../README.md) · **Começar** · [API](api.md) · [Arquitetura](arquitetura.md) · [Decisões](adr/README.md)

# Começar

Do clone ao primeiro saque. No fim, a API está rodando na sua máquina e você viu a idempotência funcionar.

**Nesta página:** [Pré-requisitos](#pré-requisitos) · [Subir a API](#subir-a-api) · [Fazer o primeiro saque](#fazer-o-primeiro-saque) · [Rodar os testes](#rodar-os-testes) · [Se algo falhar](#se-algo-falhar)

## Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop), aberto
- Ferramenta do EF Core: `dotnet tool install --global dotnet-ef`

## Subir a API

**1. Clone o repositório**

```bash
git clone https://github.com/Archangeloo/mini-core-banking.git
cd mini-core-banking
```

**2. Suba o PostgreSQL e o Redis**

```bash
docker compose up -d
```

**3. Crie as tabelas**

```bash
dotnet ef database update --project src/MiniCore.Infrastructure --startup-project src/MiniCore.Api
```

**4. Gere a chave que assina os tokens**

No PowerShell:

```powershell
$b = New-Object byte[] 48
[Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($b)
[Convert]::ToBase64String($b)
```

No Linux ou macOS:

```bash
openssl rand -base64 48
```

**5. Guarde a chave**

Ela fica nos User Secrets, fora do repositório.

```bash
dotnet user-secrets set "Jwt:Key" "<chave-gerada>" --project src/MiniCore.Api
```

**6. Rode**

```bash
dotnet run --project src/MiniCore.Api
```

Abra <http://localhost:5104/readyz>. A resposta `{"status":"Ready"}` confirma que a API fala com o banco.

## Fazer o primeiro saque

As requisições já estão prontas em [`MiniCore.Api.http`](../src/MiniCore.Api/MiniCore.Api.http). Abra no VS Code com a extensão [REST Client](https://marketplace.visualstudio.com/items?itemName=humao.rest-client) e envie nesta ordem:

| Passo | Requisição | Resultado esperado |
| --- | --- | --- |
| 1 | `POST /people` | `201`: a pessoa e a conta nascem juntas |
| 2 | `POST /auth/login` | `200` com o token, usado nas próximas |
| 3 | `POST /accounts/me/deposits` | `200` com saldo de `1000` centavos |
| 4 | O mesmo depósito, de novo | `200` com saldo de `1000`: o reenvio não credita duas vezes |
| 5 | `POST /accounts/me/withdrawals` | `422`: o arquivo reutiliza a chave do depósito, e a API recusa |
| 6 | O mesmo saque com outra `Idempotency-Key` | `200` com saldo de `0` |

## Rodar os testes

```bash
dotnet test
```

O Docker precisa estar ligado. O Testcontainers sobe um PostgreSQL só para os testes e apaga no fim, sem tocar no banco do `docker compose`.

## Se algo falhar

| Sintoma | Causa provável | Solução |
| --- | --- | --- |
| `/readyz` devolve `503` | O PostgreSQL está desligado | `docker compose up -d` |
| Todas as rotas devolvem `500`, até `/healthz` | Falta a `Jwt:Key` | Refaça os passos 4 e 5 e reinicie a API |
| Rota protegida devolve `401` | O token passou dos 15 minutos | Faça login de novo |
| O build diz que uma DLL está em uso | A API ainda está rodando | `Ctrl+C` no terminal da API |

---

Próximo: [Referência da API →](api.md)
