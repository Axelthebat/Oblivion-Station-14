# Estado da CI

Atualizado: 2026-12-10

## Situação atual

- GitHub Actions: **habilitado** e executando. A primeira leva de runs (2026-12-09) expôs o bloqueio estrutural do fork: **NU1902/NU1903 do `SixLabors.ImageSharp` 3.1.12** (6 advisories) herdado do engine — ver `DEPENDENCY-POLICY.md` para a decisão registrada (sem licença Six Labors; supressões explícitas na PR #6, absorvida pela #9).
- SDK exigido: .NET `10.0.100` (`global.json`). `dotnet` não está instalado nesta máquina e **builds locais são proibidos** pela missão (seção 3). A CI remota é a única autoridade de compilação/teste.

## Pipeline principal (`build-test-debug.yml`)

Jobs: `build`, `build-release`, `test-unit`, `test-main-core`, `test-main-fork`, `test-main-whiskey`, `test-operative-hidden` (Hidden Operative), `test-maps`, `test-gamerules`, `test-map-render` e o agregador `ci-success` ("Build & Test Debug"), que exige **todos** verdes.

### Sharding do `test-main` (2026-12-09, PR #9)

A suíte principal inteira num job só fazia o runner morrer no meio (step cancelado após ~10 min, sem resultados arquivados — sintoma também no comentário herdado do Trauma sobre timeout). Fatiada por namespace, sem pular nenhum teste:

| Shard | Filtro `NUnit.Where` | Volume medido |
|---|---|---|
| `test-main-core` | exclui `Tests._*` e `Tests.Whiskey*` | ~3.700 testes |
| `test-main-fork` | `test =~ /Tests\._/` | ~102 testes |
| `test-main-whiskey` | `test =~ /Tests\.Whiskey/` | ~100 testes |

Categorias `MapTests`/`GameRuleTests` seguem nos jobs próprios. Os três shards completam com sumário NUnit e artifacts preservados.

### Observações operacionais

- Intermitentes conhecidos de engine/harness:
  - `WelderCausesEyeDamageTest`: `DebugAssertException: Control has been disposed` em `ChatBox.OnMessageAdded` / `Control.AddChild` — corrida de UI do cliente; alterna entre verde/vermelho em runs com o mesmo código (verde em `29bf778ed3`, vermelho em `a118899fa3`, `68207ab7ba`, `3fec7ee932`). Não é conteúdo do fork; acompanhar e, se persistir após o sync com o Trauma (engine mais novo), reportar ao upstream do RobustToolbox.
  - `RepairTest`: `Collection was modified` em `ClientGameStateManager.ResetPredictedEntities` — mesma natureza de corrida no cliente.
  - Download de log ocasionalmente `BlobNotFound` (usar artifacts XML do NUnit, arquivados por shard; atenção: o writer paralelo do NUnit pode desalinhar `fullname`↔mensagem no XML, então conferir por conteúdo).
- 5 workflows `pull_request_target` (Labels PR/Size/Untriaged, Close PRs on master, Check Merge Conflicts) falham com `startup_failure` sem detalhe na API — aparente limitação do ambiente; registrado como pendência externa, não bloqueia o pipeline principal.
- O passo de arquivar resultados (`if: always()`) roda nos shards; no job monolítico antigo o cancelamento do runner o pulava.

## Workflows (20, inventário de 2026-12-09)

| Workflow | Gatilho | Jobs | Observação |
|---|---|---|---|
| build-test-debug.yml | push, merge_group, pull_request | 11 | Pipeline principal (ver acima) |
| publish.yml | workflow_dispatch, schedule (a cada 2 dias, 10:00) | 1 | **Risco**: publicação agendada; revisar antes de habilitar |
| update-credits.yml | workflow_dispatch, schedule | 1 | Guarda `github.repository == 'Trauma-Station/Trauma-Station'` |
| heisendetector.yml | workflow_dispatch, schedule | 2 | Detector de testes instáveis |
| yaml-linter.yml | push, merge_group, pull_request | 1 | Validação de YAML |
| validate-rsis.yml | push, merge_group, pull_request | 1 | Validação de RSIs |
| validate-rgas.yml | push, merge_group, pull_request | 1 | Validação de RGAs |
| validate_mapfiles.yml | push, merge_group, pull_request | 1 | Validação de mapas |
| test-packaging.yml | push, merge_group, pull_request | 1 | Empacotamento |
| check-crlf.yml | pull_request | 1 | Fim de linha |
| check-travessao.yml | push, pull_request | 1 | Convenção de travessão |
| audio-changes.yml | pull_request_target | 1 | Aviso de mudanças de áudio |
| changelog.yml | pull_request_target | 1 | Changelog de PR |
| close-master-pr.yml | pull_request_target | 1 | Fecha PRs contra master |
| labeler-conflict.yml | pull_request_target | 1 | Label de conflito |
| labeler-pr.yml | pull_request_target | 1 | Labels de PR |
| labeler-size.yml | pull_request_target | 1 | Label de tamanho |
| labeler-untriaged.yml | issues, pull_request_target | 1 | Label de não triado |
| no-submodule-update.yml | pull_request | 1 | Impede atualização de submodule via PR |
| rsi-diff.yml | pull_request_target | 1 | Diff de RSIs |

Todos os YAMLs parseiam sem erro.

## Pendências

- [ ] Decidir quais workflows manter no fork (remover publicações/agendamentos herdados que não fazem sentido) — `publish.yml` agendado merece revisão explícita do mantenedor.
- [ ] Master saudável após o merge da PR #9; revalidar #2/#5/#7/#8/#10/#11.
- [ ] Registrar logs/resultados de cada execução relevante neste arquivo.
- [ ] Investigar os 5 workflows `pull_request_target` com `startup_failure` (externo; documentado).
