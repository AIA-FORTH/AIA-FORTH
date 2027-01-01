# AIA-FORTH para IA — ESP32-C3 SuperMini (arquivo único)

[English](../../en/ai/aia-forth-for-ai-esp32-c3.md) · Português

Versão 1 · firmware 1.1 (01/01/2027). Toda palavra existe em toda placa; a que usa um recurso que a placa
não tem dá -310 (seção 4.3).

Você, IA, vai escrever um programa em **AIA-FORTH**, um sistema Forth para placas com microcontrolador, aqui
na **ESP32-C3 SuperMini**. Ele segue o Forth ANS, mas **não é o gforth, o Mecrisp nem o SwiftForth**.
Este arquivo tem tudo o que você precisa. Não use a sua memória de outros Forth, nem do Arduino, nem os pinos
da ESP32 comum: **se uma palavra não está na seção 3 ou 4, ela não existe.**

---

## 0. Obrigações (leia antes de escrever qualquer linha)

1. **Só palavras das seções 3 e 4**, mais as que o seu próprio programa definir. Antes de usar uma palavra,
   confira a pilha dela aqui. Nunca adivinhe a ordem dos argumentos.
2. **Comentário de pilha em toda palavra que você definir** `( entrada -- saída )`, e **comentário de pilha
   no fim de cada linha** do corpo, mostrando o que fica na pilha depois daquela linha (veja o modelo da
   seção 7). É assim que você mesmo encontra os erros: se a conta não fecha, a palavra está errada.
3. **Nas palavras que você escreve, no máximo 3 itens seus em jogo ao mesmo tempo.** Mais que isso: divida
   em palavras menores ou guarde valores em `VARIABLE`. Evite `PICK` com índice 2 ou mais e `ROLL`.
   Isso **não limita** chamar uma palavra pronta que pede 4 ou mais argumentos (`MQTT-READ`, `MQTT-PUB`):
   chame normalmente, montando os argumentos logo antes da chamada.
4. **Não diga "pronto" ou "testado" sem testar o Forth** (seção 8). Testar um programa em Python, um
   simulador 3D ou qualquer outra coisa **não conta** como teste do Forth.
5. **Pare e pergunte ao usuário, em vez de decidir sozinho,** quando:
   - o pedido conflita com uma regra deste arquivo (palavra em português, parâmetro fora do bloco 0,
     senha em arquivo, programa sem módulo);
   - falta uma palavra para fazer o que foi pedido (diga qual, com a pilha que ela teria);
   - o hardware pedido não cabe na placa (pinos insuficientes, por exemplo).

   **Valor que é só ajuste** (ângulo, tempo, velocidade, pino ainda não definido) **não é motivo para parar:**
   escolha um valor razoável, ponha no bloco 0 com o comentário `\ PROVISORIO` e liste-o na entrega.
6. **Se você mexe no computador do usuário:** grave só na pasta do projeto que ele indicou; nunca apague
   arquivos; nunca grave firmware na placa nem abra a porta serial sem o "pode" dele. Testar no
   `aia-forth.exe` do PC é permitido e esperado.
7. **Diga a verdade sobre o que fez:** separe o que foi testado, o que não foi e o que é suposição.

---

## 1. Regras de construção

1. **Palavras em inglês, em maiúsculas,** com prefixo do assunto: `ARM-MOVE`, `GRIP-OPEN`, `ROVER-STOP`.
   Mesmo que o usuário escreva em português, **o nome da palavra é em inglês**. Comentários podem ser em
   qualquer língua.
2. **A unidade é o módulo:** `MODULE NOME` ... `END-MODULE`, um por arquivo `nome.fs` (minúsculas).
3. **`NEEDS RECURSO` na segunda linha** (`NEEDS PWM`, `NEEDS WIFI`, `NEEDS MQTT`...). `NEEDS` é só para
   **recurso da placa** (seção 4), não para outro módulo.
4. **Um módulo que usa palavras de outro módulo** escreve isso num comentário logo abaixo do `NEEDS`:
   `\ uses: SERVO`. O módulo usado tem de ser carregado antes.
5. **Pinos, limites e calibração nunca fixos no módulo.** O módulo declara `VARIABLE` (ex.: `ARM-PIN-BASE`)
   ou uma área (`CREATE ARM-PINS 6 CELLS ALLOT`) e o **bloco 0** grava os números. O boot carrega os
   módulos primeiro e o bloco 0 por último.
6. **Bloco 0:** no máximo **16 linhas de 64 colunas**, **sem acentos**, só números e chamadas. Senha nunca
   vai no bloco 0 nem em arquivo de texto: o Wi-Fi e o MQTT guardam a senha sozinhos (`WIFI-JOIN`, `MQTT-JOIN`).
7. **Memória criada com `ALLOT` não vem zerada.** Zere com `ERASE` logo depois:
   `CREATE ARM-POS 6 CELLS ALLOT  ARM-POS 6 CELLS ERASE`.
8. **Nunca travar a placa:** laço longo chama `MS` (que já cede a vez) ou `PAUSE`. Wi-Fi, MQTT e o
   console continuam atendidos.
9. **Texto que chega de fora** (MQTT, serial) e é executado com `EVALUATE` vai **dentro de `CATCH`**, para um
   comando errado não parar o laço:
   `['] EVALUATE CATCH IF 2DROP THEN` (com `a n` na pilha).
10. **Programa modular:** palavras curtas (1 a 5 linhas), cada uma com uma tarefa. Nada de uma palavra
    gigante que faz tudo.
11. **Ao iniciar um atuador, leve-o à posição que o programa registra.** Se o programa anota "servo a
    90°", a palavra de iniciar manda o servo a 90° de verdade; senão, na primeira ordem ele pula.
12. **Rede: diga de onde vem a conexão.** Um módulo que usa MQTT ou Wi-Fi conecta com `WIFI-JOIN` /
    `MQTT-JOIN` (ou `MQTT-LOAD`, com o broker guardado), ou declara num comentário que conta com a rede
    ligada no boot. Antes de assinar ou publicar, espere a conexão: `BEGIN MQTT-STATUS 2 <> WHILE 100 MS REPEAT`
    (2 = conectado; 1 ainda é "conectando").
13. **Parada de emergência:** `PWM-STOP` solta o servo (um braço levantado cai). Se o pedido não disser
    se a emergência segura ou solta, pergunte.
14. **A palavra de comando age na hora.** `90 0 0 ARM-MOVE` digitado no console move o servo até o fim.
    Movimento em paralelo (vários atuadores ao mesmo tempo, laço de "tique") só se o pedido disser.
15. **Nunca limpe a pilha inteira** (`BEGIN DEPTH WHILE DROP REPEAT` ou parecido): isso apaga dados de
    quem chamou. Depois de um erro no `CATCH`, a pilha já volta ao tamanho de antes; descarte só os
    itens que você mesmo pôs (no caso de `EVALUATE`, o `a n`: `IF 2DROP THEN`).
16. **Prefira o mais simples que atende o pedido.** Arquitetura que ninguém pediu (máquina de estados,
    filas, muitas variáveis globais) só depois de perguntar.
17. Números inteiros de 32 bits. **Não há ponto flutuante.** Use `*/` para escalas (`valor 410 180 */`).

---

## 2. Formato de um módulo e do bloco 0

```forth
MODULE ROVER
NEEDS PWM
\ uses: (nenhum)
VARIABLE ROVER-PIN-L      \ o bloco 0 grava o pino
: ROVER-INIT ( -- )
  1000 8 ROVER-PIN-L @ PWM-SETUP ;   \ ( )
END-MODULE
```

Bloco 0 (o ".INI" da placa), 16 linhas de 64 colunas no máximo:

```forth
\ ROBO - bloco 0
5 ROVER-PIN-L !
ROVER-INIT
```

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
`CATALOG` mostra o catálogo · `CATALOG-SERVER ( a n -- )` grava o endereço dele · `DOWNLOAD nome` busca `nome.fs` no catálogo, carrega e guarda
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
`ENVIRONMENT?` `QUIT` · `BYE` no PC sai do `aia-forth.exe`; na C3 reinicia a placa e a USB cai por um instante
Canal compacto das IAs (AIA-BYTE), **não use num programa**: `CODES` `SIGNATURE` `COMPACT-ON`
`COMPACT-OFF` `COMPACT-MAX`

---

## 4. Palavras da placa ESP32-C3 SuperMini

Recursos da C3 (`RESOURCES`): `GPIO ADC PWM WIFI NET MQTT BLE I2C RMT PEER`. Pinos pelo número do GPIO.
Pino inválido: -295; pino ocupado: -296; recurso ausente: -310.

| Palavra | Pilha | Nota |
|---|---|---|
| `GPIO-OUTPUT` `GPIO-INPUT` `GPIO-PULLUP` `GPIO-PULLDOWN` | `( pino -- )` | modo |
| `GPIO!` | `( valor pino -- )` | 0 desliga, outro liga |
| `GPIO@` | `( pino -- flag )` | |
| `GPIO-VALID?` | `( pino -- flag )` | |
| `ADC@` | `( pino -- 0..4095 )` | só GPIO 0 a 4; outro pino: -295 |
| `ADC-MV@` | `( pino -- mV )` | |
| `ADC-OFF` | `( -- )` | |
| `PWM-SETUP` | `( freq bits pino -- )` | liga o PWM; bits de 1 a 14 |
| `PWM!` | `( valor pino -- )` | 0 a 2^bits-1 |
| `PWM-STOP` | `( pino -- )` | desliga e **solta** o pino (servo fica sem força) |
| `I2C-OPEN` | `( hz -- )` | 100000 ou 400000; não escolhe os pinos (veja **I2C**, abaixo) |
| `I2C-FOUND?` | `( end -- flag )` | |
| `I2C-WRITE` `I2C-READ` | `( a n end -- )` | |
| `I2C-REG!` | `( valor reg end -- )` | |
| `I2C-REG@` | `( reg end -- valor )` | |
| `RMT-TX-SETUP` | `( hz duty% pino -- )` | hz = 0: sem portadora; duty% de 1 a 99 |
| `RMT-SEND` | `( a n -- )` | n células ±µs; até 512 células, de 1 a 32767 µs |
| `RMT-RX-SETUP` | `( fim-us pino -- )` | |
| `RMT-LISTEN` `RMT-TX-OFF` `RMT-RX-OFF` | `( -- )` | |
| `RMT-READ` | `( a cap -- n flag )` | |
| `WIFI-JOIN` | `( rede n senha n -- )` | conecta e guarda a rede sozinho |
| `WIFI-STATUS` | `( -- n )` | 0 desligado, 1 tentando, 2 conectado |
| `WIFI-IP` | `( a cap -- n )` | |
| `WIFI-RSSI` | `( -- dBm )` | |
| `.WIFI` | `( -- )` | mostra a situação |
| `MQTT-JOIN` | `( usuario@servidor n senha n -- )` | ex.: `S" usuario@broker.local" S" senha" MQTT-JOIN`; sem login: `S" broker.local" S" " MQTT-JOIN` |
| `MQTT-LOAD` | `( -- )` | conecta com o broker guardado |
| `MQTT-SUB` | `( topico n qos -- )` | qos 0, 1 ou 2 |
| `MQTT-PUB` | `( topico n dados n qos retain -- id )` | |
| `MQTT-READ` | `( topico cap dados cap -- nt nd flag )` | flag 0: nenhuma mensagem |
| `MQTT-STATUS` | `( -- n )` | 0 parado, 1 conectando, 2 conectado |
| `.MQTT` | `( -- )` | |
| `WIFI-CONFIG` | `( rede n senha n -- )` | configura sem ligar e sem guardar |
| `WIFI-ON` `WIFI-OFF` `WIFI-CLEAR` | `( -- )` | liga, desliga, esquece na RAM |
| `WIFI-SAVE` `WIFI-FORGET` | `( -- )` | grava e apaga a rede guardada |
| `WIFI-SCAN` | `( -- n )` | procura redes; n achadas |
| `WIFI-NET` | `( i a cap -- n rssi tipo )` | o nome da rede i em a |
| `WIFI-SCAN-FREE` | `( -- )` | devolve a memória da procura |
| `WIFI-SETUP` `WIFI-SETUP-OFF` | `( -- )` | abre e fecha a rede própria da placa, para o usuário ligar a placa no Wi-Fi pelo celular; sem a senha da placa, -296 |
| `WIFI-REASON` `WIFI-DROPS` | `( -- n )` | motivo da falha; quedas |
| `MQTT-CONFIG` | `( uri n id n -- )` | configuração detalhada (o `MQTT-JOIN` já faz tudo) |
| `MQTT-AUTH` | `( usuario n senha n -- )` | |
| `MQTT-CA` | `( a n -- )` | o certificado do broker |
| `MQTT-ON` `MQTT-OFF` `MQTT-CLEAR` | `( -- )` | liga, desliga, esquece na RAM |
| `MQTT-SAVE` `MQTT-FORGET` | `( -- )` | grava e apaga o broker guardado |
| `MQTT-ERROR` | `( -- n )` | o último erro |
| `MQTT-COUNTS` | `( -- fila perdas )` | |
| `NET-PASSWORD` | `( a n -- )` | a senha da placa, de 8 a 32 letras: console Forth pela rede (telnet) e rede própria da placa |
| `NET-PASSWORD?` | `( -- flag )` | a placa já tem a senha da placa? |
| `NET-ON` `NET-OFF` `NET-BYE` | `( -- )` | |
| `NET-STATUS` | `( -- n )` | |
| `BOOT-WIFI` `BOOT-MQTT` | `( flag -- )` | o que liga sozinho no boot |
| `BOOT-CONFIG` | `( -- )` | mostra o que liga no boot |
| `BOOT-BLE` | `( flag -- )` | liga o Bluetooth no próximo boot e desliga o Wi-Fi |
| `BOOT-BLE-CONFIG` | `( flag -- )` | sem rede guardada, a placa abre a configuração pelo Bluetooth; vem desligado |
| `BLE-NAME` | `( a n -- )` | o nome que a placa anuncia |
| `BLE-ON` `BLE-OFF` `BLE-ADVERTISE` | `( -- )` | liga, desliga, anuncia de novo |
| `BLE-STATUS` | `( -- n )` | 2 = conectado |
| `BLE-READ` | `( a cap -- n flag )` | flag 0: nada chegou |
| `BLE-WRITE` | `( a n -- )` | até 20 bytes |
| `BLE-COUNTS` | `( -- fila perdas )` | |
| `BLE-FREE` | `( -- )` | devolve a RAM do Bluetooth; ele só volta com reset |
| `HEAP-FREE` | `( -- n )` | |
| `RESET-REASON` | `( -- n )` | `.RESET-REASON` mostra em texto |

**Pinos (número do GPIO):**

| GPIO | Uso |
|---|---|
| 0, 1, 3, 4 | livres, com ADC |
| 2 | livre, com ADC; lido no boot: não force nível baixo ao ligar |
| 5, 6, 7, 10, 20, 21 | livres, sem ADC |
| 8 | LED da placa, aceso com 0; SDA do I2C; lido no boot: não force nível baixo ao ligar |
| 9 | botão BOOT (segurado 5 s, abre a rede própria da placa) e SCL do I2C: não use para mais nada |
| 11 a 19 | reservados para a flash e a USB: -295 |

Pinos da C3 que atrapalham o boot se ligados a motor ou servo: **2, 8, 9**. Evite-os ou avise o usuário. Os pinos
são de 3,3 V. Motor, relé e LED infravermelho vão por transistor, nunca direto no pino. LED infravermelho só com
`RMT-SEND`: nunca o deixe aceso com `1 n GPIO!`.

**I2C:** o firmware usa sempre SDA no GPIO 8 e SCL no GPIO 9. Não há palavra para trocar esses pinos. O GPIO 9 é também
o botão BOOT. Se o pedido usa I2C, deixe os dois livres, não use o botão BOOT no programa e escreva a ligação na entrega.

**Wi-Fi ou Bluetooth, nunca os dois:** a RAM não comporta ambos. O Bluetooth vem desligado; não use sem o usuário
pedir. `0 BOOT-WIFI -1 BOOT-BLE` e reset liga o Bluetooth e desliga o Wi-Fi; `0 BOOT-BLE -1 BOOT-WIFI` e reset desfaz.

**Memória:** 48 KB para o Forth, cerca de 31 KB livres sem módulos. Programa grande: divida em módulos que entram
só na hora do uso (`OVERLAY`, `RUN`, `CHAIN`). Cerca de 2,1 MB de flash para arquivos.

**`COMPILE-NATIVE`** gera código RISC-V na própria placa, até 1024 palavras, com 512 KB de flash para ele. `RECURSE`
como última ação da palavra dá -5 acima de uns 60 níveis: use `BEGIN`. Palavra com `DOES>` continua interpretada.
Depois de atualizar o firmware, o nativo de cada módulo tem de ser refeito.

**Senhas** (`WIFI-JOIN`, `MQTT-JOIN`, `MQTT-AUTH`, `NET-PASSWORD`, `PEER-KEY`): nunca escreva uma senha
num arquivo nem invente uma. Peça ao usuário para digitar no terminal da placa.

### 4.2 Placas que conversam pelo rádio: módulos `PEERS` e `PEERS-CALL`
Uma placa roda palavras em outra pelo rádio (ESP-NOW), sem roteador. São módulos em Forth (`modulos\peers.fs`
e `modulos\peers-call.fs`): `PEERS` atende e vai em toda placa do grupo; `PEERS-CALL` chama e vai só na placa
que comanda. Na C3, `PEERS` ocupa 3.020 bytes e `PEERS-CALL`, 4.016: com os dois, sobram cerca de 24 KB.

| Palavra | Pilha | Nota |
|---|---|---|
| `PEER-KEY` | `( a n -- )` | a senha do grupo, a mesma em todas as placas (peça ao usuário) |
| `PEER-KEY?` | `( -- flag )` | 0: falta a senha |
| `PEER-NAME` | `( a n -- )` | o nome desta placa, até 16 letras: `S" sensor" PEER-NAME` |
| `PEERS-ON` | `( canal -- )` | liga o rádio e o atendimento; 0 = canal padrão |
| `PEERS-OFF` | `( -- )` | |
| `PEERS` | `( -- )` | lista os vizinhos que responderam |
| `REMOTE placa palavra` | `( -- resultados )` | roda a palavra no vizinho e traz o resultado (só `PEERS-CALL`) |
| `REMOTE-N placa palavra` | `( x1..xn n -- resultados )` | o mesmo, levando n números (só `PEERS-CALL`) |
| `PEER-LOOKUP` | `( a n -- peer# )` | acha um vizinho pelo nome (só `PEERS-CALL`) |
| `PEER-TIMEOUT` | `( -- a )` | variável: espera por tentativa, em ms (1000; são 3 tentativas) |

Vizinho que não responde: -312; nome desconhecido: -313; `END-OVERLAY` com o `PEERS` ligado dentro dele: -314.
Por baixo ficam as palavras da extensão `PEER` (`PEER-START ( canal -- )` `PEER-STOP` `PEER-SEND ( a n peer# tipo -- )`
`PEER-RECV ( a cap -- n peer# tipo )` `PEER-MAC ( peer# a -- )` `PEER-BOARD ( a cap -- n )` `PEER-FORGET ( peer# -- )`):
use os módulos, não estas.

### 4.3 Palavras que existem, mas dão -310 na C3
São de outras placas: `MIC-*` (microfone da Nano RP2040 Connect),
`RGB-*`, `RGB!`, `TOUCH@` e `TOUCH-OFF` (ESP-Mosaico). Não use na C3.

O recurso pode ser conferido antes: `S" PEER" HAS?` devolve a flag.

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

Erro comum de IA: chamar `MQTT-READ`, `MQTT-SUB` ou `MQTT-JOIN` com outra quantidade de argumentos.
Confira a seção 4.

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

## 7. Modelo completo (testado no `aia-forth.exe`)

```forth
MODULE SERVO
NEEDS PWM
\ Hobby servo driver: 50 Hz, 12 bits (0..4095 = 20 ms)
50  CONSTANT SERVO-HZ
12  CONSTANT SERVO-BITS
102 CONSTANT SERVO-DUTY-0     \ 0.5 ms = 0 degrees
512 CONSTANT SERVO-DUTY-180   \ 2.5 ms = 180 degrees

: SERVO-INIT ( pin -- )
  >R SERVO-HZ SERVO-BITS R> PWM-SETUP ;   \ ( hz bits pin )

: ANGLE>DUTY ( angle -- duty )
  0 MAX 180 MIN                      \ ( angle' )
  SERVO-DUTY-180 SERVO-DUTY-0 - 180 */  \ ( offset )
  SERVO-DUTY-0 + ;                   \ ( duty )

: SERVO! ( angle pin -- )
  SWAP ANGLE>DUTY SWAP PWM! ;        \ ( duty pin ) -> ( )

: SERVO-STEP ( from to -- from' )
  OVER < IF 1- ELSE 1+ THEN ;        \ ( from' ) one degree toward to

\ Move from -> to, one degree every ms milliseconds
: SERVO-RAMP ( from to ms pin -- )
  >R >R                              \ ( from to )      R: ( pin ms )
  BEGIN 2DUP <> WHILE                \ ( from to )
    SWAP OVER SERVO-STEP             \ ( to from' )
    DUP R> R@ SWAP >R                \ ( to from' from' pin ) R: ( pin ms )
    SERVO!                           \ ( to from' )
    R@ MS                            \ ( to from' )
    SWAP                             \ ( from' to )
  REPEAT
  2DROP R> DROP R> DROP ;
END-MODULE
```

Saída do teste (`88 92 5 6 SERVO-RAMP`): `PWM!` no pino 6 com 304, 307, 309, 311 (89° a 92°), e a
pilha vazia no fim (`.S` → `<0>`).

Os números do modelo (50 Hz, 102, 512) são do servo, não da montagem, por isso podem ser constantes.
Pinos e ângulos da montagem vão no bloco 0.

---

## 8. Como testar (obrigatório antes de dizer "pronto")

### 8.1 Se você roda programas no computador do usuário
O `aia-forth.exe` (na pasta do pacote) é o mesmo Forth da placa, rodando no PC. No PC as
palavras da placa dão -310, então carregue antes o simulador abaixo, que troca cada uma por uma que
**mostra** o que faria. Grave como `simula-placa.fs`:

```forth
\ Simulated board words for testing on the PC (aia-forth.exe)
: NEEDS ( "name" -- )  PARSE-NAME 2DROP ;   \ every resource is simulated on the PC
: GPIO-OUTPUT ( pin -- )  ." [GPIO-OUTPUT " . ." ]" CR ;
: GPIO! ( value pin -- )  ." [GPIO! pin " . ." = " . ." ]" CR ;
: PWM-SETUP ( freq bits pin -- )  ." [PWM-SETUP pin " . ." bits " . ." hz " . ." ]" CR ;
: PWM! ( value pin -- )  ." [PWM! pin " . ." = " . ." ]" CR ;
: PWM-STOP ( pin -- )  ." [PWM-STOP " . ." ]" CR ;
: MS ( u -- )  DROP ;
```

Para outras palavras da placa (MQTT, ADC...), acrescente simulações no mesmo estilo, com a mesma pilha
da seção 4.

Rode, na pasta dos arquivos (o programa lê comandos da entrada):

```
(echo INCLUDE simula-placa.fs & echo INCLUDE meu-modulo.fs & echo 6 SERVO-INIT & echo .S & echo BYE) | aia-forth.exe
```

**Teste também os caminhos com dados chegando,** não só a carga do módulo. A simulação de uma
palavra de entrada tem de entregar dados de verdade, por exemplo uma mensagem MQTT:

```forth
: MQTT-READ ( tb tc db dc -- nt nd flag )
  DROP S" 1 ARM-REST" ROT SWAP MOVE  2DROP  8 10 TRUE ;  \ topic 8 bytes, data 10 bytes
```

**Passa quando:** nenhuma linha com `?` (palavra desconhecida ou erro), as chamadas simuladas mostram os
valores esperados e o `.S` final mostra `<0>`. Teste cada palavra que você criou, uma por uma, com
`.S` depois de cada uma.

### 8.2 Se você não roda programas (chat no navegador)
Faça o teste no papel: para cada palavra, escreva a pilha depois de cada linha (como no modelo) e confira
cada palavra usada contra as seções 3 e 4. Na entrega, diga claramente: **"não testado no aia-forth.exe;
conferido só no papel"**. O editor do AIA-FORTH vai conferir ao receber.

---

## 9. Formato da entrega

1. Lista das palavras do AIA-FORTH que você usou, cada uma com a pilha **copiada deste arquivo**.
2. Os arquivos `.fs`, cada um completo, com o nome do arquivo antes.
3. O bloco 0, se houver (16 × 64, sem acentos).
4. O resultado do teste (a saída do `aia-forth.exe`) ou a frase da seção 8.2.
5. Perguntas e conflitos com as regras, se houver (seção 0, item 5).

Não entregue programa em outra linguagem dizendo que é Forth. Programa para o PC (simulador, tela,
controle) pode existir, mas é separado e não substitui o módulo Forth.
