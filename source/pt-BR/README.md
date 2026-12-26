# Código-fonte

[English](../README.md) · Português

Tudo aqui está sob a [licença MIT](../../LICENSE-MIT.txt).

| Pasta | O que tem |
|---|---|
| [base](base) | a parte do AIA-FORTH escrita em Forth |
| [modules](modules) | o catálogo de módulos: tela, sensores, infravermelho, rádio entre placas e o jogo NOVA |
| [examples/mosaico](examples/mosaico) | programas para o ESP-Mosaico, inclusive o [Pong](examples/mosaico/pong/pong.fs), escrito pela IA da própria placa |
| [benchmarks/mosaico-board-ai](benchmarks/mosaico-board-ai) | os programas que a IA da placa escreveu em Lua e em AIA-FORTH: 8 rainhas, ordenação e Collatz. [Tempos](../../docs/pt-BR/mosaico-ia-da-placa.md#para-o-programa-ficar-rápido) |
| [benchmarks/mosaico-queens](benchmarks/mosaico-queens) | 8 rainhas escritas por nós, o mesmo método nas duas linguagens. [Tempos](../../docs/pt-BR/mosaico.md) |
| [benchmarks/esp32](benchmarks/esp32) | medições no ESP32: AIA-FORTH, C++ e MicroPython. [Tempos](../../docs/pt-BR/desempenho.md) |

Na placa, os seus programas também ficam guardados como texto fonte: `LIST-MODULE nome` mostra um módulo.

Os mesmos programas com nomes, textos e comentários em inglês estão na [pasta em inglês](../README.md). O Pong e os programas escritos pela IA da placa são iguais nas duas: estão como a IA escreveu.
