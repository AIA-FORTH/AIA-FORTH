# Glossário

[English](../en/glossary.md) · Português

Todas as palavras do AIA-FORTH, com o que fazem e um exemplo. **Cada exemplo foi digitado de verdade e o resultado mostrado é o que apareceu.** `WORDS` mostra a lista viva, na placa ou no PC.

## Dois jeitos de usar este glossário

- **Com a sua IA (o jeito mais rápido).** Entregue à IA o arquivo para IA da sua placa ([Guia para IA](guia-para-ia.md#como-pôr-a-sua-ia-para-programar)) e peça em português o que você quer: "um módulo para o sensor de gás no pino 34 que avisa pelo MQTT quando passar do limite". A IA escreve, você testa na placa, conta o que aconteceu, ela corrige. Use o glossário para entender o que ela escreveu e para conferir.
- **Sozinho.** Quem já conhece Forth vai direto ao que o AIA-FORTH tem a mais: seções 11 a 26, e a tabela "Cuidados para quem vem de outros Forths" do [Guia para IA](guia-para-ia.md#3-comandos-adicionais-do-aia-forth-além-do-ans). Quem está começando lê as seções 1 a 8 digitando os exemplos, um por um.

Para testar sem placa: no editor, escolha o alvo **PC** (`aia-forth.exe` do pacote). As palavras de hardware dão -310 no PC; o resto funciona igual.

## Índice

| Forth padrão | AIA-FORTH | Placa |
|---|---|---|
| [1. Pilha](#1-pilha) | [11. Arquivos, INCLUDE e módulos](#11-arquivos-include-e-módulos) | [17. Recursos da placa](#17-recursos-da-placa-needs-has-resources) |
| [2. Contas e comparações](#2-contas-e-comparações) | [12. Blocos](#12-blocos-os-parâmetros-da-placa) | [18. Tempo e sistema](#18-tempo-e-sistema) |
| [3. Memória](#3-memória) | [13. INSTALL e UNINSTALL](#13-install-e-uninstall-o-módulo-fica-na-flash) | [19. GPIO, ADC e PWM](#19-pinos-gpio-adc-e-pwm) |
| [4. Controle](#4-controle-decisões-e-repetições) | [14. OVERLAY](#14-overlay-carregar-usar-e-devolver-a-memória) | [20. I2C](#20-i2c-sensores-relógio-lcd) |
| [5. Erros](#5-erros) | [15. COMPILE-NATIVE](#15-compile-native-código-de-máquina-na-placa) | [21. RMT](#21-rmt-pulsos-com-tempo-exato) |
| [6. Criar palavras](#6-criar-palavras-e-o-compilador) | [16. Aplicativos e catálogo](#16-aplicativos-cadeia-e-catálogo) | [22. Microfone](#22-microfone-só-na-arduino-nano-rp2040-connect) |
| [7. Texto, entrada e saída](#7-texto-entrada-e-saída) | [25. Extensões C/C++](#25-extensões-cc) | [23. Wi-Fi e MQTT](#23-rede-wi-fi-e-mqtt) |
| [8. Números e leitura do texto](#8-números-e-a-leitura-do-texto) | [26. AIA-BYTE](#26-aia-byte-comandos-compactos-para-a-ia) | [24. BLE e console pela rede](#24-ble-e-console-pela-rede) |
| [9 e 10. Mais palavras do padrão](#9-mais-palavras-do-padrão) | [27. Palavras internas](#27-palavras-internas) · [28. Regras finais](#28-factory-reset-e-a-pilha-de-retorno) | [29. Tela e toque](#29-tela-e-toque) |

## Como ler

- **Pilha** `( antes -- depois )`: o que a palavra pega e o que deixa. O topo é o item da direita. Ex.: `( a b -- b )` pega `a b` e deixa só `b`.
- `.S` mostra a pilha sem tirar nada: `<3> 10 20 30` quer dizer 3 itens, o último é o topo.
- Em Forth, **o espaço separa as palavras** (obrigatório); maiúsculas e minúsculas valem o mesmo.
- **Erro e pilha:** quando uma linha dá erro, a pilha **volta ao tamanho que tinha antes da linha**. Não é apagada. O mesmo vale para a pilha de retorno. Os itens abaixo desse corte podem ter sido alterados pela linha que falhou.
- **Camada 1** = núcleo em C. **Camada 2** = base em Forth (`base\base.fs` no pacote, aberta: dá para ler como cada palavra foi feita).
- **Marcas:** `■` = palavra da **camada 1** (núcleo em C); `□` = palavra da **camada 2** (base em Forth); `◆` = palavra **da placa** (no firmware de cada placa ou numa extensão; mesmos nomes em todas as placas; seções 18 a 25).
- Cabem 64 itens na pilha de dados e 64 na de retorno. Quando está quase cheia, até o `.` pode falhar, porque ele usa a pilha para montar os algarismos.
- `S"` e `."` funcionam dentro e fora de uma definição.

## 1. Pilha

| Palavra | O que faz | Efeito ao usar |
|---|---|---|
| ■ `DUP` `( a -- a a )` | duplica o topo (camada 1) | `5 DUP .S` → `<2> 5 5` |
| ■ `DROP` `( a -- )` | joga fora o topo | `1 2 DROP .S` → `<1> 1` |
| ■ `SWAP` `( a b -- b a )` | troca os dois de cima | `1 2 SWAP .S` → `<2> 2 1` |
| ■ `OVER` `( a b -- a b a )` | copia o segundo para o topo | `1 2 OVER .S` → `<3> 1 2 1` |
| ■ `ROT` `( a b c -- b c a )` | leva o terceiro para o topo | `1 2 3 ROT .S` → `<3> 2 3 1` |
| □ `NIP` `( a b -- b )` | joga fora o segundo | `1 2 NIP .S` → `<1> 2` |
| □ `TUCK` `( a b -- b a b )` | copia o topo para baixo do segundo | `1 2 TUCK .S` → `<3> 2 1 2` |
| □ `2DUP` `( a b -- a b a b )` | duplica o par de cima | `1 2 2DUP .S` → `<4> 1 2 1 2` |
| □ `2DROP` `( a b -- )` | joga fora o par de cima | `1 2 3 2DROP .S` → `<1> 1` |
| □ `?DUP` `( n -- n n \| 0 )` | duplica só se não for zero | `0 ?DUP .S` → `<1> 0`; `5 ?DUP .S` → `<2> 5 5` |
| ■ `DEPTH` `( -- n )` | quantos itens há na pilha | `7 8 DEPTH .S` → `<3> 7 8 2` |
| ■ `PICK` `( ... n -- ... x )` | copia o item de posição n (0 = topo) | `10 20 30 2 PICK .S` → `<4> 10 20 30 10` |
| ■ `>R` `( a -- )` | passa o topo para a pilha de retorno (uma pilha de apoio) | `: T 5 >R 1 R@ + R> + ; T .` → `11` |
| ■ `R>` `( -- a )` | traz de volta o que `>R` guardou, tirando de lá | (no exemplo acima) |
| ■ `R@` `( -- a )` | copia o topo da pilha de apoio, sem tirar | (no exemplo acima) |

`>R`, `R>` e `R@` funcionam também digitados no terminal: **a pilha de retorno não é zerada** de uma linha para a outra (como o LASTX da HP, o valor fica até ser usado). Exemplo: `5 >R` numa linha e `R> .` na seguinte → `5`. Dentro de uma palavra, cada `>R` precisa do seu `R>` antes do `;`, porque o `;` usa essa pilha para voltar a quem chamou. Em outros Forths, `>R` fora de definição pode não funcionar.

## 2. Contas e comparações

Comparações devolvem **-1** (verdadeiro: todos os bits ligados) ou **0** (falso).

| Palavra | O que faz | Efeito ao usar |
|---|---|---|
| ■ `+` `( a b -- soma )` | soma | `7 3 + .` → `10` |
| ■ `-` `( a b -- a-b )` | subtrai | `7 3 - .` → `4` |
| ■ `*` `( a b -- a*b )` | multiplica | `7 3 * .` → `21` |
| ■ `/MOD` `( a b -- resto quociente )` | divide e dá resto e quociente | `17 5 /MOD .S` → `<2> 2 3` |
| □ `/` `( a b -- quociente )` | divisão inteira | `17 5 / .` → `3` |
| □ `MOD` `( a b -- resto )` | resto da divisão | `17 5 MOD .` → `2` |
| □ `1+` `( n -- n+1 )` | soma 1 | `5 1+ .` → `6` |
| □ `1-` `( n -- n-1 )` | subtrai 1 | `5 1- .` → `4` |
| □ `NEGATE` `( n -- -n )` | troca o sinal | `5 NEGATE .` → `-5` |
| □ `ABS` `( n -- \|n\| )` | valor absoluto | `-7 ABS .` → `7` |
| □ `MIN` `( a b -- menor )` | o menor dos dois | `3 8 MIN .` → `3` |
| □ `MAX` `( a b -- maior )` | o maior dos dois | `3 8 MAX .` → `8` |
| ■ `AND` `( a b -- a&b )` | E bit a bit | `12 10 AND .` → `8` |
| ■ `OR` `( a b -- a\|b )` | OU bit a bit | `12 10 OR .` → `14` |
| ■ `XOR` `( a b -- a^b )` | OU exclusivo bit a bit | `12 10 XOR .` → `6` |
| ■ `INVERT` `( a -- ~a )` | inverte todos os bits | `0 INVERT .` → `-1` |
| ■ `LSHIFT` `( a n -- a<<n )` | desloca n bits para a esquerda | `1 4 LSHIFT .` → `16` |
| ■ `RSHIFT` `( a n -- a>>n )` | desloca n bits para a direita | `16 2 RSHIFT .` → `4` |
| ■ `0=` `( n -- flag )` | é zero? | `0 0= .` → `-1`; `5 0= .` → `0` |
| ■ `0<` `( n -- flag )` | é negativo? | `-3 0< .` → `-1` |
| □ `0>` `( n -- flag )` | é positivo? | `4 0> .` → `-1` |
| ■ `=` `( a b -- flag )` | são iguais? | `4 4 = .` → `-1` |
| □ `<>` `( a b -- flag )` | são diferentes? | `3 4 <> .` → `-1` |
| ■ `<` `( a b -- flag )` | a é menor que b? | `3 5 < .` → `-1` |
| ■ `<=` `( a b -- flag )` · `>=` | menor ou igual; maior ou igual | `3 3 <= .` → `-1`; `2 3 >= .` → `0` |
| □ `>` `( a b -- flag )` | a é maior que b? | `5 3 > .` → `-1` |
| ■ `U<` `( a b -- flag )` | a é menor que b, sem sinal | `-1 1 U< .` → `0` (o -1 sem sinal é enorme) |
| ■ `U<=` `( a b -- flag )` · `U>=` | o mesmo, sem sinal | `-1 1 U>= .` → `-1` |
| □ `TRUE` `( -- -1 )` | o valor verdadeiro | `TRUE .` → `-1` |
| □ `FALSE` `( -- 0 )` | o valor falso | `FALSE .` → `0` |
| □ `CELLS` `( n -- n*4 )` | bytes de n células (4 bytes cada) | `3 CELLS .` → `12` |
| □ `CELL+` `( a -- a+4 )` | endereço da célula seguinte | `100 CELL+ .` → `104` |

Contas de 32 bits: se passar do limite, "dá a volta" (como no hardware), sem travar. `/MOD` por zero dá `divisao por zero (-10)`.

## 3. Memória

**Endereço e célula:** a memória é uma fila de posições numeradas; o número de cada uma é o **endereço**. Uma **célula** é um pedaço de 4 bytes que guarda um número. Palavras como `@` e `!` sempre pedem o endereço na pilha, nunca o nome. Por isso, com `VARIABLE X`, o nome `X` **devolve o endereço** da célula, e não o valor: `X .` mostra um número de endereço qualquer, e `X @ .` mostra o valor guardado. `42 X !` quer dizer "guarde o 42 na célula de endereço X".

**Como na calculadora HP** (`STO`, `RCL`): uma `VARIABLE` é o registrador. `VARIABLE R0` cria; `5 R0 !` guarda (STO 0); `R0 @` traz o valor (RCL 0). Somar ao registrador (STO+ 0): `R0 @ 5 + R0 !`. Ou com a palavra padrão `+!`: `5 R0 +!` (seção 9). Diferença: `R0 @` e `R0 !` pegam o valor da pilha de dados, sem tirar do registrador.

| Palavra | O que faz | Efeito ao usar |
|---|---|---|
| ■ `@` `( endereço -- valor )` | **lê o valor** que está guardado na célula daquele endereço | `VARIABLE X 42 X ! X @ .` → `42` |
| ■ `!` `( valor endereço -- )` | **guarda o valor** na célula daquele endereço | (no exemplo acima) |
| ■ `C@` `( endereço -- byte )` | lê o byte guardado naquele endereço | `65 X C! X C@ .` → `65` |
| ■ `C!` `( byte endereço -- )` | guarda o byte naquele endereço | (no exemplo acima) |
| ■ `HERE` `( -- endereço )` | próximo lugar livre do dicionário | `HERE 4 ALLOT HERE SWAP - .` → `4` |
| ■ `ALLOT` `( n -- )` | reserva n bytes no dicionário | (no exemplo acima) |
| ■ `,` `( valor -- )` | guarda uma célula no `HERE` e avança | `HERE 99 , @ .` → `99` |
| ■ `C,` `( byte -- )` | guarda um byte no `HERE` e avança | `HERE 7 C, C@ .` → `7` |
| ■ `ALIGN` `( -- )` | avança o `HERE` até um múltiplo de 4 | — |
| ■ `ALIGNED` `( a -- a' )` | arredonda o endereço para múltiplo de 4 | `5 ALIGNED .` → `8` |
| □ `VARIABLE` `( "nome" -- )` | cria uma variável (começa em 0); o nome devolve o endereço | `VARIABLE CONT 0 CONT ! CONT @ 1+ CONT ! CONT @ .` → `1` |
| □ `CONSTANT` `( n "nome" -- )` | cria uma constante; o nome devolve o valor | `100 CONSTANT CEM CEM .` → `100` |
| □ `VALUE` `( n "nome" -- )` | cria um valor que se muda com `TO` | `5 VALUE V2 V2 .` → `5` |
| □ `TO` `( n "nome" -- )` | muda um `VALUE` | `8 TO V2 V2 .` → `8` |
| □ `>BODY` `( xt -- a )` | endereço dos dados de uma palavra feita com `CREATE` | uso interno de `TO` |

Endereço fora da memória dá `endereco invalido (-9)`; nunca estraga o que está ao lado.

## 4. Controle: decisões e repetições

Só dentro de uma definição (`: ... ;`).

| Palavra | O que faz | Efeito ao usar |
|---|---|---|
| □ `IF` `( flag -- )` | executa o que vem até `THEN`/`ELSE` só se não for zero | `: SINAL 0< IF ." neg" ELSE ." pos" THEN ; -2 SINAL` → `neg` |
| □ `ELSE` | o ramo "senão" do `IF` | `2 SINAL` → `pos` |
| □ `THEN` | fecha o `IF` | (no exemplo acima) |
| □ `BEGIN` `UNTIL` `( flag -- )` | repete até o flag ser verdadeiro | `: T 0 BEGIN 1+ DUP . DUP 3 = UNTIL DROP ; T` → `1 2 3` |
| □ `BEGIN` `WHILE` `REPEAT` | repete enquanto o flag de `WHILE` for verdadeiro | `: T 3 BEGIN DUP WHILE DUP . 1- REPEAT DROP ; T` → `3 2 1` |
| □ `BEGIN` `AGAIN` | repete para sempre (só se sai com `EXIT`, `THROW`...) | `: T 0 BEGIN 1+ DUP . DUP 3 = IF DROP EXIT THEN AGAIN ; T` → `1 2 3` |
| □ `DO` `LOOP` `( limite início -- )` | repete com um contador; o laço vai de início até limite-1 | `: T 5 0 DO I . LOOP ; T` → `0 1 2 3 4` |
| □ `+LOOP` `( passo -- )` | como `LOOP`, mas com passo | `: T 10 0 DO I . 3 +LOOP ; T` → `0 3 6 9` |
| □ `I` `( -- n )` | contador do laço atual | (nos exemplos acima) |
| □ `J` `( -- n )` | contador do laço de fora, em laços aninhados | `: T 2 0 DO 3 0 DO J . I . LOOP LOOP ; T` → `0 0 0 1 0 2 1 0 1 1 1 2` |
| □ `LEAVE` | sai do laço `DO` na hora | `: T 10 0 DO I . I 2 = IF LEAVE THEN LOOP ; T` → `0 1 2` |
| ■ `UNLOOP` | descarta o laço `DO` antes de um `EXIT` | `: T 10 0 DO I 3 = IF UNLOOP EXIT THEN I . LOOP ; T` → `0 1 2` |
| ■ `EXIT` | sai da palavra que está rodando | `: T2 1 . EXIT 2 . ; T2` → `1` |
| ■ `EXECUTE` `( xt -- )` | executa a palavra cujo endereço está na pilha | `3 ' DUP EXECUTE .S` → `<2> 3 3` |
| ■ `RECURSE` | a palavra chama a si mesma | `: FAT DUP 1 > IF DUP 1- RECURSE * THEN ; 5 FAT .` → `120` |

## 5. Erros

| Palavra | O que faz | Efeito ao usar |
|---|---|---|
| ■ `CATCH` `( xt -- código )` | roda a palavra protegida; devolve 0 se deu certo, ou o número do erro | `: T8 10 0 / ; ' T8 CATCH .` → `-10` |
| ■ `THROW` `( código -- )` | se o código não for zero, dá esse erro | `: T9 5 THROW ; ' T9 CATCH .` → `5` |
| □ `ABORT` `( -- )` | dá o erro -1 | `ABORT` → `ABORT ? abortado (-1)` |

A lista completa dos códigos, com o que fazer em cada um, está em [Códigos de erro](erros.md). Na tela, as mensagens saem na língua escolhida na instalação.

**O -22 (estrutura incompleta):** o `:` anota quantos itens há na pilha, e o `;` confere. Causas comuns: `IF` sem `THEN`, `DO` sem `LOOP`, `BEGIN` sem `UNTIL`/`REPEAT`; palavra `IMMEDIATE` que deixou um valor (use `LITERAL`, seção 6); número entre `[ ]` sem `LITERAL`. A definição que falha some inteira.

## 6. Criar palavras e o compilador

| Palavra | O que faz | Efeito ao usar |
|---|---|---|
| ■ `:` `( "nome" -- )` | começa uma palavra nova | `: XLERB 2 3 + . ;` e depois `XLERB` → `5` |
| ■ `;` | termina a palavra | (no exemplo acima) |
| ■ `IMMEDIATE` | a última palavra criada passa a rodar também durante a compilação | `: SAUDA ." oi " ; IMMEDIATE : T5 SAUDA ." depois " ; T5` → `oi depois` (o `oi` sai ao compilar). Se ela deixar um valor na pilha, use `LITERAL` para guardá-lo na palavra: `: PROVA7 7 ; IMMEDIATE : PROVA10 PROVA7 LITERAL ; PROVA10 .` → `7`. Sem o `LITERAL` (`: PROVA8 PROVA7 ;`) → `; ? estrutura incompleta (-22)` |
| ■ `CREATE` `( "nome" -- )` | cria uma palavra que devolve o endereço dos seus dados | `CREATE V 3 , 4 , V @ . V CELL+ @ .` → `3 4` |
| ■ `DOES>` | diz o que as palavras criadas por esta definição fazem | `: DOBRO CREATE , DOES> @ 2 * ; 9 DOBRO NOVE NOVE .` → `18` |
| ■ `'` `( "nome" -- xt )` | pega o endereço de execução de uma palavra | `3 ' DUP EXECUTE .S` → `<2> 3 3` |
| ■ `FIND` `( c-addr -- c-addr 0 \| xt ±1 )` | procura um nome (com o tamanho no primeiro byte) | `CREATE N 3 C, 68 C, 85 C, 80 C, N FIND NIP .` → `-1` (achou `DUP`) |
| ■ `[` `]` | sai e volta ao modo de compilação, para fazer uma conta durante a definição | `: T6 [ 2 3 + ] LITERAL . ; T6` → `5` |
| ■ `LITERAL` `( n -- )` | guarda um número dentro da definição | (no exemplo acima) |
| ■ `STATE` `( -- endereço )` | 0 = interpretando, diferente de 0 = compilando | `STATE @ .` → `0` |
| ■ `POSTPONE` `( "nome" -- )` | faz a palavra nova compilar `nome` (usado para criar palavras como `IF`) | `: SOMA2 2 + ; : S2I POSTPONE SOMA2 ; IMMEDIATE : T7 1 S2I . ; T7` → `3` |
| ■ `LATEST` `( -- endereço )` | endereço do cabeçalho da última palavra criada | uso interno de `WORDS` |
| ■ `SLITERAL` `( a n -- )` | guarda um texto dentro da definição | uso interno de `S"` |

## 7. Texto, entrada e saída

| Palavra | O que faz | Efeito ao usar |
|---|---|---|
| □ `.` `( n -- )` | mostra o número e tira da pilha | `7 3 + .` → `10` |
| □ `.S` `( -- )` | mostra a pilha inteira, sem tirar nada | `10 20 30 .S` → `<3> 10 20 30` |
| ■ `EMIT` `( código -- )` | mostra o caractere de código dado | `65 EMIT` → `A` |
| □ `CR` | muda de linha | `65 EMIT CR 66 EMIT` → `A` e, na linha de baixo, `B` |
| □ `SPACE` | mostra um espaço | `65 EMIT SPACE 66 EMIT` → `A B` |
| □ `SPACES` `( n -- )` | mostra n espaços | `65 EMIT 3 SPACES 66 EMIT` → `A   B` |
| □ `TYPE` `( a n -- )` | mostra n caracteres a partir do endereço | `: T18 S" abc" TYPE ; T18` → `abc` |
| □ `S"` `( "texto" -- a n )` | guarda o texto até `"` e devolve endereço e tamanho; dentro e fora de definição | (no exemplo acima); direto: `S" fora" TYPE` → `fora` |
| □ `."` `( "texto" -- )` | mostra o texto até `"`; dentro e fora de definição | `: OI ." ola" ; OI` → `ola`; direto: `." direto"` → `direto` |
| □ `.(` `( "texto" -- )` | mostra o texto até `)`, na hora | `.( oi)` → `oi` |
| □ `CHAR` `( "x" -- código )` | código do próximo caractere | `CHAR A .` → `65` |
| □ `[CHAR]` | o mesmo, dentro de uma definição | `: T19 [CHAR] A EMIT ; T19` → `A` |
| ■ `KEY` `( -- código )` | pega o próximo caractere da entrada; na janela do PC, ele só chega depois do Enter | `KEY .` e, na linha seguinte, `A` → `65` |
| □ `PAGE` | limpa a tela inteira, inclusive o que rolou para cima, como o `cls` do Windows | `PAGE` → tela limpa, cursor no canto (manda `ESC [2J ESC [H`) |
| ■ `KEY?` `( -- flag )` | tem tecla esperando? | — |
| ■ `MS-TICKS` `( -- ms )` | milissegundos desde que a placa (ou o PC) ligou | `MS-TICKS 0> .` → `-1` |
| ■ `BYE` | sai do programa (PC) | `BYE` fecha a janela |

## 8. Números e a leitura do texto

| Palavra | O que faz | Efeito ao usar |
|---|---|---|
| ■ `BASE` `( -- endereço )` | a base numérica (10 = decimal) | `2 BASE ! 101 DECIMAL .` → `5` |
| □ `DECIMAL` | liga a base 10 | (no exemplo acima) |
| □ `HEX` | liga a base 16 | `HEX FF DECIMAL .` → `255` |
| ■ `PARSE` `( delimitador -- a n )` | lê o texto até o delimitador | `: T3 41 PARSE TYPE ; T3 casa) 5 .` → `casa5` |
| ■ `PARSE-NAME` `( -- a n )` | lê a próxima palavra | `PARSE-NAME abc TYPE` → `abc` |
| ■ `EVALUATE` `( a n -- )` | executa um texto que está na memória | `: T4 S" 2 3 + ." EVALUATE ; T4` → `5` |
| ■ `SOURCE` `( -- a n )` | a linha que está sendo lida | `SOURCE TYPE` mostra a própria linha |
| ■ `>IN` `( -- endereço )` | até onde a linha já foi lida | uso avançado |
| □ `(` | comentário até `)` | `( isto e comentario )` → nada |
| □ `\` | comentário até o fim da linha | `\ isto tambem` → nada |
| □ `WORDS` | lista as palavras do dicionário, da mais nova para a mais antiga | `WORDS` → `T19 T18 ... EXIT EXECUTE` |

## 9. Mais palavras do padrão

| Palavra | O que faz | Efeito ao usar |
|---|---|---|
| □ `+!` `( n endereço -- )` | soma n ao valor guardado (como o STO+ da HP) | `VARIABLE R0 5 R0 ! 3 R0 +! R0 @ .` → `8` |
| □ `2SWAP` `( a b c d -- c d a b )` | troca os dois pares de cima | `1 2 3 4 2SWAP .S` → `<4> 3 4 1 2` |
| □ `2OVER` `( a b c d -- a b c d a b )` | copia o segundo par para o topo | `1 2 3 4 2OVER .S` → `<6> 1 2 3 4 1 2` |
| □ `2@` `2!` | lê e guarda um par de células | `CREATE PAR 2 CELLS ALLOT 10 20 PAR 2! PAR 2@ .S` → `<2> 10 20` |
| □ `WITHIN` `( n baixo alto -- flag )` | baixo ≤ n < alto? | `5 1 10 WITHIN .` → `-1`; `10 1 10 WITHIN .` → `0` |
| □ `2*` `2/` | dobra; divide por 2 arredondando para baixo | `7 2* .` → `14`; `-7 2/ .` → `-4` |
| □ `0<>` | é diferente de zero? | `5 0<> .` → `-1` |
| □ `*/` `( a b c -- a*b/c )` | multiplica e divide sem estourar no meio (64 bits) | `1000000 1000000 1000 */ .` → `1000000000` |
| □ `*/MOD` | o mesmo, com resto e quociente | — |
| □ `S>D` `( n -- d )` | número de 1 célula para 2 células (64 bits) | usado com `FM/MOD` e `SM/REM` |
| ■ `M*` <b style="color:#ff9f1c">UM*</b> | multiplica dando resultado de 64 bits (com e sem sinal) | `65536 65536 UM* . .` → `1 0` (a parte alta primeiro) |
| ■ `UM/MOD` | divide 64 bits sem sinal por 32: resto e quociente | base do `#` |
| ■ `SM/REM` | divisão com sinal, simétrica (como o `/MOD`) | `-7 S>D 2 SM/REM . .` → `-3 -1` |
| □ `FM/MOD` | divisão com sinal, arredondando para baixo | `-7 S>D 2 FM/MOD . .` → `-4 1` |
| □ `U.` `( u -- )` | mostra sem sinal | `-1 U.` → `4294967295` |
| □ `<#` `#` `#S` `HOLD` `SIGN` `#>` | montam um número em texto, do jeito do padrão | o `.` agora é feito com elas: `-2147483648 .` → `-2147483648` |
| □ `?DO` | como o `DO`, mas não entra se limite = início | `: T1 5 5 ?DO I . LOOP ." fim" ; T1` → `fim` |
| □ `FILL` `( a n c -- )` | enche n bytes com c | `CREATE BUF 8 ALLOT BUF 8 42 FILL BUF 8 TYPE` → `********` |
| □ `MOVE` `( origem destino n -- )` | copia n bytes, certo mesmo com sobreposição | `S" abcdef" BUF SWAP MOVE BUF BUF 2 + 4 MOVE BUF 6 TYPE` → `ababcd` |
| □ `CMOVE` `CMOVE>` | copiam do começo para o fim / do fim para o começo | — |
| □ `COUNT` `CHARS` `CHAR+` | texto com tamanho no 1º byte; tamanho de caracteres | — |
| □ `S"` `."` (fora de definição) | agora funcionam também digitados direto | `S" ola mundo" TYPE` → `ola mundo`; `." direto"` → `direto` |
| □ `ABORT"` `( flag "texto" -- )` | se o flag for verdadeiro, mostra o texto e aborta | `: T4 0= ABORT" deu zero" ." passou" ; 0 T4` → `deu zero` e `T4 ? abortado (-1)` |
| □ `ACCEPT` `( a n -- lidos )` | lê até n caracteres do teclado, até o Enter | — |
| □ `[']` | o `'` dentro de uma definição | `: T3 ['] DUP EXECUTE ; 4 T3 .S` → `<2> 4 4` |
| □ `SEE` | mostra como a palavra foi definida | `: QUADRADO DUP * ; SEE QUADRADO` → `: QUADRADO DUP * ;`; `SEE DUP` → `primitiva do nucleo (camada 1)` |
| □ `MARKER` | cria um marco; executar o nome apaga o marco e tudo o que veio depois | `MARKER LIMPA : X1 1 ; LIMPA X1` → `X1 ? palavra desconhecida (-13)` |
| □ `FORGET` | apaga a palavra e todas as criadas depois dela (padrão ANS) | `FORGET QUADRADO`; `FORGET DUP` → `palavra do nucleo ou da base: nao pode ser apagada (-15)` |

O `SEE` mostra o `IF`, o `DO` e os outros com os nomes do fonte (seção 10).

## 10. O conjunto completo do padrão

Com estas, a camada 2 tem todo o conjunto CORE do padrão ANS, o CORE EXT (menos as obsolescentes), mais `?` e `DUMP` (TOOLS) e `/STRING BLANK COMPARE SEARCH` (STRING).

| Palavra | O que faz | Efeito ao usar |
|---|---|---|
| □ `BL` | o código do espaço | `BL .` → `32` |
| □ `U>` | maior, sem sinal | `-1 1 U> .` → `-1` (o -1 sem sinal é o maior número) |
| □ `ROLL` `( xu ... x0 u -- ... xu )` | tira o item u da pilha e põe no topo | `1 2 3 4 3 ROLL .S` → `<4> 2 3 4 1` |
| □ `2>R` `2R>` `2R@` | dois itens de uma vez na pilha de retorno | `: T-2R 10 20 2>R 2R@ 2R> ; T-2R .S` → `<4> 10 20 10 20` |
| □ `CASE` `OF` `ENDOF` `ENDCASE` | escolhe pelo valor; o que não cair num `OF` vai para o fim | `: DIA CASE 1 OF ." domingo" ENDOF 2 OF ." segunda" ENDOF ." outro: " DUP . ENDCASE ;` `1 DIA 9 DIA` → `domingo` `outro: 9` |
| ■ `:NONAME` `( -- xt )` | definição sem nome; deixa o xt | `:NONAME 3 * ; 7 SWAP EXECUTE .` → `21`; o `RECURSE` funciona dentro dela |
| □ `COMPILE,` `( xt -- )` | compila a palavra xt na definição em andamento | `: T-COMP [ ' DUP COMPILE, ] * ; 6 T-COMP .` → `36` |
| ■ `C"` | texto com o tamanho no 1º byte (só dentro de definição) | `: T-C" C" abc" ; T-C" COUNT TYPE` → `abc` |
| □ `DEFER` `IS` `ACTION-OF` `DEFER@` `DEFER!` | palavra que executa outra, trocada depois | `DEFER FALA :NONAME ." ola" ; IS FALA FALA` → `ola`; sem o `IS`: `FALA ? DEFER sem acao (falta o IS) (-265)` |
| □ `BUFFER:` `( n "nome" -- )` | reserva n bytes com nome | `10 BUFFER: AREA` |
| □ `ERASE` `BLANK` `( a n -- )` | enche com zeros; com espaços | `AREA 3 BLANK AREA C@ .` → `32` |
| □ `PAD` | área de rascunho do usuário, 128 bytes | `PAD 3 65 FILL PAD 3 TYPE` → `AAA` |
| □ `.R` `U.R` `( n largura -- )` | mostra alinhado à direita | `-42 6 .R 42 6 U.R` → `   -42    42` |
| □ `HOLDS` | põe um texto inteiro no número em montagem (`<# #>`) | `0 0 <# 35 HOLD S" xy" HOLDS #> TYPE` → `xy#` |
| □ `?` `( endereço -- )` | mostra o valor guardado | `VARIABLE V 77 V ! V ?` → `77` |
| □ `DUMP` `( a n -- )` | mostra a memória em hexadecimal, 16 bytes por linha | `CREATE DD 65 C, 66 C, 0 C, 255 C, DD 4 DUMP` → `5A54: 41 42 00 FF  AB..` (o endereço muda) |
| □ `/STRING` `( a n k -- a+k n-k )` | pula k caracteres do começo | `S" abcdef" 2 /STRING TYPE` → `cdef` |
| □ `COMPARE` | 0 = iguais; -1 = o primeiro vem antes; 1 = depois | `S" abc" S" abd" COMPARE .` → `-1`; `S" ab" S" abc" COMPARE .` → `-1` |
| □ `SEARCH` | procura um texto dentro de outro | `S" o rato roeu" S" rato" SEARCH . TYPE` → `-1 rato roeu` |
| □ `S\"` | como o `S"`, com escapes: `\n` `\t` `\r` `\e` `\q` ou `\"` `\\` `\xHH` `\a \b \f \v \l \m \z` | `S\" a\tb" TYPE` → `a	b` (com tabulação) |
| □ `WORD` `( c -- c-addr )` | pula os c do começo e lê até o próximo c (jeito antigo; o novo é `PARSE-NAME`) | `CHAR , WORD ,,um, COUNT TYPE` → `um` |
| □ `>NUMBER` `( ud a n -- ud' a' n' )` | junta algarismos (na `BASE`) a um número de 64 bits, até achar outro caractere | `0 0 S" 1234xy" >NUMBER TYPE . .` → `xy0 1234` |
| □ `ENVIRONMENT?` | pergunta um limite deste Forth | `S" MAX-N" ENVIRONMENT? . .` → `-1 2147483647`; `S" FLOORED" ENVIRONMENT? . .` → `-1 0` (a divisão é simétrica); o que ele não conhece → `0` |
| ■ `SOURCE-ID` | de onde vem o texto: `0` teclado, `-1` `EVALUATE`, senão o arquivo | `SOURCE-ID .` → `0` |
| ■ `REFILL` | pega a próxima linha da entrada (teclado ou arquivo); no `EVALUATE` e no `LOAD` dá `0` | `REFILL` e, na linha seguinte, `.` → `-1` |
| □ `SAVE-INPUT` `RESTORE-INPUT` | guarda e volta a posição na entrada; só dentro da mesma linha ou texto (fora dele o `RESTORE-INPUT` dá `-1` = não conseguiu, como o padrão permite) | — |
| □ `QUIT` | esvazia a pilha de retorno e volta ao teclado, sem mensagem; a pilha de dados volta ao que era antes da linha | `: T-QUIT 1 2 >R >R QUIT ." nao aparece" ;` `T-QUIT` → nada |

**SEE legível:** o `SEE` mostra `IF ELSE THEN BEGIN UNTIL AGAIN WHILE REPEAT DO ?DO LOOP +LOOP LEAVE DOES>` e `."` como no fonte. Exemplos reais: `: S2 BEGIN DUP WHILE 1- REPEAT DROP ;` e `: S4 10 0 ?DO I 5 = IF LEAVE THEN 2 +LOOP ;` voltam iguais. Limites: o `CASE` aparece como o que ele compila (`1 OVER = IF DROP ... ELSE ... THEN THEN`); `BEGIN ... IF ... AGAIN THEN` aparece como `BEGIN ... WHILE ... REPEAT`, porque as duas formas compilam igual.

**Ficaram de fora de propósito** (obsolescentes no Forth 2012): `TIB` `#TIB` `EXPECT` `SPAN` `QUERY` `CONVERT` `[COMPILE]`. No lugar delas: `SOURCE`, `ACCEPT`, `REFILL`, `>NUMBER`, `POSTPONE`.

## 11. Arquivos, INCLUDE e módulos

Os nomes de arquivo são relativos à pasta onde o programa está rodando. No PC são os arquivos do Windows; na placa são os da flash (LittleFS), com as mesmas palavras. As palavras de arquivo devolvem um **código** (ior): `0` = deu certo; `-37` = erro de arquivo; `-38` = arquivo não encontrado.

| Palavra | O que faz | Efeito ao usar |
|---|---|---|
| □ `INCLUDE` `( "arquivo" -- )` | carrega e interpreta um arquivo inteiro, linha por linha; vale até o reset | `INCLUDE dados/m3-inc.fs` → `m3-inc carregado`; depois `5 DOBRO .` → `10` |
| ■ `INCLUDED` `( a n -- )` | o mesmo, com o nome na pilha | `S" dados/m3-inc.fs" INCLUDED` |
| (erro num arquivo) | mostra o arquivo e a linha, e para o arquivo (e os que o incluíram); o que veio antes do erro fica | `INCLUDE dados/m3-erro.fs` → `dados/m3-erro.fs linha 3: NAO-EXISTE ? palavra desconhecida (-13)` |
| ■ `R/O` <b style="color:#ff9f1c">W/O</b> <b style="color:#ff9f1c">R/W</b> <b style="color:#ff9f1c">BIN</b> | modo de abrir: só ler, só gravar, os dois; `BIN` = binário | — |
| ■ `CREATE-FILE` `( a n modo -- id ior )` | cria o arquivo (apaga o conteúdo, se existir) | `S" m3-tmp.txt" R/W CREATE-FILE . VALUE ARQ` → `0` |
| ■ `OPEN-FILE` `( a n modo -- id ior )` | abre um arquivo que já existe | `S" nao-tem.txt" R/O OPEN-FILE . .` → `-38 0` |
| ■ `WRITE-LINE` `( a n id -- ior )` | grava o texto e muda de linha | `S" primeira linha" ARQ WRITE-LINE .` → `0` |
| ■ `WRITE-FILE` `( a n id -- ior )` | grava o texto, sem mudar de linha | — |
| ■ `READ-LINE` `( a n id -- lidos flag ior )` | lê uma linha; flag `0` = acabou o arquivo | `CREATE LB 80 ALLOT LB 80 ARQ READ-LINE . . LB SWAP TYPE` → `0 -1 primeira linha` |
| ■ `READ-FILE` `( a n id -- lidos ior )` | lê n bytes | `LB 5 ARQ2 READ-FILE . LB SWAP TYPE` → `0 prime` |
| ■ `FILE-SIZE` `( id -- ud ior )` | tamanho em bytes (número de 2 células) | `ARQ FILE-SIZE . . .` → `0 0 23` (código, parte alta, parte baixa) |
| ■ `FILE-POSITION` <b style="color:#ff9f1c">REPOSITION-FILE</b> | onde está a leitura/gravação; mudar o lugar | `0 0 ARQ REPOSITION-FILE .` → `0` (volta ao começo) |
| ■ `CLOSE-FILE` `( id -- ior )` | fecha | `ARQ CLOSE-FILE .` → `0` |
| ■ `RENAME-FILE` `( a1 n1 a2 n2 -- ior )` | troca o nome | `S" m3-tmp.txt" S" m3-tmp2.txt" RENAME-FILE .` → `0` |
| ■ `DELETE-FILE` `( a n -- ior )` | apaga o arquivo | `S" m3-tmp2.txt" DELETE-FILE .` → `0`; de novo → `-38` |
| ■ `UNUSED` `( -- n )` | bytes livres no dicionário | `UNUSED 0> .` → `-1` |
| ■ `MODULE` `nome` ... <b style="color:#ff9f1c">END-MODULE</b> | as palavras entre os dois passam a ser do módulo `nome` | arquivo com `MODULE m3mod` / `: VERSAO 1 ;` / `: USA VERSAO 10 * ;` / `END-MODULE`; `INCLUDE` dele; `VERSAO . USA .` → `1 10` |
| ■ `RELOAD` `nome` | carrega de novo o arquivo `nome.fs` e troca o módulo, sem perder os outros | com `: VERSAO 2 ;` no arquivo: `RELOAD dados/m3mod VERSAO . USA .` → `2 20` |
| (RELOAD com erro) | as palavras novas saem e **a versão anterior continua valendo** | `dados/m3mod.fs linha 3: ERRO-AQUI ? palavra desconhecida (-13)`; `VERSAO .` → `2` |
| ■ `MODULES` | lista os módulos carregados, os instalados e os guardados (seções 13 e 16) | `MODULES` → `m3mod (2 palavras)` |

**Cuidados (iguais aos do padrão Forth):**
- Uma palavra **de fora do módulo**, compilada antes do `RELOAD`, continua chamando a versão antiga: `: CHAMA VERSAO ;` feita com a versão 1 → depois do `RELOAD`, `CHAMA .` → `1`. Para pegar a nova, recompile a palavra (ou ponha-a no módulo).
- A memória das palavras trocadas não volta a cada `RELOAD`; `UNUSED` mostra quanto sobra. Reiniciar o programa devolve tudo.
- `S"` fora de definição tem **dois** lugares provisórios, então dois na mesma linha funcionam: `S" a.txt" S" b.txt" RENAME-FILE`.
- `MODULE` dentro de `MODULE` dá erro (-258); `END-MODULE` sozinho dá erro (-260).

## 12. Blocos: os parâmetros da placa

O bloco é o **.INI da placa**: 1 KB (16 linhas de 64 caracteres) guardado num arquivo (`blocks.fb` na pasta atual; `USE` troca). O bloco n fica na posição n×1024 do arquivo. O **bloco 0 é o bloco do sistema**: ver abaixo. A RAM do bloco (1 KB) só é usada a partir do primeiro `BLOCK`. Só grava no arquivo com `FLUSH`/`SAVE-BUFFERS`, ou quando outro bloco toma o lugar de um marcado com `UPDATE`.

| Palavra | O que faz | Efeito ao usar |
|---|---|---|
| □ `USE` `( "arquivo" -- )` | passa a usar outro arquivo de blocos (grava o que estava pendente antes) | `USE dados/m3b.fb` |
| □ `BLOCK` `( n -- endereço )` | traz o bloco n para a RAM e devolve onde ele está; se o bloco ainda não existe, o arquivo cresce com espaços | `6 BLOCK C@ .` → `32` (espaço); o arquivo passa a ter `7168` bytes (blocos 0 a 6) |
| □ `BUFFER` `( n -- endereço )` | como o `BLOCK`, mas não lê o arquivo: vem cheio de espaços, para escrever um bloco novo | — |
| □ `UPDATE` | marca o bloco da RAM como alterado | `... MOVE UPDATE` |
| □ `FLUSH` | grava o bloco alterado e esvazia a RAM | `FLUSH` |
| □ `SAVE-BUFFERS` `EMPTY-BUFFERS` | só grava; só esvazia (sem gravar) | `EMPTY-BUFFERS 1 LOAD` lê de novo do arquivo |
| □ `LOAD` `( n -- )` | executa o bloco como texto Forth, linha por linha (o `\` vale até o fim da linha de 64) | bloco 1 com `MAQUINA: ROBO-01` e `1810 TO SERVO-0`: `1 LOAD MAQUINA COUNT TYPE SPACE SERVO-0 .` → `ROBO-01 1810` |
| □ `THRU` `( primeiro último -- )` | `LOAD` de vários blocos seguidos | `3 4 THRU` → `bloco-3 bloco-4 bloco-3 de-volta-ao-4` (o 4 faz `3 LOAD`) |
| □ `LIST` `( n -- )` | mostra o bloco com o número de cada linha | `1 LIST` → `bloco 1` e as linhas ` 1 \ bloco 1: parametros da placa`, ` 2 MAQUINA: ROBO-01`... |
| □ `BLK` `SCR` | bloco que o `LOAD` está executando (0 = nenhum); último bloco do `LIST` | `BLK @ .` → `0` |
| □ `-TRAILING` `( a n -- a n' )` | tira os espaços do fim de um texto | usado pelo `LIST` |
| (erro num bloco) | mostra o bloco e a linha | `2 LOAD` → `bloco 2 linha 2: NAO-EXISTE ? palavra desconhecida (-13)` |
| (bloco 0 e LOAD) | o `LOAD` não carrega o bloco 0 (padrão ANS); número negativo também é recusado | `0 LOAD` → `LOAD ? numero de bloco invalido (-35)`; `-5 BLOCK` → `BLOCK ? numero de bloco invalido (-35)` |

**O bloco 0, o bloco do sistema:**
- **Lê e edita como os outros:** `0 LIST`, `0 BLOCK`, `UPDATE`, `FLUSH`.
- **O boot o executa sozinho, por último** (depois da base; na placa, também depois dos módulos instalados), se o arquivo de blocos existir. Não cria arquivo. Um erro é mostrado e o prompt aparece: `bloco 0 linha 2: NAO-EXISTE ? palavra desconhecida (-13)`.
- **Só grava depois de testado na RAM.** Antes de gravar o bloco 0 (no `FLUSH`, no `SAVE-BUFFERS` ou quando outro bloco toma o lugar dele), o texto novo roda, já aplicando os valores. Com erro, a gravação é recusada: `bloco 0 linha 3: NAO-EXISTE-0 ? palavra desconhecida (-13)` e `? bloco 0 recusado: o antigo continua (-263)`. O arquivo fica com o antigo, e a RAM com o texto editado, ainda marcado, para corrigir; `EMPTY-BUFFERS` desiste da edição.
- **Não se apaga:** bloco 0 todo em branco é recusado: `0 BLOCK 1024 BLANK UPDATE FLUSH` → `FLUSH ? bloco 0 em branco: o antigo continua (-264)`.
- O bloco 0 pode chamar outros: `3 LOAD` dentro dele funciona (o texto roda de uma cópia).
- **É aqui que ficam os pinos e as calibrações dos seus módulos:** o módulo declara uma `VARIABLE` (`LDR-PIN`) e o bloco 0 grava o número (`26 LDR-PIN !`). Assim o mesmo módulo serve em qualquer placa e em qualquer montagem. Veja [Módulos](modulos.md#pinos-e-calibração-no-bloco-0).

**Exemplo de bloco de parâmetros** (o que o teste grava no bloco 1 e o `1 LOAD` aplica):

```forth
\ bloco 1: parametros da placa
MAQUINA: ROBO-01
1810 TO SERVO-0      \ calibracao do servo da base
4880 TO SERVO-90
7950 TO SERVO-180
```

`MAQUINA:` e os `VALUE` `SERVO-...` são palavras do programa do usuário (no teste, definidas antes do `LOAD`). Uma definição pode ocupar mais de uma linha do bloco (`: SOMA3 ...` numa linha, `+ + ;` na outra). `FORGET` e `MARKER` não apagam a RAM dos blocos.

## 13. INSTALL e UNINSTALL: o módulo fica na flash

No PC, a "flash" é a pasta `flash` dentro da pasta onde o programa roda; na placa é `/flash` no LittleFS. Ali ficam:
- `flash/boot.lst`: os módulos instalados, um nome por linha, na ordem do boot;
- `flash/nome.fs`: o texto do módulo;
- `flash/nome.cod`: os códigos compactos das palavras dele e as assinaturas, por exemplo `F0B2 ROBO_MOVE U8 S16 U8 --`.

| Palavra | O que faz | Efeito ao usar |
|---|---|---|
| ■ `INSTALL` `nome` | grava na flash **o texto do módulo que está na RAM** (a versão testada), os códigos das palavras dele, e põe o nome na lista do boot. Gravação segura: arquivo provisório, confere lendo de volta, só então troca | `MODULE m4mod` / `: M4-DOBRO 2 * ;` / ... / `END-MODULE`, depois `INSTALL m4mod`; `MODULES` → `m4mod (2 palavras) instalado` |
| (INSTALL sem o módulo na RAM) | recusa: primeiro carregar e testar | `INSTALL m4mod` antes do `MODULE` → `m4mod ? INSTALL: o modulo nao esta na RAM (carregue e teste antes) (-266)` |
| (INSTALL depois de RELOAD) | grava a versão que está valendo; um `RELOAD` com erro não muda nada | versão 2 carregada, versão 3 com erro: a flash recebe a 2 |
| ■ `UNINSTALL` `nome` | tira o módulo da lista do boot e do dicionário; **os arquivos ficam** na flash | `UNINSTALL m4mod 5 M4-DOBRO .` → `M4-DOBRO ? palavra desconhecida (-13)`; o `flash/m4mod.fs` continua lá |
| (UNINSTALL do núcleo ou da base) | recusa | `UNINSTALL base` → `base ? UNINSTALL: nucleo e base nao saem (-267)`; módulo que não existe → `-268` |
| ■ `MODULES` | agora mostra também quais estão instalados | `m4mod (2 palavras) instalado`; instalado que deu erro no boot: `m4erro (instalado, nao carregado)` |
| ■ `LIST-MODULE` `nome` | mostra o **texto-fonte do módulo**, do `MODULE` ao `END-MODULE`, como foi enviado, com os comentários: o da RAM (a versão em teste) ou, se não estiver na RAM, o da flash (o instalado). Não compila nada. Irmão do `LIST` dos blocos | `LIST-MODULE VELO` → o texto do VELO e ` ok`; módulo que não existe → `NADA ? modulo desconhecido (-268)` |
| ■ `DELETE` `nome` | apaga **só** a palavra avulsa (digitada fora de módulo); as outras ficam. Se havia uma anterior com o mesmo nome, ela volta a valer. Quem já a chamava continua funcionando (a memória volta no reset). O jeito do AIA-FORTH; o `FORGET` apaga também tudo o que veio depois | `: X 1 . ;` `: X 2 . ;` `DELETE X` `X` → `1`; `DELETE GIRA` (do VELO) → `GIRA ? DELETE: palavra de modulo (edite o modulo ou tire-o com UNINSTALL) (-290)`; `DELETE DUP` → `-15` |
| (o boot) | depois da base, carrega os módulos da lista, na ordem; antes de cada um, devolve os códigos dele; por último, o bloco 0 | a palavra do módulo funciona logo ao ligar: `5 M4-DOBRO .` → `10` |
| (erro no boot) | mostra o erro e segue com o próximo módulo; o prompt aparece sempre | `flash/m4erro.fs linha 2: NAO-EXISTE ? palavra desconhecida (-13)` |

**O que vai para a flash é o texto do `MODULE` até o `END-MODULE`**, linha por linha, como foi digitado ou carregado. O que vier depois do `END-MODULE`, na mesma linha, fica de fora. Um `INCLUDE` dentro do módulo fica como a linha do `INCLUDE`: o arquivo incluído não é copiado e precisa existir no boot. Um módulo dentro de um bloco só é guardado inteiro se couber num bloco.

No boot, um módulo com erro é mostrado e pulado; o boot segue com o próximo e o prompt aparece sempre.

## 14. OVERLAY: carregar, usar e devolver a memória

Para rotina grande e de uso eventual (por exemplo, um diagnóstico de todos os sensores): o módulo pesado fica na flash, fora da lista do boot; o `OVERLAY` o carrega, o programa usa, guarda o resultado, e o `END-OVERLAY` devolve a memória. Exemplos conferidos no PC e na placa.

| Palavra | O que faz | Efeito ao usar |
|---|---|---|
| (guardar o módulo na flash, fora do boot) | `INSTALL nome` grava; `UNINSTALL nome` tira do boot e do dicionário, **o arquivo fica** | `MODULE MERGULHO` / `: SENSORES 12345 FOTO ! ;` / `END-MODULE` / `INSTALL MERGULHO` / `UNINSTALL MERGULHO` |
| ■ `OVERLAY` `nome` | marca onde o dicionário está e carrega `flash/nome.fs` (com os códigos compactos de `nome.cod`). Com erro no arquivo, nada dele fica e a memória volta | na placa: `OVERLAY MERGULHO` → `MODULES` mostra `MERGULHO (2 palavras) em overlay`; o dicionário gastou 108 bytes |
| ■ `END-OVERLAY` | volta o dicionário para a marca do `OVERLAY` mais novo: somem as palavras do overlay **e as criadas depois dele**; a memória volta inteira | na placa: `SENSORES END-OVERLAY` → memória livre igual à de antes (diferença `0`); `FOTO @ .` → `12345`; `SENSORES` → `palavra desconhecida (-13)` |
| (a "foto") | o resultado fica em variável criada **antes** do `OVERLAY`, ou num bloco/arquivo | `VARIABLE FOTO` antes; o `SENSORES` grava nela |
| (dentro de uma palavra) | o `OVERLAY` lê o nome na hora; dentro de uma definição, use `EVALUATE` | `: VERIFICA S" OVERLAY m4ov M4-MEDE END-OVERLAY" EVALUATE ;` |
| (um dentro do outro) | até 4 ao mesmo tempo; o `END-OVERLAY` fecha o mais novo | o 5º → `overlays demais (no maximo 4, um dentro do outro) (-280)` |
| (recusas) | `END-OVERLAY` sem overlay (-281); de dentro do próprio overlay, porque apagaria o código que está rodando (-282); `OVERLAY` de módulo que já está na RAM (-283); trocar ou tirar, durante o overlay, um módulo carregado antes dele (-284); no meio de uma definição (-29) | `: M4-SAI END-OVERLAY ;` dentro do overlay → `M4-SAI ? END-OVERLAY de dentro do proprio overlay (-282)` |

**Quando usar:** para a rotina grande e de uso eventual (conferir todos os sensores da casa, calibrar, um relatório). O preço é o tempo de carregar o módulo da flash a cada vez; o programador escolhe o que fica residente e o que vira overlay. **Cuidado:** o `UNINSTALL` não devolve na hora a memória do módulo que estava carregado; reiniciar a placa devolve. `OVERLAY` e `RUN` devolvem tudo.

## 15. COMPILE-NATIVE: código de máquina na placa

Depois de testado, o módulo vira código de máquina **na própria placa**, sem compilador no PC. O resultado é sempre o mesmo do interpretado; só o tempo muda. Medidas: [Desempenho](desempenho.md). No PC não há código de máquina: `COMPILE-NATIVE` dá -285.

| Palavra | O que faz | Efeito ao usar (na placa) |
|---|---|---|
| ■ `COMPILE-NATIVE` `nome` | as palavras de `:` do módulo `nome` viram código de máquina; grava o texto e o código na flash e põe o módulo no boot. Mostra quantas ficaram nativas e quais ficaram interpretadas, com o motivo | `COMPILE-NATIVE NB` → `6 nativas, 0 interpretadas; gravado para o boot` |
| (palavra solta) | uma palavra fora de módulo fica nativa só até o reset | `GIRA nativa ate o reset (para o boot: COMPILE-NATIVE do modulo)` |
| (o que fica interpretado) | palavra com `DOES>`; o resto vira nativo: `IF ELSE THEN`, `BEGIN UNTIL`, `DO ?DO LOOP +LOOP LEAVE`, `I J`, `EXIT`, `RECURSE`, `S"`, `."`, números, `EXECUTE`, variáveis, constantes, `VALUE`, `CATCH`/`THROW` | `T-CRIA fica interpretada: tem DOES>` |
| `COMPILE-NATIVE BASE` | compila a base inteira. O instalador já faz isso; refaça depois de atualizar o firmware | mostra quantas palavras ficaram nativas |
| (`SEE` de uma nativa) | avisa e mostra o corpo | `( nativa ) : GIRA 1000000 0 DO LOOP ;` |
| ■ `UNINSTALL-NATIVE` `nome` | apaga só o nativo guardado; o módulo volta a interpretado | — |

| Caso | O que acontece |
|---|---|
| reset depois do `COMPILE-NATIVE` | o módulo volta nativo |
| módulo editado e carregado de novo na RAM | vale a versão da RAM, interpretada; o nativo guardado fica para o próximo boot |
| `INSTALL` de um módulo nativo | grava o texto e descarta o nativo: `NB: nativo descartado: use COMPILE-NATIVE de novo` |
| firmware novo | o módulo roda interpretado e o boot avisa: `use COMPILE-NATIVE NB` |
| texto que não confere com o nativo | roda interpretado e avisa |
| módulo em overlay | recusado (-288) |

Uma palavra nativa chama outra nativa direto. Recursão funda dá -5 (pilha de retorno cheia) e não trava a placa. Isso vale também para `RECURSE` como última palavra da definição, que cabe até uns 60 níveis: para repetir mais que isso, use `BEGIN`.

## 16. Aplicativos, cadeia e catálogo

Detalhes e casos em [Módulos](modulos.md). Exemplos conferidos na Arduino Nano RP2040 Connect.

| Palavra | O que faz | Efeito ao usar |
|---|---|---|
| ■ `RUN` `nome` | `OVERLAY` + roda a palavra `MAIN` do módulo + `END-OVERLAY` | `MODULE REPORT` ... `: MAIN ... ;` `END-MODULE` `INSTALL REPORT` `UNINSTALL REPORT` `RUN REPORT` → mostra o relatório; depois `' MAIN` → `-13` |
| □ `CHAIN` `nome` | dentro de um `RUN`: o módulo atual sai e o próximo entra no lugar, rodando o `MAIN` dele; a pilha passa adiante (fases de jogo). Fora de um `RUN`, vale como `RUN` | `: MAIN 10 + CHAIN FASE2 ;` |
| ■ `DELETE-MODULE` `nome` | apaga o módulo guardado (texto e nativo) | `DELETE-MODULE REPORT` → `MODULES` não mostra mais |
| ■ `UNINSTALL-NATIVE` `nome` | apaga só o nativo guardado; o módulo volta a interpretado | — |
| ■ `CATALOG-SERVER` `( a n -- )` | grava o endereço do catálogo | `S" http://servidor:8080" CATALOG-SERVER` |
| ■ `CATALOG` | mostra a lista do servidor e o que já está na placa | ESP32 e ESP32-C3 |
| ■ `DOWNLOAD` `nome` | busca `nome.fs` no catálogo, carrega, compila e guarda | ESP32 e ESP32-C3; na Nano, **-304** |
| ■ `APPS` / <b style="color:#ff9f1c">APP</b> `( n -- )` | lista os aplicativos; `n APP` roda o item n | — |
| (MODULES) | mostra também os guardados e quem é nativo | `GASCAL (guardado, para OVERLAY)`; `IMU (9 palavras) instalado nativo` |

## 17. Recursos da placa: NEEDS, HAS?, RESOURCES

**Um AIA-FORTH só:** toda palavra existe em toda placa. O que a placa não tem dá **-310** quando usado; o programa carrega e o resto roda.

| Palavra | O que faz | Efeito ao usar (Nano RP2040 Connect) |
|---|---|---|
| ■ `RESOURCES` | mostra os recursos deste firmware, com as extensões C no fim | `RESOURCES` → `GPIO ADC PWM WIFI MQTT I2C MIC RMT` |
| ■ `HAS?` `( a n -- flag )` | a placa tem o recurso? | `S" RMT" HAS? .` → `-1`; no PC → `0` |
| ■ `NEEDS` `nome` | no começo de um módulo ou bloco: sem o recurso, para ali com **-311** e nada do módulo fica | `NEEDS ADC` na 2ª linha do módulo |

Recursos de cada placa: Nano `GPIO ADC PWM WIFI MQTT I2C MIC RMT`, e `NET` com o módulo de Wi-Fi (NINA) 1.6.0 ou mais novo; C3 `GPIO ADC PWM WIFI NET MQTT BLE I2C RMT PEER`; ESP32 `GPIO ADC PWM WIFI NET MQTT BLE I2C RMT PEER`; ESP-Mosaico `MOSAICO SCREEN GPIO ADC PWM` e as extensões `PEER RGB RMT TOUCH`; PC `PC`.

## 18. Tempo e sistema

| Palavra | O que faz | Efeito ao usar |
|---|---|---|
| ■ `MS` `( u -- )` | espera u milissegundos **cedendo a vez** (Wi-Fi, MQTT e console seguem) | `250 MS` → 250 ms |
| ■ `PAUSE` | cede a vez ao sistema uma vez; usar em laço longo | — |
| ■ `RESET-REASON` `( -- n )` | por que a placa reiniciou: 0 desconhecido, 1 energia, 2 pino ou USB, 3 programa, 4 erro fatal, 5 cão de guarda, 6 queda de tensão, 7 sono profundo | — |
| ■ `.RESET-REASON` | o mesmo, em texto | Nano depois da gravação: `reinicio pelo programa (BYE, atualizacao)` |
| ◆ `HEAP-FREE` `( -- n )` | bytes livres no heap do sistema (placa) | — |
| ◆ `FACTORY-RESET` | volta ao estado de fábrica; pede confirmação (ver o fim deste arquivo) | — |

## 19. Pinos: GPIO, ADC e PWM

**◆ = palavra da placa** (em C, no firmware de cada placa; mesmos nomes e pilhas em todas). Pinos pelo **número do chip** (GPIO). Pino ocupado por outro uso (PWM, ADC, uma extensão): **-296**; pino que não existe ou não pode ser usado: **-295**.

**No ESP-Mosaico:** só os pinos dos encaixes laterais (esquerda: 4 12 13 15 16 17 18 19 48 53 55; direita: 5 10 11 38 46 47); com uma placa encaixada em uso por outro programa, **-296**; PWM em até 2 pinos ao mesmo tempo; ADC até cerca de 1 V. Detalhes em [Placas](placas/esp-mosaico.md#pinos).

| Palavra | O que faz | Efeito ao usar (Nano RP2040 Connect) |
|---|---|---|
| ◆ `GPIO-OUTPUT` `GPIO-INPUT` `GPIO-PULLUP` `GPIO-PULLDOWN` `( pino -- )` | modo do pino | `25 GPIO-OUTPUT` |
| ◆ `GPIO!` `( valor pino -- )` | liga (diferente de 0) ou desliga | `0 5 GPIO!` |
| ◆ `GPIO@` `( pino -- flag )` | lê: -1 alto, 0 baixo | — |
| ◆ `GPIO-VALID?` `( pino -- flag )` | o pino pode ser usado nesta placa? | — |
| ◆ `ADC@` `( pino -- 0..4095 )` | leitura analógica (Nano: GPIO 26 a 29 = A0 a A3) | `26 ADC@ .` → `152` (pino com LDR) |
| ◆ `ADC-MV@` `( pino -- mV )` | o mesmo, em milivolts | `26 ADC-MV@ .` → `189` |
| ◆ `ADC-OFF` | solta os pinos de ADC | — |
| ◆ `PWM-SETUP` `( freq bits pino -- )` | liga o PWM no pino | `1000 8 25 PWM-SETUP` |
| ◆ `PWM!` `( valor pino -- )` | 0 a 2^bits-1 | `128 25 PWM!` |
| ◆ `PWM-STOP` `( pino -- )` | desliga e solta o pino | — |

## 20. I2C (sensores, relógio, LCD)

| Palavra | O que faz | Efeito ao usar |
|---|---|---|
| ◆ `I2C-OPEN` `( hz -- )` | liga o I2C da placa (100000 ou 400000) | `400000 I2C-OPEN` |
| ◆ `I2C-FOUND?` `( end -- flag )` | alguém responde nesse endereço (7 bits)? | Nano: `106 I2C-FOUND? .` → `-1` (o sensor de movimento) |
| ◆ `I2C-WRITE` `( a n end -- )` | manda n bytes da memória | — |
| ◆ `I2C-READ` `( a n end -- )` | lê n bytes para a memória | — |
| ◆ `I2C-REG!` `( valor reg end -- )` | grava um registrador de 8 bits | `64 16 106 I2C-REG!` |
| ◆ `I2C-REG@` `( reg end -- valor )` | lê um registrador de 8 bits | `15 106 I2C-REG@ .` → `108` |

Os pinos são fixos em cada placa: ESP32, SDA 21 e SCL 22; ESP32-C3, SDA 8 e SCL 9 (o 9 é também o botão BOOT); Nano RP2040 Connect, SDA 12 e SCL 13. Ninguém respondeu: **-297**. Sem `I2C-OPEN`: **-296**. Exemplos completos: `modulos/imu.fs` no pacote e o módulo LUX no [Guia para IA](guia-para-ia.md#52-sensor-i2c-bh1750-lux).

## 21. RMT: pulsos com tempo exato

Base do infravermelho (módulo `IR`) e do ultrassônico. Vem da extensão `RMT`, que entra de fábrica no firmware do C3, do ESP32, da Nano e do ESP-Mosaico (nele, só o envio foi testado). Sem a extensão (ou no PC): as palavras existem e dão **-310**.

| Palavra | O que faz | Efeito ao usar (Nano RP2040 Connect) |
|---|---|---|
| ◆ `RMT-TX-SETUP` `( hz duty% pino -- )` | prepara o envio; hz = 0 sem portadora (duty% de 1 a 99 mesmo assim: `0 50 pino`); 38000 33 para IR. Na Nano, a portadora reserva também o outro pino do mesmo bloco de PWM | `38000 33 25 RMT-TX-SETUP` |
| ◆ `RMT-SEND` `( a n -- )` | manda n células (até 512): +µs nível alto, -µs nível baixo (cada uma de 1 a 32767 µs); espera acabar | Nano: 200 células de ±5000 µs → `1000` ms medidos; ESP32-C3: 20 de ±25000 µs → `500` ms, com e sem portadora; ESP32: quadro NEC (`IR-NEC-SEND`) → `71` ms |
| ◆ `RMT-TX-OFF` | desliga o envio e solta o pino | — |
| ◆ `RMT-RX-SETUP` `( fim-us pino -- )` | prepara a recepção; o quadro acaba após fim-us sem mudança | `100 26 RMT-RX-SETUP` |
| ◆ `RMT-LISTEN` | começa a ouvir um quadro | — |
| ◆ `RMT-READ` `( a cap -- n flag )` | flag -1: chegou um quadro de n células; flag 0: ainda não | sem sinal → `0 0` |
| ◆ `RMT-RX-OFF` | desliga a recepção | — |

Envio sem `RMT-TX-SETUP` → **-296**; pino ou valor inválido (célula 0 ou fora de ±32767) → **-295**; n fora de 1 a 512, ou quadro maior que o espaço → **-298**.

O módulo `IR` (envio e aprendizado de controle remoto) é feito em Forth em cima destas palavras: veja [Exemplos](exemplos.md#infravermelho).

### LEDs coloridos e teclas de toque: RGB e TOUCH (ESP-Mosaico)

Nas outras placas, dão **-310**.

| Palavra | O que faz | Efeito ao usar (placa de interação do Mosaico) |
|---|---|---|
| ◆ `RGB-SETUP` `( n pino -- )` | prepara n LEDs coloridos (1 a 64), apagados | `6 38 RGB-SETUP` |
| ◆ `RGB!` `( r g b i -- )` | cor do LED i, de 0 a 255 cada; só aparece no `RGB-SHOW` | `255 0 0 0 RGB!` |
| ◆ `RGB-SHOW` | manda as cores para os LEDs | o LED 0 acende em vermelho |
| ◆ `RGB-OFF` | desliga os LEDs | — |
| ◆ `TOUCH@` `( pino -- flag )` | -1 enquanto o dedo está na tecla; a primeira chamada prepara a tecla e dá 0 | `11 TOUCH@ .` |
| ◆ `TOUCH-OFF` | solta as teclas | — |

## 22. Microfone (só na Arduino Nano RP2040 Connect)

| Palavra | O que faz | Efeito ao usar |
|---|---|---|
| ◆ `MIC-START` / `MIC-STOP` | liga e desliga o microfone da placa | — |
| ◆ `MIC-LEVEL` `( ms -- media pico )` | ouve ms milissegundos: média e pico da amplitude (0 a 32767) | silêncio: pico perto de 287 |
| ◆ `MIC-READ` `( a n -- lidos )` | copia até n amostras recentes (16 bits cada) | — |

Nas outras placas: **-310**.

## 23. Rede: Wi-Fi e MQTT

| Palavra | O que faz |
|---|---|
| ◆ `WIFI-JOIN` `( rede n senha n -- )` | configura, liga e espera conectar (o jeito fácil) |
| ◆ `.WIFI` | mostra a situação da rede |
| ◆ `WIFI-CONFIG` `( rede n senha n -- )` · `WIFI-ON` · `WIFI-OFF` · `WIFI-CLEAR` | configurar, ligar, desligar, esquecer na RAM |
| ◆ `WIFI-SAVE` · `WIFI-FORGET` | gravar e apagar a rede guardada |
| ◆ `WIFI-STATUS` `( -- n )` | 0 desligado, 1 tentando, 2 conectado |
| ◆ `WIFI-IP` `( a cap -- n )` · `WIFI-RSSI` `( -- dBm )` · `WIFI-REASON` `( -- n )` · `WIFI-DROPS` `( -- n )` | endereço, sinal, motivo da falha, quedas |
| ◆ `WIFI-SCAN` `( -- n )` · `WIFI-NET` `( i a cap -- n rssi tipo )` · `WIFI-SCAN-FREE` | procurar redes e ler cada uma |
| ◆ `WIFI-SETUP` · `WIFI-SETUP-OFF` | abrir e fechar a rede própria da placa, para ligar a placa no Wi-Fi pelo celular (o mesmo que o botão BOOT segurado 5 s; na ESP32 e no ESP32-C3; sem a senha da placa, **-296**) |
| ◆ `MQTT-JOIN` `( usuario@servidor n senha n -- )` | conecta ao broker (o jeito fácil): `S" aia@servidor" S" senha" MQTT-JOIN` |
| ◆ `.MQTT` | mostra a situação do MQTT |
| ◆ `MQTT-CONFIG` `( uri n id n -- )` · `MQTT-AUTH` · `MQTT-CA` · `MQTT-ON` · `MQTT-OFF` · `MQTT-CLEAR` | configuração detalhada |
| ◆ `MQTT-SUB` `( topico n qos -- )` | assina um tópico |
| ◆ `MQTT-PUB` `( topico n dados n qos retain -- id )` | publica |
| ◆ `MQTT-READ` `( topico cap dados cap -- nt nd flag )` | lê a próxima mensagem recebida (flag 0: nenhuma) |
| ◆ `MQTT-STATUS` `( -- n )` · `MQTT-ERROR` · `MQTT-COUNTS` `( -- fila perdas )` | situação |
| ◆ `MQTT-SAVE` · `MQTT-LOAD` · `MQTT-FORGET` | gravar, carregar e apagar o broker guardado |
| ◆ `BOOT-WIFI` `( flag -- )` · `BOOT-MQTT` `( flag -- )` · `BOOT-BLE` `( flag -- )` · `BOOT-CONFIG` | o que liga sozinho no boot |
| ◆ `BOOT-BLE-CONFIG` `( flag -- )` | se a placa sem rede gravada abre a configuração pelo Bluetooth ao ligar. De fábrica: não |

Sem Wi-Fi habilitado: **-300**; MQTT sem Wi-Fi: **-302**.

### Placas que conversam: PEERS e PEERS-CALL

Uma placa roda palavras em outra pelo rádio (ESP-NOW), sem roteador. Dois módulos em Forth: `PEERS` atende (toda placa do grupo), `PEERS-CALL` chama (a placa que comanda). **Antes de carregar, confira a memória: veja a tabela em [Módulos](modulos.md#placas-que-conversam-peers-e-peers-call).**

| Palavra | O que faz |
|---|---|
| ◆ `PEER-KEY` `( a n -- )` | a senha do grupo (a mesma em todas as placas) |
| ◆ `PEER-NAME` `( a n -- )` | o nome desta placa: `S" sensor" PEER-NAME` |
| ◆ `PEERS-ON` `( canal -- )` · `PEERS-OFF` | liga e desliga o rádio e o atendimento (0 = canal padrão) |
| ◆ `PEERS` | lista os vizinhos que responderam ao anúncio |
| ◆ `REMOTE` `( "placa" "palavra" -- ... )` | roda a palavra no vizinho e traz o resultado (só `PEERS-CALL`) |
| ◆ `REMOTE-N` `( x1..xn n "placa" "palavra" -- ... )` | o mesmo, levando n números da pilha (só `PEERS-CALL`) |
| ◆ `PEER-LOOKUP` `( a n -- peer# )` · `PEER-TIMEOUT` | achar um vizinho pelo nome; o tempo de espera da resposta |
| ■ `IDLE-HOOK` | variável com a palavra que roda quando a placa espera (prompt, `MS`, `PAUSE`); o `PEERS-ON` usa |

**O rádio direto.** Os dois módulos usam as palavras abaixo; só precisa delas quem for escrever o próprio protocolo. Primeiro a senha (`PEER-KEY`), depois o rádio.

| Palavra | O que faz |
|---|---|
| ◆ `PEER-START` `( canal -- )` · `PEER-STOP` | liga e desliga o rádio (0 = o canal atual) |
| ◆ `PEER-SEND` `( a n peer# tipo -- )` | manda até 78 bytes; tipo 1 = anúncio a todos, 2 = pedido, 3 = resposta |
| ◆ `PEER-RECV` `( a cap -- n peer# tipo )` | pega a próxima mensagem que chegou; tipo 0 = nenhuma |
| ◆ `PEER-KEY?` `( -- flag )` | a placa já tem a senha do grupo? |
| ◆ `PEER-MAC` `( peer# a -- )` | grava em `a` os 6 bytes do MAC do vizinho (-1 = esta placa) |
| ◆ `PEER-BOARD` `( a cap -- n )` | o nome técnico desta placa, como `ESP32-C3` |
| ◆ `PEER-FORGET` `( peer# -- )` | esquece o vizinho; ele volta quando falar de novo |

Exemplo real (ESP32 chamando uma C3 chamada `c3`, com `MEDE` definida nela):

```forth
PEERS
-1 CENTRAL
  0 C3                ESP32-C3
REMOTE c3 MEDE .
100  ok
```

Vizinho que não responde: **-312**; nome desconhecido: **-313**; `END-OVERLAY` com o `PEERS` ligado dentro dele: **-314** (chame `PEERS-OFF` antes).

## 24. BLE e console pela rede

| Palavra | O que faz |
|---|---|
| ◆ `BLE-NAME` `( a n -- )` · `BLE-ON` · `BLE-OFF` · `BLE-ADVERTISE` · `BLE-STATUS` `( -- n )` | Bluetooth LE: nome, ligar, desligar, anunciar de novo, situação (0, 1, 2 conectado) |
| ◆ `BLE-READ` `( a cap -- n flag )` · `BLE-WRITE` `( a n -- )` | receber e mandar até 20 bytes |
| ◆ `BLE-COUNTS` `( -- fila perdas )` · `BLE-FREE` | situação; devolver a RAM do BLE (só volta com reset) |
| ◆ `NET-PASSWORD` `( a n -- )` · `NET-ON` · `NET-OFF` · `NET-BYE` · `NET-STATUS` `( -- n )` | console Forth pela rede (telnet), com a senha da placa, de 8 a 32 caracteres (no ESP32 e no ESP32-C3 ela protege também a rede própria da placa) |
| ◆ `NET-PASSWORD?` `( -- flag )` | a placa já tem a senha da placa? |

No ESP32 e no C3, o programa liga o Bluetooth com `-1 BOOT-BLE` e reset (o Wi-Fi desliga: os dois não cabem juntos na RAM); ele vem desligado, e o instalador pergunta. Na Nano RP2040 Connect e no PC, estas palavras existem e dão **-310** quando usadas; `S" BLE" HAS?` dá 0. Na Nano, as `NET-*` funcionam com o programa do módulo de Wi-Fi (NINA) 1.6.0 ou mais novo; antes dele, dão **-310**.

## 25. Extensões C/C++

Palavras novas em C ou C++ entram **na compilação do firmware**, como extensão (pasta `extensoes/<NOME>/`, cabeçalho `aia.h`); por fora, são palavras Forth comuns e o nome da extensão vira recurso (`NEEDS`, `HAS?`). Como escrever: [Extensões em C/C++](extensoes.md) e o [Guia para IA](guia-para-ia.md), seção 6. A extensão modelo `DEMO` (só com `--extensao extensoes/DEMO`):

| Palavra | O que faz | Efeito ao usar (Nano RP2040 Connect) |
|---|---|---|
| ◆ `TWICE` `( n -- 2n )` | exemplo de conta | `21 TWICE .` → `42` |
| ◆ `SUM-CELLS` `( a n -- soma )` | exemplo de leitura da memória | `CREATE V 1 , 2 , 3 , 40 ,` `V 4 SUM-CELLS .` → `46` |
| ◆ `DEMO-PIN` / `DEMO-FREE` `( pino -- )` | exemplo de pino marcado pela extensão | `25 DEMO-PIN` e `25 GPIO-OUTPUT` → `-296` |

## 26. AIA-BYTE: comandos compactos para a IA

A IA pode mandar comandos em pacotes binários pelo mesmo canal do texto: menos bytes, resposta conferida por CRC. O formato completo está em [AIA-BYTE](aia-byte.md).

| Palavra | O que faz | Efeito ao usar |
|---|---|---|
| ■ `CODES` | mostra a tabela (`código nome assinatura`, uma por linha) e a impressão digital, e passa a aceitar pacotes com ela | `CODES` → `00 CODES S32 -- S32` ... `IMPRESSAO 985E95F9` |
| ■ `SIGNATURE` `nome tipos -- tipos` | declara os tipos de entrada e saída de uma palavra: `U8 S8 S16 S32 TXT`, `VAR` (quantidade variável) | `SIGNATURE ROBO_MOVE U8 S16 U8 --` |
| ■ `COMPACT-ON` `COMPACT-OFF` | liga e desliga o canal compacto (ligado de fábrica) | `COMPACT-OFF` |
| □ `COMPACT-MAX` | `VALUE`: maior conteúdo de um pacote, 64 de fábrica (1 a 255); parâmetro do bloco 0 | `100 TO COMPACT-MAX` no bloco 0 |

Um módulo instalado volta no boot com os mesmos códigos.

## 27. Palavras internas

Palavras entre parênteses, como `(LIT)`, `(BRANCH)`, `(DO)` e `(S")`, são peças que o compilador põe dentro das definições. Aparecem no `WORDS`, mas não se digitam: executadas sozinhas dão -294.

## 28. FACTORY-RESET e a pilha de retorno

### FACTORY-RESET

`FACTORY-RESET` volta a placa ao estado de fábrica **sem apagar o AIA-FORTH**: pede `YES` (`SIM` no firmware em português) com alerta em vermelho, apaga os módulos instalados, a lista do boot, o nativo dos módulos e os blocos (o bloco 0 volta ao padrão), e reinicia. Ficam o núcleo, a base e a base nativa. Qualquer resposta diferente de `SIM` cancela sem apagar nada.

**Pilha de retorno (regra do manual):** dentro de uma palavra, o que entra com `>R` sai com `R>` antes do `;`, por todos os caminhos. O AIA-FORTH confere isso ao compilar (-291, -292, -293) e ao rodar: a placa nunca pula nem executa lixo por causa do R. Entre linhas, no terminal, pode deixar valor no R.

## 29. Tela e toque

No ESP-Mosaico, estas palavras já vêm no firmware. Nas outras placas e no PC, o módulo `SCREEN` do catálogo desenha a mesma tela no editor. São 320 × 240 pontos e 16 cores, de 0 (preto) a 15 (branco); [a lista das cores](mosaico.md#tela-e-toque).

| Palavra | O que faz |
|---|---|
| ◆ `SCREEN-CLEAR` `( cor -- )` | pinta a tela inteira |
| ◆ `SCREEN-RECT` `( x y larg alt cor -- )` | retângulo cheio |
| ◆ `SCREEN-TEXT` `( x y a n cor -- )` | escreve um texto |
| ◆ `SCREEN-SHOW` `( -- )` | mostra o que foi desenhado; uma vez por quadro |
| ◆ `SCREEN-KEY` `( -- c )` | a tecla apertada, ou 0. No Mosaico, o toque vira tecla: `a` esquerda, `d` direita, `w` em cima, `s` embaixo, espaço no centro |
| ◆ `SCREEN-TOUCH` `( -- x y true \| false )` | onde está o dedo (só no Mosaico) |
| ◆ `SCREEN-BEEP` `( hz ms -- )` | som; no Mosaico é aceita, mas ainda não toca |
| ◆ `SAVE-APP` `( a1 n1 a2 n2 -- )` | põe o programa `a1 n1` no menu do Mosaico, com o ícone `a2 n2`: `S" game.fs" S" game.icon" SAVE-APP`. Segundo nome vazio (`S" "`): usa `game.icon`, se houver, ou o logo. Sem o arquivo do programa: -38 |
