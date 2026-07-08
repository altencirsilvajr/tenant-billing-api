# 002 - Create .NET Solution

## Commit

`chore: create dotnet solution`

## Objetivo

Criar a primeira base executavel do laboratorio em .NET 9 sem antecipar dominio ou persistencia.

## Problema

O projeto ja tinha visao e governanca, mas ainda nao tinha um host ASP.NET Core, nem projetos
separados para `Api`, `Application`, `Domain` e `Infrastructure`.

Sem isso, nao existia um lugar claro para crescer o fluxo vertical nem para proteger a leitura do
repositorio em entrevista.

## Solucao

Este commit cria:

- `global.json` fixando o SDK `9.0.315`;
- `.gitignore` e `.editorconfig`;
- `TenantBillingApi.sln`;
- projetos `TenantBilling.Api`, `TenantBilling.Application`, `TenantBilling.Domain` e
  `TenantBilling.Infrastructure`;
- extension methods de composicao por camada;
- endpoint `GET /api/health`.

## ADR Traceability

- Estado: decisao local sem ADR novo.
- ADR aplicado: `ADR-0001-project-vision-as-source-of-truth.md`.
- Motivo: este commit executa a visao do laboratorio e preserva os ADRs `0002` a `0004` para as
  decisoes arquiteturais exigidas pelo projeto.

## Explicacao Tecnica

O host nasce com `dotnet new web` em vez de `webapi` para evitar boilerplate de exemplo e manter a
superficie HTTP inteiramente intencional.

Tambem foram criados dois pontos de extensao que vao segurar a evolucao futura sem inflar o
`Program.cs`:

- `AddApplication(...)`;
- `AddInfrastructure(...)`.

Mesmo vazios neste momento, esses pontos deixam claro onde o composition root vai ligar casos de uso
e detalhes externos quando o laboratorio ganhar dominio, EF Core e tenant boundary.

## Validacao

- `dotnet restore TenantBillingApi.sln`
- `dotnet build TenantBillingApi.sln --no-restore`
- `dotnet run --project src/TenantBilling.Api/TenantBilling.Api.csproj --no-build --urls http://127.0.0.1:5188`
- `GET http://127.0.0.1:5188/api/health -> {"status":"ok"}`

## Argumento de Entrevista Fortalecido

Eu consigo defender por que a solution foi separada desde o inicio sem virar arquitetura cerimonial:
as camadas existem para tornar boundary e dependencia visiveis, nao para produzir abstração vazia.
