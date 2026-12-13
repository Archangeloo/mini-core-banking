# ADR 0005: `DateOnly` na data de nascimento

**Status:** Aceito · 2026-12-13

## Contexto
Data de nascimento não tem hora nem fuso. Com `DateTime`, o Npgsql recusa valores que não são UTC, e o dado ganharia uma hora que não significa nada.

## Decisão
Usar `DateOnly` em `Person.BirthDate`, mapeado para a coluna `date` do PostgreSQL. A idade mínima (18 anos) é calculada a partir dessa data no construtor de `Person`.

## Alternativas consideradas
- **`DateTime` em UTC:** funciona, mas a hora vira ruído e pode deslocar o dia ao converter fuso.
- **`string`:** perde validação de tipo.

## Consequências
- O tipo representa exatamente o dado do mundo real.
- O parâmetro do construtor precisa ter o mesmo tipo da propriedade, pra o EF Core conseguir montar a entidade.
