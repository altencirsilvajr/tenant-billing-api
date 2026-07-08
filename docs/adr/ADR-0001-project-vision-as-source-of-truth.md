# ADR-0001 - Project Vision as Source of Truth

## Contexto

O Tenant Billing API sera construido em muitos commits pequenos, cada um com Journal proprio e com
ADRs para decisoes tecnicas relevantes.

Esse modelo cria boa rastreabilidade, mas tambem cria um risco: o repositorio pode ficar correto em
nivel de commit e ainda assim perder coerencia de produto e de laboratorio.

## Problema

Precisamos de um artefato estavel que responda:

- qual laboratorio esta sendo construido;
- que pressao arquitetural ele precisa demonstrar;
- o que fica deliberadamente fora de escopo;
- quais principios devem guiar novas decisoes;
- como o historico do Git deve ser usado como evidencia de aprendizado.

## Alternativas

### Manter apenas README

Vantagem: descoberta facil.

Desvantagem: README tende a misturar visao, setup e onboarding operacional.

### Manter apenas Journals

Vantagem: excelente historico incremental.

Desvantagem: Journal explica um commit, nao a intencao completa do laboratorio.

### Manter apenas ADRs

Vantagem: boas decisoes tecnicas ficam explicitas.

Desvantagem: ADR nao deve virar documento de produto, escopo e narrativa geral.

### Criar `PROJECT_VISION.md`

Vantagem: existe uma fonte de verdade estrategica para todo o restante.

Desvantagem: o arquivo precisa ser mantido quando o foco do laboratorio mudar.

## Decisao

Criar `PROJECT_VISION.md` na raiz do repositorio no primeiro commit.

Esse arquivo passa a ser a constituicao do laboratorio. Ele nao substitui README, Journal ou ADR.
Ele orienta todos eles.

## Consequencias

- o repositorio ganha uma fonte de verdade antes de ganhar framework;
- journals podem focar no incremento local sem repetir toda a visao;
- ADRs podem ficar focados em decisao e trade-off;
- futuras mudancas de direcao precisam aparecer primeiro na visao do projeto.
