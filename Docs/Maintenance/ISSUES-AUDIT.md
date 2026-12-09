# Auditoria de issues do Whiskey Station

Atualizado: 2026-12-09
Estado: inventário completo (3 issues); correções ainda não implementadas (Fase 2/5).

Repositório de referência: https://github.com/Whiskey-Station/Whiskey-Station-14

## Inventário (via API do GitHub)

Somente 3 issues no repositório, todas abertas e sem triagem:

### #128 - test-maps reprova em toda PR: dois mapas do _ES citam 190 prototypes que não existem

- Autora: Felipealmeidaz, 2026-09-06, 2 comentários.
- Sintoma: `Maps/_ES/toast.yml` e `Maps/_ES/Shuttles/arrivals.yml` citam 190 prototypes ausentes (`AirlockMaintStationAdminLocked`, `ESCarpetFancyBlue`, `ESChemDispenser`, ...).
- Verificação local (2026-12-09): os prototypes citados continuam **AUSENTES** (`grep` em `Resources/Prototypes`). Porém `Resources/Maps/_ES/toast.yml` e `_ES/Shuttles/arrivals.yml` **não existem mais** no master atual, e nenhum mapa existente referencia esses prototypes.
- Aplicabilidade: provavelmente **parcialmente obsoleta** - a falha do `test-maps` precisa ser reconfirmada na CI remota (build local é proibido). Se ainda falhar, corrigir os prototypes faltantes ou o conteúdo importado.

### #122 - Portar a Kilo Station do /tg/station

- Autora: Felipealmeidaz, 2026-09-05, 2 comentários.
- Pedido de funcionalidade grande (novo mapa, requer remapeamento manual - DMM BYOND → YAML SS14).
- Aplicabilidade: **feature de baixa prioridade**; depende de decisão de escopo. Não implementar sem aprovação.

### #116 - Sete arquivos temporários de tradução ficaram no master

- Autora: Felipealmeidaz, 2026-09-05, 0 comentários.
- Verificação local (2026-12-09): os 7 arquivos ainda existem no master:
  `tmp_translate_batch.py`, `tmp_mass_translate_auto.py`, `tmp_translate_oneword_all.py`, `tmp_check_single_candidates.py`, `translation_status_round.csv`, `translation-check-summary.json`, `translation-check-files.csv`.
- Aplicabilidade: **imediata** - remoção simples, sem referências no código (a issue comprova com `git grep`). Fazer em branch própria com PR.

## Próximos passos

- [ ] Fix #116 (remover temporários) em `maintenance/whiskey-issues`.
- [ ] Reconfirmar #128 na CI remota antes de mexer.
- [ ] #122: aguardar decisão de escopo.
