# Source code

English · [Português](pt-BR/README.md)

Everything here is under the [MIT license](../LICENSE-MIT.txt).

| Folder | What it has |
|---|---|
| [base](base) | the part of AIA-FORTH written in Forth |
| [modules](modules) | the module catalog: screen, sensors, infrared, radio between boards and the NOVA game |
| [examples/mosaico](examples/mosaico) | programs for the ESP-Mosaico, including [Pong](examples/mosaico/pong/pong.fs), written by the board's own AI |
| [benchmarks/mosaico-board-ai](benchmarks/mosaico-board-ai) | the programs the board's AI wrote in Lua and in AIA-FORTH: 8 queens, sorting and Collatz. [Times](../docs/en/mosaico-board-ai.md#to-make-the-program-fast) |
| [benchmarks/mosaico-queens](benchmarks/mosaico-queens) | [8 queens](benchmarks/mosaico-queens/queens.fs) written by us, the same method in both languages. [Times](../docs/en/mosaico.md) |
| [benchmarks/esp32](benchmarks/esp32) | measurements on the ESP32: AIA-FORTH, C++ and MicroPython. [Times](../docs/en/benchmarks.md) |

The same programs with names, texts and comments in Portuguese are in [pt-BR](pt-BR/README.md). Pong and the programs written by the board's AI are the same in both: they are exactly as the AI wrote them.

On the board, your programs are also stored as source text: `LIST-MODULE name` shows a module.
