<p align="center">
  <img src=".github/assets/oblivion-banner.jpg" alt="Oblivion Station 14" width="900" />
</p>

<p align="center">
  <img src=".github/assets/oblivion-avatar.jpg" alt="Emblema da Oblivion Station 14" width="160" />
</p>

<h1 align="center">Oblivion Station 14</h1>

<p align="center">
  <strong>Fork independente de Space Station 14, em português do Brasil, derivado da linhagem Trauma Station e Whiskey Station.</strong>
</p>

<p align="center">
  <a href="https://docs.spacestation14.com/">Documentação do SS14</a>
</p>

## Sobre o projeto

Oblivion Station 14 é um projeto independente construído sobre uma base aberta de Space Station 14, mantida por Axel (Axelthebat). O código deriva da linhagem [Space Station 14](https://github.com/space-wizards/space-station-14) → [Trauma Station](https://github.com/Trauma-Station/Trauma-Station) → [Whiskey Station](https://github.com/Whiskey-Station/Whiskey-Station-14), e preserva integralmente a proveniência, os créditos e as licenças originais.

O projeto adapta essa base para a comunidade PT-BR, com localização em português e manutenção contínua da estrutura herdada (Trauma, Goobstation, Lavaland e Medical).

## Características

- Base Space Station 14 com camadas herdadas de Trauma Station, Goobstation, Lavaland e Medical.
- Localização PT-BR em andamento.
- Protótipos e conteúdo em YAML, validados por workflows próprios do repositório.
- Licenças de assets preservadas por arquivo (não existe licença única para todo o conteúdo).

## Tecnologias

- **C# / .NET 10** (`global.json` fixa o SDK 10.0.100).
- **Robust Toolbox** como submodule (`RobustToolbox`, apontando para o QuietToolbox do Trauma).
- **YAML** para protótipos e mapas; **Fluent** (`.ftl`) para localização (`Resources/Locale/en-US`, canônico, e `Resources/Locale/pt-BR`, tradução).
- **GitHub Actions** para validação (YAML, RSI, RGA, mapas, empacotamento).

## Compilação e instalação

1. Clone este repositório com submodules.
2. Execute `RUN_THIS.py` para inicializar os submodules e baixar a engine.
3. Compile a solução (`dotnet build`).

Consulte também o [guia de desenvolvimento do SS14](https://docs.spacestation14.com/en/general-development/setup.html).

## Desenvolvimento e contribuição

1. Leia [CONTRIBUTING.md](CONTRIBUTING.md) (há uma versão em [PT-BR](CONTRIBUTING.pt-BR.md)).
2. Abra uma issue ou proponha a mudança antes de PRs grandes.
3. Mantenha a alteração focada, documente decisões e rode as validações aplicáveis.
4. Confirme a autoria e a licença de todo código, áudio, textura ou asset adicionado.

### Qualidade e uso de IA

Não aceitamos contribuições de baixo esforço, produzidas em massa ou geradas integralmente por IA. Ferramentas assistivas não substituem autoria nem revisão: quem contribui deve compreender, revisar, testar e assumir responsabilidade por todo o conteúdo enviado.

## Status da CI

[![Build & Test Debug](https://github.com/Oblivion-Station/Oblivion-Station-14/actions/workflows/build-test-debug.yml/badge.svg?branch=master)](https://github.com/Oblivion-Station/Oblivion-Station-14/actions/workflows/build-test-debug.yml)

## Licenças

O código deste repositório é distribuído sob [AGPL-3.0-or-later](LICENSES/AGPL-3.0-or-later.txt). Arquivos provenientes de outros projetos preservam suas licenças originais; os textos disponíveis estão em [LICENSES](LICENSES/).

Texturas (RSI) registram licença e copyright nos campos `license` e `copyright` do `meta.json` de cada sprite (em geral no nível do sprite, mas qualquer dos dois campos pode ser especificado por estado); confira esses campos e os arquivos de atribuição antes de reutilizar qualquer asset. RSIs sem campo de licença exigem revisão antes de redistribuição comercial.

A maioria dos assets de mídia usa [CC-BY-SA 3.0](https://creativecommons.org/licenses/by-sa/3.0/), salvo indicação diferente no arquivo de atribuição correspondente. Alguns assets usam [CC-BY-NC-SA 3.0](https://creativecommons.org/licenses/by-nc-sa/3.0/) ou outra licença não comercial e precisam ser removidos antes de qualquer distribuição comercial.

## Créditos e atribuições

- Space Wizards Federation e contribuidores de [Space Station 14](https://github.com/space-wizards/space-station-14): base do projeto e da engine.
- Trauma Station e contribuidores: camada de conteúdo herdada.
- Whiskey Station e contribuidores: camada de conteúdo e localização herdada.
- Goobstation, Lavaland, Medical e demais projetos de origem: conteúdo herdado com suas licenças.

As atribuições detalhadas de código e assets permanecem nos arquivos originais (`attributions.yml`, cabeçalhos SPDX e `LICENSES/`).
