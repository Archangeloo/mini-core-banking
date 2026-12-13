# ADR 0002: Dinheiro em centavos com `long`

**Status:** Proposto · vale a partir do módulo Contas & Ledger

## Contexto
Valores monetários precisam de precisão exata. Em ponto flutuante, `0.1 + 0.2` não dá `0.3`, e num banco essa diferença aparece no extrato.

## Decisão
Guardar todo valor monetário como inteiro em centavos, em `long` (ex: `BalanceCents`). R$ 10,50 vira `1050`. A conversão pra reais acontece só na hora de exibir.

## Alternativas consideradas
- **`double`/`float`:** rápido, mas impreciso. Descartado.
- **`decimal`:** preciso, mas permite frações de centavo que não existem na operação e precisa de cuidado com escala no banco.

## Consequências
- Somas e subtrações exatas, sem arredondamento escondido.
- Toda entrada e saída da API precisa deixar claro que o valor está em centavos.
