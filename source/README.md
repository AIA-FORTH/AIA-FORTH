# Source code

Everything here is under the [MIT license](../LICENSE-MIT.txt). [Português abaixo](#código-fonte).

| Folder | What it has |
|---|---|
| [base](base) | the part of AIA-FORTH written in Forth |
| [modules](modules) | the module catalog: screen, sensors, infrared, radio between boards and the NOVA game |
| [examples/mosaico](examples/mosaico) | programs for the ESP-Mosaico, including [Pong](examples/mosaico/pong/pong.fs), written by the board's own AI |
| [benchmarks/mosaico-board-ai](benchmarks/mosaico-board-ai) | the programs the board's AI wrote in Lua and in AIA-FORTH: 8 queens, sorting and Collatz. [Times](../docs/en/mosaico-board-ai.md#to-make-the-program-fast) |
| [benchmarks/mosaico-queens](benchmarks/mosaico-queens) | 8 queens written by us, the same method in both languages. [Times](../docs/en/mosaico.md) |
| [benchmarks/esp32](benchmarks/esp32) | measurements on the ESP32: AIA-FORTH, C++ and MicroPython. [Times](../docs/en/benchmarks.md) |

Comments in the files are mostly in Portuguese. On the board, your programs are also stored as source text: `LIST-MODULE name` shows a module.

---

# Código-fonte

Tudo aqui está sob a [licença MIT](../LICENSE-MIT.txt).

| Pasta | O que tem |
|---|---|
| [base](base) | a parte do AIA-FORTH escrita em Forth |
| [modules](modules) | o catálogo de módulos: tela, sensores, infravermelho, rádio entre placas e o jogo NOVA |
| [examples/mosaico](examples/mosaico) | programas para o ESP-Mosaico, inclusive o [Pong](examples/mosaico/pong/pong.fs), escrito pela IA da própria placa |
| [benchmarks/mosaico-board-ai](benchmarks/mosaico-board-ai) | os programas que a IA da placa escreveu em Lua e em AIA-FORTH: 8 rainhas, ordenação e Collatz. [Tempos](../docs/pt-BR/mosaico-ia-da-placa.md#para-o-programa-ficar-rápido) |
| [benchmarks/mosaico-queens](benchmarks/mosaico-queens) | 8 rainhas escritas por nós, o mesmo método nas duas linguagens. [Tempos](../docs/pt-BR/mosaico.md) |
| [benchmarks/esp32](benchmarks/esp32) | medições no ESP32: AIA-FORTH, C++ e MicroPython. [Tempos](../docs/pt-BR/desempenho.md) |

Na placa, os seus programas também ficam guardados como texto fonte: `LIST-MODULE nome` mostra um módulo.
