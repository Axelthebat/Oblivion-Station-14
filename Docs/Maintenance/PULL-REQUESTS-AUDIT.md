# Auditoria de pull requests do Whiskey Station

Atualizado: 2026-12-09
Estado: inventário completo; análise de conteúdo em andamento (Fase 2).

Repositório de referência: https://github.com/Whiskey-Station/Whiskey-Station-14

## Resultado do inventário (via API do GitHub, paginação completa)

- **130 PRs** no total.
- **97 mergeadas** - todas já presentes no histórico do Oblivion. Verificado uma a uma por ancestralidade: `git merge-base --is-ancestor <merge_commit_sha> master` retorna 0 para as 97 (existência do objeto sozinha não bastaria). Nada a backportar desse grupo.
- **33 fechadas sem merge** - analisadas abaixo (detalhes via API: tamanho, arquivos, corpo).
- **0 abertas**.

## PRs fechadas sem merge (33)

| PR | Título | Tamanho | Fechada | Resumo | Prioridade preliminar | Status |
|---|---|---|---|---|---|---|
| #49 | Prevent client packages from using the server engine | +500/-17 (8 arq) | 2026-09-08 | Separação engine client/server nos pacotes | MÉDIA (engine client/server) | pendente |
| #133 | A economia da Whiskey, terminada e entregue | +2555/-143 (37 arq) | 2026-09-09 | Sobre a PR | MÉDIA (economia) | pendente |
| #132 | Atualiza o regulamento com o que mudou desde agosto | +13/-1 (1 arq) | 2026-09-08 | Sobre a PR | BAIXA (doc) | pendente |
| #130 | Tira a escrita de dinheiro do shared e leva para o servidor | +228/-143 (6 arq) | 2026-09-08 | Sobre a PR | MÉDIA | pendente |
| #127 | A tripulação passa a receber, e o dinheiro sai do departamento | +371/-0 (4 arq) | 2026-09-08 | Sobre a PR | MÉDIA | pendente |
| #125 | DWAINE PR 15: adiciona o Nano XP 2000 e a NanoNet | +1953/-1 (18 arq) | 2026-09-06 | Sobre a PR | MÉDIA | pendente |
| #121 | Dá peso ao mapa no sorteio, para os do SS13 caírem mais | +164/-1 (9 arq) | 2026-09-08 | O pedido | MÉDIA | pendente |
| #119 | 29 mapas no repositório, você já jogou em 8 | +4/-4 (4 arq) | 2026-09-08 | O problema | MÉDIA | pendente |
| #117 | Adiciona sotaques regionais brasileiros: carioca e Mooca | +584/-0 (9 arq) | 2026-09-05 | Sobre a PR | MÉDIA | pendente |
| #107 | Analisa o rework dos limpabots e propõe cortar o escopo | +121/-0 (1 arq) | 2026-09-08 | Sobre a PR | MÉDIA | pendente |
| #106 | Configura o CodeRabbit para as regras do Whiskey | +130/-0 (1 arq) | 2026-09-03 | Sobre a PR | ALTA (CodeRabbit) | analisada - regras úteis, adaptar para V3 em PR próprio |
| #105 | Traço Monofobia, a primeira fobia do fork | +135/-0 (4 arq) | 2026-09-08 | Sobre a PR | a avaliar | pendente |
| #104 | Ficar sozinho pesa, traduzido do terror handler do TG | +379/-0 (4 arq) | 2026-09-08 | Sobre a PR | a avaliar | pendente |
| #103 | Deixa uma fobia sentir só a fonte dela | +166/-0 (3 arq) | 2026-09-08 | Sobre a PR | a avaliar | pendente |
| #102 | Documenta o que a pressão mental herda e o que ela traz de novo | +146/-0 (1 arq) | 2026-09-08 | Sobre a PR | BAIXA (doc) | pendente |
| #101 | Traço Sensível, que é quem finalmente sente a pressão | +115/-0 (4 arq) | 2026-09-08 | Última da pilha. **Mergear #78, #94, #95 e #96 antes desta.** | a avaliar | pendente |
| #100 | Leva o engine até a tag v289.0.0, que ele já dizia ser | +1/-1 (1 arq) | 2026-09-05 | Sobre a PR | MÉDIA (tag do engine) | pendente |
| #96 | Dor vira pressão, e ela sai pela fala | +151/-1 (3 arq) | 2026-09-08 | Empilhada na #95. **Mergear a #94 e a #95 antes desta.** | a avaliar | pendente |
| #95 | Ver morte aperta a visão | +176/-0 (3 arq) | 2026-09-08 | Empilhada na #94, que é o motor. **Mergear a #94 antes desta.** | a avaliar | pendente |
| #94 | Motor de sintomas: a fonte passa a poder declarar o que causa | +262/-0 (3 arq) | 2026-09-08 | Empilhada na #78, que é o sistema de pressão. **Mergear a #78 antes de | a avaliar | pendente |
| #93 | Pressão mental ganha sintoma: visão na morte, fala na dor | +413/-0 (6 arq) | 2026-08-31 | Empilhada na #78, que é o sistema. **Mergear a #78 antes desta.** | a avaliar | pendente |
| #91 | Tempestade radioativa curta e brutal, como a host pediu | +242/-15 (3 arq) | 2026-09-08 | Empilhada na #90, que é a parte de comunicação. **Mergear a #90 antes  | MÉDIA | pendente |
| #78 | Pressão mental: estado mental que sabe de onde veio | +974/-0 (11 arq) | 2026-09-08 | Sobre a PR | MÉDIA | pendente |
| #59 | Porta o sistema de humor do Einstein Engines, e a depressão em ci | +2793/-0 (43 arq) | 2026-08-30 | Sobre a PR | MÉDIA (humor/depressão) | pendente |
| #53 | Corrige os erros do analisador que quebram a build da master | +7/-3 (1 arq) | 2026-08-29 | Sobre a PR | ALTA (build/analisador) | descartada - correção já presente no master (verificado 2026-12-09) |
| #50 | Porte sistema de jogo de cartas do RMC-14 (#9173) | +1924/-0 (76 arq) | 2026-09-09 | <!-- Diretrizes: https://github.com/Whiskey-Station/Whiskey-Station-14 | ALTA (jogo de cartas - Fase 6) | analisada - referência para a Fase 6 (não importar sem auditoria de licença) |
| #45 | Normaliza caminhos e atribuição das músicas da PR #44 | +14/-0 (4 arq) | 2026-08-27 | Follow-up operacional da #44 antes do deploy.\n\n-  registra fonte, au | a avaliar | pendente |
| #30 | Traduz também o que a pessoa escuta, na fala local e no rádio | +2027/-3 (28 arq) | 2026-08-21 | > **Depende da #29.** Esta PR é a segunda metade do tradutor e foi sep | a avaliar | pendente |
| #29 | Adiciona tradutor de fala entre português, inglês e russo | +1632/-1 (23 arq) | 2026-08-21 | About the PR | a avaliar | pendente |
| #28 | Adiciona sotaques regionais brasileiros: carioca e Mooca | +584/-0 (9 arq) | 2026-09-08 | O que faz | a avaliar | pendente |
| #19 | Equaliza conteúdo aberto para playtest no Bucefalo | +65/-34 (3 arq) | 2026-08-20 | O que esta PR consolida | a avaliar | pendente |
| #15 | Adiciona tratamento para as doenças de Parasite e OwnCells | +50/-0 (4 arq) | 2026-08-11 | Fecha o buraco de haver doenças no jogo sem tratamento nenhum. | a avaliar | pendente |
| #13 | Adiciona boombox portátil em 7 cores | +424/-0 (51 arq) | 2026-08-10 | Porta o boombox do Funky Station: um jukebox que se carrega. | a avaliar | pendente |
## Análise de conteúdo (iniciada 2026-12-09)

### #53 - Corrige os erros do analisador que quebram a build da master

- Diff: 1 arquivo de teste (`Content.IntegrationTests/Tests/Whiskey/OperativeHiddenTest.cs`), +7/-3, trocando strings por `ProtoId<T>`.
- Verificação no Oblivion atual: o arquivo já usa `ProtoId<ReagentPrototype>`, `ProtoId<TagPrototype>` (`OperativeTriclorReagent`, `CannotSuicideTag`) e `SProtoMan.Index(...)` com esses valores.
- Conclusão: **já incorporada** (por outra PR/caminho). Descartada.

### #106 - Configura o CodeRabbit para as regras do Whiskey

- Diff: cria `.coderabbit.yaml` (V2) com `language: pt-BR`, `tone_instructions`, `profile: chill`, `path_filters` (exclui RobustToolbox, Content.Goobstation/Lavaland/Medical, `_ES`, `_DV` e outros forks herdados, mapas, texturas, áudio, RSIs e locale FTL) e `path_instructions` cobrindo o regulamento de maintainers.
- Verificação: o nosso `.coderabbit.yaml` é V3 e mais enxuto; as regras do Whiskey são compatíveis em espírito.
- Conclusão: adaptar um subconjunto (path_filters, idioma, tom) para o V3 em PR separado `ci/coderabbit-rules`. O schema V3 difere do V2 (path instructions vão para `.coderabbit/`), então não copiar literalmente.

### #50 - Porte sistema de jogo de cartas do RMC-14 (#9173)

- Diff: 76 arquivos (+1924) - 65 em `Resources`, 6 em `Content.Shared`, 4 em `Content.Client`, 1 em `Content.Server`.
- Verificação no Oblivion atual: 0 arquivos com sistema de cartas (`playingcard|cardgame|CardStack`).
- Conclusão: **não importar diretamente**. A missão manda integrar o jogo de cartas a partir do repositório X3R0TH e exige auditoria de licença prévia (Fase 6). Esta PR fica como referência técnica.


## Próximos passos

- [ ] Triar as 15 PRs marcadas como "a avaliar": atribuir prioridade ALTA/MÉDIA/BAIXA ou registrar o descarte, comparando cada uma com o estado atual do Oblivion.
- [ ] Para cada PR de prioridade ALTA/MÉDIA: ler o diff completo, comparar com o estado atual do Oblivion **e** verificar se a funcionalidade já existe no Trauma; então avaliar backport caso a caso.
- [ ] Registrar justificativa para as descartadas, incluindo as de prioridade BAIXA ainda pendentes (#132, #102): avaliar ou adiar explicitamente.
- [ ] Nenhuma PR foi importada ainda.

> Regra da missão: não importar PR inteira sem entender dependências; não reproduzir alterações já presentes.
