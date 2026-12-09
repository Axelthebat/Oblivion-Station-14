# Auditoria de rebranding

Atualizado: 2026-12-09
Estado: inventário inicial; substituições ainda não executadas.

## Diretriz de proveniência (obrigatória)

O rebranding afeta a **identidade e apresentação do produto**, nunca a proveniência:

- NÃO remover a indicação de fork do GitHub, nem alterar a origem do repositório.
- NÃO reescrever histórico de commits, autoria, copyrights, créditos ou avisos de licença.
- NÃO apagar referências de rastreabilidade (`Whiskey-Station` URLs, `attributions.yml`, changelogs históricos, `Docs/_Whiskey`).
- Identificadores técnicos (namespaces `Content.*.Whiskey.*`, classes, protótipos herdados) são código, não marca visual: manter, salvo decisão explícita em contrário.

## Inventário (grep no tree, 2026-12-09)

- 639 arquivos contêm "whiskey" (case-insensitive).
- 331 arquivos contêm a expressão "Whiskey Station".
- 2.086 tokens `Whiskey*`: 1.366 `Whiskey`, 339 `Whiskey Station`, 18 `Whiskey-Station`, e identificadores técnicos/de conteúdo (`WhiskeyBottleFull`, `WhiskeyGlass`, `WhiskeySour`, `WhiskeyDwaine*`, `WhiskeyCVars`...).

Distribuição dos 331 arquivos com "Whiskey Station": Resources 101, Content.Server 81, Content.Shared 74, Content.IntegrationTests 28, Content.Client 15, Docs 11, Content.Tests 11, Content.Lavaland.Server 4, Tools 1, REGULAMENTO-MAINTAINERS.md 1.

## Classificação por categoria

| Categoria | Ação | Exemplos |
|---|---|---|
| Marca/README/banners | **SUBSTITUIR** pela identidade Oblivion | `README.md`, `.github/assets/whiskey-banner.jpeg`, `whiskey-avatar.jpeg` |
| Strings de apresentação do produto (UI/lobby/guidebook) | **REVISAR caso a caso** e substituir onde for marca | `Resources/Locale/**/*.ftl` (62 arquivos), `Content.Client/Options/UI/Tabs/*.xaml` |
| Nome de servidor/launcher/identificadores de publicação | **SUBSTITUIR** onde for identidade do produto | configs de servidor, `*.service` de launcher |
| Nomes técnicos (namespaces, classes, CVars) | **MANTER** | `Content.Server.Whiskey.*`, `WhiskeyCVars` |
| Conteúdo de jogo que não é marca | **MANTER** | `WhiskeyBottleFull`, `WhiskeyGlass`, `WhiskeySour`, alfabeto fonético |
| Proveniência (créditos, licenças, changelogs, docs, URLs) | **MANTER** | `Resources/Audio/_Whiskey/**/attributions.yml`, `Resources/Changelog/WhiskeyChangelog.yml`, `Docs/_Whiskey`, links `Whiskey-Station` |
| Dados de mapa | **AVALIAR** (nome de mapa/estação é conteúdo) | `Resources/Maps/**` |

## Plano

1. Reescrever `README.md` como Oblivion Station 14 (com origem declarada: SS14 → Trauma → Whiskey), sem inventar funcionalidades.
2. Substituir banners/identidade visual em `.github/assets/` (trabalho de design; a skill `logo-design` está disponível).
3. Varrer strings de UI e configs de servidor, substituindo apenas apresentação.
4. Rodar testes que dependem de marca (ex.: `WhiskeyChangelogTest`) após qualquer renomeação.
5. Validar pela CI remota.

## Pendências

- [ ] README novo.
- [ ] Assets visuais novos.
- [ ] Varredura das strings .ftl.
- [ ] Testes de changelog/CI verdes.
