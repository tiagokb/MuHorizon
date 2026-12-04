# 19 — Inventário do legado

Status: **decidido** (2026-12-01): blocos A e B aprovados, C depois; desgaste desligado até a sessão de economia. Fontes: código e banco do openMU; do `MuMain`,
só a lista de janelas (`NewUI*.h`). "Hoje" é o que foi visto no código/banco — nada foi testado no jogo
para este documento. A coluna **Destino** é recomendação.

- **Manter** — fica; migra-se o que faltar no cliente.
- **Redesenhar** — pauta da sessão indicada; o legado fica como referência até lá.
- **Remover** — sai sem substituto direto.
- Sessões (frente 2 do doc 18): **loop**, **itens**, **PvP**, **economia**, **monetização**, **fim de jogo**; **balanceamento** fica por último.

## 1. Itens

| # | Sistema | Hoje | Destino | Por quê |
|---|---|---|---|---|
| I1 | Nível +0 a +15 (joias e mixes +10 a +15) | Funciona | Decidido (doc 21): +0 a +15, falha só gasta material | Base reconhecível; o risco de perder o item precisa de decisão |
| I2 | Luck, skill da arma, opção | Funciona | Decidido (doc 21): vira afixo; skill da arma sai | Decidir se as "opções" viram uma camada só |
| I3 | Excellent | Ativo no drop e nos bônus | Decidido (doc 21): vira afixo de valor fixo | Conceito forte; bônus em % pesam no PvP |
| I4 | Ancient (sets) | Ativo | Decidido (doc 21): bônus de conjunto | A ideia de conjunto serve |
| I5 | Sockets e seeds | 51 itens com socket, 4 receitas; nosso cliente manda sempre slot 0 | **Removido** | Sistema fracassado |
| I6 | Opção 380 (guardian) | Motor e receita | **Removido** | Sistema fracassado |
| I7 | Harmony e refino | Joia e 3 receitas | **Removido** | Mais uma camada de opção; a sessão de itens cria a nossa |
| I8 | Asas (3 níveis) | Funciona | Decidido (doc 21): slot de poder; visual vira skin | Identidade do MU; separar poder de visual |
| I9 | Durabilidade e reparo | Desgaste desligado (0 nos três campos de durabilidade do `GameConfiguration`); sem reparo no cliente | Decidido (doc 23): desgaste leve, reparo barato | Possível sink de zen |
| I10 | Flechas (munição) | Consome | **Removido** | Burocracia que não combina com MOBA; mexe no equipamento da Elf |
| I11 | Poções (vida, mana, shield, complexas) | Funciona | Decidido (doc 22) no PvP: cooldown no mundo, proibidas na arena; NPC barato (doc 23) | Uso em PvP e cooldown |
| I12 | Frutas | Lógica existe, cliente não mostra resultado | **Removido** | Poder permanente por consumível |
| I13 | Poções de cerco e álcool | Lógica existe | **Removido** | Sem conteúdo |
| I14 | Caixas (Box of Luck/Kundun) | Dropam itens | Decidido (doc 21): recompensa de conteúdo, tabela visível | De onde vêm os itens |
| I15 | Juntar/separar joias (Lahap) | Sem cliente | Decidido (doc 23): continua | Depende de a joia ser moeda |
| I16 | Orbes/scrolls de skill | Funciona | Decidido (doc 21): sai; skills por nível e Missions | Aprender por item × por nível |
| I17 | Anéis de transformação | Atributo e visual | **Remover** (doc 24) | Candidato ao sistema de skins |
| I18 | Requisito de atributo por item | Funciona | Decidido (doc 21): sai; fica nível e classe | Amarra a build |
| I19 | Itens de estação (Cherry Blossom, lucky item/coin) | Receita do Cherry Blossom; o resto só no cliente legado | **Removido** | Conteúdo morto |
| I20 | Baú: guardar e tirar | Funciona | Manter | — |
| I21 | Baú: senha | Sem cliente | **Removido** | Segurança é da conta |
| I22 | Baú: zen | Sem cliente | Decidido (doc 23): zen da conta | — |
| I23 | Expansão de inventário e baú | Motor existe | Decidido (doc 24): básica por zen, além disso conveniência de conta | Conveniência sem P2W |
| I24 | Cash shop | Só enum e opcode | **Removido** | P2W; a loja de skins será nova |

## 2. Chaos Machine e NPCs de receita

| # | Sistema | Hoje | Destino | Por quê |
|---|---|---|---|---|
| C1 | Motor de receitas | Funciona, dados no banco | Manter | Genérico |
| C2 | +10 a +15, armas do caos, asas | No banco | Decidido (doc 21): segue I1 | Segue I1 e I8 |
| C3 | Ingressos de Devil Square e Blood Castle | No banco | Redesenhar (fim de jogo) | Depende da entrada dos eventos |
| C4 | Illusion Temple (ingresso e Secromicon) | No banco | **Removido** | O evento não existe no server |
| C5 | Life Stone, Bless/Soul potion, frutas | No banco | **Removido** | Segue I12, I13 |
| C6 | Seeds, refino, restauração, 380 | Vários NPCs | **Removido** | Segue I5–I7 |
| C7 | Dark Horse, Raven, Dinorant, Fenrir | No banco | Decidido (doc 21): Missions e conquistas; receitas saem | O motor de companheiros é novo; a forma de obter, não |
| C8 | Cherry Blossom, Chaos Card | Uma receita; Chaos Card só o NPC | **Removido** | Conteúdo morto |

## 3. Personagem e progressão

| # | Sistema | Hoje | Destino | Por quê |
|---|---|---|---|---|
| P1 | Classes e evoluções | 18 registros (7 classes) | Manter | Identidade; a evolução vira Mission |
| P2 | Desbloqueio de classe por nível | Ativo (SU 1, RF 150, MG 220, DL 250) | **Remover** (loop decidiu: todas as classes livres, doc 20) | Trava a classe favorita |
| P3 | Nível 400 e pontos de atributo | Funciona | Redesenhar (itens, PvP) | Base da build |
| P4 | Master skill: views e comando antigos | Substituídos pela `TalentWindow` | **Removido** | O motor (`AddMasterPointAction`) fica: Talentos e bots usam |
| P5 | Reset de personagem | Desligado | **Removido** | Contra a progressão planejada; os bots dependem (adaptar) |
| P6 | Reset de atributos | Desligado | Redesenhar (itens) | Junto com o reset de talentos |
| P7 | Combo do DK | Ainda ligado às actions que o cast novo usa; conferir no jogo | Redesenhar (balanceamento) | Pode virar passiva |
| P8 | Shield (SD) | Ativo | Decidido (doc 22): sai | Segunda barra de vida só no PvP |
| P9 | Quests de classe (grupo 0, 16 quests) | Fluxo antigo | Redesenhar → Missions | Já decidido; furos no doc 18 |
| P10 | 483 quests de matar/coletar (grupos 15, 18, 19) | No banco, sem janela | **Removido** | Missions substitui |
| P11 | Buff da Elf Soldier | Sem cliente | Redesenhar (loop) | Ajuda a novatos |
| P12 | Perda de exp e zen na morte | Ativa | Decidido (doc 22): morte sem perda | Contra o ritmo MOBA |
| P13 | Configuração de teclas no server | Sem cliente; loadout substitui | **Removido** | Preferência de tecla é local |
| P14 | Emotes | Sem cliente | Manter (migrar) | Pequeno; abre skins de emote |
| P15 | Happy hour | Ativo | Redesenhar (loop) | Formato pronto de evento temporário |
| P16 | Skills do RF, Chain Lightning, teleportar aliado, cancelar efeito | Sem Protobuf | Redesenhar (balanceamento) | Passada de skills por classe |
| P17 | Skills sem uso (castle siege e outras) | 284 no banco | Redesenhar (balanceamento) | Separar o que é do jogador, de mob e lixo |

## 4. PvP e guild

| # | Sistema | Hoje | Destino | Por quê |
|---|---|---|---|---|
| G1 | PK (estado herói/assassino) | O método que muda o estado **não é chamado**; ainda é lido em vários lugares | **Removido** | `PvpRules` substituiu |
| G2 | Autodefesa | Plugin ativo; só alimenta o PK e os bots | **Removido** | Segue G1 |
| G3 | Guardas atacarem PK | Lê o estado | **Removido** | Segue G1 |
| G4 | Guild básica | Migrada | Manter | — |
| G5 | Aliança e rivalidade | Sem cliente | Redesenhar (fim de jogo) | Depende do conteúdo de guild |
| G6 | Guild war | Sem cliente | Redesenhar (fim de jogo) | Pode usar o motor do Desafio |
| G7 | Battle Soccer | Sem cliente | **Removido** | Nicho, com código e tabela próprios |
| G8 | Castle siege | Sem lógica de evento | Redesenhar (fim de jogo) | Nasce do zero |
| G9 | Gens | Só NPCs, enum e chat | **Removido** | Uma facção nossa seria nova |
| G10 | Configuração do duel | Usada pelo Desafio | Manter | Renomear na revisão |

## 5. Eventos, bosses e mundo

| # | Sistema | Hoje | Destino | Por quê |
|---|---|---|---|---|
| E1 | Devil Square, Blood Castle, Chaos Castle | Funcionam, congelados | Redesenhar (fim de jogo) | Doc 15 |
| E2 | Motor de minigame | Funciona | Manter | Base dos eventos novos e do Desafio |
| E3 | Illusion Temple, Doppelganger, Imperial, Crywolf, Kanturu e Raklion (eventos) | Mapas e restos, sem evento | **Removido** os restos | As ideias e os mapas entram na sessão de fim de jogo |
| E4 | Invasões (dourada, dragão, mago) | Ativas; cliente não recebe o aviso | Redesenhar (fim de jogo) | Evento de mundo serve ao loop |
| E5 | Bosses de mapa (Kundun, Erohim, Hell Maine, Selupan) | Spawn no mapa | Redesenhar (fim de jogo) | Boss precisa de mecânica |
| E6 | Kalima (Lost Map, Symbol of Kundun) | Lógica existe | Redesenhar (fim de jogo) | "Chave de dungeon" é aproveitável |
| E7 | Balgass (3ª classe) | Comandos antigos, sem cliente | Redesenhar | Segue P9 |
| E8 | Mercadores andantes | Ativo | Decidido (doc 23): estoque raro rotativo | Serve se tiver estoque especial |
| E9 | Clima | Ativo, sem cliente | **Removido** do server | Visual: fica no cliente |
| E10 | Mapas | 12 terrenos no cliente; o banco tem dezenas de mapas | Redesenhar (loop) | Escolher quais o jogo terá |
| E11 | NPCs sazonais (Golden Archer, Santa) | Sem função migrada | **Removido** | Conteúdo morto |
| E12 | Warps | Migrado | Manter | — |

## 6. Social e comandos

| # | Sistema | Hoje | Destino | Por quê |
|---|---|---|---|---|
| S1 | Chat, party, trade, amigos, cartas | Migrados | Manter | — |
| S2 | Sala de chat (Chat Server) | O projeto já saiu; ficaram restos no FriendServer, configuração e Dapr | **Removido** | O sussurro substitui |
| S3 | Aparecer offline | Sem cliente | Manter (migrar depois) | Pequeno |
| S4 | `/post` (anúncio pago) | Existe | Decidido (doc 23): conveniência paga | Possível sink |
| S5 | Comandos de GM | Existem | Manter | Revisar na frente 3 |
| S6 | Comandos de jogador `/add*` | Os por atributo estão desligados | **Removido** | A ficha já distribui |

## 7. Infraestrutura

| # | Sistema | Hoje | Destino | Por quê |
|---|---|---|---|---|
| T1 | Versões 0.75, 0.95d e 0.97d | ~6.800 linhas; a Season 6 herda parte (14 arquivos) | **Removido**: as heranças foram fundidas na S6 (banco gerado idêntico) | Temos um jogo só |
| T2 | `RemotePlayer`, pacotes, criptografia, Connect Server | Código morto | **Removido** (RemotePlayer, views/handlers binários, Network.Packets, Connect Server). Resta o núcleo de `Network` (Connection, pipes, criptografia), usado pelos testes de rede | Doc 18 |
| T3 | 83 plugins de atualização do banco | Só servem a bancos antigos | Frente 3 | Uma base nova zera o histórico |
| T4 | Bots e `OfflinePlayer` | Ativos; usam regras antigas (reset, PK, joias) | Manter até o auto-play novo | Teste de carga |
| T5 | Detecção de speed hack | Ativa, do ritmo antigo | Frente 3 | O server novo valida por conta própria |
| T6 | Dapr (8 projetos) | Fora do ambiente de dev | Frente 4 | Decidir com a medição de carga |
| T7 | Admin panel, limite por IP, banimento, idioma | Em uso | Manter | — |

## 8. Decisões

- **Bloco A — limpeza sem efeito no jogo (aprovado, feito):** I24, P4, P10, P13, S2, S6.
- **Bloco B — tira algo do jogo (aprovado; feito em fatias: PvP/guild, mundo, itens 1 (sockets, 380, Harmony), itens 2 (flechas, frutas, poções, Illusion Temple, Cherry Blossom, senha do baú) e reset):** I5, I6, I7, I10, I12, I13, I19, I21, C4, C5, C6, C8, P5, G1, G2, G3, G7, G9, E3, E9, E11.
- **Bloco C — limpeza maior de código (feito):** T1 (heranças fundidas na S6), T2 (stack binário e Connect Server).
- **Restos que ficam de propósito:** o revide dos bots (`BotSelfDefensePlugIn`, G2); os mapas dos eventos (E3) e a Santa Village (E11), que vão para a sessão de fim de jogo; valores de enum gravados como número no banco (`NpcWindow`: Illusion Temple, Doppelganger, Lucky Coin/Item; `MiniGameType`: Illusion Temple, Doppelganger; `QuestRewardType.GensAttribution`), que saem no próximo reset do banco porque tirá-los desloca os números seguintes.
- **Bloco D — vai para as sessões:** todos os "Redesenhar".

Remover item, opção ou skill do banco exige conferir antes o que já existe nos personagens (inventário,
opções nos itens, skills aprendidas) e uma migração.
