# Guia para IA: escrever um módulo em Forth ou uma extensão em C/C++

[English](../en/ai-guide.md) · Português

## Como pôr a sua IA para programar

**Você não precisa conhecer Forth. Com o arquivo para IA, a sua IA conhece.**

Entregue à IA o **arquivo para IA** da sua placa, junto com o pedido. É um arquivo único, com tudo o que ela precisa: as obrigações, todas as palavras com a pilha, as palavras que **não** existem no AIA-FORTH (com a troca de cada uma), um módulo-modelo, um simulador da placa para testar no PC e o formato da entrega.

| Placa | Arquivo para IA |
|---|---|
| ESP32 | [aia-forth-para-ia-esp32.md](ia/aia-forth-para-ia-esp32.md) |
| ESP-Mosaico (ESP32-S31) | [aia-forth-para-ia-mosaico.md](ia/aia-forth-para-ia-mosaico.md) |
| ESP32-C3 SuperMini | [aia-forth-para-ia-esp32-c3.md](ia/aia-forth-para-ia-esp32-c3.md) |
| Arduino Nano RP2040 Connect | [aia-forth-para-ia-nano.md](ia/aia-forth-para-ia-nano.md) |

O arquivo também vem no pacote de instalação, na pasta `ia`.

### Texto pronto para entregar à sua IA

Anexe o arquivo para IA (ou diga em que pasta ele está), copie o texto abaixo e troque só a primeira linha:

```
O que eu quero: um jogo em que eu toco num quadrado que foge, e a pontuação aparece na tela.

Escreva isso em AIA-FORTH para a minha placa. Eu não programo.
1. Antes de escrever, leia inteiro o arquivo para IA que eu entreguei. Ele diz quais palavras existem, quais não existem e como testar.
   Não use o que você sabe de outros Forth.
2. Trabalhe nesta ordem: escrever, testar no PC com o aia-forth.exe e o simulador do arquivo, corrigir, entregar.
3. Você pode: ler os arquivos do AIA-FORTH, criar arquivos na pasta deste projeto e rodar o aia-forth.exe.
4. Você não pode, sem o meu "pode": mandar programa para a placa, abrir a porta serial, gravar firmware, apagar arquivos.
5. Nunca escreva senha em arquivo e nunca invente uma.
6. Se faltar uma palavra ou a placa não tiver o que eu pedi, pare e me diga. Não improvise.
7. No fim, diga o que você testou no PC, o que eu preciso conferir na placa e os passos para pôr o programa nela.
Responda em português do Brasil, sem termos técnicos.
```

O caminho do programa é sempre este: **a IA escreve → testa no PC → você põe na placa e confere → só então grava para ficar.**

**No ESP-Mosaico há duas IAs possíveis.** A da própria placa escreve e testa direto nela, e é boa para programas pequenos
([como pedir](mosaico-ia-da-placa.md)). Para um programa maior, use a IA do seu computador com o arquivo acima.

### Recomendado: uma IA com acesso ao seu computador

Antigravity, Claude Code, Codex, Cursor e similares. A IA lê o arquivo, escreve o módulo, roda no `aia-forth.exe` com a placa simulada, corrige e só então entrega.

### Prefira o modo mais obediente

Para escrever módulos, um modelo rápido, com **esforço de raciocínio baixo**, costuma ir melhor que o mais "pensante": segue o arquivo para IA ao pé da letra e entrega o mais simples que atende o pedido. Nos testes, o modelo gratuito no esforço mais baixo entregou o código mais simples e fiel; um modelo de raciocínio mais forte acertou a sintaxe, mas inventou uma arquitetura que ninguém pediu e trouxe defeitos com ela. Se a sua IA deixa escolher, comece pelo modo rápido e só suba o esforço se ela travar.

### IA no navegador

Anexe o arquivo à conversa. A IA confere o módulo só no papel e diz isso na entrega. Antes de mandar para a placa, rode o módulo no `aia-forth.exe` com o simulador da placa (seção 8 do arquivo para IA) e leve os erros de volta à IA.

### Por que testar faz diferença

O mesmo pedido (os módulos de um robô: servo, braço, triciclo, MQTT e bloco 0) foi feito a três IAs, e cada entrega foi conferida no `aia-forth.exe`:

| IA | Resultado |
|---|---|
| com acesso ao computador, testando no `aia-forth.exe` | certo, simples e fiel ao pedido |
| com acesso ao computador, testando no `aia-forth.exe` | sintaxe certa e testes passando, mas projeto complicado demais e 3 defeitos de comportamento |
| no navegador, conferindo só no papel | 7 defeitos; depois da correção, ainda 1 silencioso (o comando MQTT chegava e não era executado) |

Testar pega os erros de sintaxe e de pilha; o projeto simples vem das regras do arquivo para IA ("prefira o mais simples", "a palavra de comando age na hora").

### Segurança da IA no seu computador

O arquivo manda a IA gravar só na pasta do projeto, nunca apagar arquivos e nunca gravar firmware nem abrir a porta serial sem o seu "pode".

## Referência para quem lê

O resto desta página é a referência para pessoas: regras, palavras de hardware, exemplos em Forth e extensões em C/C++. Versão do gancho C/C++: **`aia.h` API 1**.

---

## 1. O que é o AIA-FORTH, em 10 linhas

- Um sistema **Forth** (padrão ANS) para microcontroladores: ESP32, ESP32-C3, Nano RP2040 Connect (e outros a caminho).
- **Um AIA-FORTH só:** o mesmo programa roda em qualquer placa; só os números dos pinos mudam.
- Três camadas:
  1. **Núcleo em C** (a parte de cada placa em C++, por causa das bibliotecas do Arduino): interpretador, compilador, `COMPILE-NATIVE` (gera código de máquina na placa).
  2. **Base** (Forth, aberta): `IF`, `DO`, `VARIABLE`, `.`, blocos...
  3. **Módulos** (Forth, abertos): sensores, acessórios, aplicativos. **É aqui que quase tudo se faz.**
- Hardware que exige microssegundos ou um periférico especial entra como **extensão C/C++** (seção 6),
  compilada no firmware. Por fora, ela vira palavras Forth comuns.
- Célula de **32 bits**; verdadeiro = **-1**, falso = **0**; maiúsculas = minúsculas.

## 2. Regras de ouro (vale para os dois caminhos)

1. **Forth sempre que der.** C/C++ só para o que é sensível: pulsos em microssegundos, vídeo, rádio,
   biblioteca pronta do fabricante.
2. **Palavras em inglês, em maiúsculas,** com prefixo do assunto: `GAS-LEVEL`, `LUX-START`, `IR-SEND`.
3. **A unidade é o módulo:** `MODULE NOME` ... `END-MODULE`. Arquivo `nome.fs` (minúsculas).
4. **Pinos e calibração nunca fixos no módulo.** O módulo declara uma `VARIABLE` (ex.: `LDR-PIN`);
   o **bloco 0** do projeto (o ".INI" da placa) grava o número: `26 LDR-PIN !`.
   Motivo: no boot, os módulos carregam **antes** do bloco 0; constante do bloco 0 ainda não existiria.
5. **`NEEDS RECURSO` na segunda linha** do módulo (`NEEDS ADC`, `NEEDS I2C`, `NEEDS RMT`): sem o
   recurso, a carga para com -311 e nada do módulo fica pela metade. `RESOURCES` mostra os recursos.
6. **Erros por código, com `THROW`** (tabela na seção 7). Sem texto no C; em Forth, texto só para mostrar resultado.
7. **Nunca travar a placa:** laço longo chama `PAUSE` (ou `MS`, que já cede a vez). Wi-Fi, MQTT e
   console continuam atendidos.
8. **Comentário de pilha em toda palavra:** `( entrada -- saída )`.

## 3. Comandos adicionais do AIA-FORTH (além do ANS)

O AIA-FORTH segue o ANS; abaixo, o que ele tem a mais. A descrição completa de cada palavra está no glossário.

| Assunto | No AIA-FORTH |
|---|---|
| Módulo | `MODULE NOME` ... `END-MODULE`; `INSTALL NOME` grava na flash e põe no boot; `UNINSTALL NOME` tira do boot (o arquivo fica, para `OVERLAY`/`RUN`) |
| Nativo | `COMPILE-NATIVE NOME`: depois de testado, vira código de máquina e grava (texto junto) |
| Overlay | `OVERLAY NOME` carrega um módulo guardado; `END-OVERLAY` devolve a memória inteira. Dentro de uma definição, via `EVALUATE` (seção 5.4) |
| Aplicativo | módulo com a palavra `MAIN`; `RUN NOME` = overlay + `MAIN` + devolve; `CHAIN NOME` troca de módulo (fases) |
| Recursos | `NEEDS X` (para a carga), `S" X" HAS? ( -- flag )`, `RESOURCES` |
| Tempo | `MS ( u -- )` espera cedendo a vez; `MS-TICKS ( -- u )` milissegundos desde o boot; `PAUSE` |
| Erros | `CATCH`/`THROW`; um erro **não zera** a pilha (volta ao que era antes da linha) |
| Pilha de retorno | `>R`/`R>` conferidos: desequilíbrio é recusado ao compilar (-291 a -293) |

**Cuidados para quem vem de outros Forths:**

| Assunto | No AIA-FORTH |
|---|---|
| Não existem | `FOR NEXT` (use `DO LOOP`), `REMEMBER`/autoexec (use `INSTALL`), editor na placa |
| `S"` | duas áreas de texto: uma palavra recebe **no máximo dois** textos `S"` digitados |
| `I`, `J`, `DO` | só dentro de `: ... ;` |

## 4. Palavras de hardware (iguais em todas as placas)

Pinos pelo **número do chip** (GPIO). Placa sem o recurso: a palavra existe e dá **-310** quando usada.

| Palavra | Pilha | Nota |
|---|---|---|
| `GPIO-OUTPUT` `GPIO-INPUT` `GPIO-PULLUP` `GPIO-PULLDOWN` | `( pino -- )` | |
| `GPIO!` | `( valor pino -- )` | 0 = baixo |
| `GPIO@` | `( pino -- flag )` | -1 alto, 0 baixo |
| `GPIO-VALID?` | `( pino -- flag )` | o pino pode ser usado nesta placa? |
| `ADC@` | `( pino -- 0..4095 )` | Nano: GPIO 26..29 (A0..A3) |
| `ADC-MV@` | `( pino -- mV )` | |
| `ADC-OFF` | `( -- )` | solta os pinos de ADC |
| `PWM-SETUP` | `( freq bits pino -- )` | |
| `PWM!` | `( valor pino -- )` | 0 .. 2^bits-1 |
| `PWM-STOP` | `( pino -- )` | |
| `I2C-OPEN` | `( hz -- )` | 100000 ou 400000 |
| `I2C-FOUND?` | `( end -- flag )` | alguém responde nesse endereço (7 bits)? |
| `I2C-WRITE` `I2C-READ` | `( a n end -- )` | n bytes da/para a memória |
| `I2C-REG!` | `( valor reg end -- )` | registrador de 8 bits |
| `I2C-REG@` | `( reg end -- valor )` | |
| `RMT-TX-SETUP` | `( hz duty% pino -- )` | pulsos exatos; hz = 0 sem portadora, duty% sempre de 1 a 99 (`0 50 pino`) (extensão RMT) |
| `RMT-SEND` | `( a n -- )` | n células: +µs alto, -µs baixo; espera acabar |
| `RMT-RX-SETUP` `RMT-LISTEN` `RMT-READ` | `( fim-us pino -- )` `( -- )` `( a cap -- n flag )` | recepção de um quadro |
| `RMT-TX-OFF` `RMT-RX-OFF` | `( -- )` | |
| `RGB-SETUP` `RGB!` `RGB-SHOW` `RGB-OFF` | `( n pino -- )` `( r g b i -- )` `( -- )` `( -- )` | LEDs coloridos; só no ESP-Mosaico |
| `TOUCH@` `TOUCH-OFF` | `( pino -- flag )` `( -- )` | teclas de toque; só no ESP-Mosaico |
| `SCREEN-CLEAR` `SCREEN-RECT` `SCREEN-TEXT` `SCREEN-SHOW` | `( cor -- )` `( x y larg alt cor -- )` `( x y a n cor -- )` `( -- )` | tela de 320 × 240, 16 cores; `SCREEN-SHOW` uma vez por quadro. No Mosaico, `NEEDS SCREEN`; nas outras placas, o módulo `SCREEN` |
| `SCREEN-TOUCH` | `( -- x y true \| false )` | dedo na tela; só no ESP-Mosaico |
| `SAVE-APP` | `( a1 n1 a2 n2 -- )` | põe um `.fs` no menu, com o ícone; só no ESP-Mosaico |
| `RECURSE` | dentro de uma definição | a palavra chama a si mesma; pelo próprio nome dá -13. Como última palavra, até uns 60 níveis; para mais, `BEGIN` |
| `WIFI-JOIN` `.WIFI` `MQTT-JOIN` `MQTT-PUB` `MQTT-SUB` `MQTT-READ` | ver o glossário | rede |

## 5. Exemplos em Forth (todos testados na placa)

### 5.1 Sensor analógico: LDR (luz)

```forth
\ LDR: luz ambiente por um divisor com LDR num pino de ADC.
\ Bloco 0 do projeto:  26 LDR-PIN !  30 LDR-DARK !
MODULE LDR
NEEDS ADC
VARIABLE LDR-PIN
VARIABLE LDR-DARK  0 LDR-DARK !
: LDR-RAW  ( -- n )  LDR-PIN @ ADC@ ;
: LDR-MV  ( -- mv )  LDR-PIN @ ADC-MV@ ;
: LDR-PERCENT  ( -- 0..100 )  LDR-RAW 100 4095 */ ;
: LDR-DARK?  ( -- flag )  LDR-PERCENT LDR-DARK @ < ;
END-MODULE
```
Na placa: `26 LDR-PIN !  30 LDR-DARK !` e `LDR-RAW . LDR-MV . LDR-PERCENT . LDR-DARK? .` → `152 189 7 -1`.
O mesmo molde serve para o sensor de gás (MQ-2/MQ-135) e o alicate SCT-013 (este com muitas leituras por ciclo).

### 5.2 Sensor I2C: BH1750 (lux)

```forth
\ LUX: sensor de luz BH1750 no I2C, endereco 23 (hexa) = 35.
MODULE LUX
NEEDS I2C
35 CONSTANT LUX-ADDR
CREATE LUX-BUF 2 ALLOT
: LUX-CMD  ( byte -- )  LUX-BUF C!  LUX-BUF 1 LUX-ADDR I2C-WRITE ;
: LUX-START  ( -- )  100000 I2C-OPEN  LUX-ADDR I2C-FOUND? 0= IF -297 THROW THEN  1 LUX-CMD  16 LUX-CMD ;
: LUX@  ( -- lux )  LUX-BUF 2 LUX-ADDR I2C-READ  LUX-BUF C@ 8 LSHIFT LUX-BUF 1+ C@ OR  10 12 */ ;
END-MODULE
```
Sem o sensor ligado: `' LUX-START CATCH .` → `-297` (o programa segue). O mesmo molde vale para o
relógio RTC (DS3231, 0x68), o LCD 16×2 com placa I2C (PCF8574, 0x27) e o sensor de movimento (veja `imu.fs`).
O endereço do sensor é do próprio chip, por isso pode ser constante; o pino, não.

### 5.3 Aplicativo com `MAIN`, rodado por `RUN`

```forth
MODULE REPORT
NEEDS ADC
: REPORT-LINE  ( pino -- )  DUP . ." mV " ADC-MV@ . CR ;
: MAIN  ( -- )  ." report" CR  26 REPORT-LINE  27 REPORT-LINE ;
END-MODULE
```
Guardar sem ocupar memória: `INSTALL REPORT` e `UNINSTALL REPORT`. Rodar quando quiser: `RUN REPORT`
(carrega, roda o `MAIN`, devolve a memória; depois disso `MAIN` não existe mais: -13).

### 5.4 Overlay: rotina pesada e eventual, com o resultado guardado antes

Uso típico: calibrar, diagnosticar todos os sensores, gerar um relatório. A rotina fica na flash e só
ocupa memória enquanto roda.

```forth
\ 1) o modulo pesado, guardado fora do boot
MODULE GASCAL
NEEDS ADC
VARIABLE GASCAL-PIN
: GASCAL-MEASURE  ( -- media )  0  64 0 DO  GASCAL-PIN @ ADC@ +  5 MS  LOOP  64 / ;
END-MODULE
INSTALL GASCAL
UNINSTALL GASCAL

\ 2) no programa residente: a variavel do resultado existe ANTES do overlay
VARIABLE GAS-ZERO
: CALIBRATE  ( pino -- )
  S" OVERLAY GASCAL  GASCAL-PIN !  GASCAL-MEASURE GAS-ZERO !  END-OVERLAY" EVALUATE ;
```
Na placa: `26 CALIBRATE GAS-ZERO @ .` → `741`; depois, `GASCAL-MEASURE` não existe mais (-13) e a memória voltou.
Regras: o resultado vai para variável criada **antes** do `OVERLAY` (ou bloco/arquivo); dentro de uma
definição, `OVERLAY` só com `EVALUATE`; até 4 overlays um dentro do outro; `END-OVERLAY` nunca de dentro do próprio overlay (-282).

### 5.5 Laço de monitoramento que não trava a placa

```forth
: MONITOR  ( -- )
  BEGIN
    LDR-PERCENT .  GAS-ZERO @ .  CR
    1000 MS                       \ espera 1 s cedendo a vez (Wi-Fi, MQTT, console seguem)
  KEY? UNTIL ;                    \ qualquer tecla para (a tecla fica para o console; KEY DROP a consome)
```
Na placa: uma linha por segundo (`13 741`) até chegar uma tecla.

### 5.6 Protocolo em Forth sobre a extensão RMT: módulo `IR`

O módulo completo está em `modulos/ir.fs` no pacote (NEC, RC5, aprender, decodificar). Trecho:
```forth
: NEC-BIT  ( f -- )  560 IR+  IF -1690 ELSE -560 THEN IR+ ;
: NEC-BYTE  ( b -- )  8 0 DO DUP I RSHIFT 1 AND NEC-BIT LOOP DROP ;
```
Na placa: `5 12 IR-NEC-FRAME IR-NEC-DECODE . . .` → `-1 12 5`; com o LED no pino 25,
`38000 33 25 IR-TX  5 12 IR-NEC-SEND` leva 68 ms. O ultrassônico HC-SR04 segue o mesmo caminho
(pulso de disparo com `RMT-SEND`, eco medido com `RMT-READ`).

## 6. Extensão em C/C++ (só para o que é sensível)

### 6.1 O que existe

<!-- code-2 (014): o kit para compilar extensões (núcleo como biblioteca já compilada para cada placa + aia.h + compilar.py) é decisão da seção 11 do DEFINICOES e ainda não está no pacote. -->
- Pasta `extensoes/<NOME>/` com:
  - `extensao.json` (o cartão);
  - o fonte `.c`/`.cpp` (ou a biblioteca pronta `.a` do fabricante);
  - opcional: a parte em Forth (`.fs`), instalada como módulo.
- Compilar: `python -I compilar.py --placa c3 --extensao extensoes/<NOME>`
  (placas: `c3`, `esp32`, `nano`). A extensão `RMT` já entra sozinha; `--sem-rmt` a deixa fora.
- O nome vira recurso: `NEEDS NOME`, `S" NOME" HAS?`, `RESOURCES`.
- A extensão só inclui **`aia.h`**. Nada mais do núcleo é visível.

### 6.2 O cartão `extensao.json`

```json
{
  "name": "DEMO",
  "version": "1.0.0",
  "api": 1,
  "description": "Minimal example of a C/C++ extension.",
  "boards": { "c3": ["demo.cpp"], "esp32": ["demo.cpp"], "nano": ["demo.cpp"] },
  "libraries": [],
  "words": [ "TWICE ( n -- 2n )", "SUM-CELLS ( addr n -- sum )" ]
}
```
- `name`: maiúsculas, igual ao nome da pasta. `api`: a versão do `aia.h` usada.
- `boards`: as placas aceitas e os arquivos de cada uma (um `.cpp` por família de chip, se o hardware for diferente; a extensão `RMT` tem `rmt_esp32.cpp` e `rmt_rp2040.cpp`).
- `libraries`: pastas de bibliotecas Arduino, relativas à extensão (ex.: `["lib/LoRa"]`). Um `.a` entra direto em `boards`.

### 6.3 A API (`aia.h`, versão 1)

| Função | Para quê |
|---|---|
| `aia_args(t, in, out)` | **primeira linha de toda palavra**: confere in itens na pilha e espaço para out |
| `aia_pop(t)`, `aia_push(t, v)` | tirar e pôr na pilha (`aia_cell` = int32) |
| `aia_throw(codigo)` | erro, como `THROW` (não retorna) |
| `aia_addr(a, bytes)` | ponteiro C para a memória do Forth, conferido (-9 se fora) |
| `aia_fetch(a)`, `aia_store(a, v)` | `@` e `!` conferidos |
| `aia_text(a, n, dst, cap)` | texto `( a n )` do Forth para string C |
| `aia_pin(t)` | tira um pino da pilha e confere (-295) |
| `aia_pin_valid(p)` | o pino pode ser usado nesta placa? |
| `aia_pin_claim(p, tag)`, `aia_pin_release(p)` | marca o pino como da extensão (GPIO/PWM/ADC recusam com -296) |

### 6.4 Modelo completo (testado: `extensoes/DEMO/demo.cpp`)

```cpp
#include "aia.h"

static void p_twice(aia_task *t) {
    aia_args(t, 1, 1);
    aia_push(t, 2 * aia_pop(t));
}
static void p_sum_cells(aia_task *t) {
    aia_args(t, 2, 1);
    aia_cell n = aia_pop(t), a = aia_pop(t);
    if (n < 0 || n > 4096) aia_throw(-295);   /* confere os valores ANTES de usar */
    aia_addr(a, n * 4);                       /* o bloco inteiro esta na memoria? */
    aia_cell soma = 0;
    for (aia_cell i = 0; i < n; ++i) soma += aia_fetch(a + 4 * i);
    aia_push(t, soma);
}
static void p_demo_pin(aia_task *t) { aia_args(t, 1, 0); aia_pin_claim(aia_pin(t), 1); }
static void p_demo_free(aia_task *t) { aia_args(t, 1, 0); aia_pin_release(aia_pin(t)); }

static const aia_word words[] = {
    { "TWICE", p_twice }, { "SUM-CELLS", p_sum_cells }, { "DEMO-PIN", p_demo_pin }, { "DEMO-FREE", p_demo_free },
};
AIA_EXTENSION(DEMO) = { AIA_API_VERSION, "DEMO", words, sizeof words / sizeof words[0], 0 };
```
Na placa: `21 TWICE .` → `42`; `CREATE V 1 , 2 , 3 , 40 ,  V 4 SUM-CELLS .` → `46`; tamanho negativo → `-295`; pilha vazia → `-4`;
`25 DEMO-PIN` e depois `25 GPIO-OUTPUT` → `-296`; pino inexistente → `-295`.

### 6.5 Regras do C/C++

1. Toda palavra começa com `aia_args`, confere **todos** os valores e só então mexe no hardware.
2. Nada de texto para a pessoa: só códigos de erro. Nada de `Serial.print`.
3. Buffers **estáticos** (sem `malloc` dentro das palavras); tamanho máximo conferido (-298).
4. Palavra que espera (envio de um quadro) tem tempo máximo; espera longa é dividida e controlada pelo Forth (com `PAUSE`).
5. Interrupção: só guarda dados em variáveis `volatile`; quem entrega ao Forth é a palavra, com `noInterrupts()`/`interrupts()` em volta da leitura.
6. Um arquivo por família de chip, protegido por `#if defined(ARDUINO_ARCH_ESP32)` ou `#if defined(ARDUINO_ARCH_RP2040)`.
7. Se o recurso tiver **palavras padrão** (hoje: `RMT-*`), use exatamente os mesmos nomes e pilhas: o módulo Forth roda igual em todas as placas.
8. O protocolo (o que os pulsos ou bytes significam) vai num **módulo Forth** em cima da extensão, não no C.

## 7. Códigos de erro

| Código | Quando |
|---|---|
| -4 / -3 | pilha vazia / cheia |
| -9 | endereço fora da memória |
| -13 | palavra desconhecida |
| -295 | valor ou pino inválido |
| -296 | ocupado, desligado ou ainda não preparado |
| -297 | o hardware (ou a rede) falhou; ninguém respondeu |
| -298 | grande demais / não cabe |
| -310 | esta placa não tem este recurso |
| -311 | o módulo precisa de um recurso que a placa não tem (`NEEDS`) |
| -280 a -284 | uso errado do `OVERLAY` |

## 8. Como testar

1. **PC, sem placa:** o `aia-forth.exe` do pacote roda o Forth; palavras de hardware dão -310, o resto funciona.
2. **Placa, pelo editor (AIA-FORTH-CONSOLE):** abrir o `.fs` e **Salvar** (Ctrl+S): o módulo vai para a RAM da placa; testar cada palavra com `CATCH`.
3. Sempre testar: pilha vazia (-4), valor inválido (-295), recurso desligado (-296), sem o acessório (-297), e `.S` vazio no fim.
4. Só depois: `INSTALL NOME` e, se for rápido o bastante interpretado, nada mais; se precisar de velocidade, `COMPILE-NATIVE NOME`.

## 9. O que entregar (lista de conferência da IA)

- [ ] Módulo Forth `nome.fs`: cabeçalho de comentário (o que é, ligação, bloco 0), `MODULE`, `NEEDS`, palavras com comentário de pilha, `END-MODULE`.
- [ ] Nenhum pino fixo; `VARIABLE` + linha para o bloco 0.
- [ ] Erros com os códigos da seção 7.
- [ ] Laços longos com `MS` ou `PAUSE`.
- [ ] Se houver C/C++: pasta com `extensao.json`, fonte por família de chip, só `aia.h`, regras da 6.5.
- [ ] Linha para o `catalog.txt`: `NOME  descrição curta (precisa de ...)`.
- [ ] Como testar na placa, com os resultados esperados.
