# Como contribuir com a Oblivion Station 14

Este documento vale para a Oblivion Station 14. O [`CONTRIBUTING.md`](CONTRIBUTING.md) em inglês veio do Trauma e continua servindo como referência técnica detalhada, mas quando os dois discordarem, vale este.

Se você é Maintainer, leia também o [Regulamento de Maintainers](REGULAMENTO-MAINTAINERS.md), que trata de responsabilidade, revisão e uso de permissão.

## O básico

Não precisa saber programar para contribuir. Boa parte do conteúdo do jogo é YAML, que é arquivo de texto com uma lista de propriedades: item, receita, roupa, cargo e mapa saem sem escrever uma linha de C#. Tradução, teste e documentação também são contribuição.

Não mande código que você não consegue explicar. Ferramenta de IA pode ajudar, mas quem responde pelo código é você, e vão te pedir para explicar o que ele faz.

## Abrindo uma PR

Preencha o template. Ele existe para você mesmo pegar os erros que mais voltam em revisão, antes de alguém ter que apontar.

Diga **como testou**. "Compila" não é teste. Descreva o que você fez no jogo e o que aconteceu, de um jeito que outra pessoa consiga repetir.

Anexe imagem ou vídeo se a mudança é visível no jogo.

Quando pedirem mudanças, faça, marque os comentários como resolvidos e **teste de novo**. Testar depois de mudar é onde mais aparece bug.

PR grande é mais difícil de revisar e mais difícil de reverter. Quando der para dividir, divida.

Se a tua entrega tem um sistema novo e o conteúdo que usa ele, mande em duas PRs: uma para o sistema, outra para o conteúdo. O sistema entra primeiro. Assim, se o conteúdo precisar voltar atrás por balanceamento, o sistema fica. Vale igual quando o sistema vem portado de outro fork.

## Onde colocar arquivo

Conteúdo novo da Oblivion vai em pasta própria, `_Oblivion` (por exemplo `Resources/Prototypes/_Oblivion`, `Content.Server/_Oblivion`). O que já existe em `_Whiskey` continua lá: ajustes nesse conteúdo são feitos no próprio `_Whiskey`, sem mover arquivos. Conteúdo de outra origem vai na pasta daquela origem.

Prefira alterações em sistemas, partials e protótipos próprios. Quando um arquivo herdado precisar mudar, registre no PR o caminho afetado, a origem e a adaptação que deverá ser preservada durante a sincronização. Leve decisões duradouras a `Docs/Maintenance/`. Preserve os avisos e créditos existentes.

Arquivo novo precisa de cabeçalho de licença:

```csharp
// SPDX-License-Identifier: AGPL-3.0-or-later
```

## Localização

O inglês é o idioma canônico. Conteúdo novo precisa da chave em `Resources/Locale/en-US`, mesmo que você só vá jogar em português.

Tradução para pt-BR é bem-vinda e não substitui o inglês. Nada pode depender da tradução para funcionar.

Cuidado com o que **não** se traduz: nome de comando de console, palavra de encantamento, símbolo de unidade e gíria que o jogo procura no chat. Se traduzir, quebra.

## Código

Use as APIs do projeto em vez de acessar o `EntityManager` direto: `TryComp`, `HasComp`, `EnsureComp`.

Não use `frameTime` para lógica de jogo. Use `IGameTiming.CurTime` e compare com um instante guardado. Frame varia, e a lógica passa a depender do computador de quem está jogando.

No `EntityQueryEnumerator`, ponha primeiro o componente menos comum. Ele é o que corta a busca.

Componente que pode ser compartilhado vai em `Shared` e precisa ser networkado, salvo razão registrada. Interação deve ser predita, salvo razão registrada.

## Ports de outro fork

Antes de portar, verifique a licença da origem. Nem todo fork usa licença livre, e alguns têm contrato próprio que proíbe uso público. Repositório marcado como `Other` ou `NOASSERTION` no GitHub quase sempre é isso, e aí é preciso ler o arquivo de licença inteiro.

Mantenha a atribuição original nos arquivos portados.

Portar algo que funciona em outro projeto não prova que funciona aqui. Confira se a funcionalidade não depende de sistema, componente ou evento que este fork não tem.

## Changelog

Mudança que o jogador percebe precisa de changelog. Refatoração e mudança interna são dispensadas.

Inclua a entrada em `Resources/Changelog/OblivionChangelog.yml`, no mesmo PR da mudança. Use o próximo ID do Oblivion, preserve os IDs publicados e informe a data, a autoria e o link do PR quando disponível. O CI valida a sequência. As entradas herdadas permanecem nas abas de origem. Se preferir preparar a entrada com o gerador existente, inclua `:cl:` no corpo da PR, seguido de linhas como `- fix: Corrige o problema`. O workflow Changelog disponibiliza um arquivo patch de prévia para revisão e inclusão na branch.

## Testando

Rode o `YAML Linter` e a build em Release antes de abrir. Tem analisador que só reprova em Release.

Depois de trocar de branch, compile a solução inteira. Cliente e servidor compartilham tipos que trafegam pela rede, e binário de branches diferentes se desentende com erro que não menciona a causa.

Clone sempre com `--recursive`. O motor é submódulo, e sem ele a build falha com um erro que não fala nada sobre submódulo.
