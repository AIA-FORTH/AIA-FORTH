# AIA-FORTH no ESP-Mosaico

[English](../en/mosaico.md) · Português

O AIA-FORTH roda **dentro do firmware de fábrica** do ESP-Mosaico (ESP32-S31, RISC-V), ao lado do Lua. A tela, a câmera, o Lua, os aplicativos e a IA da placa continuam funcionando. O que entra de novo é uma linguagem que se testa palavra por palavra, vira código de máquina na própria placa e que a IA do Mosaico já sabe usar.

> [!IMPORTANT]
> **A instalação no ESP-Mosaico foi testada numa placa de verdade em 26/12/2026**, partindo da fábrica, com a volta ao que
> era antes. Foi uma placa só: **faça antes um backup do seu ESP-Mosaico**, a flash inteira (16 MB) e também os arquivos da
> memória NAND (aplicativos, programas, conversas e fotos). O instalador copia os dois. Passo a passo:
> [backup, instalação e restauração](mosaico-roteiros.md). O backup contém as senhas de Wi-Fi: guarde em lugar seguro.

| | |
|---|---|
| Firmware da Espressif | 0.6.0 |
| Firmware do AIA-FORTH | v22, gravado e testado na placa em 26/12/2026, em inglês e em português |
| Memória do Forth | 128 KB, na PSRAM |
| Espaço para código de máquina | 72 KB |
| Onde ficam os programas | na memória NAND, pasta `/aia` |

Pinos, limites e recursos: [Placas](placas.md#esp-mosaico-esp32-s31).

## Desempenho: o mesmo cálculo em AIA-FORTH e em Lua

As 8 rainhas, com as 92 soluções, pelo mesmo método nas duas linguagens. Só o cálculo, sem tela. Medido no Mosaico em 23/12/2026, com o firmware v19, em três voltas alternadas na mesma partida.

| 8 rainhas, 92 soluções | Medidas | Mediana | Menor e maior |
|---|---:|---:|---:|
| **AIA-FORTH nativo** (`COMPILE-NATIVE`) | 12 | **18,4 ms** | 18,4 e 18,6 |
| AIA-FORTH interpretado | 9 | 181,7 ms | 181,3 e 185,0 |
| Lua do firmware de fábrica | 12 | 306,5 ms | 306,2 e 334,6 |

Neste cálculo, o código nativo é **16,7 vezes mais rápido que o Lua** e 9,9 vezes mais rápido que o AIA-FORTH interpretado. É um teste só, de contas e laços: não diz nada sobre desenho na tela, rede ou som. Na versão anterior (v17), sem código nativo, o Lua ganhava: 325 ms contra 485 ms.

Repetido no mesmo dia com a v21: 19,25 ms no nativo e 305,2 ms no Lua.

O programa em AIA-FORTH:

```forth
CREATE Q 8 CELLS ALLOT
VARIABLE SOL
: SAFE? ( r c -- f )
  OVER 0 ?DO
    I CELLS Q + @ OVER - ABS
    DUP 0= SWAP 3 PICK I - = OR IF 2DROP UNLOOP FALSE EXIT THEN
  LOOP 2DROP TRUE ;
: FOUND ( -- ) 1 SOL +! ;
: TRY ( r -- )
  DUP 8 = IF DROP FOUND EXIT THEN
  8 0 DO
    DUP I SAFE? IF I OVER CELLS Q + ! DUP 1+ RECURSE THEN
  LOOP DROP ;
: SOLVE ( -- ) 0 SOL ! 0 TRY ;
: BENCH ( n -- ) MS-TICKS SWAP 0 DO SOLVE LOOP MS-TICKS SWAP - . SOL @ . ;
```

O mesmo em Lua:

```lua
local system = require("system")
local q, sol = { 0, 0, 0, 0, 0, 0, 0, 0 }, 0
local function safe(r, c)
    for i = 0, r - 1 do
        local d = math.abs(q[i + 1] - c)
        if d == 0 or d == r - i then return false end
    end
    return true
end
local function found() sol = sol + 1 end
local function try(r)
    if r == 8 then found() return end
    for c = 0, 7 do
        if safe(r, c) then q[r + 1] = c try(r + 1) end
    end
end
local function solve() sol = 0 try(0) end
local t = system.millis()
for _ = 1, 5 do solve() end
print(system.millis() - t, sol)
```

Para repetir: guarde o primeiro como `queens.fs` na pasta `/aia` e, no console USB do Mosaico:

```
forth INCLUDE queens.fs
forth 3 BENCH
forth COMPILE-NATIVE SAFE?
forth COMPILE-NATIVE FOUND
forth COMPILE-NATIVE TRY
forth COMPILE-NATIVE SOLVE
forth 20 BENCH
```

`BENCH` mostra o tempo total e o número de soluções (92). Divida o tempo pelo número de voltas.

### Os mesmos programas, escritos pela IA da placa

Os números acima são de programas feitos com cuidado para a comparação. E quando quem escreve é a IA do Mosaico? Em 23/12/2026, com a v20, ela recebeu o mesmo pedido para as duas linguagens. Os programas foram medidos sem nenhuma mudança e sem pedido de correção:

| 8 rainhas, programas da IA | Mediana (12 medidas) | Menor e maior |
|---|---:|---:|
| **AIA-FORTH nativo** | **74,8 ms** | 74,0 e 77,8 |
| Lua | 227,6 ms | 222,2 e 229,8 |
| AIA-FORTH interpretado | 256,7 ms | 256,0 e 259,0 |

- **Rodando,** o nativo ganha do Lua por 3 vezes. Com as instruções novas da IA, medidas em 26/12, ganha por [11 vezes](mosaico-ia-da-placa.md#para-o-programa-ficar-rápido). Sem o `COMPILE-NATIVE`, o Lua ganha por pouco.
- **Para escrever,** o Lua foi mais fácil para ela: 15,5 s, contra 50,8 s do AIA-FORTH, em que errou duas vezes e corrigiu sozinha.
- **Tamanho:** o arquivo em Lua é menor (456 contra 555 bytes); carregado, o AIA-FORTH ocupa menos RAM (668 contra 1.509 bytes). O código nativo gasta mais 1.216 bytes de flash, medidos no emulador.

### Memória

Os dois sistemas gastam memória de jeitos diferentes, e no total o Lua gasta menos no Mosaico. Medido em 23/12/2026, com o firmware v17:

| | AIA-FORTH | Lua |
|---|---:|---:|
| programa salvo, só o cálculo | 507 bytes | 745 bytes |
| memória a mais com o cálculo carregado | 568 bytes | cerca de 2 KB |
| memória externa (PSRAM) para funcionar | 147.456 bytes, sempre reservados | cerca de 80.500 bytes, só enquanto um programa roda |

## `COMPILE-NATIVE`: código de máquina na placa

`COMPILE-NATIVE` funciona no Mosaico como nas outras placas: escreva e teste interpretado; depois de pronto, compile. O resultado é o mesmo; só o tempo muda.

- **Uma palavra solta** (`COMPILE-NATIVE SOLVE`) fica nativa até o Forth recomeçar.
- **Um módulo** (`COMPILE-NATIVE nome`) fica gravado e volta nativo depois de desligar. Conferido na placa: 19,0 ms nas 8 rainhas, antes e depois de reiniciar.
- **Os erros continuam erros.** Uma palavra nativa com a pilha vazia dá -4, e o Forth segue vivo.
- **Recursão sem saída também para.** Desde a v21, `: F RECURSE ;` dá -5 em nativo, como no interpretado; antes, travava a placa.
- **Um laço sem fim para** com a ferramenta `aia_forth_stop`, também em código nativo.
- Se a placa cair por um erro grave, os módulos rodam interpretados na partida seguinte.

O gerador de código é o da família RISC-V, o mesmo da ESP32-C3. Como usar: [Glossário](glossario.md#15-compile-native-código-de-máquina-na-placa).

## Programar o Mosaico

1. **Pelo console USB:** `forth 2 3 + .` → `5  ok`. Cada linha aceita até 31 palavras; programa maior vai em arquivo.
2. **Por arquivo:** escreva no editor do PC, teste no `aia-forth.exe` e mande o `.fs` para a pasta `/aia` pela página da placa no navegador. Na tela, o ícone **AIA-FORTH** lista os arquivos e roda cada um com um toque.
3. **Pela IA do seu computador:** entregue a ela o [arquivo para IA do Mosaico](ia/aia-forth-para-ia-mosaico.md). Ela escreve e testa no PC antes de você pôr na placa. [Texto pronto para o pedido](guia-para-ia.md#texto-pronto-para-entregar-à-sua-ia).
4. **Pela IA da própria placa:** veja a seguir.

### A IA da placa programa em Forth

Como pedir para sair certo e rápido, com os pedidos exatos e as medidas: [A IA do ESP-Mosaico programando em AIA-FORTH](mosaico-ia-da-placa.md).

O firmware entrega à IA do Mosaico o guia, o glossário e cinco ferramentas:

| Ferramenta | O que faz |
|---|---|
| `aia_forth_eval` | roda um trecho de Forth e devolve o que apareceu, com o erro, se houver |
| `aia_forth_stop` | para um programa que ainda está rodando |
| `aia_forth_restart` | recomeça o Forth |
| `aia_forth_app_save` | salva o programa como aplicativo com ícone |
| `aia_forth_app_menu` | mostra os aplicativos salvos e põe ou tira cada um do menu |

Assim ela escreve, testa na própria placa, lê o erro, corrige e só então salva. O pedido abaixo foi colado no Web Chat do Mosaico em 22/12/2026:

```
Use the aia_forth skill. Do not use other agents. Do not read guide.md or the glossary.
Write a short AIA-FORTH game, at most 30 lines, and save it with aia_forth_app_save: app_id "catch", display_name "Catch".
First line: NEEDS SCREEN. Last line: MAIN.
A red square is on the screen. When a new touch is inside the square, the square moves to another place and the score goes up by 1. A touch outside the square does nothing.
Show the score as a white bar at the top that grows with each point.
At 5 points, fill the screen with green. The next touch starts again.
If there is no random word, calculate the next place with simple arithmetic.
If this is too big for you, say so in one sentence and stop.
Answer in Portuguese, in one sentence.
```

Em 70 segundos, a IA da placa escreveu, testou, resolveu sozinha um erro de pilha e salvou este jogo, copiado aqui sem mudança. Foi conferido na tela:

```forth
NEEDS SCREEN
VARIABLE SX VARIABLE SY VARIABLE SC VARIABLE SD VARIABLE TX VARIABLE TY VARIABLE TP VARIABLE TF VARIABLE ST
: RAND SD @ 9 * 13 + 255 AND SD ! ;
: NEWPOS RAND SD @ 37 * 7 MOD 40 * SX ! RAND SD @ 53 * 5 MOD 40 * 40 + SY ! ;
: TOUCH SCREEN-TOUCH IF TY ! TX ! -1 ELSE 0 THEN TF ! ;
: INBOX? TX @ SX @ >= TX @ SX @ 40 + < AND TY @ SY @ >= AND TY @ SY @ 40 + < AND ;
: FRAME 0 SCREEN-CLEAR SX @ SY @ 40 40 4 SCREEN-RECT 0 0 SC @ 20 * 10 15 SCREEN-RECT SCREEN-SHOW ;
: PLAY TF @ TP @ 0= AND IF INBOX? IF SC @ 1 + SC ! NEWPOS THEN THEN SC @ 5 >= IF 1 ST ! THEN ;
: RESET TF @ TP @ 0= AND IF 0 SC ! NEWPOS 0 ST ! THEN ;
: LOGIC TOUCH ST @ 0= IF FRAME PLAY ELSE 2 SCREEN-CLEAR RESET THEN TF @ TP ! SCREEN-SHOW ;
: GAME 0 SC ! 0 TP ! NEWPOS 0 ST ! BEGIN LOGIC 30 MS AGAIN ;
: MAIN GAME ;
MAIN
```

**Confira o que ela faz.** Um primeiro programa dela, o Tap, funcionou na tela, mas deixava números esquecidos na pilha a cada toque; só apareceu ao testar no PC com `DEPTH .`, que deve dar 0.

**O que ajuda:** pedir um programa pequeno, com número máximo de linhas; dizer a primeira linha (`NEEDS SCREEN`) e a última (`MAIN`); avisar que `IF`, `DO` e `LOOP` só valem dentro de uma definição.

**O limite:** um jogo inteiro num pedido só falha. Peça em partes. A IA usa o serviço gratuito da Espressif, que tem cota por semana.

## Aplicativos com ícone

Um programa em Forth vira aplicativo de três jeitos:

1. **Na tela:** o botão **+ ÍCONE**, ao lado do arquivo na lista do AIA-FORTH (tocar de novo tira).
2. **Pela IA da placa:** a ferramenta `aia_forth_app_save`.
3. **Em Forth:** `S" game.fs" S" game.icon" SAVE-APP`. O primeiro nome é o programa, na pasta `/aia`; o segundo, o desenho do ícone. No editor do PC, é o comando *Pôr este programa no menu do Mosaico*.

### O menu: 11 lugares

O menu tem **quatro telas**; arraste para o lado. Os programas em Forth começam na terceira, ao lado do Interaction, e seguem para a quarta. São 11 lugares: um do aplicativo AIA-FORTH e 10 dos seus programas.

- **Menu cheio não perde programa.** Um programa novo da IA fica salvo, fora do menu, e a resposta avisa. Tire um do menu para pôr outro.
- **Salvar de novo** o mesmo programa não gasta outro lugar.
- **Todos os salvos**, dentro ou fora do menu, aparecem na lista do aplicativo AIA-FORTH.
- **Ao abrir**, o programa começa com a pilha vazia: o que ficou esquecido no console não atrapalha.
- **Sair:** arraste para cima a partir da barrinha de baixo, como nos aplicativos de fábrica.
- **Remover:** `remove_app`, o caminho normal do Mosaico.

### Desenhar o ícone

O desenho é um arquivo de texto, com as mesmas palavras da tela, numa área de 96 × 96 pontos:

```forth
1 SCREEN-CLEAR
20 20 56 56 14 SCREEN-RECT
36 36 24 24 4 SCREEN-RECT
```

Guarde como `game.icon`, ao lado do `game.fs`. A IA da placa também desenha. Sem desenho, ou com defeito nele, vale o logo do AIA-FORTH. Só `SCREEN-CLEAR` e `SCREEN-RECT` são lidas: o arquivo não roda como programa, então um desenho errado não trava a placa.

## Tela e toque

A tela do Forth tem 320 × 240 pontos e 16 cores; a placa amplia para a tela de verdade. São as mesmas palavras da [tela virtual](glossario.md#29-tela-e-toque) das outras placas, mais `SCREEN-TOUCH`.

| Palavra | O que faz |
|---|---|
| `SCREEN-CLEAR ( cor -- )` | pinta a tela inteira |
| `SCREEN-RECT ( x y larg alt cor -- )` | retângulo cheio |
| `SCREEN-TEXT ( x y a n cor -- )` | escreve um texto |
| `SCREEN-SHOW ( -- )` | mostra o que foi desenhado; uma vez por quadro |
| `SCREEN-TOUCH ( -- x y true \| false )` | onde está o dedo |
| `SCREEN-KEY ( -- c )` | o toque como tecla: esquerda `a`, direita `d`, em cima `w`, embaixo `s`, centro espaço; 0 se não houver |

`SCREEN-BEEP` é aceita, mas ainda não faz som no Mosaico.

Cores: 0 preto, 1 azul, 2 verde, 3 ciano, 4 vermelho, 5 magenta, 6 marrom, 7 cinza claro, 8 cinza escuro, 9 azul claro, 10 verde claro, 11 ciano claro, 12 vermelho claro, 13 rosa, 14 amarelo, 15 branco.

## Placa de interação

Com a placa de interação no encaixe da **direita** e o aplicativo de fábrica dela fechado, o Forth comanda todas as peças. Testado na placa em 11/12/2026.

| Peça | Palavras |
|---|---|
| 6 LEDs coloridos (pino 38) | `6 38 RGB-SETUP`, `( r g b i -- ) RGB!`, `RGB-SHOW`, `RGB-OFF` |
| 2 teclas de toque (pinos 11 e 10) | `11 TOUCH@`, `10 TOUCH@` `( pino -- flag )`, `TOUCH-OFF` |
| LED infravermelho (pino 47) | `38000 33 47 RMT-TX-SETUP`, `RMT-SEND` |
| sensor de luz (pino 46) | `46 ADC@`: número maior = mais escuro |
| sensor de presença (pino 5) | `5 GPIO@`: -1 = movimento |

As teclas acendem os LEDs, uma em verde e a outra em azul:

```forth
NEEDS RGB
NEEDS TOUCH
6 38 RGB-SETUP
: KEY-COLOR ( -- r g b )
  11 TOUCH@ IF 0 255 0 EXIT THEN
  10 TOUCH@ IF 0 0 255 EXIT THEN
  40 0 0 ;
: PAINT ( r g b -- )
  6 0 DO 2 PICK 2 PICK 2 PICK I RGB! LOOP DROP DROP DROP RGB-SHOW ;
: KEYS-DEMO ( -- )
  MS-TICKS 90000 +
  BEGIN KEY-COLOR PAINT 50 MS DUP MS-TICKS - 0< UNTIL
  DROP RGB-OFF TOUCH-OFF ;
KEYS-DEMO
```

## O Mosaico comanda outras placas

Pelo rádio ESP-NOW, sem roteador no meio, o Mosaico roda palavras em outra placa com AIA-FORTH e recebe o resultado:

```forth
REMOTE esp32 RED-ON          \ acende um LED ligado na ESP32
REMOTE esp32 MS-TICKS .      \ há quantos ms a outra placa está ligada
```

Medido: 20 chamadas em 655 ms do Mosaico para a ESP32. Como preparar: [Placas que conversam](modulos.md#placas-que-conversam-peers-e-peers-call).

## Instalar, voltar atrás e tirar

O instalador confere a versão do firmware, copia a flash inteira duas vezes, compara as cópias e só então pergunta se pode gravar. Grava o programa e as telas; o Wi-Fi e a chave da IA ficam como estão. Passo a passo: [Comece aqui](comece.md).

- **Voltar ao que era antes:** `restaurar.bat`, a partir da cópia.
- **Tirar só o ícone e as instruções da IA:** `forth --uninstall`. Para trazer de volta: `forth --reinstall`.

**Os seus arquivos.** Aplicativos, programas, conversas e fotos ficam em outra memória, a NAND, fora da cópia da flash. O instalador copia esses arquivos pelo Wi-Fi antes de gravar, confere depois e devolve se faltar algum. Por isso, ligue o Mosaico na mesma rede do computador antes de começar.

Por que tanto cuidado: o firmware de fábrica formata a NAND quando não consegue abri-la, e isso acontece depois de uns 128 MB gravados, com ou sem o AIA-FORTH. Reproduzimos a causa no PC, com o mesmo código, e o firmware do AIA-FORTH a corrige desde a v20. Quem voltar a um firmware anterior perde a correção: copie os arquivos antes.

## O que ainda falta

| Assunto | Situação em 27/12/2026 |
|---|---|
| pacotes do instalador | os dois pacotes da v22 (inglês e português) foram instalados numa placa de verdade em 27/12/2026, por cima de um AIA-FORTH que já estava nela, com escolha de módulos. A partida da fábrica foi testada na placa com a v21. Foi uma placa só |
| `devolver.bat` | testado só no PC, com placa simulada |
| overlay e `CHAIN` | não conferidos no Mosaico; `RUN` foi testado na placa em 26/12/2026 |
| editor do navegador, pelo cabo | testado só com o Mosaico imitado no PC |
| I2C, Wi-Fi, MQTT e BLE pelo Forth | as palavras existem e dão -310 |
