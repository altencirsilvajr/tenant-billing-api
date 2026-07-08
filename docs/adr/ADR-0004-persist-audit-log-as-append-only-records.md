# ADR-0004 - Persist Audit Log as Append-Only Records

## Contexto

O laboratorio registra acoes importantes em `AuditLogEntry` durante os casos de uso.

Como esse projeto existe para portfolio e entrevista, a trilha de auditoria nao e enfeite. Ela faz
parte da historia do sistema e precisa permanecer confiavel.

## Problema

Precisamos decidir como a auditoria sera persistida.

As opcoes obvias seriam:

- guardar o estado final mais recente em uma tabela mutavel;
- sobrescrever registros de auditoria quando algo mudar;
- persistir eventos append-only.

## Alternativas

### Estado mutavel unico

Vantagem: consulta simples.

Desvantagem: perde a historia do que realmente aconteceu.

### Atualizar registros existentes

Vantagem: economiza linhas.

Desvantagem: mistura auditoria com estado corrente e fragiliza confianca historica.

### Append-only

Vantagem: cada acao relevante gera um registro imutavel, ordenavel e revisavel.

Desvantagem: cresce mais rapido e exige pensar em retenção no futuro.

## Decisao

Persistir o audit log como registros append-only.

No escopo atual isso significa:

- o contrato da aplicacao so permite `AppendAsync`;
- a tabela usa chave crescente por identidade;
- nao existe caso de uso para editar ou apagar entradas de auditoria;
- a query natural do log e por `TenantId` e `OccurredUtc`.

## Consequencias

- o laboratorio passa a ter trilha historica confiavel para tenant, usuario, plano e assinatura;
- a conversa de entrevista ganha um ponto forte sobre auditoria e integridade historica;
- futuras estrategias de retenção, particionamento ou exportacao podem ser discutidas sem quebrar o
  contrato atual;
- o custo e aceitar mais volume de dados em troca de narratividade e confianca.
