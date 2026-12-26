# Extensões em C/C++

[English](../en/extensions.md) · Português

O AIA-FORTH é escrito para que quase tudo se faça em Forth, em módulos. Quando o hardware exige microssegundos, um periférico especial ou uma biblioteca pronta do fabricante, a parte sensível entra como **extensão em C ou C++**, compilada no firmware. Por fora, ela vira palavras Forth comuns, iguais às outras.

## Como funciona

- Cada extensão é uma pasta com um cartão (`extensao.json`), o fonte em C/C++ (um arquivo por família de chip, se o hardware for diferente) e, se quiser, a parte em Forth.
- A extensão só enxerga o cabeçalho público **`aia.h`** (API 1): tirar e pôr na pilha, conferir argumentos, gerar erro como `THROW`, acessar a memória do Forth com conferência e reservar pinos.
- O nome da extensão vira recurso da placa: `NEEDS NOME`, `S" NOME" HAS?` e `RESOURCES`.
- Placa sem a extensão: as palavras existem assim mesmo e dão -310 quando usadas.

## A regra

- **Sensores e acessórios são módulos em Forth.** C/C++ só no que depende de microssegundos ou de hardware especial.
- **O protocolo fica em Forth.** A extensão entrega os pulsos ou os bytes; o que eles significam vai num módulo em cima dela.
- **Pinos numa `VARIABLE` do módulo,** gravada pelo bloco 0 do projeto, nunca fixos.

## Exemplo: a extensão `RMT`

A extensão `RMT` gera e lê pulsos com tempo exato, com portadora opcional para LED infravermelho. Ela vem no firmware do ESP32, do ESP32-C3 e da Arduino Nano RP2040 Connect, com as mesmas palavras em todas:

| Palavra | O que faz |
|---|---|
| `RMT-TX-SETUP ( hz duty% pino -- )` | prepara o envio; hz = 0 sem portadora (duty% de 1 a 99 mesmo assim: `0 50 pino`) |
| `RMT-SEND ( a n -- )` | manda n células: +µs nível alto, -µs nível baixo |
| `RMT-TX-OFF` | desliga o envio |
| `RMT-RX-SETUP ( fim-us pino -- )` | prepara a recepção |
| `RMT-LISTEN` | começa a ouvir um quadro |
| `RMT-READ ( a cap -- n flag )` | flag -1: chegou um quadro de n células |
| `RMT-RX-OFF` | desliga a recepção |

No ESP-Mosaico, o envio foi testado com o LED infravermelho da placa de interação; a recepção não.

Em cima dela, o módulo `IR`, em Forth, fala os protocolos de controle remoto. Veja [Exemplos](exemplos.md#infravermelho).

## As extensões `RGB` e `TOUCH` (ESP-Mosaico)

| Palavra | O que faz |
|---|---|
| `RGB-SETUP ( n pino -- )` | prepara uma fita de n LEDs coloridos (1 a 64), apagados |
| `RGB! ( r g b i -- )` | escolhe a cor do LED i, de 0 a 255 cada |
| `RGB-SHOW` | manda as cores para os LEDs |
| `RGB-OFF` | desliga |
| `TOUCH@ ( pino -- flag )` | -1 enquanto o dedo está na tecla; a primeira chamada prepara a tecla e dá 0 |
| `TOUCH-OFF` | solta as teclas |

Exemplo completo: [placa de interação](mosaico.md#placa-de-interação).

## Como escrever uma extensão

O passo a passo, a API completa do `aia.h`, o modelo de extensão e as regras do C/C++ estão no [Guia para IA](guia-para-ia.md#6-extensão-em-cc-só-para-o-que-é-sensível), seção 6.
