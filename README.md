<h1 align="center">Oblivion Station 14</h1>

<p align="center">
  <strong>Fork brasileiro de Space Station 14 em manutenção independente, com base no Trauma Station e origem na Whiskey Station.</strong>
</p>

<p align="center">
  <a href="https://github.com/Axelthebat/Oblivion-Station-14/actions/workflows/build-test-debug.yml"><img src="https://github.com/Axelthebat/Oblivion-Station-14/actions/workflows/build-test-debug.yml/badge.svg" alt="Build &amp; Test Debug"></a>
  <a href="https://docs.spacestation14.com/">Documentação do SS14</a>
</p>

## Sobre o projeto

Oblivion Station 14 é um fork de [Space Station 14](https://github.com/space-wizards/space-station-14) mantido em português do Brasil. Ele deriva do [Trauma Station](https://github.com/Trauma-Station/Trauma-Station), que por sua vez deriva do Space Station 14, e tem origem na [Whiskey Station](https://github.com/Whiskey-Station/Whiskey-Station-14).

A proveniência é parte do projeto: histórico, autoria, créditos, avisos de licença e identificadores técnicos herdados são preservados. O rebranding trata da identidade do produto, não da origem do código.

## Características principais

- Base Space Station 14 sobre a engine [Robust Toolbox](https://github.com/space-wizards/RobustToolbox), com as camadas do Trauma Station.
- Conteúdo herdado de múltiplas bases (Trauma, Whiskey, Goobstation, Lavaland, Medical), cada uma com sua própria política de licença e atribuição.
- Localização PT-BR.
- Validação contínua de conteúdo por workflows: YAML Linter, validadores de RSI, RGA e mapas, checagem de CRLF e de travessão.
- Licenciamento por arquivo, no modelo REUSE (`LICENSES/` mais metadados de cada recurso).

## Tecnologias

- C# sobre .NET SDK 10.0.100 (`global.json`).
- Robust Toolbox como submódulo (fork `QuietToolbox` do Trauma Station).
- YAML de protótipos para o conteúdo de jogo.
- GitHub Actions para CI e CodeRabbit v3 (`.coderabbit.yaml`) para revisão de pull requests.

## Instalação

1. Clone o repositório.
2. Rode `python3 RUN_THIS.py` para inicializar os submódulos e baixar a engine.
3. Compile a solução (`dotnet build`) ou use os scripts `runserver.sh` e `runclient.sh`.

Instruções detalhadas: [guia de desenvolvimento do SS14](https://docs.spacestation14.com/en/general-development/setup.html).

## Desenvolvimento

- Documentação de manutenção em [`Docs/Maintenance/`](Docs/Maintenance/).
- Contribuições seguem o [`CONTRIBUTING.md`](CONTRIBUTING.md) e o [`CONTRIBUTING.pt-BR.md`](CONTRIBUTING.pt-BR.md); mantenedores seguem o [`REGULAMENTO-MAINTAINERS.md`](REGULAMENTO-MAINTAINERS.md).
- Toda mudança passa por CI remota (build e testes) antes do merge.

## Contribuindo

Contribuições são bem-vindas quando preservam a estabilidade e a qualidade do projeto:

1. Leia as diretrizes de contribuição.
2. Mantenha a alteração focada, documente decisões relevantes e rode as validações aplicáveis.
3. Confirme a autoria e a licença de todo código, áudio, textura ou outro asset adicionado.

### Qualidade e uso de IA

Não aceitamos contribuições de baixo esforço, produzidas em massa ou geradas integralmente por IA. Ferramentas assistivas não substituem autoria nem revisão: quem contribui deve compreender, revisar, testar e assumir responsabilidade por todo o conteúdo enviado.

## Status da CI

- Build e testes: workflow [`build-test-debug.yml`](.github/workflows/build-test-debug.yml), com o badge acima.
- Revisão de pull requests: CodeRabbit v3.
- Validadores herdados de YAML, RSI, RGA, mapas, CRLF e travessão rodam em pull requests e pushes.

## Licenças

O código deste repositório é distribuído sob a licença [AGPL-3.0-or-later](LICENSES/AGPL-3.0-or-later.txt). Arquivos provenientes de outros projetos preservam suas licenças originais; os textos disponíveis estão no diretório [LICENSES](LICENSES/).

A maioria dos assets de mídia utiliza [CC-BY-SA 3.0](https://creativecommons.org/licenses/by-sa/3.0/), salvo indicação diferente no arquivo de atribuição correspondente. Alguns assets usam [CC-BY-NC-SA 3.0](https://creativecommons.org/licenses/by-nc-sa/3.0/) ou outra licença não comercial e precisam ser removidos antes de qualquer distribuição comercial.

## Créditos e atribuições

- **Space Wizards Federation**: Space Station 14 e a engine Robust Toolbox.
- **Trauma Station**: base direta deste fork.
- **Whiskey Station**: origem do fork.
- **Goobstation, Lavaland, Medical** e demais projetos de onde conteúdo foi herdado.
- Autores de assets individuais: ver `attributions.yml` e os metadados de cada RSI.

Créditos e avisos de copyright originais são preservados e não devem ser removidos.
