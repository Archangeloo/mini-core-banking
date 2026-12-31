[Início](../README.md) · [Começar](comecar.md) · **API** · [Arquitetura](arquitetura.md) · [Decisões](adr/README.md)

# Referência da API

Nove rotas, em `http://localhost:5104`. Todo valor em dinheiro é um inteiro em centavos: `1050` é R$ 10,50.

**Nesta página:** [Exemplo](#exemplo-um-saque) · [Autenticação](#autenticação) · [Rotas](#rotas) · [Idempotência](#idempotência) · [Erros](#erros)

## Exemplo: um saque

```http
POST /accounts/me/withdrawals
Authorization: Bearer <token>
Idempotency-Key: 6f1c2a9e-0b7d-4c3e-9a51-2d8e7f4b1c60
Content-Type: application/json

{ "amountCents": 1050 }
```

```http
HTTP/1.1 200 OK

{ "balanceCents": 3950 }
```

## Autenticação

`POST /auth/login` devolve um `token` válido por 15 minutos. Envie em `Authorization: Bearer <token>` nas rotas marcadas com 🔒.

## Rotas

### Pessoas

| Rota | O que faz | Sucesso | Erros |
| --- | --- | --- | --- |
| `POST /people` | Cadastra a pessoa e abre a conta | `201` `{ "id": 1 }` | `400` dados inválidos · `409` CPF ou e-mail já cadastrado |
| `POST /auth/login` | Troca e-mail e senha por um token | `200` `{ "token": "..." }` | `401` |
| 🔒 `GET /people/me` | Devolve o id de quem está logado | `200` `{ "id": "1" }` | `401` |

Corpo do cadastro (só maiores de 18 anos):

```json
{
  "name": "Maria",
  "cpf": "529.982.247-25",
  "email": "maria@exemplo.com",
  "password": "Senha123!",
  "birthDate": "1995-04-10"
}
```

### Contas

| Rota | O que faz | Sucesso | Erros |
| --- | --- | --- | --- |
| 🔒 `GET /accounts/me/balance` | Consulta o saldo | `200` `{ "balanceCents": 5000 }` | `401` · `404` |
| 🔒 `POST /accounts/me/deposits` | Deposita `amountCents` | `200` com o novo saldo | `400` · `401` · `404` · `422` chave reutilizada |
| 🔒 `POST /accounts/me/withdrawals` | Saca `amountCents` | `200` com o novo saldo | `400` · `401` · `404` · `422` saldo insuficiente ou chave reutilizada |

### Saúde

| Rota | O que responde |
| --- | --- |
| `GET /healthz` | `200` se a API está de pé |
| `GET /readyz` | `200` se o banco responde, `503` se não |

Em desenvolvimento, o documento OpenAPI fica em `GET /openapi/v1.json`.

## Idempotência

Depósito e saque exigem o header `Idempotency-Key`. Gere uma chave nova por operação e repita a mesma só quando for reenviar.

| Situação | Resposta |
| --- | --- |
| Chave nova | Processa e devolve o novo saldo |
| Mesma chave, mesmo pedido | `200` com o saldo da primeira vez, sem movimentar de novo |
| Mesma chave, outro valor ou outra operação | `422` |
| Sem chave | `400` |

A chave vale por conta. Um saque recusado por falta de saldo não consome a chave.

## Erros

Os erros tratados pelas rotas seguem o `ProblemDetails` (RFC 9457):

```json
{
  "type": "https://tools.ietf.org/html/rfc4918#section-11.2",
  "title": "Saldo insuficiente.",
  "status": 422,
  "detail": "Saldo insuficiente.",
  "traceId": "00-37991c1479487ae91b785b46bfa4ce77-3f842fe55ddd6a35-00"
}
```

Duas respostas vêm sem corpo: o `401` de token ausente ou inválido e o `503` do `/readyz`.

---

[← Começar](comecar.md) · Próximo: [Arquitetura →](arquitetura.md)
