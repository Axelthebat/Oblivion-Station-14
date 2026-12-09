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

## 2026-12-09 - Fase 2 iniciada

- Inventário completo do Whiskey via API: **3 issues**, **130 PRs** (97 mergeadas, 33 fechadas sem merge, 0 abertas).
- As 97 PRs mergeadas já estão todas no histórico local (verificado por ancestralidade: `git merge-base --is-ancestor <merge_commit_sha> master` = 0 para todas).
- `PULL-REQUESTS-AUDIT.md` e `ISSUES-AUDIT.md` preenchidos com o inventário.
- Dados brutos: `/home/axel/.local/share/oblivion-station/whiskey/` (issues-all.json, pulls-all.json, closed-details.json).
- PRs prioritárias para análise: #50 (jogo de cartas), #106 (CodeRabbit), #53 (build), #100 (engine), #49 (engine client/server).
- Issue com correção imediata: #116 (7 arquivos temporários de tradução no master - ainda presentes).

## 2026-12-09 - Análise das PRs prioritárias (#50, #53, #106)

- **#53** (fix de analisador): já incorporada ao master atual - o teste usa `ProtoId<T>`; descartada.
- **#106** (CodeRabbit do Whiskey): regras úteis (pt-BR, tom, path_filters de forks herdados); adaptar subconjunto para o schema V3 em PR `ci/coderabbit-rules`.
- **#50** (jogo de cartas do RMC-14): 76 arquivos, 0 sistemas de cartas no Oblivion atual; não importar diretamente - Fase 6 vem do X3R0TH com auditoria de licença.
- Segunda revisão do CodeRabbit na PR #2 concluída: 3 achados documentais no total, todos tratados (verificação de ancestralidade com `merge-base --is-ancestor`; etapa de triagem; comparação com Oblivion no checklist).
