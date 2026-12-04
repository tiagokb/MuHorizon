# 24 — Monetização

Status: **decidido** (2026-12-04), sessão 5 da frente 2 (`18-design-pause.md`).

## Modelo: desenhar agora, ligar depois

O jogo usa a base e os assets do MU Online, propriedade intelectual da Webzen. Cobrar dinheiro com esses recursos é um
risco legal que não é de design. Por isso:

- O design de monetização fica **decidido** e o código pode ser **preparado** (skins, coleção, passe).
- **Nada é cobrado** até haver uma decisão sobre assets e IP (trocar por assets próprios, licença, ou seguir não
  comercial).
- Enquanto isso, skins e passe funcionam como **recompensas de jogo**.

## Regra: nada de poder à venda

Nunca à venda por dinheiro real: poder, itens com atributo, zen, joias, moedas do fim de jogo, caixas, bônus de
experiência.

## O que pode ser vendido (quando houver venda)

| Categoria | Exemplos |
|---|---|
| **Skins** | Arma, armadura, asa, montaria, pet, efeitos, emotes (P14). Zero atributo |
| **Passe de temporada** | Trilha grátis para todos + trilha premium só de cosméticos, liberada jogando na temporada |
| **Conveniências de conta** | Slots de personagem, expansão de baú/inventário além da básica (I23), troca de nome e de aparência |

- Preços numa **moeda premium simples**: comprada com dinheiro, sem pacotes que deixam sobra proposital, sem troca
  por zen, joias ou qualquer moeda do jogo.

## Skins e aparência

- **Coleção da conta (transmog)**: toda aparência de item que um personagem já equipou ou conquistou entra na
  coleção da conta; qualquer peça pode usar qualquer aparência do mesmo tipo de slot. Os sets do MU viram aparências
  colecionáveis — o leveling também desbloqueia visuais.
- **Asas e montarias**: o poder fica no item; a aparência entra na coleção (docs 21 e 22).
- **Conquistadas nunca à venda**: skins de ranking, temporada e conquistas são exclusivas de quem conquistou. A loja tem
  catálogo próprio.
- **Anéis de transformação saem** (I17): nem item, nem skin.

## O que isto decide no inventário (`19-legacy-inventory.md`)

| # | Decisão |
|---|---|
| I17 | Anéis de transformação saem |
| I23 | Expansão básica por zen (doc 23); além disso, conveniência de conta |
| P14 | Emotes ficam (migrar) e abrem skins de emote |

## Fica para depois

- **Decisão de IP/assets** — antes de qualquer cobrança.
- **Fim de jogo**: quais conquistas e rankings dão quais skins; conteúdo do passe.
- **Implementação**: coleção de aparências da conta (modelo de dados, janela no cliente), aparência separada do item
  no protocolo de visual (`14-visual-equipment.md`), remoção dos anéis de transformação.
