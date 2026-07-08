# Tenant Billing API - Project Vision

## Produto

O Tenant Billing API e um laboratorio vertical pequeno, estudavel e tecnicamente denso.

O objetivo nao e construir um SaaS completo. O objetivo e demonstrar, em uma trilha curta e bem
defensavel, como modelar:

- multi-tenancy em banco compartilhado;
- tenant boundary explicito no backend;
- billing basico por assinatura;
- audit log append-only;
- rastreabilidade arquitetural por ADR e Journal.

## Problema

Projetos de portfolio backend frequentemente falham em um destes extremos:

- sao simples demais para render boas conversas de entrevista Senior;
- ou crescem demais e viram produtos inacabados.

Este projeto existe para ficar no meio certo: pequeno no escopo funcional, forte no desenho tecnico.

## Usuario Principal

O usuario principal sou eu, como engenheiro Senior em construcao de portfolio, GitHub, LinkedIn e
preparacao para entrevistas.

O repositorio precisa responder com clareza:

- que problema foi escolhido;
- por que o escopo foi mantido pequeno;
- como o tenant boundary foi protegido;
- por que certas decisoes de persistencia foram tomadas;
- que trade-offs foram aceitos para manter o laboratorio ensinavel.

## Objetivos Tecnicos

- usar .NET 9 e `net9.0`;
- expor apenas backend HTTP;
- evitar UI publica;
- usar Minimal APIs como superficie HTTP principal;
- usar EF Core com migrations para persistencia relacional;
- usar PostgreSQL como banco principal do laboratorio;
- demonstrar tenant boundary em leitura e escrita;
- registrar auditoria append-only de acoes importantes;
- cobrir regras criticas com testes de dominio, aplicacao, arquitetura e integracao.

## Escopo do Laboratorio

O laboratorio precisa implementar apenas o seguinte fluxo vertical:

1. criar tenant;
2. criar usuario dentro do tenant;
3. criar plano;
4. assinar plano;
5. consultar assinatura;
6. registrar audit log append-only;
7. impedir acesso cruzado entre tenants.

## Fora de Escopo

Para manter o projeto pequeno e defensavel, ficam fora de escopo:

- UI administrativa;
- faturamento real com gateway de pagamento;
- invoices e cobranca recorrente real;
- jobs de renovacao;
- database-per-tenant;
- mensageria distribuida;
- identity provider completo;
- ACL complexo de roles e permissoes.

## Restricoes Arquiteturais

- backend-only;
- um unico host ASP.NET Core;
- commits atomicos;
- um Journal por commit;
- ADR para decisao tecnica relevante;
- todo Journal precisa declarar rastreabilidade ADR;
- o `README.md` precisa manter a secao `Decisoes Que Eu Consigo Defender Em Entrevista`.

## Principios de Engenharia

- explicitar boundary antes de otimizar abstrações;
- preferir poucos conceitos fortes a muitas camadas cerimoniais;
- modelar tenant ownership de forma visivel no codigo e no banco;
- manter handlers HTTP finos e regras relevantes fora do host;
- registrar trade-offs para facilitar narrativa de entrevista;
- aceitar pequenas decisoes locais sem ADR novo quando nao criarem politica reutilizavel.

## Modelo Mental

```text
Tenant -> Users -> Subscription -> Audit Trail
                  ^
                  |
                Plan
```

## Contrato de Aprendizado

Cada commit precisa responder:

- o que mudou;
- por que mudou;
- qual ADR foi criado, aplicado ou explicitamente dispensado;
- que argumento de entrevista este incremento fortalece.

## Decisoes Iniciais

- `PROJECT_VISION.md` e a fonte de verdade do laboratorio.
- O repositorio sera construido commit por commit com journals numerados.
- Os ADRs `0001` a `0004` ja estao reservados para as decisoes exigidas pelo projeto.
