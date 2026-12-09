# Relatório inicial de reconhecimento

Data: 2026-12-09
Responsável: agente de engenharia (OpenCode)
Estado: Fase 1 concluída (reconhecimento). Nenhuma modificação de código feita.

> Nota de ambiente: a missão referencia `/home/Axel` (com A maiúsculo). Nesta máquina o home real é
> `/home/axel` (minúsculo). O clone de trabalho está em `/home/axel/projects/Oblivion-Station-14`.

## Estado atual do projeto

- Repositório: `Axelthebat/Oblivion-Station-14` (público).
- É fork de `Whiskey-Station/Whiskey-Station-14`; a origem do fork network é `Trauma-Station/Trauma-Station`.
- Clone local: `/home/axel/projects/Oblivion-Station-14`, ~3,2 GB em disco, 75.000 arquivos rastreados, 13.714 arquivos `.cs`.
- Código é um fork de Space Station 14 com camadas de múltiplas bases: `Content.*` padrão, `Content.Trauma.*`, `Content.Goobstation.*`, `Content.Lavaland.*`, `Content.Medical.*`.
- Submodule `RobustToolbox` aponta para `https://github.com/Trauma-Station/QuietToolbox.git` (branch master), **não inicializado** no clone.
- SDK exigido: .NET `10.0.100` (`global.json`); `dotnet` não está instalado nesta máquina. Builds locais do SS14 são proibidos pela missão.

## Estado da branch principal

- Branch local: `master` rastreando `origin/master`, working tree limpo.
- HEAD: `6f738a073b` — "Merge pull request #131 from Whiskey-Station/fix/anti-lag-log-storm" (2026-09-08, autor Soylent).
- Sem tags de versão no repositório. Sem outras branches locais.
- Nenhuma alteração local não commitada.

## Configuração dos remotes

Configuração atual do clone (remotes `whiskey` e `upstream` adicionados nesta sessão, sem fetch):

- `origin`  → https://github.com/Axelthebat/Oblivion-Station-14.git
- `whiskey` → https://github.com/Whiskey-Station/Whiskey-Station-14.git
- `upstream` → https://github.com/Trauma-Station/Trauma-Station.git

Nenhum token é persistido em `.git/config` (verificado: 0 ocorrências).

## Situação da CI

- GitHub Actions habilitado no repositório (`allowed_actions: all`).
- 20 workflows em `.github/workflows/`, todos com YAML válido. Nenhum foi executado: **0 runs** registrados na API.
- Workflows marcantes: `build-test-debug.yml` (9 jobs; push/pull_request/merge_group), `publish.yml` (agendado a cada 2 dias + manual), `update-credits.yml` (agendado; tem guarda `github.repository == 'Trauma-Station/Trauma-Station'`), `heisendetector.yml` (agendado/manual) e validadores de YAML/RSI/RGA/mapfiles.
- Sem issues abertas e sem pull requests abertas no repositório.

## Situação das licenças

- `LICENSES/AGPL-3.0-or-later.txt` e `LICENSES/MIT.txt` (MIT: "Copyright (c) 2017-2026 Space Wizards Federation").
- **Não existe arquivo `LICENSE` na raiz** do repositório (achado a investigar; a base SS14 é AGPL-3.0-or-later).
- Licenças de assets individuais (texturas, sons, fontes, RSIs) não foram auditadas ainda — pendente da Fase 3 / auditoria jurídica. Há diretórios herdados de múltiplas bases (Trauma, Whiskey, Goobstation, Lavaland), cada uma com sua própria política de atribuição.

## Principais diferenças em relação ao Trauma

Medido via API de comparação do GitHub (fork network compartilhado):

- `Oblivion/master` vs `Whiskey-Station/master`: **idêntico** (ahead 0 / behind 0). O Oblivion ainda não tem commits próprios.
- `Oblivion/master` vs `Trauma-Station/master`: **divergiu** — o Trauma está **1073 commits à frente**; a linhagem Whiskey/Oblivion tem **422 commits** que o Trauma não possui. Merge base: `5d8ad0ff6a58`.
- Há também diferenças estruturais: diretórios `Content.Trauma.*` já mesclados no Oblivion, mas com a base Whiskey por cima.

## Pendências identificadas

1. Auditoria das issues/PRs do Whiskey (Fase 2) — método e rastreamento precisam ser definidos.
2. Auditoria de licenças por asset e a ausência do `LICENSE` raiz.
3. Rebranding completo (README ainda é Whiskey Station, banners Whiskey em `.github/assets/`).
4. CI nunca executada: validar workflows antes de confiar na pipeline remota.
5. Inicialização do submodule `RobustToolbox` (só quando necessário; sem build local).
6. Sincronização com Trauma (1073 commits de diferença).
7. Integração do jogo de cartas do `X3R0TH/Whiskey-Station-14` (com auditoria de licença prévia).

## Riscos técnicos

- **Licença**: ausência de `LICENSE` raiz e assets não auditados em projeto público de 2 GB (risco jurídico).
- **CI não validada**: 20 workflows herdados nunca rodaram neste repositório; `publish.yml` agendado pode disparar builds publicações inesperadas se habilitado.
- **Divergência grande com Trauma**: 1073 commits de atraso dificultam merges futuros; a estrutura multi-base (Whiskey + Trauma + Goobstation + Lavaland) aumenta o risco de conflitos.
- **Submodule apontando para `QuietToolbox` do Trauma**: mudança de engine própria do Trauma; compatibilidade precisa ser verificada.
- **Disco**: HDD rotacional; operações Git grandes são lentas (o clone inicial levou ~28 min).

## Plano de execução priorizado

1. **Licenças** (risco legal): encontrar/restaurar o `LICENSE` raiz adequado, auditar assets e atribuições.
2. **CI**: revisar workflows herdados, remover/ajustar os que não fazem sentido neste fork, e validar a pipeline com uma execução controlada (depende de autorização para push).
3. **Rebranding**: README, banners, nomes de servidor, identificadores de aplicação e interface.
4. **Sincronização com Trauma**: planejar merge controlado dos 1073 commits.
5. **Jogo de cartas**: extrair do repositório X3R0TH após auditoria de licença.
6. **Correções herdadas**: issues/PRs do Whiskey (Fase 2).

## O que não foi validado

- Nenhum build (proibido localmente; CI remota nunca rodou).
- Licenças de assets individuais.
- Conteúdo das issues/PRs do Whiskey (Fase 2).
- Compatibilidade do submodule QuietToolbox.
