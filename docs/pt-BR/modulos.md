# Módulos

[English](../en/modules.md) · Português

No AIA-FORTH, quase tudo se faz em **módulos**: um sensor, um acessório, um aplicativo, um jogo. Um módulo é um texto em Forth entre `MODULE NOME` e `END-MODULE`. Você o escreve no editor do PC, manda para a placa, testa e guarda. A placa compila o módulo em código de máquina ali mesmo, sem regravar o firmware.

## Dois caminhos: com a sua IA ou sozinho

### Com a sua IA (o jeito mais rápido)

Você não precisa conhecer Forth para ter um módulo funcionando hoje. A IA escreve e você testa na placa.

1. Entregue à IA o arquivo para IA da sua placa ([Guia para IA](guia-para-ia.md#como-pôr-a-sua-ia-para-programar)). Recomendado: uma IA com acesso ao seu computador, que testa o módulo no `aia-forth.exe` antes de entregar.
2. Diga o que quer, com o que está ligado e onde:
   > "Tenho um sensor de gás MQ-2 no pino 34 de um ESP32. Quero um módulo que leia o nível a cada 5 segundos e publique no MQTT, no tópico casa/gas, quando passar de 2000."
3. Abra o módulo no editor e clique em **Salvar** (Ctrl+S). O editor grava o arquivo no PC e manda o módulo para a memória da placa.
4. Teste as palavras que a IA criou, digitando no terminal do editor. Se der erro, mande para a IA o número do erro e a linha que o editor marcou em vermelho. Ela corrige, e você salva de novo.
5. Quando estiver bom, clique em **INSTALL**, ou em **COMPILE-NATIVE** se precisar de velocidade. Pronto: o módulo volta sozinho toda vez que a placa ligar.

Mesmo quem sabe Forth ganha tempo assim: a IA faz o rascunho e você revisa. Peça também explicações ("o que faz a linha 4?"). É um bom jeito de aprender Forth.

### Sozinho

- **Já conhece Forth?** Leia o [Glossário](glossario.md) a partir da seção 11 e a tabela "Cuidados para quem vem de outros Forths" do [Guia para IA](guia-para-ia.md#3-comandos-adicionais-do-aia-forth-além-do-ans). O resto é Forth padrão (ANS).
- **Curioso, começando agora?** Faça o primeiro módulo abaixo. Depois, digite os exemplos das seções 1 a 8 do [Glossário](glossario.md), no PC (sem placa) ou na placa.

## O primeiro módulo: piscar o LED

```forth
\ BLINK: pisca um LED.  Bloco 0 do projeto:  2 LED-PIN !
MODULE BLINK
NEEDS GPIO
VARIABLE LED-PIN
: LED-ON   ( -- )  -1 LED-PIN @ GPIO! ;
: LED-OFF  ( -- )   0 LED-PIN @ GPIO! ;
: BLINK  ( n -- )                 \ pisca n vezes
  LED-PIN @ GPIO-OUTPUT
  0 ?DO  LED-ON 200 MS  LED-OFF 200 MS  LOOP ;
END-MODULE
```

1. No editor, clique em **Novo módulo**, dê o nome `BLINK`, cole o texto e clique em **Salvar** (Ctrl+S).
2. Diga qual é o pino do LED:
   - ESP32 DevKit: `2 LED-PIN !`
   - ESP32-C3 SuperMini: `8 LED-PIN !` (nesta placa o LED acende com 0: `LED-ON` apaga, mas o `BLINK` pisca igual)
   - Arduino Nano RP2040 Connect: `6 LED-PIN !`
3. Digite `5 BLINK`. O LED pisca 5 vezes.
4. Gostou? Clique em **INSTALL**. Na próxima vez que a placa ligar, `BLINK` já estará lá.
5. Para o pino também voltar sozinho, ponha `2 LED-PIN !` (com o número da sua placa) no bloco 0. Veja abaixo.

Note três hábitos que valem para todo módulo:
- **Palavras em inglês e em maiúsculas,** com o assunto na frente (`LED-ON`, `LED-OFF`).
- **`NEEDS` na segunda linha:** numa placa sem o recurso, a carga para ali e nada fica pela metade.
- **O pino numa `VARIABLE`,** nunca fixo no módulo.

## O ciclo de um módulo

| Passo | Como | O que acontece |
|---|---|---|
| Escrever | no editor, arquivo `nome.fs` (o nome do módulo em minúsculas) | — |
| Mandar | botão **Salvar** (Ctrl+S) | grava o arquivo no PC e manda o módulo para a memória da placa (RAM); na placa, nada é gravado na flash |
| Testar | digite as palavras no terminal; **▶ Rodar** (Ctrl+Enter) manda só a linha ou a definição onde está o cursor; `CATCH` mostra o código de um erro | `' LUX-START CATCH .` → `-297` (sensor desligado) |
| Corrigir | edite e salve de novo | a versão nova troca a anterior; com erro, a linha fica vermelha e a anterior continua valendo |
| Guardar | **INSTALL** | grava o texto testado na flash e põe o módulo no boot |
| Acelerar | **COMPILE-NATIVE** | grava texto + código de máquina; no boot, já volta nativo |
| Ver | `MODULES`, `LIST-MODULE nome`, `SEE palavra` | o que está carregado, instalado, guardado e nativo |
| Tirar do boot | `UNINSTALL nome` | sai do boot; o texto e o nativo continuam guardados |
| Apagar | `DELETE-MODULE nome` | apaga o módulo guardado |

Só o que está entre `MODULE` e `END-MODULE` vai para a placa no **Salvar**. O resto do arquivo é rascunho (aparece apagado); para rodar uma linha dele, use **▶ Rodar**.

## Pinos e calibração no bloco 0

O **bloco 0** é o arquivo de parâmetros da placa, como um `.INI`. No boot, a placa carrega primeiro a base, depois os módulos instalados e, **por último, o bloco 0**. Por isso:

- o módulo declara a variável: `VARIABLE LDR-PIN`;
- o bloco 0 grava o número: `26 LDR-PIN !  30 LDR-DARK !`.

Assim o mesmo módulo serve em qualquer placa e em qualquer montagem: só o bloco 0 muda. O bloco 0 só é gravado depois de testado. Se tiver erro, a placa recusa e o antigo continua. Detalhes no [Glossário](glossario.md#12-blocos-os-parâmetros-da-placa).

## O mesmo módulo em qualquer placa

| Palavra | Uso |
|---|---|
| `NEEDS RECURSO` | segunda linha do módulo: sem o recurso, para com -311 |
| `S" RECURSO" HAS?` | decide na hora: `IF ... ELSE ... THEN` |
| `RESOURCES` | mostra o que esta placa tem |

Palavra de um recurso que a placa não tem existe assim mesmo e dá -310 quando usada. Os recursos de cada placa estão em [Placas](placas.md).

## Overlay: memória só enquanto usa

Rotina grande e de uso eventual (calibrar, diagnosticar todos os sensores, gerar um relatório) não precisa ocupar memória o tempo todo. Ela fica guardada na flash e só entra quando é usada.

```forth
\ 1) guardar o módulo fora do boot
MODULE GASCAL
NEEDS ADC
VARIABLE GASCAL-PIN
: GASCAL-MEASURE  ( -- media )  0  64 0 DO  GASCAL-PIN @ ADC@ +  5 MS  LOOP  64 / ;
END-MODULE
INSTALL GASCAL
UNINSTALL GASCAL

\ 2) no programa: a variável do resultado existe ANTES do overlay
VARIABLE GAS-ZERO
: CALIBRATE  ( pino -- )
  S" OVERLAY GASCAL  GASCAL-PIN !  GASCAL-MEASURE GAS-ZERO !  END-OVERLAY" EVALUATE ;
```

`26 CALIBRATE GAS-ZERO @ .` → `741`. Depois, `GASCAL-MEASURE` não existe mais e a memória voltou inteira.

Regras:
- o resultado vai para uma variável criada **antes** do `OVERLAY` (ou para um bloco ou arquivo);
- dentro de uma definição, `OVERLAY` só com `EVALUATE`;
- até 4 overlays, um dentro do outro;
- `END-OVERLAY` nunca de dentro do próprio overlay (-282).

O preço é o tempo de carregar o módulo da flash a cada vez: de 0,05 a 0,15 s no ESP32. Se o módulo foi guardado com `COMPILE-NATIVE`, ele já entra nativo.

## Aplicativos: `RUN` e `CHAIN`

Um módulo com a palavra `MAIN` é um **aplicativo**.

- `RUN nome` é uma **chamada**: carrega o módulo, roda o `MAIN` e devolve a memória. Quem chamou continua.
- `CHAIN nome` é uma **troca**: o módulo que está rodando sai da memória e o próximo entra no lugar. Serve para dividir um programa grande em partes, como as fases de um jogo, e ocupa sempre a memória de um módulo só.
- A pilha de dados passa de um módulo para o outro: é assim que o placar, as vidas e o nível viajam. Variáveis criadas antes do primeiro `RUN` também continuam valendo.
- Os dois funcionam no prompt e dentro de definições, também em código nativo.

```forth
MODULE FASE1
: MAIN  ( placar -- placar )  10 +  ." fase 1 vencida "  CHAIN FASE2 ;
END-MODULE

MODULE FASE2
: MAIN  20 +  ." fase 2 "  RUN BONUS  ." de volta "  CHAIN FIM ;
END-MODULE

MODULE FIM
: MAIN  ." fim, placar " . ;
END-MODULE

0 RUN FASE1        \ fase 1, fase 2 (que chama o BONUS e volta), fim
```

Cada módulo é guardado como sempre: `COMPILE-NATIVE nome` e depois `UNINSTALL nome`.

Medido no ESP32:

| | FASE1 | FASE2 |
|---|---:|---:|
| Texto | 272 bytes | 317 bytes |
| Código nativo | 1.691 bytes | 2.223 bytes |
| Memória do Forth enquanto carregado | 336 bytes | 632 bytes |
| Carga | cerca de 100 ms | cerca de 100 ms |
| Execução interpretada | 2.041 ms | 1.871 ms |
| Execução nativa | 10 ms | 218 ms |

Foram 400 cargas e descargas seguidas, sempre nativas e sem perder memória.

## O catálogo pela rede (ESP32 e ESP32-C3)

O catálogo é uma pasta servida por HTTP na sua rede, com:
- `catalog.txt`: em cada linha, o nome do módulo e uma descrição curta (linhas com `\` ou `#` são comentário);
- um `nome.fs` para cada módulo.

A pasta `modulos` do pacote já está nesse formato. Para servir do seu PC, rode, dentro dela:

```
python -m http.server 8377
```

Na placa, com o Wi-Fi ligado (veja [Ligar a placa no Wi-Fi](wifi.md)):

```forth
S" http://endereco-do-seu-pc:8377" CATALOG-SERVER
APPS
```

| Palavra | O que faz |
|---|---|
| `CATALOG-SERVER ( a n -- )` | grava o endereço do catálogo |
| `CATALOG` | mostra a lista do servidor e o que já está na placa |
| `DOWNLOAD nome` | busca `nome.fs`, carrega, compila e guarda |
| `APPS` | menu: escolha pelo número; ele busca se precisar, roda e volta ao menu |

Use o catálogo só na sua rede local: ele é HTTP simples.

A Nano RP2040 Connect não baixa pela rede (`DOWNLOAD` dá **-304**), e o ESP-Mosaico também não tem o catálogo. Nas duas, escolha os módulos no instalador ou mande pelo [editor](editor.md).

## Escrever um módulo para o catálogo

```forth
MODULE PRIMES
: COUNT-PRIMES  ( n -- k )  ... ;
: MAIN  ( -- )  ... ;      \ a palavra que o RUN e o APPS chamam
END-MODULE
```

- Arquivo `primes.fs`, em minúsculas.
- Uma linha no `catalog.txt`: `PRIMES  conta os números primos`. Se o módulo precisar de um recurso ou acessório, escreva na descrição: `(precisa de I2C e de um BH1750)`.
- Siga a lista de entrega do [Guia para IA](guia-para-ia.md#9-o-que-entregar-lista-de-conferência-da-ia). Ela vale para gente também.

## Quando o nativo guardado não confere

Firmware novo, texto mudado ou arquivo estragado: a placa avisa e roda o módulo interpretado, com o mesmo resultado. Para refazer o nativo, use `COMPILE-NATIVE nome` com o módulo carregado. Se for do catálogo, `DOWNLOAD nome` de novo.

## Placas que conversam: PEERS e PEERS-CALL

Uma placa roda palavras em outra pelo rádio, sem roteador: a ESP32 ou a S3 é o "cérebro", e as placas menores medem e agem. Os dois módulos são Forth: você lê, muda e carrega de novo em segundos, sem recompilar o firmware.

Funciona no ESP32, no ESP32-C3 e no [ESP-Mosaico](placas/esp-mosaico.md#exemplos) (rádio ESP-NOW). A Arduino Nano RP2040 Connect não tem esse rádio.

- `PEERS` (3.020 bytes): **atende**. Vai em toda placa do grupo.
- `PEERS-CALL` (4.016 bytes): **chama** (`REMOTE`). Vai na placa que comanda, junto com o `PEERS`.

### Atenção à memória: veja quanto sobra antes de escolher a placa

**Quem monta o projeto precisa conhecer o limite de memória da placa.** Os módulos ocupam a memória do Forth, e o que sobra é o espaço para o seu programa. Medido nas placas, com `UNUSED .`:

| Placa | Livre sem módulos | Com `PEERS` (atende) | Com `PEERS` + `PEERS-CALL` (chama) | Quando |
|---|---|---|---|---|
| ESP32 | 30.416 bytes | **27.396 bytes** | **23.356 bytes** | 09/12/2026, antes da versão 1.1 |
| ESP32-C3 | 31.260 bytes | cerca de 28.200 bytes (calculado) | **24.200 bytes** | 29/12/2026 |

- **O ESP32-C3 também chama.** Com os dois módulos, sobram cerca de 24 KB para o seu programa, quase o mesmo que na ESP32.
- Em outra placa, faça a conta na hora: `UNUSED .` antes, carregue o módulo, `UNUSED .` depois.
- O `PEERS` fica carregado enquanto atende (o rádio é atendido o tempo todo), por isso não serve como overlay. Com o `PEERS` ligado dentro de um overlay, o `END-OVERLAY` recusa com -314: chame `PEERS-OFF` antes.

### Exemplo

Na placa que atende (`sensor`):

```forth
S" senha-do-grupo-1" PEER-KEY
S" sensor" PEER-NAME
VARIABLE LEITURA 0 LEITURA ! : MEDE 1 LEITURA +! LEITURA @ 100 * ;
0 PEERS-ON
```

Na placa que chama, com `PEERS` e `PEERS-CALL` carregados, a mesma senha e `0 PEERS-ON`:

```forth
REMOTE sensor MEDE .
100  ok
```

Cada chamada leva cerca de 22 ms (ESP32 chamando a C3). Em 29/12/2026, com a C3 chamando a ESP32, 20 chamadas seguidas levaram de 0,5 a 0,7 s. As palavras estão no [Glossário](glossario.md#placas-que-conversam-peers-e-peers-call).

## Quando precisa de C ou C++

Quase nunca. Sensores, acessórios e protocolos ficam em Forth. C/C++ só para o que depende de microssegundos ou de hardware especial. Veja [Extensões em C/C++](extensoes.md).
