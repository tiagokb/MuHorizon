# 22 — PvP × PvE

Status: **decidido** (2026-12-04), sessão 3 da frente 2 (`18-design-pause.md`). Segue o loop (`20-player-loop.md`) e os
itens (`21-items.md`). Números (tetos semanais, força do atributo de PvP, cooldowns) são do balanceamento e ficam no
banco (P3).

## Duas rotas, mesmo poder

- **Duas moedas do fim de jogo**, cada uma com teto semanal:
  - **PvE**: dungeons, bosses, eventos.
  - **PvP**: arena (ranqueada e não ranqueada), castle siege, facção.
- As duas compram equipamento do **tier da temporada**, com poder equivalente. Quem só gosta de um lado chega ao teto
  pelo seu caminho.
- O drop continua sendo a caça (afixos aleatórios, negociável); o comprado com moeda fica preso à conta (doc 21).

## Atributo de PvP

- O equipamento da rota PvP tem um **atributo que só vale contra jogadores** (reduz o dano recebido de jogadores e/ou
  aumenta o causado). Quem leva PvP a sério mantém um equipamento de PvP.
- A rota PvE não tem atributo próprio; o que a diferencia são os bônus de conjunto (ponto de partida; revisar no
  balanceamento).
- **O equipamento conta em todo PvP**, inclusive na arena ranqueada. A justiça vem do matchmaking e da entrada acessível:

## Entrada no PvP

- **Conjunto PvP inicial**: barato e rápido (poucos dias de moeda de PvP ou partidas não ranqueadas), já com o atributo
  de PvP. Reduz a distância para o topo sem igualar.
- **Fila não ranqueada**: sem ranking; dá um pouco da moeda de PvP. Serve para aprender e montar o conjunto.
- **Matchmaking por rating** na ranqueada: quem está começando enfrenta gente do seu nível.

## Regras de combate

- **Shield (SD) sai** (P8): uma barra de vida só. Escudo, quando existir, é efeito de skill, item ou talento.
- **Poções**: cooldown no mundo aberto e no castle siege; **sem poções** na arena (ranqueada ou não) e no Desafio.
- **Morte não tira nada** (P12), em PvE ou PvP: o custo é o tempo. Um custo pequeno de economia (ex.: reparo) pode
  existir — sessão de economia.
- `PvpRules` (D-F7-04) continua: cidades PvE, mapas flagged (consentido) e mapas PvP.

## Mundo aberto: facções

- **Duas facções** escolhidas pelo jogador. Nos mapas PvP, matar a outra facção dá pontos e moeda de PvP; **rank de
  facção** por temporada (zera com a temporada, como a arena).
- Substitui a ideia do Gens (removido). Quantas facções, troca de lado, relação com guild e com o castle siege ficam
  para a sessão de fim de jogo.

## O que isto decide no inventário (`19-legacy-inventory.md`)

| # | Decisão |
|---|---|
| P8 | Shield (SD) sai |
| P12 | Morte sem perda de exp/zen |
| I11 | Poções: cooldown no mundo; proibidas na arena e no Desafio (o resto é economia) |

## Fica para as próximas sessões

- **Economia**: valores dos tetos semanais e preços; poções (custo, fontes); custo de morte via reparo, se houver.
- **Fim de jogo**: facções (quantas, troca, guild), castle siege, formato da fila não ranqueada, recompensas de
  temporada por rank.
- **Balanceamento**: força do atributo de PvP; dano entre jogadores; bônus de conjunto PvE × PvP.
- **Implementação**: remover SD (atributos, poções de SD, cliente); proibir poções na arena; perda na morte off.
