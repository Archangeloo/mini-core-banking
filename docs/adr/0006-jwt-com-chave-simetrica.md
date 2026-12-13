# ADR 0006: JWT com chave simétrica em User Secrets

**Status:** Aceito · 2026-12-13

## Contexto
Depois do cadastro, a pessoa precisa provar quem é em cada requisição para acessar os próprios dados. A API é stateless e vai atender clientes que não são navegador (apps, outros serviços).

## Decisão
- `POST /auth/login` confere a senha e devolve um **JWT assinado com HS256**, válido por **15 minutos**.
- A chave de assinatura (`Jwt:Key`, 48 bytes aleatórios em base64) fica em **User Secrets** no desenvolvimento e nunca entra no repositório.
- O middleware `JwtBearer` valida a assinatura e a expiração do token; rotas protegidas usam `RequireAuthorization`.
- Login inválido devolve `401` com a mesma mensagem para e-mail inexistente e senha errada.

## Alternativas consideradas
- **Sessão com cookie:** simples no navegador, mas guarda estado no servidor e se encaixa mal em clientes que não são navegador.
- **RS256 (chave assimétrica):** permite que outros serviços validem o token só com a chave pública. Faz sentido com vários serviços; com uma API só, a chave simétrica resolve com menos complexidade.

## Consequências
- Validar o token não precisa de consulta ao banco.
- Token emitido não pode ser revogado antes de expirar; por isso a validade curta.
- Com 15 minutos, a pessoa precisaria logar de novo com frequência: **refresh token fica pendente**.
- Em produção, a chave precisa vir de um cofre de segredos ou variável de ambiente, não de User Secrets.
