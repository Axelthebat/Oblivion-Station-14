# Auditoria de rebranding

Atualizado: 2026-12-10
Estado: substituições de apresentação concluídas (README, `.ftl`, moeda, guias de contribuição, banner/avatar novos, template de PR); resta a validação por CI/revisão (item 5 do plano).

## Regra de decisão (diretriz do dono + seção 5 da missão)

O rebranding afeta **identidade e apresentação do produto**, nunca a proveniência:

| Categoria | Ação |
|---|---|
| 1. Identidade do produto (README, banners, strings de UI, nome do servidor, launcher) | **Substituir** Whiskey → Oblivion |
| 2. Proveniência (créditos, attributions, copyright, URLs do repositório original, histórico, docs) | **Preservar** |
| 3. Técnico (namespaces `Content.*.Whiskey`, classes, CVars, ids internos, mapas) | **Preservar** (renomear é churn sem valor de marca) |
| 4. Conteúdo/itens (`WhiskeyBottleFull`, `WhiskeyGlass`, `WhiskeySour`) | **Preservar** (são objetos do mundo real, não marca) |

Não tocar no status de fork do GitHub, na origem do repositório, no histórico de commits ou em atribuições.

## Inventário medido (master + docs, 2026-12-09)

- **639 arquivos** contêm "whiskey" (case-insensitive): Resources 272, Content.Server 138, Content.Shared 105, Content.IntegrationTests 34, Content.Client 31, Content.Tests 14, Lavaland.Server 8, Tools 6, Native 6, `.github` 5...
- Por extensão: `.cs` 341, `.yml` 185, `.ftl` 62, `.json` 28, `.md` 7, `.py` 4, `.csproj` 3, `.xaml` 2, `.service` 2, `.xml` 1.
- **2.086 tokens** "Whiskey*": `Whiskey` 1.366, `Whiskey Station` 339, `Whiskey-Station` 18; o restante são identificadores técnicos/protótipos (ex.: `WhiskeyDwaineMainframe`, `WhiskeyCVars`, `WhiskeyBottleFull`, `WhiskeySour`).
- O literal "Whiskey Station" aparece em **331 arquivos**: Resources 101, Content.Server 81, Content.Shared 74, IntegrationTests 28, Client 15, Docs 11, Tests 11, Lavaland.Server 4, Tools 1, `REGULAMENTO-MAINTAINERS.md` 1...

## Superfícies de produto identificadas

- `README.md` (título, banners `whiskey-banner.jpeg` / `whiskey-avatar.jpeg` em `.github/assets/`).
- `Content.Client/Options/UI/Tabs/AccessibilityTab.xaml` e `MiscTab.xaml` (UI de opções).
- `Tools/_Whiskey/tradutor/tradutor-usuario.service` e `tunel-tradutor.service` (nomes de serviço).
- Strings em `Resources/Locale/**` (62 arquivos `.ftl` - muitos são comentários de proveniência; revisar caso a caso).
- `Resources/Changelog/WhiskeyChangelog.yml` (changelog do fork).

## Casos que NÃO são marca (não alterar)

- `WhiskeyBottleFull`, `WhiskeyGlass`, `WhiskeySour` e afins (bebidas do jogo).
- Namespaces/classe `Content.Server.Whiskey.*`, `Content.Client.Whiskey.*`, `Content.IntegrationTests.Tests.Whiskey.*`.
- Comentários de origem ("veio da Whiskey Station"), `attributions.yml`, créditos e cabeçalhos SPDX.
- URLs `github.com/Whiskey-Station/...` (rastreabilidade).

## Plano

1. [x] README reescrito como Oblivion Station 14.
2. [x] Varredura `.ftl` concluída (ver abaixo).
3. [x] Revisão das demais superfícies concluída (ver abaixo): `.xaml`, `*.service`, YAML, JSON e Markdown classificados; só apresentação do produto foi substituída.
4. [x] Gerar nova identidade visual (banner/avatar): arte oficial Oblivion fornecida pelo mantenedor (`oblivion-banner.jpg`/`oblivion-avatar.jpg`), com atribuição atualizada em `.github/assets/attributions.yml`; arte antiga `whiskey-*.jpeg` removida da apresentação (histórico preservado no Git).
5. [ ] Validar por CI e revisão manual.

## Varredura .ftl (2026-12-09)

- 62 arquivos `.ftl` contêm "whiskey": 154 linhas (119 strings, 35 comentários).
- Substituído apenas o que é identidade do produto:
  - `_ES/lobby/closed.ftl` (pt-BR e en-US): "Whiskey Station" → "Oblivion Station 14".
  - `_ES/theater/stagehand.ftl` (pt-BR e en-US): idem.
  - `_Trauma/launcher/launcher-connecting.ftl` (pt-BR "Estação Whiskey" e en-US "Whiskey Station") → "Oblivion Station 14".
  - `_Goobstation/servercurrency` e `_Trauma/servercurrency`: "Whiskey Coin(s)" → "Oblivion Coin(s)" (moeda do servidor). No pt-BR, os nomes traduzidos ("Moeda(s) de uísque") não casavam com o literal em inglês varrido; substituídos para "Moeda(s) Oblivion" para alinhar saldo e preços (2026-12-10).
- Preservado: ids técnicos (`WhiskeyDwaine*`, armas, mood effects), conteúdo (bebidas, alfabeto fonético, dataset de nomes, barsign), lore ("Whiskey feed system") e a aba "Whiskey" do changelog (`WhiskeyChangelog.yml` é o registro histórico do fork e o `WhiskeyChangelogTest` fixa esse nome).

## Superfícies restantes (2026-12-10)

- `CONTRIBUTING.pt-BR.md` (título e escopo): apresentação do projeto atual, substituída para Oblivion Station 14. A pasta de conteúdo novo passou a ser `_Oblivion` (decisão do mantenedor, 2026-12-11); o conteúdo existente em `_Whiskey` é preservado no lugar (identificador técnico, não apresentação).
- Banner/avatar e template de PR (2026-12-10): arte oficial Oblivion fornecida pelo mantenedor (`oblivion-banner.jpg`/`oblivion-avatar.jpg`) substituindo `whiskey-*.jpeg` na apresentação, com `attributions.yml` atualizado (mesma licença AGPL-3.0-or-later da arte anterior); template de PR passou a apontar para as diretrizes deste repositório. Marcadores `<Whiskey>` de sincronismo, namespaces e chaves técnicas (`whiskey.translation.*`) preservados por rastreabilidade/compatibilidade.
