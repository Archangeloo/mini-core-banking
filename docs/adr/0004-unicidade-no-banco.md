# ADR 0004: Unicidade de CPF e e-mail garantida no banco

**Status:** Aceito · 2026-12-13

## Contexto
CPF e e-mail não podem se repetir entre pessoas. O `RegisterPersonService` confere isso antes de salvar, mas duas requisições simultâneas podem passar pela checagem ao mesmo tempo e gravar duplicado (condição de corrida).

## Decisão
Manter as duas camadas de proteção:
- **No serviço:** `ExistsByCpfAsync` e `ExistsByEmailAsync`, pra devolver uma mensagem clara (`409 Conflict`).
- **No banco:** índices `UNIQUE` em `Cpf` e `Email`, configurados com `HasIndex(...).IsUnique()` e criados na migration `CreatePeople`.

CPF e e-mail são normalizados antes (CPF só com dígitos, e-mail com trim e minúsculas), pra que formatos diferentes do mesmo dado não escapem do índice.

## Alternativas consideradas
- **Só checar no código:** não resolve a corrida.
- **Só o índice:** funciona, mas o erro chega como exceção genérica do banco.

## Consequências
- Duplicidade impossível mesmo sob concorrência.
- A exceção de violação de UNIQUE também precisa ser traduzida para `409`.
