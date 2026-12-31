# ADR 0007: Lock pessimista e idempotência em saque e depósito

**Status:** Aceito · 2026-12-31

## Contexto
Sem lock, dois saques simultâneos leem o mesmo saldo e a conta entrega um dinheiro que não tem. Sem chave de idempotência, um reenvio por falha de rede processa a operação duas vezes sem o cliente saber.

## Decisão
- **Lock:** `SELECT ... FOR UPDATE` na conta antes de ler o saldo.
- **Idempotência:** header `Idempotency-Key` obrigatório, com registro `UNIQUE (AccountId, Key)` gravado na mesma transação do saldo. Chave repetida em pedido diferente devolve `422`.

## Alternativas consideradas
- **Lock otimista:** em conta movimentada, geraria muitos conflitos e novas tentativas.
- **Confiar que o cliente não reenvia:** falha de rede não depende dele.

## Consequências
- Operações na mesma conta entram em fila; contas diferentes não se atrapalham.
- O lock é provado por teste de integração com Postgres real.