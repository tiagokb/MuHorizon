# 20 — Loop do jogador

Status: **decidido** (2026-12-04), sessão 1 da frente 2 (`18-design-pause.md`). Define o ritmo do jogo; números
(duração da temporada, tetos, quantidades) são ponto de partida e ficam no banco (P3).

## Princípios

1. **O jogo começa no nível máximo.** O leveling é a entrada: ensina a classe e os mapas, e leva **1 a 2 semanas**
   para um jogador casual (1–2 h por dia).
2. **O poder tem teto por temporada.** Itens e talentos chegam a um teto; a temporada seguinte sobe o teto. Depois do
   teto, o progresso é horizontal: builds alternativas, cosméticos, ranking. Quem parou volta e alcança.
3. **Solo viável, grupo melhor.** Toda recompensa dá para conseguir sozinho; em party ou guild é mais rápido e tem
   conteúdo próprio (dungeon de party, arena em time, castle siege).
4. **Jogar pouco não fica para trás.** A moeda do fim de jogo tem teto semanal, as diárias são curtas, e não há
   recompensa só por logar.
5. **A conta progride, não só o personagem.** Alts são incentivados.

## As quatro escalas

| Escala | O que o jogador faz | Sistemas |
|---|---|---|
| **Sessão** (30–60 min) | Diárias rápidas, uma atividade principal (fila de arena, dungeon, evento), mercado e crafting | Missions, Desafio/arena, eventos, Mercado |
| **Dia** | Diárias e o bônus da primeira vitória em cada tipo de atividade | Missions (diária), bônus diário |
| **Semana** | Semanais, castle siege, completar o teto semanal da moeda | Missions (semanal), guild, moeda do fim de jogo |
| **Temporada** (~3 meses) | Subir no ranking, completar as recompensas da temporada, chegar ao teto novo | Arena ranqueada, facção, skins da temporada |

## Leveling (1 → máximo)

- **Missions guiam**: uma cadeia leva o jogador mapa a mapa (Lorencia → Devias → Noria → …), apresenta NPCs,
  sistemas (mercado, party, desafio, companheiros) e a classe. As quests de classe (P9) entram nessa cadeia.
- **Grind ajuda**: matar monstro e os eventos dão experiência; party tem bônus. Quem só quer farmar consegue, mais devagar.
- **Mapas antigos continuam vivos** como mapas de quem está começando; o fim de jogo usa conteúdo próprio, não os
  mesmos mapas com monstros mais fortes.

## Fim de jogo (no nível máximo)

- **Quest de especialização** libera os talentos (`16-game-design-plan.md` §5); os pontos vêm de qualquer conteúdo do
  fim de jogo (arena, dungeons, eventos, bosses, siege).
- **Atividades** (o conteúdo de cada uma é das sessões seguintes):
  - *Sob demanda*: fila de arena (1v1, 2v2, 3v3), dungeons (solo e party), Desafio.
  - *Hora marcada* (poucas, para juntar gente): castle siege semanal, invasões, um evento grande por dia.
- **Diário**: Missions diárias curtas (15–20 min no total, variando PvE, PvP e social) e o **bônus da primeira vitória**
  por tipo de atividade (primeira arena, primeiro evento, primeiro boss do dia).
- **Semanal**: Missions semanais e o **teto semanal** da moeda do fim de jogo.

## Temporada

- Duração inicial: **3 meses** (configurável).
- **Zera**: ranking (arena e facção) e as recompensas da temporada. **Fica**: personagem, nível, itens, talentos.
- **Sobe**: o teto de poder (itens e talentos da temporada nova).
- **Recompensas**: skins e títulos da temporada, para sempre na conta de quem conquistou.

## Conta e alts

- **Todas as classes liberadas desde o início** (substitui o desbloqueio por nível, P2).
- Da **conta**: cosméticos e skins, coleções, baú, algumas liberações; o segundo personagem sobe mais rápido
  (ex.: bônus de experiência até o nível do personagem mais alto da conta).
- Do **personagem**: nível, itens equipados, talentos, ranking.

## O que isto decide no inventário do legado (`19-legacy-inventory.md`)

| # | Decisão |
|---|---|
| P2 | Desbloqueio de classe por nível sai: todas as classes livres |
| P9 | Quests de classe viram parte da cadeia de leveling nas Missions |
| P11 | Buff da Elf Soldier: cabe como ajuda ao novato no leveling (forma decide no balanceamento) |
| P15 | Happy hour: formato pronto para o "evento de hora marcada" ou bônus de fim de semana |
| P3 | Nível 400: o número pode mudar (o que importa é 1–2 semanas); decide-se na sessão de itens/balanceamento |

## Fica para as próximas sessões

- **Itens**: o que é o teto de poder da temporada (tier de item? nível de opção?) e de onde vêm os itens.
- **PvP × PvE**: o que cada caminho dá; a moeda do fim de jogo (uma só ou PvE/PvP separadas) e o que ela compra.
- **Economia**: valor do teto semanal; zen e sinks; perda na morte (P12).
- **Monetização**: passe de temporada, skins.
- **Fim de jogo**: quais dungeons, eventos e bosses; regras dos eventos legados (DS, BC, CC) — `15-events-rework.md`.
