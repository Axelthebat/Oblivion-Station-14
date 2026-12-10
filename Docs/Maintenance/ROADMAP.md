# Roadmap de manutenção

Atualizado: 2026-12-10

Ordem de execução conforme a missão (seção 14). Marcar como concluído somente com evidência.

| Fase | Descrição | Estado |
|---|---|---|
| 1 | Reconhecimento (ambiente, repo, git, branches/remotes, estrutura, workflows, licenças, CI) | ✅ concluída (2026-12-09) — ver `RECON-REPORT.md` |
| 2 | Auditoria de origem (Whiskey issues/PRs, Trauma, X3R0TH) | 🔄 em andamento — inventário Whiskey feito (PR #2, aguardando CI); X3R0TH auditado na Fase 6 |
| 3 | Licenças e rebranding | 🔄 em andamento — LICENSE raiz (PR #7), README + `.ftl` + superfícies (PR #8), aguardando CI |
| 4 | Infraestrutura de CI (Actions + CodeRabbit v3) | 🔄 em andamento — CodeRabbit v3 configurado e revisando; ImageSharp via PR #6/#9; sharding do `test-main` na PR #9; decisions sobre workflows herdados registradas em `CI-STATUS.md` |
| 5 | Correções herdadas (bugs, segurança, backports) | 🔄 em andamento — PR #9 (correções de teste herdadas) em validação |
| 6 | Jogo de cartas (X3R0TH) | 🔄 auditoria concluída e importação preparada (PR #10), aguardando CI sobre master saudável |
| 7 | Sincronização com Trauma | 🔄 medição e plano concluídos (PR #11): 1.079 commits atrás, 85 conflitos estimados via `merge-tree`; execução após PR #9 |
| 8 | Estabilização final | ⏳ pendente (depende das fases 2–7 mergeadas) |

## Ordem imediata

1. PR #9 verde → mergear (autorização do mantenedor já registrada para CI verde + CodeRabbit limpo).
2. Mergear a master nova nas branches das PRs #2, #5, #7, #8, #10, #11 e revalidar cada uma.
3. Encerrar a PR #6 (absorvida pela #9).
4. Executar a Fase 7 (sync com Trauma) na branch `maintenance/upstream-sync`.
5. Fase 8: revisões finais, licenças/rebranding verificados, documentação sincronizada.

## PRs abertas (2026-12-10)

| PR | Tema | Estado |
|---|---|---|
| #2 | Auditoria de issues/PRs do Whiskey | aberta; vermelha só pelo NU1903 herdado |
| #5 | Agregador de CI em PR draft | aberta; idem |
| #6 | ImageSharp 3.1.12 + supressões | aberta; absorvida pela #9 |
| #7 | LICENSE raiz | aberta; idem NU1903 |
| #8 | Rebranding (README, `.ftl`, superfícies) | aberta; idem NU1903 |
| #9 | Correções herdadas + deps + sharding CI | **em validação** (head `b287ef95f9`) |
| #10 | Jogo de cartas RMC-14 (Fase 6) | aberta; idem NU1903 |
| #11 | Plano de sync com Trauma (Fase 7) | aberta; idem NU1903 |

## Convenções operacionais registradas

- Toda mudança vai como PR; merge só com CI verde + CodeRabbit sem apontamentos pendentes.
- Sem build local (missão, seção 3): validação é a CI remota.
- Sem automações agendadas: acompanhamento via watcher em background (`/home/axel/.local/share/oblivion-station/watch-pr.sh`).
- Hora de referência: Cloudflare (`time.cloudflare.com`), não a do servidor.
