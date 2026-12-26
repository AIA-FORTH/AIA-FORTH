# AIA-FORTH para IA — ESP-Mosaico (arquivo único)

[English](../../en/ai/aia-forth-for-ai-mosaico.md) · Português

Versão 1 · 26/12/2026 · firmware v21 do AIA-FORTH para o ESP-Mosaico (ESP32-S31). Lista de palavras conferida com o `WORDS` do
`aia-forth.exe` e com o código do firmware.

Você, IA, vai escrever um programa em **AIA-FORTH** para a placa **ESP-Mosaico**. O AIA-FORTH segue o Forth ANS, mas **não é o
gforth, o Mecrisp nem o SwiftForth**. Este arquivo tem tudo o que você precisa. Não use a sua memória de outros Forth: **se uma
palavra não está na seção 3 ou 4, ela não existe.**

Este arquivo é para uma IA fora da placa: no computador ou no navegador. A IA da própria placa já tem as instruções dela.

---

## 0. Obrigações (leia antes de escrever qualquer linha)

1. **Trabalhe nesta ordem:** escrever → testar no PC (seção 8) → corrigir → entregar. Só depois o usuário põe na placa.
2. **Só palavras das seções 3 e 4**, mais as que o seu próprio programa definir. Antes de usar uma palavra, confira a pilha dela
   aqui. Nunca adivinhe a ordem dos argumentos.
3. **Comentário de pilha em toda palavra que você definir** `( entrada -- saída )`, e **comentário de pilha no fim de cada
   linha** do corpo, mostrando o que fica na pilha depois daquela linha (veja os modelos da seção 7).
4. **Nas palavras que você escreve, no máximo 3 itens seus em jogo ao mesmo tempo.** Mais que isso: divida em palavras menores ou
   guarde valores em `VARIABLE`. Isso **não limita** chamar uma palavra pronta que pede 5 argumentos, como `SCREEN-RECT`: monte os
   argumentos logo antes da chamada.
5. **Não diga "pronto" ou "testado" sem testar o Forth.** Testar uma versão em Python ou em JavaScript **não conta**.
6. **Pare e pergunte ao usuário, em vez de decidir sozinho,** quando:
   - o pedido conflita com uma regra deste arquivo (senha em arquivo, por exemplo);
   - falta uma palavra para fazer o que foi pedido (diga qual, com a pilha que ela teria);
   - o pedido precisa de algo que o Forth do Mosaico não tem: som, câmera, Wi-Fi, MQTT, I2C ou Bluetooth.

   **Valor que é só ajuste** (cor, tempo, velocidade, tamanho) **não é motivo para parar:** escolha um valor razoável e liste-o na
   entrega.
7. **Se você mexe no computador do usuário:** grave só na pasta do projeto que ele indicou; nunca apague arquivos; **nunca grave
   firmware, nunca abra a porta serial e nunca mande nada para a placa sem o "pode" dele.** Testar no `aia-forth.exe` do PC é
   permitido e esperado.
8. **Diga a verdade sobre o que fez:** separe o que foi testado no PC, o que falta conferir na placa e o que é suposição.

---

## 1. Regras de construção

1. **Palavras em inglês, em maiúsculas,** com prefixo do assunto: `BALL-MOVE`, `SCORE-DRAW`. Mesmo que o usuário escreva em
   português, **o nome da palavra é em inglês**. Comentários e textos da tela podem ser em outra língua, **sem acentos**.
2. **Um programa por arquivo.** Nome do arquivo só com letras minúsculas sem acento, números, `-` e `_`: `tap.fs`.
3. **`NEEDS RECURSO` antes de tudo**, um por linha: `NEEDS SCREEN`, `NEEDS RGB`, `NEEDS ADC`. Sem o recurso, o programa para ali com
   uma mensagem clara (-311). `NEEDS` é só para **recurso da placa** (seção 4), não para outro módulo.
4. **Pinos e ajustes no começo do arquivo,** com nome: `CONSTANT` para o que a placa fixa (o pino do sensor), `VARIABLE` para o que
   a pessoa vai querer ajustar.
5. **A palavra principal se chama `MAIN`** e a última linha do programa é `MAIN`.
6. **`MAIN` põe todas as variáveis no valor inicial.** O programa pode ser aberto de novo sem reiniciar o Forth.
7. **Memória criada com `ALLOT` não vem zerada.** Zere com `ERASE` logo depois.
8. **Todo laço longo chama `MS`** (`30 MS` num jogo). É o que deixa o resto da placa andar e o programa ser parado.
9. **Num laço, a pilha termina cada volta como começou.** Um número esquecido por volta enche a pilha, e o programa cai depois de
   um tempo.
10. **Programa modular:** palavras curtas (1 a 5 linhas), cada uma com uma tarefa.
11. **Nunca limpe a pilha inteira** (`BEGIN DEPTH WHILE DROP REPEAT` ou parecido).
12. **Prefira o mais simples que atende o pedido.** Arquitetura que ninguém pediu só depois de perguntar.
13. Números inteiros de 32 bits. **Não há ponto flutuante.** Use `*/` para escalas (`valor 6 19000 */`).
14. **Senha nunca vai em arquivo** e você nunca inventa uma. A do grupo do rádio (`PEER-KEY`) quem digita é o usuário, na placa.

---

## 2. Formato: programa ou módulo

**Programa** (jogo, demonstração, aplicativo com ícone): é o caso comum. O arquivo roda quando a pessoa toca nele.

```forth
\ hello.fs
NEEDS SCREEN
: MAIN ( -- )
  1 SCREEN-CLEAR                          \ ( )
  100 110 S" HELLO" 15 SCREEN-TEXT        \ ( )
  SCREEN-SHOW ;                           \ ( )
MAIN
```

**Módulo** (palavras novas que ficam na placa e voltam sozinhas quando ela liga): só se o usuário pedir. O arquivo começa com
`MODULE`, tem o `NEEDS` na segunda linha e **não** chama `MAIN` no fim.

```forth
MODULE LAMP
NEEDS GPIO
VARIABLE LAMP-PIN  4 LAMP-PIN !           \ adjust: the pin the lamp is on
: LAMP-ON ( -- )   LAMP-PIN @ GPIO-OUTPUT  1 LAMP-PIN @ GPIO! ;   \ ( )
: LAMP-OFF ( -- )  LAMP-PIN @ GPIO-OUTPUT  0 LAMP-PIN @ GPIO! ;   \ ( )
END-MODULE
```

A memória do Forth no Mosaico é de 128 KB. Um módulo maior que 16 KB não passa pelo console: divida.

---

## 3. Palavras do núcleo (todas as placas)

Palavras listadas sem pilha seguem o Forth ANS (ex.: `+ ( a b -- a+b )`, `. ( n -- )`).
Notação: `n` número, `u` sem sinal, `flag` (-1 verdadeiro, 0 falso), `a` endereço, `a n` texto,
`x` qualquer, `R:` pilha de retorno. O topo da pilha é o item da direita.

### 3.1 Pilha
| Palavra | Pilha |
|---|---|
| `DUP` | `( x -- x x )` |
| `DROP` | `( x -- )` |
| `SWAP` | `( a b -- b a )` |
| `OVER` | `( a b -- a b a )` |
| `ROT` | `( a b c -- b c a )` |
| `NIP` | `( a b -- b )` |
| `TUCK` | `( a b -- b a b )` |
| `PICK` | `( ... n -- ... x )` 0 = topo (`0 PICK` = `DUP`, `1 PICK` = `OVER`) |
| `ROLL` | `( ... n -- ... )` evite |
| `?DUP` | `( x -- x x | 0 )` |
| `2DUP` `2DROP` `2SWAP` `2OVER` | pares |
| `DEPTH` | `( -- n )` |
| `>R` | `( x -- )  R: ( -- x )` |
| `R>` | `( -- x )  R: ( x -- )` |
| `R@` | `( -- x )  R: ( x -- x )` só o **topo** da pilha de retorno |
| `2>R` `2R>` `2R@` | pares na pilha de retorno |

**Pilha de retorno:** só existe acesso ao topo (`R@`). Não há `R1@`, `R2@`. Dentro de uma palavra, todo
`>R` precisa do seu `R>` (o compilador recusa o desequilíbrio, erros -291 a -293). Dentro de `DO ... LOOP`
não use `>R`/`R>` que atravessem o laço.

### 3.2 Contas e comparações
`+ - * / MOD /MOD */ */MOD NEGATE ABS MIN MAX 1+ 1- 2* 2/ AND OR XOR INVERT LSHIFT RSHIFT`
`M* UM* UM/MOD SM/REM FM/MOD S>D`

`*/` `( a b c -- a*b/c )` com resultado intermediário de 64 bits (bom para escalas).

Comparações, todas `( a b -- flag )`: `= <> < > U< U> >= <= U>= U<=`
Com zero, `( a -- flag )`: `0= 0<> 0< 0>`
`WITHIN ( n lo hi -- flag )` verdadeiro se lo <= n < hi. `TRUE` `FALSE`.

### 3.3 Memória e dados
| Palavra | Pilha |
|---|---|
| `@` `!` | `( a -- x )` `( x a -- )` |
| `C@` `C!` `+!` `2@` `2!` | byte, somar na memória, pares |
| `CELLS` `CELL+` `CHARS` `CHAR+` `ALIGN` `ALIGNED` | tamanhos (1 célula = 4 bytes) |
| `HERE` `ALLOT` `,` `C,` `UNUSED` | dicionário |
| `VARIABLE nome` | cria `( -- a )` |
| `CONSTANT nome` | `( x -- )` cria `( -- x )` |
| `VALUE nome` · `x TO nome` | valor que se troca com `TO` |
| `CREATE nome` | cria `( -- a )`; use com `ALLOT` ou `,` |
| `BUFFER: nome` | `( u -- )` área de u bytes |
| `FILL ( a u c -- )` `ERASE ( a u -- )` `BLANK` `MOVE ( de para u -- )` `CMOVE` `CMOVE>` | blocos de memória |
| `DEFER nome` · `' x IS nome` · `DEFER@` `DEFER!` `ACTION-OF` | palavra trocável |

Vetor: `CREATE ARM-POS 6 CELLS ALLOT` e o item i fica em `ARM-POS i CELLS +`.

### 3.4 Controle (só dentro de `: ... ;`)
`IF ... THEN` · `IF ... ELSE ... THEN` (não existe `ENDIF`)
`BEGIN ... UNTIL` `( flag -- )` · `BEGIN ... WHILE ... REPEAT` · `BEGIN ... AGAIN`
`limite início DO ... LOOP` · `?DO` · `+LOOP ( n -- )` · `I` `J` (não existe `K`) · `LEAVE` · `UNLOOP` · `EXIT`
`CASE  x OF ... ENDOF  ...  ENDCASE` · `RECURSE`

### 3.5 Definir palavras
`: nome ... ;` · `:NONAME` · `IMMEDIATE` · `CREATE ... DOES>` · `'` · `[']` · `EXECUTE` · `LITERAL`
`POSTPONE` · `[` `]` · `STATE` · `MARKER` · `FORGET` · `FIND` · `COMPILE,`

### 3.6 Erros
`CATCH ( xt -- 0 | erro )` · `THROW ( n -- )` · `ABORT` · `ABORT" texto"`
Depois de um erro na linha, a pilha volta ao tamanho que tinha antes da linha.

### 3.7 Texto e números
`.` `U.` `.R ( n largura -- )` `U.R` `.S` `?` `EMIT` `CR` `SPACE` `SPACES` `TYPE ( a n -- )` `PAGE`
`." texto"` (dentro de `:`) · `.( texto)` · `S" texto"` → `( -- a n )` · `S\" texto"` · `C" texto"`
`CHAR x` · `[CHAR] x` · `BL` · `COUNT` · `COMPARE ( a1 n1 a2 n2 -- n )` · `SEARCH` · `/STRING` · `-TRAILING`
`<# # #S #> HOLD HOLDS SIGN` · `>NUMBER` · `BASE` `DECIMAL` `HEX`
`KEY` `KEY?` `ACCEPT` `PARSE` `PARSE-NAME` `WORD` `EVALUATE ( a n -- )` `PAD`

### 3.8 Arquivos, módulos e blocos
`INCLUDE nome.fs` · `INCLUDED` · `OPEN-FILE CREATE-FILE CLOSE-FILE READ-FILE READ-LINE WRITE-FILE WRITE-LINE DELETE-FILE RENAME-FILE FILE-SIZE FILE-POSITION REPOSITION-FILE R/O W/O R/W BIN`
`MODULE nome` `END-MODULE` `INSTALL nome` `UNINSTALL nome` `RELOAD` `MODULES` `LIST-MODULE nome`
`OVERLAY nome` ... `END-OVERLAY` (dentro de uma definição, só via `EVALUATE`) · `RUN nome` · `COMPILE-NATIVE nome`
`BLOCK BUFFER UPDATE FLUSH SAVE-BUFFERS EMPTY-BUFFERS LOAD THRU LIST SCR BLK`
`NEEDS nome` · `HAS? ( a n -- flag )` · `RESOURCES`
`CHAIN nome` (dentro de um `RUN`: o módulo atual sai e o próximo entra, rodando o `MAIN` dele; a pilha passa adiante)
`APPS` lista os aplicativos · `n APP ( n -- )` roda o item n · `USE arquivo` troca o arquivo de blocos
**Apagam coisas: só use se o usuário pedir, com essas palavras.** `DELETE nome` (só uma palavra avulsa) ·
`DELETE-MODULE nome` (o módulo guardado, texto e nativo) · `UNINSTALL-NATIVE nome` (só o nativo) · `FACTORY-RESET`

### 3.9 Tempo
`MS ( u -- )` espera u ms **cedendo a vez** · `PAUSE` cede a vez uma vez · `MS-TICKS ( -- u )` ms desde o boot.
`IDLE-HOOK ( -- a )` variável com a palavra que roda quando a placa espera (prompt, `MS`, `PAUSE`); o
`PEERS-ON` usa. Não troque com o `PEERS` ligado.

### 3.10 Outras palavras do núcleo
`\ texto` comentário até o fim da linha · `( texto)` comentário · `SEE nome` mostra a definição · `WORDS`
`DUMP ( a n -- )` memória em hexadecimal · `LATEST ( -- a )` cabeçalho da última palavra criada
Forth ANS, sem novidade: `>BODY` `SLITERAL` `SOURCE` `SOURCE-ID` `>IN` `REFILL` `SAVE-INPUT` `RESTORE-INPUT`
`ENVIRONMENT?` `QUIT` · `BYE` no PC, sai do `aia-forth.exe`; na placa, reinicia o Forth: não use num programa
Canal compacto das IAs (AIA-BYTE), **não use num programa**: `CODES` `SIGNATURE` `COMPACT-ON`
`COMPACT-OFF` `COMPACT-MAX`

---

## 4. Palavras da placa ESP-Mosaico

Recursos do Mosaico (`RESOURCES`): `MOSAICO SCREEN GPIO ADC PWM PEER RGB RMT TOUCH`. Pinos pelo número do GPIO.
Pino ou valor inválido: -295; pino ocupado: -296; recurso ausente: -310.

### 4.1 Tela e toque (`NEEDS SCREEN`)
A tela tem **320 × 240** pontos: x de 0 a 319, y de 0 a 239, com 0 0 no canto de cima, à esquerda. A placa amplia para a tela real.

| Palavra | Pilha | Nota |
|---|---|---|
| `SCREEN-CLEAR` | `( color -- )` | pinta a tela inteira |
| `SCREEN-RECT` | `( x y w h color -- )` | retângulo cheio; o que sai da tela é cortado |
| `SCREEN-TEXT` | `( x y a n color -- )` | até 127 letras, sem acento; cada letra tem uns 6 × 10 pontos |
| `SCREEN-SHOW` | `( -- )` | mostra o que foi desenhado; uma vez no fim de cada quadro |
| `SCREEN-TOUCH` | `( -- x y true \| false )` | onde está o dedo agora |
| `SCREEN-KEY` | `( -- c )` | o toque como tecla, ou 0; não espera |
| `SCREEN-BEEP` | `( hz ms -- )` | aceita, mas ainda **não faz som** no Mosaico |
| `SAVE-APP` | `( a1 n1 a2 n2 -- )` | põe um programa da pasta `/aia` no menu, com um desenho como ícone: `S" tap.fs" S" tap.icon" SAVE-APP` |

**Cores:** 0 preto, 1 azul, 2 verde, 3 ciano, 4 vermelho, 5 magenta, 6 marrom, 7 cinza claro, 8 cinza escuro, 9 azul claro,
10 verde claro, 11 ciano claro, 12 vermelho claro, 13 rosa, 14 amarelo, 15 branco.

**Teclas do `SCREEN-KEY`:** terço esquerdo da tela = `a`, terço direito = `d`; no meio, em cima = `w`, embaixo = `s`, centro = espaço. O
dedo parado repete a tecla. Compare com `[CHAR] a =` e `BL =`.

**Número na tela:** converta antes. `10 10 SCORE @ 0 <# #S #> 15 SCREEN-TEXT`.

**Como desenhar um jogo:** a tela inteira uma vez só; depois, em cada volta, apague o que se moveu (com a cor do fundo), desenhe no
lugar novo, `SCREEN-SHOW` e `30 MS`.

**Toque novo ou dedo parado?** `SCREEN-TOUCH` diz só onde o dedo está. Para reagir uma vez por toque, guarde se ele já estava na tela na
volta anterior (modelo da seção 7.1).

### 4.2 Pinos dos encaixes laterais
Só valem estes. Esquerda: **4, 12, 13, 15, 16, 17, 18, 19, 48, 53, 55**. Direita: **5, 10, 11, 38, 46, 47**. Outro pino dá -295. Se a
câmera ou um aplicativo de fábrica estiver usando o encaixe, dá -296: peça ao usuário para fechar o aplicativo.

| Palavra | Pilha | Nota |
|---|---|---|
| `GPIO-OUTPUT` `GPIO-INPUT` `GPIO-PULLUP` `GPIO-PULLDOWN` | `( pin -- )` | modo |
| `GPIO!` | `( value pin -- )` | 0 desliga, outro liga |
| `GPIO@` | `( pin -- flag )` | |
| `GPIO-VALID?` | `( pin -- flag )` | |
| `ADC@` | `( pin -- n )` | leitura bruta; **passa de 60000**, não é de 0 a 4095 como na ESP32 |
| `ADC-MV@` | `( pin -- mV )` | |
| `ADC-OFF` | `( -- )` | solta os pinos de leitura |
| `PWM-SETUP` | `( freq bits pin -- )` | no máximo **2** pinos com PWM ao mesmo tempo |
| `PWM!` | `( value pin -- )` | 0 a 2^bits-1 |
| `PWM-STOP` | `( pin -- )` | |

**Os pinos voltam para a placa** cerca de 10 segundos depois que o programa termina. Para manter uma saída ligada, o programa
continua rodando.

### 4.3 Placa de interação, no encaixe da **direita**
| Peça | Como usar |
|---|---|
| 6 LEDs coloridos, pino 38 (`NEEDS RGB`) | `6 38 RGB-SETUP`, depois `RGB!` para cada LED e `RGB-SHOW` |
| 2 teclas de toque, pinos 11 (embaixo) e 10 (em cima) (`NEEDS TOUCH`) | `11 TOUCH@` · `10 TOUCH@`; `GPIO@` não enxerga o dedo |
| sensor de luz, pino 46 (`NEEDS ADC`) | `46 ADC@`: número maior = mais escuro (cerca de 44700 na sala clara, 63000 coberto) |
| sensor de presença, pino 5 (`NEEDS GPIO`) | `5 GPIO@`: -1 = movimento; é muito sensível |
| LED infravermelho, pino 47 (`NEEDS RMT`) | `38000 33 47 RMT-TX-SETUP`, depois `RMT-SEND` |

| Palavra | Pilha | Nota |
|---|---|---|
| `RGB-SETUP` | `( n pin -- )` | n LEDs, até 64 |
| `RGB!` | `( r g b i -- )` | cor do LED i; r, g e b de 0 a 255; i de 0 a 5 |
| `RGB-SHOW` `RGB-OFF` | `( -- )` | acende o que foi escolhido · apaga e solta o pino |
| `TOUCH@` | `( pin -- flag )` | -1 com o dedo; a primeira chamada prepara a tecla e responde 0 |
| `TOUCH-OFF` | `( -- )` | solta as teclas |
| `RMT-TX-SETUP` | `( hz duty% pin -- )` | |
| `RMT-SEND` | `( a n -- )` | n células em µs: positivo = ligado, negativo = desligado |
| `RMT-TX-OFF` | `( -- )` | |

De baixo para cima, como se vê na placa, os LEDs são i = 0, 1, 2, 3, 5, 4.
`RMT-RX-SETUP ( us pin -- )`, `RMT-LISTEN ( -- )`, `RMT-READ ( a cap -- n flag )` e `RMT-RX-OFF ( -- )` recebem pulsos; **a recepção não
foi testada no Mosaico**.

### 4.4 Outras palavras da placa
`HEAP-FREE ( -- n )` · `RESET-REASON ( -- n )` · `.RESET-REASON ( -- )`

### 4.5 Placas que conversam pelo rádio: módulos `PEERS` e `PEERS-CALL`
O Mosaico roda palavras em outra placa com AIA-FORTH, sem roteador no meio, e a outra roda palavras nele. `PEERS` atende;
`PEERS-CALL` chama. Eles precisam estar instalados no Mosaico: pergunte ao usuário.

| Palavra | Pilha | Nota |
|---|---|---|
| `PEER-KEY` | `( a n -- )` | a senha do grupo; **quem digita é o usuário**, nunca num arquivo |
| `PEER-KEY?` | `( -- flag )` | 0: falta a senha |
| `PEER-NAME` | `( a n -- )` | o nome desta placa, até 16 letras |
| `PEERS-ON` | `( channel -- )` | liga o rádio; 0 = canal atual |
| `PEERS-OFF` `PEERS` | `( -- )` | desliga · lista as placas vizinhas |
| `REMOTE` | `( -- results )` | `REMOTE kitchen TEMPERATURE` roda a palavra na outra placa |
| `REMOTE-N` | `( x1..xn n -- results )` | o mesmo, levando n números: `7 1 REMOTE-N kitchen TRIPLE` |
| `PEER-LOOKUP` | `( a n -- peer# )` | acha um vizinho pelo nome |
| `PEER-TIMEOUT` | `( -- a )` | variável: espera por tentativa, em ms (1000; são 3 tentativas) |

Vizinho que não responde: -312; nome desconhecido: -313. Trate com `CATCH`. Espere alguns segundos entre `PEERS-ON` e a primeira
chamada. Por baixo ficam `PEER-START` `PEER-STOP` `PEER-SEND` `PEER-RECV` `PEER-MAC` `PEER-BOARD` `PEER-FORGET`: use os módulos, não estas.

### 4.6 Palavras que existem, mas não servem no Mosaico
Dão -310: `WIFI-*` `.WIFI` `MQTT-*` `.MQTT` `NET-*` `I2C-*` `BLE-*` `MIC-*` `BOOT-*`. O Wi-Fi da placa é ligado na tela dela
(*Settings > Network*), não pelo Forth. O catálogo pela rede (`CATALOG` `CATALOG-SERVER` `DOWNLOAD`) também não existe no Mosaico.

---

## 5. Palavras que NÃO existem no AIA-FORTH

| Não existe | Use |
|---|---|
| `R1@` `R2@` (ler fundo da pilha de retorno) | guarde em `VARIABLE`, ou reorganize: só o topo (`R@`) é acessível |
| `-ROT` | `ROT ROT` |
| `NOT` | `0=` |
| `ENDIF` | `THEN` |
| `CELL` `CELL-` | `1 CELLS` · `1 CELLS -` |
| `2VARIABLE` `2CONSTANT` | `CREATE nome 2 CELLS ALLOT` |
| `D+` `D.` e números duplos em geral | trabalhe em 32 bits (`*/` para escalas) |
| `K` | guarde o índice externo numa `VARIABLE` |
| `FOR ... NEXT` | `n 0 DO ... LOOP` |
| `LOCALS|` `{ ... }` (variáveis locais) | `VARIABLE` ou palavras menores |
| `BOUNDS` | `OVER + SWAP` |
| `ON` `OFF` | `TRUE nome !` · `FALSE nome !` |
| `0>=` | `0< 0=` |
| `?LEAVE` | `IF LEAVE THEN` |
| `UNDER+` `2ROT` `PERFORM` `NOOP` `UMIN` `TIMES` | escreva com as palavras da seção 3 |
| `F.` `F+` e todo ponto flutuante | inteiros |
| `ALLOCATE` `FREE` | `CREATE ... ALLOT` ou `BUFFER:` |
| `[IF]` `[ELSE]` `[THEN]` | `HAS?` em tempo de execução |
| `SQRT` | escreva a sua, em inteiros |
| `SERVO-*` `MOTOR-*` `DELAY` | não há biblioteca pronta: escreva com `PWM-SETUP`, `PWM!`, `MS` |

Erros comuns de IA no Mosaico: trocar a ordem de `SCREEN-RECT` (é `x y w h cor`, a cor por último), esquecer o
`SCREEN-SHOW` (nada aparece) e usar `IF`, `DO` ou `BEGIN` fora de `: ... ;`.

---

## 6. Como escrever sem errar a pilha

- **Uma palavra, uma tarefa, até 3 itens.** Se precisar de 4 ou mais, crie palavras auxiliares.
- **Comentário de pilha no fim de cada linha** do corpo. Ao terminar, a última linha tem de bater com o
  lado direito do comentário da palavra.
- **Os dois lados do `IF`** deixam a pilha igual. Cada volta do laço deixa a pilha igual.
- **Valor usado em várias partes da palavra** (um número de braço, por exemplo): guarde numa
  `VARIABLE` (`ARM-ID !` no começo, `ARM-ID @` onde precisar) em vez de `2 PICK` repetido.
- **Cuidado com `DUP` + `PICK`:** `DUP 90 0 2 PICK ARM-MOVE` deixa um item a mais. Faça a conta.

---

## 7. Modelos completos (testados no `aia-forth.exe` com o simulador da seção 8)

### 7.1 Tela e toque: `tap.fs`
Um quadrado que muda de cor a cada toque novo.

```forth
\ tap.fs - a square that changes color at each new touch
NEEDS SCREEN
VARIABLE TAP-COLOR                   \ 1 to 15
VARIABLE TAP-DOWN                    \ was the finger down in the last frame?
: TAP-DRAW ( -- )
  110 70 100 100 TAP-COLOR @         \ ( x y w h color )
  SCREEN-RECT SCREEN-SHOW ;          \ ( )
: TAP-FINGER ( -- flag )
  SCREEN-TOUCH                       \ ( x y true | false )
  IF 2DROP TRUE ELSE FALSE THEN ;    \ ( flag )
: TAP-NEW? ( -- flag )               \ true only when the finger arrives
  TAP-FINGER DUP                     \ ( down down )
  TAP-DOWN @ 0= AND                  \ ( down new )
  SWAP TAP-DOWN ! ;                  \ ( new )
: TAP-NEXT ( -- )
  TAP-COLOR @ 15 MOD 1+ TAP-COLOR !  \ ( )
  TAP-DRAW ;                         \ ( )
: MAIN ( -- )
  4 TAP-COLOR !  FALSE TAP-DOWN !    \ ( )
  0 SCREEN-CLEAR TAP-DRAW            \ ( )
  BEGIN
    TAP-NEW? IF TAP-NEXT THEN        \ ( )
    30 MS                            \ ( ) yields; the program can be stopped here
  AGAIN ;
MAIN
```

### 7.2 Placa de interação: `light.fs`
Quanto mais escura a sala, mais LEDs azuis acendem.

```forth
\ light.fs - interaction board: the darker the room, the more LEDs light up
NEEDS RGB
NEEDS ADC
38 CONSTANT LIGHT-LED-PIN            \ fixed by the interaction board
46 CONSTANT LIGHT-SENSOR-PIN
VARIABLE LIGHT-BRIGHT  44000 LIGHT-BRIGHT !   \ adjust: reading in a lit room
VARIABLE LIGHT-DARK    63000 LIGHT-DARK !     \ adjust: reading when covered
: LIGHT-LEVEL ( -- n )               \ 0 (bright) to 6 (dark)
  LIGHT-SENSOR-PIN ADC@ LIGHT-BRIGHT @ -              \ ( above )
  6 LIGHT-DARK @ LIGHT-BRIGHT @ - */                  \ ( n )
  0 MAX 6 MIN ;                                       \ ( n )
: LIGHT-LED ( on? i -- )
  SWAP IF >R 0 0 60 R> ELSE >R 0 0 0 R> THEN          \ ( r g b i )
  RGB! ;                                              \ ( )
: LIGHT-SHOW ( n -- )
  6 0 DO I OVER < I LIGHT-LED LOOP                    \ ( n )
  DROP RGB-SHOW ;                                     \ ( )
: MAIN ( -- )
  6 LIGHT-LED-PIN RGB-SETUP                           \ ( )
  BEGIN LIGHT-LEVEL LIGHT-SHOW 100 MS AGAIN ;
MAIN
```

---

## 8. Como testar (obrigatório antes de dizer "pronto")

### 8.1 Se você roda programas no computador do usuário
O `aia-forth.exe` (na pasta do pacote) é o mesmo Forth da placa, rodando no PC. No PC não há tela nem pinos, então carregue antes o
simulador abaixo: ele **mostra** cada ordem de desenho, imita o dedo na tela e para o programa depois de 8 quadros. Grave como
`simula-mosaico.fs`:

```forth
\ Simulated ESP-Mosaico for testing on the PC (aia-forth.exe)
: NEEDS ( "name" -- )  PARSE-NAME 2DROP ;   \ every resource is simulated
VARIABLE SIM-FRAME  0 SIM-FRAME !
VARIABLE SIM-LAST   8 SIM-LAST !            \ the program is stopped after 8 frames
\ the finger in each frame: x , y ,   ( -1 , -1 , = no finger )
CREATE SIM-FINGER
  -1 , -1 ,  160 , 120 ,  160 , 120 ,  -1 , -1 ,
  20 , 120 ,  -1 , -1 ,  300 , 120 ,  -1 , -1 ,
: SIM-SPOT ( -- a )  SIM-FRAME @ 8 MOD 2* CELLS SIM-FINGER + ;
: SCREEN-TOUCH ( -- x y true | false )
  SIM-SPOT @ 0< IF FALSE ELSE SIM-SPOT @ SIM-SPOT CELL+ @ TRUE THEN ;
: SIM-ZONE ( x y -- c )
  OVER 107 < IF 2DROP [CHAR] a EXIT THEN
  OVER 212 > IF 2DROP [CHAR] d EXIT THEN
  NIP DUP 80 < IF DROP [CHAR] w EXIT THEN
  160 < IF BL ELSE [CHAR] s THEN ;
VARIABLE SIM-KEY-FRAME  -1 SIM-KEY-FRAME !   \ one key per frame
: SCREEN-KEY ( -- c )
  SIM-FRAME @ SIM-KEY-FRAME @ = IF 0 EXIT THEN  SIM-FRAME @ SIM-KEY-FRAME !
  SCREEN-TOUCH IF SIM-ZONE ELSE 0 THEN ;
: SCREEN-CLEAR ( color -- )  ." [CLEAR " . ." ]" CR ;
: SCREEN-RECT ( x y w h color -- )
  ." [RECT color " . ." h " . ." w " . ." y " . ." x " . ." ]" CR ;
: SCREEN-TEXT ( x y a n color -- )
  ." [TEXT color " . TYPE ."  y " . ." x " . ." ]" CR ;
: SCREEN-SHOW ( -- )  ." [SHOW]" CR ;
: SCREEN-BEEP ( hz ms -- )  2DROP ;
: MS ( u -- )                                \ one frame; shows the depth of the stack
  DROP  ." -- frame " SIM-FRAME @ . ." depth " DEPTH . CR
  1 SIM-FRAME +!  SIM-FRAME @ SIM-LAST @ >= IF -28 THROW THEN ;
\ interaction board
: ADC@ ( pin -- value )  DROP 50000 ;
: GPIO@ ( pin -- flag )  DROP TRUE ;
: TOUCH@ ( pin -- flag )  11 = ;             \ the bottom key is always touched
: TOUCH-OFF ( -- ) ;
: RGB-SETUP ( n pin -- )  ." [RGB-SETUP pin " . ." leds " . ." ]" CR ;
: RGB! ( r g b i -- )  ." [RGB! led " . ." b " . ." g " . ." r " . ." ]" CR ;
: RGB-SHOW ( -- )  ." [RGB-SHOW]" CR ;
: RGB-OFF ( -- )  ." [RGB-OFF]" CR ;
```

Para outra palavra da placa, acrescente uma simulação no mesmo estilo, com a mesma pilha da seção 4. Mude a tabela `SIM-FINGER` para o
dedo passar onde o seu programa espera, e `SIM-LAST` para rodar mais quadros.

Rode, na pasta dos arquivos (o programa lê comandos da entrada):

```
(echo INCLUDE simula-mosaico.fs & echo INCLUDE tap.fs & echo .S & echo BYE) | aia-forth.exe
```

**Passa quando:**
- o número depois de `depth` é o **mesmo em todos os quadros**. Se ele cresce (1, 2, 3...), a sua volta esquece um número na pilha;
- os desenhos e as cores são os esperados, e cada quadro com desenho termina em `[SHOW]`;
- a única linha com `?` é a do fim, `MAIN ?` com o código **-28**: é o simulador parando o programa. Qualquer outro `?` é erro.

Teste também as palavras uma por uma, com `.S` depois de cada uma.

### 8.2 Se você não roda programas (chat no navegador)
Faça o teste no papel: para cada palavra, escreva a pilha depois de cada linha (como nos modelos) e confira cada palavra usada contra as
seções 3 e 4. Na entrega, diga claramente: **"não testado no aia-forth.exe; conferido só no papel"**.

### 8.3 O que o PC não mostra
O tamanho real das coisas na tela, a velocidade, o toque de verdade e os sensores. Diga ao usuário o que olhar na placa.

---

## 9. Formato da entrega

1. O arquivo `.fs` completo, com o nome antes.
2. As palavras do AIA-FORTH que você usou, cada uma com a pilha **copiada deste arquivo**.
3. O resultado do teste (a saída do `aia-forth.exe`) ou a frase da seção 8.2.
4. Os valores que você escolheu sozinho e onde mudar cada um.
5. O que o usuário faz agora:
   1. abrir o arquivo no editor do AIA-FORTH, com o Mosaico ligado no cabo USB;
   2. menu **Arquivo > Enviar este arquivo para a flash da placa**;
   3. na tela do Mosaico, tocar no ícone **AIA-FORTH** e depois no nome do programa;
   4. se gostar, tocar em **+ ÍCONE** ao lado do nome, para ele virar um aplicativo no menu.

**Ícone próprio,** se o usuário pedir: um arquivo `tap.icon` ao lado do `tap.fs`, área de 96 × 96 pontos, **só** com `SCREEN-CLEAR` e
`SCREEN-RECT` e números escritos, sem variáveis nem laços:

```forth
1 SCREEN-CLEAR
20 20 56 56 14 SCREEN-RECT
```

**Mais velocidade,** em programa de cálculo, busca ou ordenação (jogo e desenho não precisam):
1. No laço de dentro, não chame palavras suas: chamar custa cerca de 120 instruções, e uma conta, de 4 a 9. Escreva no lugar: `I CELLS Q + @`.
2. Com o resultado certo, rode na placa `COMPILE-NATIVE nome` para **cada** palavra feita com `:`, sem esquecer nenhuma, e teste de novo.
3. Recursão com `RECURSE`. Evite no laço `EXECUTE`, `DEFER`, `DOES>`, `CATCH` e `*/`.
4. Não use nome de palavra que já existe (`ABS`, `FILL`, `ERASE`, `KEY`). Para limpar um vetor, `ERASE` ou `FILL`.
5. Saia do laço assim que souber a resposta: `UNLOOP EXIT` ou `LEAVE`.

Não entregue programa em outra linguagem dizendo que é Forth.
