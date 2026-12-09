# Estado da CI

Atualizado: 2026-12-09

## Situação atual

- GitHub Actions: **habilitado** (`allowed_actions: all`), mas **0 execuções** registradas (a CI nunca rodou neste repositório).
- Sem pull requests e sem issues abertas no momento da checagem.
- SDK exigido: .NET `10.0.100` (`global.json`). `dotnet` não está instalado nesta máquina e **builds locais são proibidos** pela missão (seção 3 do documento de missão).
- A CI remota é a única autoridade de compilação/teste.

## Workflows (20)

| Workflow | Gatilho | Jobs | Observação |
|---|---|---|---|
| build-test-debug.yml | push, merge_group, pull_request | 9 | Pipeline principal de build/teste |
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

- [ ] Decidir quais workflows manter no fork (remover publicações/agendamentos herdados que não fazem sentido).
- [ ] Primeira execução controlada da CI (depende de push autorizado).
- [ ] Configurar CodeRabbit v3 para review de PR (ver `.coderabbit.yaml`).
- [ ] Registrar logs de cada execução relevante neste arquivo.
