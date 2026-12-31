[Início](../../README.md) · [Começar](../comecar.md) · [API](../api.md) · [Arquitetura](../arquitetura.md) · **Decisões**

# Decisões de arquitetura

Cada ADR registra uma escolha: o contexto, o que foi decidido, as alternativas descartadas e as consequências.

| ADR | A pergunta que ele responde |
| --- | --- |
| [0001: Arquitetura em camadas](0001-arquitetura-em-camadas.md) | Onde mora a regra de negócio? |
| [0002: Dinheiro em centavos](0002-dinheiro-em-centavos.md) | Por que `long`, e não `double` ou `decimal`? |
| [0003: Hash de senha com PBKDF2](0003-hash-de-senha-pbkdf2.md) | Como guardar senha sem guardar a senha? |
| [0004: Unicidade no banco](0004-unicidade-no-banco.md) | Por que conferir no código não basta? |
| [0005: `DateOnly` no nascimento](0005-dateonly-na-data-de-nascimento.md) | Por que não usar `DateTime`? |
| [0006: JWT com chave simétrica](0006-jwt-com-chave-simetrica.md) | Por que HS256, e onde fica a chave? |
| [0007: Lock e idempotência](0007-lock-e-idempotencia.md) | Como evitar saldo negativo e operação repetida? |

---

[← Arquitetura](../arquitetura.md) · [Voltar ao início](../../README.md)
