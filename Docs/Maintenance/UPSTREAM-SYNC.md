# Sincronização com upstream

Atualizado: 2026-12-10

## Remotes configurados

- `origin` → Axelthebat/Oblivion-Station-14
- `whiskey` → Whiskey-Station/Whiskey-Station-14
- `upstream` → Trauma-Station/Trauma-Station

## Estado medido (2026-12-09, API do GitHub + git local)

| Comparação | Resultado |
|---|---|
| Oblivion/master vs Whiskey/master | idêntico em conteúdo (master = `c7a8d5ded8`, merge da PR #3) |
| Oblivion/master vs Trauma/master | divergido: **1.079 commits atrás**, 426 à frente |
| Merge base com Trauma | `5d8ad0ff6a58` |
| Submodule RobustToolbox | nosso `1ac60955d7` × Trauma `62d7c07fa6` (QuietToolbox) — atualizar junto |

Fetch do `upstream/master` já feito localmente (2026-12-09), sem checkout.

## Escopo do incoming (lado Trauma desde o merge-base)

- 6.297 arquivos alterados (379.845 inserções, 531.137 deleções): Resources 3.566, Content.Shared 532, Content.Trauma.Shared 524, Content.Server 434, Content.Client 296, demais namespaces 945.
- Por extensão: `.cs` 2.485, `.png` 1.629, `.yml` 1.384, `.json` 231, `.xaml` 175, `.ftl` 173, `.ogg` 112.
- Apenas **201 arquivos** foram alterados dos dois lados desde o merge-base.

## Estimativa de conflitos (medida, não palpite)

`git merge-tree --write-tree origin/master upstream/master` (2026-12-09): **85 arquivos em conflito** — ou seja, o merge automático resolve ~93% dos arquivos tocados dos dois lados.

| Área | Conflitos |
|---|---:|
| Resources (24 `.yml`, 19 `.xml` de guidebook, 4 `.ftl`) | 47 |
| Content.Server / Content.Shared / Content.Client (C# core) | 21 |
| Content.Trauma.*, Goobstation, Lavaland | 10 |
| `.github/workflows` (labeler-conflict, labeler-size, publish, update-credits) | 4 |
| `Content.Packaging` | 1 |
| README.md, submodule RobustToolbox | 2 |

Lista completa em `/home/axel/.local/share/oblivion-station/upstream-merge-conflicts.txt` (ambiente local).

## Plano de execução (fatiado, após as PRs #9 e #8 mergearem)

Ordem obrigatória: primeiro a master precisa ficar saudável com a PR #9 (supressão NU1902/NU1903 + correções de teste) e com o README rebrandeado da PR #8. Depois:

0. **Fixar a revisão do Trauma a integrar**: fazer fetch de `upstream` e registrar o SHA-alvo como `<upstream-rev>`, conferindo o gitlink de `RobustToolbox` presente nessa revisão. Toda a sincronização usa exatamente essa revisão — nunca a ponta móvel `upstream/master`. Se `upstream/master` avançar antes do merge, repetir este passo (e o passo 2) para a nova revisão.
1. **Pré-adaptação à API do engine alvo (obrigatória antes do bump)**: comparar a API entre o pin atual do submodule e o gitlink de `<upstream-rev>` quanto aos símbolos usados no nosso tree e migrar/remover usos de APIs ausentes no alvo, em PR própria que compile contra o pin ATUAL. Caso medido: `ReAnchorEvent` (presente no pin atual, ausente no gitlink alvo `62d7c07fa6`; 14 usos em 7 arquivos nossos — Airtight, NodeContainer, ExtensionCable, Radiation, Docking, Singularity e GenericFieldGenerator — e nenhum no tree do upstream): identificar a API substituta no engine alvo e migrar esses call sites antes de qualquer bump. A PR do passo 2 só abre quando o tree não usar mais API ausente no alvo (a CI dela é o portão).
2. **PR prévia só do submodule**: bump de `RobustToolbox` para o gitlink presente em `<upstream-rev>`, em PR separada tocando apenas o submodule. Motivo: `no-submodule-update.yml` reprova qualquer PR que altere o submodule junto de outros arquivos — commits separados na mesma PR não mudam o diff verificado.
3. Branch `maintenance/upstream-sync` a partir da master nova.
4. `git merge <upstream-rev>` (a revisão fixada no passo 0; re-medir ahead/behind contra ela antes de mergear).
5. Resolver os 85 conflitos em grupos, nesta ordem:
   - **Workflows (4)**: manter/adaptar os de CI nossos (build-test-debug etc. não conflitaram; os 4 do Trauma prevalecem, revisando `publish.yml` com cuidado).
   - **Submodule**: aceitar o gitlink de `<upstream-rev>` (QuietToolbox acompanha o engine deles); se a PR prévia do passo 2 já o atualizou, o merge só o confirma.
   - **Fallback de ordenação**: se restar incompatibilidade que não compile isoladamente em nenhum dos pins, validar a árvore combinada (conteúdo de `<upstream-rev>` + gitlink alvo) abrindo a PR de sync para `master` (o gatilho de push do `build-test-debug.yml` só cobre `master`/`staging`/`stable`, então push direto na branch não roda a CI; na PR, os jobs de build/teste validam a árvore e o check de `no-submodule-update.yml` falhará por conter o bump junto dos demais arquivos, o que é esperado neste passo) e só então mergear a PR do submodule e a de sync em sequência imediata, registrando a janela vermelha breve, sem deixar a master parada no estado intermediário.
   - **C# core (21)**: GameTicker, Chat, SharedActions, Doors, Melee, Plant, PDA/Stealth — resolver mantendo adaptações PT-BR/Whiskey onde houver (marcadores `<Whiskey>`/`<Trauma>` ajudam a localizar).
   - **Trauma/Goob/Lavaland (10)**: upstream tende a prevalecer; preservar ports Whiskey (ex.: DWAINE não conflitou).
   - **Resources (47)**: `.yml` de protótipos manter os dois lados quando aditivo; `.xml` de ServerInfo/guidebook mesclar caso a caso; `.ftl` mesclar chaves.
   - **README/changelog**: prevalece a versão Oblivion (README rebrandeado na PR #8, já integrada neste ponto; changelog do Trauma entra como histórico do upstream).
6. CI remota completa + CodeRabbit; corrigir apontamentos legítimos.
7. Se a compilação quebrar por drift de API em código Whiskey (fora dos 85), corrigir em commits separados na mesma branch.

## Mecanismo futuro de sincronização

- Sync periódico via PR (`maintenance/upstream-sync-YYYYMM`), nunca merge automático.
- Antes de cada sync: fixar a revisão do upstream, re-medir ahead/behind, comparar a API do engine entre os pins e rodar o `merge-tree` para dimensionar conflitos.
- Preservar: proveniência (marcadores/SPDX), rebranding de produto, correções herdadas das PRs #6/#9.

## Pendências

- [x] Fetch do Trauma e medição ahead/behind.
- [x] Estimativa de conflitos via `merge-tree`.
- [ ] Executar o merge na branch dedicada (após PR #9).
- [ ] Classificar os 85 conflitos por arquivo no momento da resolução.
- [ ] Definir cadência de sync (sugestão: mensal ou por release relevante do Trauma).
