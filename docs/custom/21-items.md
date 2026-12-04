# 21 — Itens

Status: **decidido** (2026-12-04), sessão 2 da frente 2 (`18-design-pause.md`). Segue o loop (`20-player-loop.md`):
o poder tem teto por temporada. Números (quanto cada + dá, chances, custos, quantos afixos) são do
balanceamento e ficam no banco (P3).

## Estrutura de um item

| Camada | O que é | Origem no MU |
|---|---|---|
| **Tier** | O degrau do item. Cada temporada traz um tier novo de fim de jogo — é o teto de poder | Novo (no leveling, os sets do MU são os degraus) |
| **+Nível** | +0 a +15 dentro do tier; a progressão fina | Nível do item (I1) |
| **Afixos** | Poucos bônus aleatórios, de valor fixo (sem % enormes); absorvem luck e a opção +4…+28 | Excellent, luck, opção (I2, I3) |
| **Conjunto** | Bônus por usar peças do mesmo conjunto; direciona a build | Ancient (I4) |

- **Requisito**: nível e classe. O requisito de atributo sai (I18): a distribuição de pontos é escolha de build.
- **Skill da arma** (I2): sai como opção do item; skills vêm de nível e Missions (abaixo).

## Upgrade (+nível)

- Pode falhar, mas **só gasta o material**: o item nunca regride nem some.
- Joias (Bless, Soul, Life, Chaos…) e a Chaos Machine continuam sendo o meio; quais joias, receitas e chances é do
  balanceamento/economia. As receitas +10…+15 (C2) seguem esta regra.

## De onde vêm os itens

- **Leveling**: os sets clássicos do MU (Leather, Bronze, Dragon…) como degraus, com menos variedade e sem farm
  longo — vêm de Missions e drop comum, trocados a cada faixa de nível.
- **Fim de jogo**:
  - **Drop** (monstros, bosses, eventos) dá a base e os afixos aleatórios — a caça.
  - **Moeda do fim de jogo** compra peças do tier de forma garantida (protege o azarado; respeita o teto semanal).
  - **Crafting** melhora e rerrola (afixos, +nível).
- **Caixas** (Box of Luck/Kundun, I14): viram recompensa de conteúdo (evento, boss, diária), com tabela visível.
  Nunca vendidas por dinheiro real.

## Troca

- O que **dropa** é negociável (trade e mercado).
- O que foi **comprado com a moeda do fim de jogo** fica preso à conta (o teto semanal não vira comércio).
- Materiais e joias são livres.

## Asas

- Continuam sendo um **slot de poder** dentro do tier.
- A **aparência vira skin**: qualquer asa conquistada ou comprada pode ser usada como visual (sistema de skins,
  sessão de monetização). A asa mais bonita não precisa ser a mais forte.

## Skills

- Liberam por **nível e Missions** da classe. Orbes e scrolls saem (I16); o drop fica para equipamento.

## Montarias e pets

- O básico vem de **Missions** (ex.: cavalo e corvo do DL na cadeia da classe); os melhores, de **conquistas** do fim
  de jogo (boss, ranking, temporada). As receitas da Chaos Machine saem (C7).
- Visual diferente pode virar skin. Os anéis de transformação (I17) também são candidatos a skin.

## O que isto decide no inventário (`19-legacy-inventory.md`)

| # | Decisão |
|---|---|
| I1, C2 | +0 a +15 fica; falha só gasta material |
| I2, I3 | Luck, opção e excellent viram afixos; skill da arma sai |
| I4 | Ancient vira bônus de conjunto |
| I8 | Asa: slot de poder + visual como skin |
| I14 | Caixas: recompensa de conteúdo com tabela visível |
| I16 | Orbes e scrolls saem |
| I18 | Requisito de atributo sai; fica nível e classe |
| C7 | Montarias por Missions e conquistas; receitas saem |

## Fica para as próximas sessões

- **PvP × PvE**: uma moeda do fim de jogo ou duas; o que o PvP dá em item (equipamento próprio? normalização na ranqueada?).
- **Economia**: joias como moeda (I15), durabilidade e reparo (I9), poções (I11), zen no baú (I22), preços.
- **Monetização**: skins (asas, montarias, anéis de transformação), expansão de inventário/baú (I23).
- **Balanceamento**: valores de tier, +nível, afixos e conjuntos; quais sets do MU são degraus de quais faixas.
- **Implementação**: modelo de dados de tier e afixos; migração do excellent/ancient; troca presa à conta
  (flag no item); remoção de orbes e do requisito de atributo — cada um vira tarefa quando a construção começar.
