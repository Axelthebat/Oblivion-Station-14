# Diário de manutenção

## 2026-12-09

- Clone completo de `Axelthebat/Oblivion-Station-14` em `/home/axel/projects/Oblivion-Station-14` (75.000 arquivos, ~3,2 GB, HDD).
- Token de acesso usado apenas em header temporário; nada persistido em `.git/config` (verificado: 0 ocorrências).
- Remotes `whiskey` e `upstream` adicionados ao clone.
- Fase 1 (reconhecimento) executada: ver `RECON-REPORT.md`.
- Comparações medidas via API do GitHub: idêntico ao Whiskey/master; 1073 commits atrás do Trauma (422 à frente; merge base `5d8ad0ff6a58`).
- CI verificada: Actions habilitado, 20 workflows com YAML válido, **0 execuções** até agora.
- Licenças: `LICENSES/` presente (AGPL-3.0-or-later, MIT); **`LICENSE` raiz ausente**.
- Documentação de manutenção inicial criada em `Docs/Maintenance/`.
- Criado `.coderabbit.yaml` com schema V3 (perfil assertive, auto review em PRs contra `master`, yamllint/actionlint/markdownlint). O app CodeRabbit ainda precisa ser instalado no repositório pelo usuário, e o acesso ao V3 habilitado na conta.

### Pendências imediatas

- Configurar CodeRabbit v3 (`.coderabbit.yaml`) e instalar o app no GitHub (ação do usuário).
- Primeira execução controlada da CI (requer push autorizado).
- Fase 2: auditoria de issues/PRs do Whiskey.

## 2026-12-10

- PRs abertas a partir do trabalho de 2026-12-09: #2 (auditoria Whiskey), #5 (agregador CI em draft), #6 (ImageSharp — decisão: manter 3.1.12 com supressões documentadas, sem licença Six Labors), #7 (LICENSE raiz), #8 (rebranding), #9 (correções herdadas), #10 (jogo de cartas RMC-14), #11 (plano de sync com Trauma).
- PR #9 absorveu a #6 (merge da branch na branch de trabalho) para quebrar a dependência circular de compilação.
- Diagnóstico do `test-main`: job único cancelado pelo runner após ~10 min em todas as tentativas. Fatiado em `test-main-core`/`-fork`/`-whiskey` (PR #9) — os shards completam com sumário e artifacts.
- Correções herdadas validadas por shard: BloodCultRift (guardião vazava), ESInsiderCodenames (80 strings ausentes), ESPhantomMaterialized (guarda em terminação), DWAINE (mídia inicial marcada), PVS do CorpseProcedure (`RunTicksSync`), SlowOnDamage/Mercury/Surgery (totais de dano pós-conversão), ESTileFire (coin-flip de threshold), trophy slots declarados no YAML, DWAINE `Computer.board`, WhiskeyEuforico vs SpaceDrugs, `heatCapacity` do tile fire, perfis detached do OperativeHidden.
- Fase 6 auditada e importada em branch própria (PR #10): código MIT (RMC-14), texturas/áudios CC-BY-SA-3.0 (CM-SS13) com atribuições preservadas. Ver `CARD-GAME-INTEGRATION.md`.
- Fase 7 medida (PR #11): 1.079 commits atrás do Trauma, 85 conflitos estimados via `merge-tree`. Execução condicionada à master saudável pós-PR #9. Ver `UPSTREAM-SYNC.md`.
- Convenções registradas pelo mantenedor: sempre PR; merge com CI verde + CodeRabbit limpo; sem automações agendadas (watcher em background por branch); hora de referência = Cloudflare, não a do servidor; sem subagents; sem build local.

### Pendências imediatas

- PR #9 verde → merge; depois master nas branches #2/#5/#7/#8/#10/#11 e revalidação.
- Encerrar a PR #6 como absorvida após o merge da #9.
- Executar a Fase 7 (merge com Trauma) na branch dedicada.
- Decidir os workflows herdados (`publish.yml` agendado) e gerar arte nova de banner/avatar quando houver assets.
