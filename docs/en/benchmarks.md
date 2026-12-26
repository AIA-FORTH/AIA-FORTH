# Performance

English · [Português](../pt-BR/desempenho.md)

Faster than MicroPython in every test, including viper mode, without having to declare types. On the simple loop, better performance than C++; on the sum, the same result. C++ still wins on Fibonacci, primes and the table.

## Conditions

- Board: ESP32 (ESP32-D0WD-V3, 240 MHz).
- Measured on the board on November 12, 2026, with the firmware of that date; MicroPython 1.29.0.
- Each routine measured 5 times; the median counts.
- The same algorithms in all three languages.

## Results

| Routine (ms) | C++ | AIA-FORTH native | MicroPython viper |
|---|---:|---:|---:|
| Empty loop, 1 million | 21 | **8** | 88 |
| Sum of 1 million | 8 | **8** | 107 |
| Fibonacci of 22 (recursive) | 4 | **35** | 310 |
| Primes up to 20,000 | 866 | **4,005** | 8,611 |
| Table of 64 squares × 5,000 | 6 | **9** | 79 |


Times in milliseconds; lower is better.

## ESP-Mosaico: AIA-FORTH and Lua

8 queens, all 92 solutions, same method in both languages, calculation only. Measured on the Mosaico on December 23, 2026, with firmware v19.

| | Measurements | Median (ms) |
|---|---:|---:|
| **AIA-FORTH native** | 12 | **18.4** |
| AIA-FORTH interpreted | 9 | 181.7 |
| Lua | 12 | 306.5 |

In this calculation, native code is 16.7 times faster than Lua. Both programs, what the test does not measure and the memory of each one: [Mosaico](mosaico.md#performance-the-same-calculation-in-aia-forth-and-in-lua).

With programs written by the board's own AI, with no fixes from us, the gap was smaller on December 23: 74.8 ms native, 227.6 in Lua and 256.7 interpreted. With the AI's new instructions, on December 26, its native time dropped to [20.1 ms](mosaico-board-ai.md#to-make-the-program-fast). [Details](mosaico.md#the-same-programs-written-by-the-boards-ai).

## ESP32-C3

No table yet: the measurements with the new code generator, of December 23, 2026, have not been made on this board.

## Arduino Nano RP2040 Connect

Measured on the board (133 MHz) on December 1, 2026.

| Routine (ms) | Interpreted | Native |
|---|---:|---:|
| `DO 1+ LOOP` loop, 1 million | 1,571 | **567** |
| Fibonacci of 22 (recursive) | 389 | **159** |

## Repeat the test

The ESP32 programs (AIA-FORTH, C++ and MicroPython) and the results are in the package, in the `medicao\` folder. See [Getting started](getting-started.md). The Mosaico ones are on [its page](mosaico.md#performance-the-same-calculation-in-aia-forth-and-in-lua).
