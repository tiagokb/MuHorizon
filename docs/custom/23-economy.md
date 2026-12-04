# 23 — Economia

Status: **decidido** (2026-12-04), sessão 4 da frente 2 (`18-design-pause.md`). Segue o loop (`20-player-loop.md`), os
itens (`21-items.md`) e PvP × PvE (`22-pvp-pve.md`). Valores (preços, taxas, tetos, desgaste) são do balanceamento e
ficam no banco (P3).

## Moedas

| Moeda | Para quê | Troca | Fontes |
|---|---|---|---|
| **Zen** | O dinheiro: mercado, trade, NPCs, upgrade, conveniências | Livre | Missions, diárias e eventos (a maior parte); venda a NPC; pouco drop |
| **Joias** (Bless, Soul, Life, Chaos…) | Material de upgrade e crafting; mercadoria com preço próprio | Livre | Drop, recompensas |
| **Moeda PvE / moeda PvP** | Peças do tier da temporada | Presa à conta | Conteúdo do fim de jogo, com teto semanal (doc 22) |

- O mercado negocia em **zen**. As joias têm preço no mercado como qualquer item; empacotar e desempacotar joias
  (Lahap, I15) continua para facilitar a troca em quantidade.
- **Zen no baú** é da conta (I22): alts usam o zen do main (progresso da conta, doc 20).

## Fontes de zen

- **Recompensas** (Missions, diárias, semanais, eventos) são a fonte principal e controlável.
- **Venda a NPC** do drop dá o resto.
- **Zen no chão** diminui muito: farmar dinheiro com bot rende pouco, e a entrada de zen fica previsível.

## Ralos (sinks) de zen

1. **Upgrade e crafting** — o principal: cada tentativa de +nível, rerrolagem de afixo e receita cobra zen além do
   material; cresce com o tier.
2. **Mercado** — taxa ao anunciar (hoje 5%); pode subir para itens caros ou cobrar também na venda (balanceamento).
3. **Conveniências** — teleporte entre mapas, `/post` (S4), expansão básica de baú, troca de facção, reset de talentos.
4. **Reparo** — desgaste **leve** (sobretudo ao morrer) e reparo **barato** em NPC (I9). Sink pequeno e constante;
   precisa de reparo no cliente.
5. **Mercadores andantes** (E8) — aparecem em lugares e horários variáveis com estoque raro rotativo e limitado
   (materiais raros, consumíveis úteis, receitas).

Poções de vida e mana: **NPC barato** (I11). Não são barreira nem lucro; o limite é o cooldown (doc 22).

## Ritmo do fim de jogo

- Só com a moeda do fim de jogo, um jogador regular completa o equipamento do tier em **~metade da temporada**
  (~6 semanas). O teto semanal é calibrado para isso; drop e mercado aceleram.
- A segunda metade da temporada é para otimizar: afixos, +nível, o conjunto da outra rota, alts.

## O que isto decide no inventário (`19-legacy-inventory.md`)

| # | Decisão |
|---|---|
| I9 | Desgaste leve (sobretudo ao morrer), reparo barato em NPC |
| I11 | Poções: NPC barato (com as regras de PvP do doc 22) |
| I15 | Empacotar joias continua (facilita troca) |
| I22 | Zen no baú, da conta |
| E8 | Mercadores andantes com estoque raro rotativo |
| S4 | `/post` fica como conveniência paga |

## Fica para as próximas sessões

- **Monetização**: o que se vende por dinheiro real e se algo disso toca a economia (nunca zen, joias ou poder).
- **Fim de jogo**: o que cada atividade paga em zen e moedas.
- **Balanceamento**: preços, taxas, teto semanal, custo de upgrade por tier, quanto o desgaste tira.
- **Implementação**: ligar o desgaste com valores leves e o reparo no cliente; zen no baú no cliente; reduzir zen no
  chão; recompensas de zen nas Missions; estoque rotativo dos mercadores.
