# Integração do jogo de cartas (X3R0TH)

Atualizado: 2026-12-09
Estado: auditoria concluída e arquivos importados nesta branch (`maintenance/card-game-integration`); validação por CI remota pendente. Não considerar a integração concluída antes da CI verde.

Repositório de referência: https://github.com/X3R0TH/Whiskey-Station-14
Origem do código: https://github.com/RMC-14/RMC-14 (PR #9173), portado pelo X3R0TH para o Whiskey.

## Regras

- Não fazer merge completo do repositório X3R0TH (ele está 277 commits atrás do Whiskey/Oblivion atual).
- Importar somente a funcionalidade do jogo de cartas.
- **Auditar licenças antes de importar qualquer código ou asset.** Se a licença de um recurso não for determinável, interromper a importação daquele recurso e registrar pendência.
- Preservar a arquitetura ECS e os padrões do projeto.

## 1. Inspeção do repositório X3R0TH (medição via API, 2026-12-09)

- `X3R0TH/Whiskey-Station-14` é fork de `Whiskey-Station/Whiskey-Station-14` (source: Trauma-Station), branch `master`, último push em 2026-08-31.
- `compare(master...master)`: **6 commits à frente, 277 atrás** do Whiskey atual (divergiu). Os 6 commits são todos do jogo de cartas:

| Commit | Data | Resumo |
|---|---|---|
| `c5dedd4877` | 2026-08-28 | Porte sistema de jogo de cartas do RMC-14 (#9173) |
| `7419e1255c` | 2026-08-28 | Porte sistema de jogo de cartas do RMC-14 (#9173) |
| `4cce075720` | 2026-08-29 | Migra sistema de cartas do _Trauma para _RMC14, restaura saque em grupo e correção de bug no sistema de saque de cartas |
| `c07428767f` | 2026-08-29 | Correção CS0108 e adição de attributions de áudio _RMC14 |
| `d6ddff0a0c` | 2026-08-30 | Corrigir indentação dos blocos de verbas no SharedPlayingCardSystem |
| `447063bb82` | 2026-08-31 | Correcao do Arquivo Herdado |

## 2. Arquivos envolvidos (76 no compare)

- 75 **adicionados**, em namespaces `Content.{Client,Server,Shared}/_RMC14/PlayingCards/` (10 `.cs` + 1 `.xaml`), `Resources/Prototypes/_RMC14/Entities/Objects/Fun/playing_cards.yml`, locale en-US/pt-BR, 57 PNGs + `meta.json` do RSI, 2 OGGs + `attributions.yml`.
- 1 **modificado**: `Resources/Prototypes/Catalog/VendingMachines/Inventories/games.yml` (+3 linhas: `RMCPlayingCardDeck: 4` no inventário `GoodCleanFunInventory`).
- Nenhum arquivo existente do Oblivion colide com os caminhos adicionados (verificado na importação: 0 conflitos).

## 3. Componentes identificados

- **ECS compartilhado/server/client**: `SharedPlayingCardSystem` (712 linhas, regras/saques/verbas), `PlayingCardSystem` (server 272, client 235), componentes `PlayingCard`, `PlayingCardDeck`, `PlayingCardHand`, `PlayingCardDeckPickupDoAfterEvent`, enum de UI `PlayingCardHandUi`.
- **Interface**: `PlayingCardHandBui` + `PlayingCardHandMenu.xaml(.cs)` (mão de cartas aberta), sem texto de marca na interface.
- **Protótipos**: `RMCPlayingCardBase` (abstracta), `RMCPlayingCard`, `RMCPlayingCardHand`, `RMCPlayingCardDeck` (deck de 52, `cardPrototype: RMCPlayingCard`).
- **Assets**: RSI `playing_cards.rsi` (57 estados = 57 PNGs, conferido), sons `paper_drop.ogg`/`paper_pickup.ogg`.

## 4. Dependências

Somente sistemas de core já presentes: `DoAfter`, `Hands`/`SharedHandsSystem`, `Examine`, `Interaction`, `Popups`, `Verbs`, `Containers`, `Audio` (shared/server/client), `UserInterface` (BUI). Nenhuma referência a `_Trauma` ou `_Whiskey`, nenhum pacote novo. Risco principal: drift de API entre a base de agosto/2026 do X3R0TH e o master atual — a confirmar na compilação remota.

## 5. Auditoria de licenças (veredito: importável, com atribuições preservadas)

| Recurso | Licença | Evidência |
|---|---|---|
| Código C# (10 arquivos) | MIT | `// SPDX-License-Identifier: MIT` + `// Portado de https://github.com/RMC-14/RMC-14 (PR #9173)` em todos; upstream RMC-14 confirma licença MIT no repositório |
| Texturas do RSI | CC-BY-SA-3.0 | `meta.json`: `"license": "CC-BY-SA-3.0"`, copyright "Taken from cmss13..." — **manter o `meta.json` como está** |
| Áudios (2 OGGs) | CC-BY-SA-3.0 | `Resources/Audio/_RMC14/Handling/attributions.yml` (CM-SS13, com URL da fonte) — **manter** |
| Protótipos YAML / locale / XAML | Mesma origem (MIT no código; YAML/locale acompanham o porte) | Arquivos do porte; nenhum asset de terceiro adicional detectado |

Compatibilidade: código MIT pode ser incorporado ao projeto (AGPL) mantendo os avisos SPDX de origem. Texturas/áudios CC-BY-SA-3.0 já coexistem no projeto sob o modelo REUSE; as atribuições foram importadas junto.

Ajuste local aplicado na importação: adicionadas as 8 chaves `ent-`/`desc-RMCPlayingCard*` que faltavam no locale en-US (o pt-BR já as tinha; sem elas o fallback são os `name:`/`description:` do protótipo).

## 6. Comparação com o Oblivion atual

- Não existe implementação de jogo de cartas no Oblivion/Whiskey atual (busca por `PlayingCard`/`playing_cards`: 0 arquivos). O PR #50 do Whiskey (cartas RMC-14) foi apenas referência e não entrou.
- Já existe conteúdo `_RMC14` no projeto (de outros portes, ex.: `_White`/áudios de xenomorfo), então o namespace `_RMC14` não é estranho à árvore; os caminhos novos não colidem.

## 7. Plano de integração (executado nesta branch)

1. Importar os 75 arquivos adicionados exatamente como estão no tip do X3R0TH (inclui a correção CS0108 e o conserto de indentação dos verbos).
2. Aplicar no `games.yml` atual apenas o acréscimo de 3 linhas (não sobrescrever o arquivo com a versão de agosto/2026 do fork).
3. Adicionar as chaves `ent-`/`desc-` faltantes no en-US.
4. Validar por CI remota (build + testes relacionados) e corrigir drift de API se houver.
5. Compatibilidade com Trauma: nenhum sistema `_Trauma` é usado; a pasta `_RMC14` segue o padrão de namespace por fork já usado no projeto.

## Pendências

- [ ] CI remota verde para esta branch (compilação na base atual).
- [ ] Confirmar comportamento em jogo (mão, saque, verbos) — sem cliente local nesta missão, fica para validação posterior do mantenedor.
- [ ] Após o merge, registrar no `MAINTENANCE-LOG.md`.
