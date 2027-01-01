# Exemplos reais

[English](../en/examples.md) · Português

Cada exemplo daqui pode ser pedido a uma IA: entregue a ela o arquivo para IA da sua placa ([Guia para IA](guia-para-ia.md#como-pôr-a-sua-ia-para-programar)) e descreva o que quer.

**O fonte destes programas:** [pasta dos fontes](../../source/pt-BR/README.md).

## NOVA: um jogo inteiro dentro do ESP32

Um jogo de nave em cinco partes: abertura, cinturão de asteroides, pouso, nave-mãe e fim com recorde.

- Roda inteiro dentro do ESP32. A imagem aparece numa janela do editor no computador (a "tela virtual"), sem display ligado na placa, e as setas do teclado controlam a nave.
- As cinco partes se revezam na memória com `CHAIN`: só uma fica carregada por vez. É assim que um programa grande cabe numa placa pequena.
- 278 das 280 palavras do jogo rodam em código de máquina gerado na própria placa, a 16 a 20 quadros por segundo.

## ILLUMINARE: um painel de 2011 comandado pelo Home Assistant

O painel de controle das luzes da sala é de 2011: não tem rede e só obedece a controle remoto infravermelho.

- Uma placa ESP32-C3 com AIA-FORTH fica na frente dele, fazendo o papel do controle remoto.
- O Home Assistant manda a ordem pelo Wi-Fi (MQTT), por exemplo "liga" ou "cena 3", e a placa envia o sinal infravermelho ao painel.
- O programa é todo em Forth, e a placa funciona sozinha, sem computador.
- Homologado na placa definitiva em 22/12/2026.

O circuito, o programa e a configuração do Home Assistant: [ILLUMINARE](illuminare.md).

## Catch: um jogo feito pela IA do Mosaico

A IA da própria placa recebeu o pedido em texto, escreveu o jogo em Forth, testou, corrigiu e salvou como aplicativo com ícone, em 70 segundos. O pedido e o programa, sem mudança: [Mosaico](mosaico.md#a-ia-da-placa-programa-em-forth).

## Um programa que se adapta à placa

O mesmo módulo roda em qualquer placa. Com `NEEDS`, ele só carrega onde o recurso existe; com `HAS?`, ele decide sozinho.

```forth
MODULE SOM
NEEDS MIC                  \ sem microfone: para aqui (-311)
: OUVIR  ( -- )  MIC-START 500 MIC-LEVEL . . CR MIC-STOP ;
END-MODULE
```

```forth
: SENTIR  ( -- )
  S" MIC" HAS? IF  MIC-START 500 MIC-LEVEL . . MIC-STOP
  ELSE  ." esta placa nao tem microfone" CR  THEN ;
```

## Sensor de movimento

O módulo `IMU` do catálogo lê o sensor LSM6DSOX pelo I2C. Na Arduino Nano RP2040 Connect ele já vem na placa; nas outras, vale com o sensor ligado no I2C.

```forth
IMU-START 500 MS IMU-SHOW
```

| Palavra | O que devolve |
|---|---|
| `IMU-ACCEL ( -- x y z )` | aceleração em mg (1000 = 1 g) |
| `IMU-GYRO ( -- x y z )` | giro em milésimos de grau por segundo |
| `IMU-TEMP ( -- c )` | temperatura em centésimos de grau |

## Infravermelho

O módulo `IR` do catálogo envia e aprende sinais de controle remoto (protocolos NEC e RC5), sobre a extensão `RMT`. Vale em toda placa que tem `RMT` (ESP32, ESP32-C3 e Arduino Nano RP2040 Connect). Precisa de um LED infravermelho (com transistor) num pino e, para aprender, um receptor (TSOP ou VS1838) noutro.

```forth
38000 33 25 IR-TX          \ portadora de 38 kHz no pino 25
5 12 IR-NEC-SEND           \ endereço 5, comando 12
```

| Palavra | O que faz |
|---|---|
| `IR-TX ( hz duty% pino -- )` | prepara o envio (38000 33 para NEC, 36000 33 para RC5) |
| `IR-NEC-SEND ( endereço comando -- )` | monta e manda um quadro NEC |
| `IR-RC5-FRAME ( endereço comando -- )` | monta um quadro RC5 |
| `IR-LEARN ( fim-us pino ms -- n )` | espera o sinal de um controle remoto por até ms |
| `IR-NEC-DECODE ( -- endereço comando -1 \| 0 )` | lê o quadro aprendido como NEC |
| `IR-SHOW` | mostra o quadro |

Os pinos vêm do bloco 0 do projeto, nunca do módulo.

