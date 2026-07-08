# ADR-0002 - Shared Database with Tenant Boundary Instead of Database-per-Tenant

## Contexto

O Tenant Billing API precisa demonstrar multi-tenancy, tenant boundary e billing basico sem virar
uma arquitetura SaaS grande.

Como este projeto e um laboratorio pequeno para portfolio e entrevista, a estrategia de isolamento
precisa ser forte o suficiente para gerar boas conversas tecnicas, mas simples o suficiente para ser
implementada e estudada de ponta a ponta.

## Problema

Precisamos escolher como os dados dos tenants serao separados.

As opcoes mais obvias seriam:

- `database-per-tenant`;
- `schema-per-tenant`;
- banco compartilhado com boundary logico por `TenantId`.

## Alternativas

### Database-per-tenant

Vantagem: isolamento forte no nivel de infraestrutura.

Desvantagem: aumenta muito a carga operacional para um laboratorio pequeno e desloca a conversa para
provisionamento, migrations por tenant e observabilidade multi-banco.

### Schema-per-tenant

Vantagem: separacao mais forte que tabela compartilhada, sem multiplicar bancos.

Desvantagem: ainda complica migrations, bootstrap e manutencao para um escopo pequeno.

### Banco compartilhado com boundary por `TenantId`

Vantagem: mantem o foco na modelagem, nas queries, nos indices e na protecao do boundary.

Desvantagem: exige disciplina rigorosa em API, repositorios, filtros e chaves compostas para evitar
vazamento entre tenants.

## Decisao

Usar banco compartilhado com tenant boundary explicito.

As consequencias praticas desta decisao sao:

- todo agregado tenant-owned carrega `TenantId`;
- leitura e escrita tenant-scoped sempre recebem o tenant explicitamente;
- o boundary sera protegido na API e na persistencia;
- indices e unicidades relevantes serao compostos por `TenantId` quando necessario;
- planos podem continuar globais, mas assinatura e usuarios pertencem a um tenant.

## Consequencias

- o laboratorio continua pequeno o suficiente para ser estudado em poucos commits;
- a conversa de entrevista foca em boundary, filtragem e trade-offs, nao em operacao pesada;
- o risco principal passa a ser vazamento logico entre tenants, entao testes e filtros se tornam
  obrigatorios;
- se o projeto evoluir para necessidades fortes de isolamento fisico, a estrategia podera ser
  reavaliada com novo ADR.
