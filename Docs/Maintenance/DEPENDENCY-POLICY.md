# Política de dependências

Atualizado: 2026-12-09

## ImageSharp 3.1.12 (Six Labors)

### Situação

`SixLabors.ImageSharp` 3.1.12 vem do engine (`RobustToolbox/Directory.Packages.props`) e é a mesma versão usada pelo upstream SS14. A auditoria NuGet aponta 6 advisories:

| Código | Advisory | Gravidade |
|---|---|---|
| NU1902 | GHSA-wmxv-xphr-5c9g | moderada |
| NU1902 | GHSA-gwg2-r3hj-4w44 | moderada |
| NU1903 | GHSA-j3p4-wp97-rph4 | alta |
| NU1903 | GHSA-j9gm-c75j-xc9q | alta |
| NU1903 | GHSA-jjfr-hcj7-qf5w | alta |
| NU1903 | GHSA-v76p-62qx-wwq2 | alta |

### Por que não atualizar

A correção existe a partir de 3.2.0 (linha 3.x) ou 4.1.2 (linha 4.x). Verificado em 2026-12-09 baixando os pacotes do NuGet: a partir de 3.2.0 o pacote inclui `SixLabors.ImageSharp.targets`, que valida licença no MSBuild e **falha builds Release sem chave** (`SixLaborsLicenseKey`/`sixlabors.lic`). Em Debug o erro é tolerado (`ContinueOnError`), mas o build de release/empacotamento não.

Decisão do mantenedor (2026-12-09): o projeto é open source e não será adquirida licença Six Labors. Portanto permanece a 3.1.12 do engine, com os advisories suprimidos explicitamente em `Directory.Packages.props` (`NuGetAuditSuppress`).

Nota sobre a alternativa gratuita: a Six Labors oferece chaves **Community** gratuitas para projetos open source (assembly-scoped, aplicáveis em `licensing.sixlabors.com`). Mesmo gratuitas, o mantenedor optou por não solicitá-las: uma chave comitada no repositório fica vinculada a este fork e à sua linhagem inteira de assemblies, e preferimos não acoplar o projeto a um programa de licenciamento externo. A decisão pode ser revista se o upstream SS14 migrar para 3.2.0+/4.1.2+.

### Avaliação de risco

- Uso no repositório: processamento de imagens locais e confiáveis (RSI/PNG do próprio conteúdo, screenshots, geração de parallax em `Content.Client`, `Content.MapRenderer` e `Content.Goobstation.Shared`).
- Não há processamento de imagens recebidas de rede ou de usuários finais nesses caminhos. O job `test-map-render` roda em PRs não-draft contra `master` **sem gate de revisão**: ele decodifica sprites de tiles controlados pela própria PR antes de qualquer review, então a supressão também cobre esse caminho pré-merge. A distinção relevante é: são assets do próprio repositório (versionados, sujeitos a review no merge), não dados de terceiros em runtime.
- O upstream SS14 mantém a mesma versão (3.1.12) com a mesma justificativa de escopo de uso; o sandbox do engine **não** torna os caminhos de decodificação inacessíveis (a whitelist permite `Image.Load`), então a base real deste risco aceito é somente o escopo de inputs acima.

### Critérios de revisão

- Reavaliar quando o engine atualizar o ImageSharp.
- Reavaliar se algum código novo passar a processar imagens de origem não confiável.
- A supressão é restrita aos advisories listados; qualquer novo advisory volta a aparecer na auditoria.

## Warnings do Pow3r

Os NU1903 de `Microsoft.NETCore.App`/`Microsoft.NETCore.Jit` vêm de `Pow3r/Pow3r.csproj` (projeto antigo de terceiros). São warnings, não quebram o build, e não são suprimidos.
