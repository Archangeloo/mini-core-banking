# Mini Core Banking 🏦

O "coração" de um banco digital em versão reduzida, construído do zero em C# e .NET 10: pessoas, contas com saldo em tempo real e ledger. Pix, boleto e TED são os próximos módulos.

**O problema que ele resolve:** uma conta tem R$ 10,00 e recebe dois saques de R$ 10,00 no mesmo instante. Só um pode passar. Aqui só um passa, e um [teste contra um PostgreSQL real](tests/MiniCore.IntegrationTests/WithdrawConcurrencyTests.cs) prova isso.

## Escolha seu caminho

| Você quer | Vá para |
| --- | --- |
| Rodar o projeto na sua máquina | [Começar](docs/comecar.md) |
| Consultar rotas, respostas e erros | [Referência da API](docs/api.md) |
| Entender como funciona por dentro | [Arquitetura](docs/arquitetura.md) |
| Saber por que foi feito assim | [Decisões (ADRs)](docs/adr/README.md) |

## Destaques

- **Saldo protegido contra concorrência:** `SELECT ... FOR UPDATE` coloca as operações da mesma conta em fila.
- **Reenvio sem cobrança dupla:** `Idempotency-Key` obrigatória em depósito e saque.
- **Dinheiro exato:** valores em centavos (`long`), nunca em ponto flutuante.
- **Cada um na sua conta:** a conta vem do token, então não existe id na URL para trocar.
- **Senha protegida:** só o hash PBKDF2 é salvo, e o login devolve um JWT de 15 minutos.

## Stack

C# · .NET 10 · ASP.NET Core · EF Core 10 · PostgreSQL 17 · JWT · xUnit · Testcontainers · Docker Compose

## Roadmap

| Módulo | Status |
| --- | --- |
| Pessoas e autenticação | ✅ |
| Contas e ledger | ✅ |
| Concorrência e idempotência | ✅ |
| Pix: cobrança, webhook e pagamento | ⏳ |
| Boleto | ⏳ |
| TED com horário de corte | ⏳ |
| Segurança: rate limiting e dados sensíveis | ⏳ |
| Observabilidade | ⏳ |
| CI e documentação publicada | ⏳ |

✅ pronto · ⏳ planejado
