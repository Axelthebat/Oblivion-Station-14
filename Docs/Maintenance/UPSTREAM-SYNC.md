# Sincronização com upstream

Atualizado: 2026-12-09

## Remotes configurados

- `origin` → Axelthebat/Oblivion-Station-14
- `whiskey` → Whiskey-Station/Whiskey-Station-14
- `upstream` → Trauma-Station/Trauma-Station

## Estado medido (2026-12-09, via API de comparação do GitHub)

| Comparação | Resultado |
|---|---|
| Oblivion/master vs Whiskey/master | idêntico (0 à frente, 0 atrás) |
| Oblivion/master vs Trauma/master | divergido: Trauma 1073 commits à frente; linhagem local 422 commits à frente do Trauma |
| Merge base com Trauma | `5d8ad0ff6a58` |

## Estratégia (pendente de aprovação)

1. Não fazer merge cego.
2. Buscar o Trauma com `git fetch --filter=blob:none upstream master` quando necessário (economia de disco/rede; sem blobs).
3. Analisar commits por área (Content.Trauma.*, protótipos, sistemas ECS) antes de integrar.
4. Integrar em branch `maintenance/trauma-sync`, uma leva por vez, com CI remota.
5. Preservar funcionalidades próprias do Whiskey/Oblivion.

## Pendências

- [ ] Fazer o fetch (sem blobs) do Trauma.
- [ ] Classificar os 1073 commits do Trauma por tema.
- [ ] Identificar conflitos prováveis.
- [ ] Definir automação de sincronização (workflow com PR de sync, sem merge automático).
