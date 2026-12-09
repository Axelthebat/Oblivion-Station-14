# Auditoria de licenças

Atualizado: 2026-12-09
Estado: reconhecimento inicial. Auditoria completa pendente (Fase 3).

## Evidências coletadas

- `LICENSES/AGPL-3.0-or-later.txt` presente.
- `LICENSES/MIT.txt` presente — "Copyright (c) 2017-2026 Space Wizards Federation".
- **Não existe `LICENSE` na raiz do repositório.** Achado que precisa ser resolvido (provável perda na linhagem de forks).
- Base do projeto: AGPL-3.0-or-later (Space Station 14 / Space Wizards Federation), mas assets podem ter outras licenças (CC-BY-SA 3.0, CC-BY-NC-SA 3.0 etc.).
- Submodule `RobustToolbox` → `Trauma-Station/QuietToolbox`: licença do submodule não verificada ainda.
- Heranças múltiplas: Trauma Station, Whiskey Station, Goobstation, Lavaland.

## Regras obrigatórias (da missão)

1. Não remover arquivos de licença.
2. Não modificar licenças para adequá-las à nova identidade.
3. Não transformar créditos de terceiros em créditos próprios.
4. Não remover avisos de copyright.
5. Não alterar a autoria original.
6. Preservar atribuições exigidas pelas licenças.
7. Identificar incompatibilidades entre licenças.
8. Avaliar separadamente cada asset importado.
9. Preservar arquivos LICENSES.
10. Não declarar licença única quando não for verdade.

## Checklist pendente

- [ ] Restaurar/preservar `LICENSE` raiz (sem inventar licença: verificar a intenção original da base).
- [ ] Auditar metadados de licença de assets (RSI `meta.json`, arquivos `.license`, `Resources/Textures`, `Resources/Audio`, fontes).
- [ ] Auditar licenças de bibliotecas NuGet (`Directory.Packages.props`).
- [ ] Auditar submodule QuietToolbox.
- [ ] Auditar créditos e attributions existentes (`Resources/Credits` ou equivalente).
- [ ] Auditar o jogo de cartas X3R0TH antes de qualquer importação.
- [ ] Produzir relatório final de conformidade.

> Não assumir que a licença do repositório inteiro cobre automaticamente todos os arquivos.
