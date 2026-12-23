# ILLUMINARE: um painel de luzes de 2011 no Home Assistant

[English](../en/illuminare.md) · Português

O painel que controla as luzes da sala é de 2011. Não tem rede: só obedece a um controle remoto infravermelho. Uma placa ESP32-C3 SuperMini com AIA-FORTH fica na frente dele, recebe ordens do Home Assistant pelo Wi-Fi e faz o papel do controle.

É o primeiro aplicativo real do AIA-FORTH. Homologado na protoboard em 08/11/2026 e, em 22/12/2026, na placa definitiva: soldada, na caixa, ligada numa fonte USB e sem computador.

## A ideia central: a mensagem já é o programa

```
 Home Assistant   →   broker MQTT   →   ESP32-C3 (AIA-FORTH)   →   painel
  botão "Cena 3"       "3 SCENE"         executa  3 SCENE           infravermelho
                                         responde "ok 3 SCENE"
```

O Home Assistant publica o texto `3 SCENE`. Para a placa, isso é uma linha de Forth: ela executa e responde. Não há tabela de mensagens para traduzir. Um comando novo é uma palavra nova.

O coração do programa:

```forth
: RUN-COMMAND
    -1 BOARD-LED!
    2DUP COMMAND-SIZE ! COMMAND-ADDR !
    ['] EVALUATE CATCH RESULT !
    CLEAR-STACK
    REPORT
    0 RED-LED!  0 BOARD-LED! ;
```

`EVALUATE` roda o texto recebido; `CATCH` pega qualquer erro. Comando errado vira resposta, não travamento.

## Comandos

| Palavra | O que faz no painel |
|---|---|
| `POWER` | apagado: liga na última cena; aceso: desliga |
| `1 SCENE` a `8 SCENE` | vai para a cena do número |
| `NEXT-SCENE` | avança uma cena |
| `SLEEP-TIMER` | avança o tempo de desligar |
| `n SEND-COMMAND` | envia o código `n` (0 a 63), para testar |

| Enviado | Resposta |
|---|---|
| `3 SCENE` | `ok 3 SCENE` |
| `9 SCENE` | `error -24 9 SCENE` (cena que não existe) |
| `POWR` | `error -13 POWR` (palavra desconhecida) |

Em automações, prefira as cenas: `3 SCENE` sempre dá a cena 3, e `POWER` alterna.

## Do código ao infravermelho

O painel entende o protocolo RC5, com portadora de 36 kHz. Cada quadro tem 14 bits, e cada bit são duas metades de 889 µs, uma acesa e uma apagada. O programa monta o quadro em palavras pequenas:

```forth
: ADD-BIT  IF 0 ADD-HALF -1 ADD-HALF ELSE -1 ADD-HALF 0 ADD-HALF THEN ;

: BUILD-FRAME
    0 FRAME-SIZE !
    14 0 DO  DUP 13 I - RSHIFT 1 AND ADD-BIT  LOOP
    DROP ;
```

A extensão [`RMT`](extensoes.md#exemplo-a-extensão-rmt) cuida do tempo exato dos pulsos. Cada comando vai 13 vezes, uma a cada 114 ms, e o programa espera 5 s entre um comando e outro, porque o painel precisa disso. O programa é todo interpretado: aqui a velocidade não faz diferença.

## O circuito

| Pino do C3 | Ligado a | Uso |
|---|---|---|
| GPIO 3 | 150 Ω → base de um 2N2222A | LED infravermelho, com 10 Ω 1 W no 5 V |
| GPIO 0 | LED vermelho, por 470 Ω | aceso durante o envio |
| GPIO 4 | LED amarelo, por 470 Ω | aceso: MQTT conectado; piscando: só o Wi-Fi |
| GPIO 1 | botão para o GND | toque: reinicia; 10 s: apaga o Wi-Fi gravado |
| GPIO 8 | LED da própria placa | aceso enquanto executa um comando |
| GPIO 2 | receptor infravermelho | para aprender códigos (pendente, abaixo) |

Um resistor de 10 kΩ liga a base do transistor ao GND, para o LED ficar apagado enquanto a placa liga. **Nunca digite `1 3 GPIO!`:** o LED infravermelho foi feito para pulsos e esquentaria.

## No Home Assistant

Exemplo para o `configuration.yaml`; repita o botão para cada cena:

```yaml
mqtt:
  button:
    - name: "Painel: liga/desliga"
      command_topic: "illuminare/command"
      payload_press: "POWER"
      retain: false
    - name: "Painel: cena 3"
      command_topic: "illuminare/command"
      payload_press: "3 SCENE"
      retain: false
  sensor:
    - name: "Painel: resposta"
      state_topic: "illuminare/result"
```

**Nunca use `retain: true` nos comandos.** O broker entregaria o comando de novo a cada reconexão, e a luz mudaria sozinha depois de uma falta de luz.

**Segurança:** quem publica no tópico de comando executa Forth na placa. Proteja o broker com senha e use só na rede local.

## Começar sozinho

Dois módulos ficam na lista de partida: o `ILLUMINARE` e um de partida, que só chama o laço principal:

```forth
MODULE START-ILLUMINARE
RUN-ILLUMINARE
END-MODULE
```

Depois de uma falta de luz, a placa volta, conecta e segue atendendo. Se o MQTT ficar 10 minutos sem conectar com o Wi-Fi bom, ela se reinicia.

## Testado e pendente

| | Situação |
|---|---|
| Home Assistant acendendo cenas e apagando, na placa definitiva | testado em 22/12/2026 |
| Wi-Fi, MQTT, LEDs e infravermelho na placa definitiva | testado em 22/12/2026 |
| Programa no PC, com as peças simuladas | testado: quadros, repetições, esperas, erros e botão |
| Receptor infravermelho | pendente: não captou sinal; o envio não depende dele |
| Botão reiniciando a placa definitiva | os apertos foram lidos; falta conferir o reinício |
| Aviso de que a placa saiu do ar | não existe: a placa só avisa quando conecta |

A placa não sabe se a luz acendeu, porque o painel não responde. `ok` quer dizer que o sinal foi enviado.
