# Mini Core Banking 🏦

Projeto pessoal com as principais operações de um banco digital: contas, saldo, ledger, Pix, boleto e TED.

Estou construindo ele para praticar e enriquecer meu portfólio backend.

## Stack
.NET 10 · ASP.NET Core Web API

## Arquitetura
```
Api → Application → Domain ← Infrastructure
```
O Domain concentra as regras de negócio e não depende de nenhuma outra camada.

## Como rodar
```
dotnet run --project src/MiniCore.Api
```
Depois acesse `http://localhost:5104/healthz`

## Status
🚧 Em construção: semana 1 de 12