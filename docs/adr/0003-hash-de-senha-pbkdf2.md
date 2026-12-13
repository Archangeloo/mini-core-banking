# ADR 0003: Hash de senha com `PasswordHasher` do ASP.NET Identity

**Status:** Aceito · 2026-12-13

## Contexto
O cadastro de pessoas recebe senha. Se o banco vazar, a senha não pode ser recuperável, nem por força bruta barata.

## Decisão
Usar o `PasswordHasher<T>` do pacote `Microsoft.Extensions.Identity.Core` (PBKDF2 com salt aleatório e várias iterações), encapsulado no adapter `IdentityPasswordHasher`, que implementa a interface `IPasswordHasher` da Application. Só o hash é salvo em `Person.PasswordHash`.

## Alternativas consideradas
- **Hash simples (SHA-256):** rápido demais, facilita força bruta e não tem salt. Descartado.
- **Criptografia reversível:** quem tem a chave lê todas as senhas. Descartado.
- **Argon2:** mais moderno, mas exige biblioteca de terceiros; o PBKDF2 do framework é suficiente e mantido pela Microsoft.

## Consequências
- Senha nunca é guardada nem logada em texto puro.
- Como a Application depende só da interface, trocar pra Argon2 no futuro mexe apenas na Infrastructure.
- Versão do pacote fixada e auditada com `dotnet list package --vulnerable`.
