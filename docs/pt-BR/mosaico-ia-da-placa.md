# A IA do ESP-Mosaico programando em AIA-FORTH

[English](../en/mosaico-board-ai.md) · Português

O ESP-Mosaico tem uma IA própria, da Espressif. Com o AIA-FORTH instalado, ela escreve, testa na própria placa, corrige e salva programas em
Forth. Esta página mostra como pedir para o programa sair **certo** e **rápido**. Tudo aqui foi feito numa placa de verdade.

**Os programas, em código-fonte:** [pasta dos fontes](../../source/pt-BR/README.md).

## As instruções que ela segue

O firmware do AIA-FORTH já entrega à IA da placa as instruções, o guia e o glossário: não é preciso instalar nem colar nada. O texto que ela
recebe está publicado aqui: [instruções da IA da placa](../en/ai/aia-forth-skill-mosaico.md) (em inglês).

Você só precisa mandar usá-las: comece o pedido com `Use the aia_forth skill.`

## Como pedir

1. Abra a página da placa no navegador (o endereço está em *Settings > AI Model*), **Web Chat**, **New conversation**.
2. Escreva o pedido em inglês: foi assim que funcionou. A resposta pode ser em português.
3. Use uma conversa nova para cada programa.

| Diga no pedido | Por quê |
|---|---|
| `Use the aia_forth skill. Do not use other agents. Do not read guide.md or the glossary.` | gasta menos da cota grátis da semana |
| o número máximo de linhas (15 a 30) | programa grande num pedido só costuma falhar |
| `First line: NEEDS SCREEN. Last line: MAIN.` | a primeira garante as palavras da tela; a última faz o programa começar ao abrir |
| tamanhos, posições e cores em números | ela não precisa inventar |
| `IF, BEGIN and UNTIL work only inside a : definition.` | ela já errou nisso |
| `Leave the data stack empty after every frame.` | um número esquecido a cada quadro derruba o programa depois de um tempo |
| o resultado certo, se for conta (`1028 is right`) | ela confere sozinha e corrige |
| a palavra `RECURSE`, se for recursivo | ela não a usa sozinha |
| `COMPILE-NATIVE name for each word` | **é o que dá velocidade**; veja a seguir |

## Para o programa ficar rápido

O AIA-FORTH transforma o programa em código de máquina na própria placa, com a palavra `COMPILE-NATIVE`. Dois passos dão a velocidade:

1. **Compilar todas as palavras.**
2. **Escrever o laço de dentro sem chamar outras palavras.**

O ganho, medido na placa com o firmware v22 em 26 e 27/12/2026. Os programas em Lua e em AIA-FORTH foram escritos pela IA da placa, sem correção
nossa. Para cada tarefa, a IA escreveu o programa em AIA-FORTH três vezes, a partir do mesmo pedido. Só o cálculo, sem tela; cada tempo é a
mediana de pelo menos 12 medidas:

| Programa | Lua | AIA-FORTH, o do meio entre os três | Os três programas | Contra o Lua |
|---|---:|---:|---:|---:|
| 8 rainhas, 92 soluções | 228 ms | **18,5 ms** | 17,3 · 18,5 · 20,6 | **12 vezes mais rápido** |
| ordenar 200 números | 26,2 ms | **7,39 ms** | 1,93 · 7,39 · 7,39 | **3,5 vezes** |
| Collatz até 2999 | 763 ms | **26,0 ms** | 24,9 · 26,0 · 26,0 | **29 vezes** |
| primos até 8192 | 31,2 ms | **1,78 ms** | 1,55 · 1,78 · 2,28 | **17 vezes** |

- Todos os tempos do AIA-FORTH são com `COMPILE-NATIVE`. **Sem ele, o Lua ganha na ordenação e nos primos.**
- **A IA não escreve sempre igual.** Na ordenação, dois dos três programas guardaram a posição numa variável e a leram várias vezes a cada passo;
  o mais rápido deixou a posição na pilha.
- O primeiro programa das rainhas, da ordenação e do Collatz foi pedido em 26/12, na v21, com as instruções postas na placa para o teste, e medido
  de novo na v22. Os outros nove foram pedidos na v22, em 27/12.
- Em 27/12 fizemos 13 pedidos: 9 terminaram com o resultado certo, 3 foram cortados pela rede ou pelo servidor da IA, e o último esgotou a cota
  grátis do dia. Um dos programas dos primos usou o nome `SIEVE` em vez do `SOLVE` pedido.
- Cada pedido terminou em 20 segundos a 4 minutos.
- Para comparar, com as instruções antigas (até a v21), um programa de cada: 77,0, 19,8, 28,3 e 2,19 ms.

### O que custa caro

Instruções de máquina gastas a cada uso, contadas no emulador, em código já compilado:

| No laço | Custo |
|---|---:|
| `+ - * / MOD`, `DUP SWAP ROT`, `I`, ler ou gravar variável, `IF`, `ABS MIN MAX` | 4 a 9 |
| item de um vetor, no lugar: `I CELLS Q + @` | cerca de 20 |
| **chamar qualquer palavra feita com `:`, mesmo vazia** | **cerca de 120** |
| `EXECUTE` | 190 |
| `*/` | 240 |
| palavra feita com `DOES>` | 280 |
| `CATCH` | 300 |
| palavra feita com `DEFER` | 430 |

**As regras, da que mais pesa para a que menos pesa:**

1. **No laço de dentro, não chame palavras suas.** Faça a conta no lugar: `I CELLS Q + @`, e não `I Q@`. Só isso deixou a ordenação 9 vezes
   mais leve no emulador.
2. **Compile todas as palavras.** Uma esquecida, chamada pelo laço de dentro, põe a perder o que se ganhou.
3. **Recursão com `RECURSE`.**
4. **Não use o nome de uma palavra que já existe** (`ABS`, `FILL`, `ERASE`, `KEY`). A sua é mais lenta e esconde a original enquanto
   estiver na memória. Desde a v22, as palavras de um App saem da memória quando ele termina.
5. **Saia do laço assim que souber a resposta:** `UNLOOP EXIT` ou `LEAVE`.
6. **Para limpar um vetor, use `ERASE` ou `FILL`,** e não um laço.

Variável ou pilha dá quase no mesmo: use o que deixar a palavra mais simples.

### Como usar isso hoje

As instruções novas já vêm no firmware v22: com ele, é só pedir. Com a v21 ou mais antiga, atualize, ou acrescente ao pedido:

```
Make it fast: in the innermost loop do not call small helper words, write the array access in place (I CELLS Q + @). Use RECURSE for recursion. Do not redefine existing words. When the result is right, run COMPILE-NATIVE name for every word, none left out, and test again.
```

A frase acima, sozinha, não foi testada.

Num jogo o ganho aparece menos: o tempo é gasto no desenho e na espera de cada quadro (`30 MS`), não na conta.

### Um pedido rápido, exatamente como foi feito

```
Use the aia_forth skill. Do not read its docs. No App. Save with write_file /nand/aia/ai_queens.fs, at most 25 lines, in AIA-FORTH: count the solutions of 8 queens, no drawing. Method: recursive, row by row, try columns 0 to 7; an array keeps the column of each row; test each earlier row for same column or diagonal. SOLVE ( -- n ) starts from zero, returns the count. Run it: 92 is right. Fix your errors. Then COMPILE-NATIVE name for each word, test again. Answer in one sentence.
```

O que a IA da placa escreveu com as instruções novas, sem mudança (18,5 ms na v22, contra 228 ms do Lua dela):

```forth
\ 8 queens: count the solutions, recursive row by row
CREATE Q 8 CELLS ALLOT
VARIABLE CNT
VARIABLE RW
: SAFE? ( c row -- f )
  RW !
  RW @ 0 ?DO
    DUP I CELLS Q + @ = IF DROP FALSE UNLOOP EXIT THEN
    DUP I CELLS Q + @ - ABS RW @ I - = IF DROP FALSE UNLOOP EXIT THEN
  LOOP DROP TRUE ;
: SOLVE-ROW ( row -- )
  DUP 8 = IF DROP 1 CNT +! EXIT THEN
  8 0 ?DO
    I OVER SAFE? IF I OVER CELLS Q + ! DUP 1+ RECURSE THEN
  LOOP DROP ;
: SOLVE ( -- n )
  0 CNT !
  0 SOLVE-ROW
  CNT @ ;
```

Um programa nosso, escrito com cuidado, leva 18,4 ms: veja [o mesmo cálculo nas duas linguagens](mosaico.md#desempenho-o-mesmo-cálculo-em-aia-forth-e-em-lua).

## Um jogo inteiro: Pong

O pedido, exatamente como foi colado no Web Chat:

```
Do the work yourself in this conversation; do not use other agents. Activate the aia_forth skill. Do not read guide.md or the glossary. Keep it short.
Write a short one-player ping-pong in AIA-FORTH, at most 30 lines, and save it as a new App: app_id "pong", display_name "Pong". Screen 320 x 240, black.
- First line: NEEDS SCREEN. Last line: MAIN.
- A gray wall, 8 wide, on the right edge (x = 312).
- A yellow paddle, 14 x 80, at x = 24. Finger on the screen: the paddle goes at once to the height of the finger (y = finger y minus 40, kept from 0 to 160). No finger: it stays where it is.
- A white ball, 16 x 16, starts at x = 160, y = 100 and moves 4 per frame in x and 2 per frame in y. It bounces off the top, the bottom and the wall. The speed never changes.
- When the ball moves left and reaches x = 38: if it touches the paddle, it goes back to the right and HITS goes up by 1; if not, fill the screen with red, SCREEN-SHOW, 1000 MS, and the game ends.
- Show HITS as small green squares at the top, one for each hit.
- At 5 hits, celebrate: fill the screen with green, yellow, blue and green again, 250 MS each, then draw 5 white squares in the middle, SCREEN-SHOW, 2000 MS, and the game ends.
- Each frame: paint the old ball and paddle black, move, paint everything again, SCREEN-SHOW, 30 MS.
- Leave the data stack empty after every frame. IF, BEGIN and UNTIL work only inside a : definition.
Steps: 1) aia_forth_eval with everything but the last line MAIN; fix any error. 2) Draw a logo with a yellow paddle, a white ball and a gray wall, 3 to 8 rectangles, and save it with write_file as /nand/aia/pong.icon. 3) aia_forth_app_save with the complete program and "icon": "/nand/aia/pong.icon".
Answer in Portuguese, in two sentences: what you tested and whether the logo became the icon.
```

A IA da placa carregou as instruções, escreveu, fez quatro testes, desenhou o ícone e salvou o aplicativo, sem nenhum erro no caminho. O
programa, sem mudança:

```forth
NEEDS SCREEN
VARIABLE BX VARIABLE BY VARIABLE VX VARIABLE VY VARIABLE PY VARIABLE HITS VARIABLE GAME
: WALL 312 0 8 240 8 SCREEN-RECT ;
: PADDLE 24 PY @ 14 80 14 SCREEN-RECT ;
: BALL BX @ BY @ 16 16 15 SCREEN-RECT ;
: ERASE BX @ BY @ 16 16 0 SCREEN-RECT 24 PY @ 14 80 0 SCREEN-RECT ;
: MARKS 0 BEGIN DUP HITS @ < WHILE DUP 12 * 4 + 4 8 8 2 SCREEN-RECT 1+ REPEAT DROP ;
: GRAB SCREEN-TOUCH IF 40 - 0 MAX 160 MIN PY ! DROP THEN ;
: TOUCH? BY @ 16 + PY @ > BY @ PY @ 80 + < AND ;
: MOVE BX @ VX @ + BX ! BY @ VY @ + BY ! ;
: BOUNCE BY @ 0 < IF 0 BY ! 2 VY ! THEN BY @ 224 > IF 224 BY ! -2 VY ! THEN BX @ 296 > IF 296 BX ! -4 VX ! THEN ;
: LOSE 4 SCREEN-CLEAR SCREEN-SHOW 1000 MS 0 GAME ! ;
: WIN 2 SCREEN-CLEAR SCREEN-SHOW 250 MS 14 SCREEN-CLEAR SCREEN-SHOW 250 MS 1 SCREEN-CLEAR SCREEN-SHOW 250 MS 2 SCREEN-CLEAR SCREEN-SHOW 250 MS 0 BEGIN DUP 5 < WHILE DUP 24 * 104 + 112 16 16 15 SCREEN-RECT 1+ REPEAT DROP SCREEN-SHOW 2000 MS 0 GAME ! ;
: HIT 38 BX ! 4 VX ! HITS @ 1+ HITS ! HITS @ 5 >= IF WIN THEN ;
: CHECK VX @ 0 < BX @ 38 <= AND IF TOUCH? IF HIT ELSE LOSE THEN THEN ;
: FRAME ERASE MARKS GRAB MOVE BOUNCE CHECK GAME @ IF MARKS WALL PADDLE BALL SCREEN-SHOW 30 MS THEN ;
: MAIN 0 SCREEN-CLEAR WALL 160 BX ! 100 BY ! 4 VX ! 2 VY ! 0 HITS ! 80 PY ! 1 GAME ! BEGIN GAME @ WHILE FRAME REPEAT ;
MAIN
```

Este jogo **não** usa `COMPILE-NATIVE`: roda interpretado, e basta para 30 ms por quadro.

Mais pedidos prontos: o Catch, na [página do Mosaico](mosaico.md#a-ia-da-placa-programa-em-forth), e a pasta `ia` do pacote de instalação.

## Limites

- A IA usa o servidor grátis da Espressif, com limite por semana. Resposta vazia pode ser o limite: tente mais tarde.
- Jogo grande: peça em partes, ou use a IA do seu computador com o [arquivo para IA do Mosaico](ia/aia-forth-para-ia-mosaico.md).
- Ela pode errar. Abra o programa e use por um minuto antes de confiar.
