# Performance

English · [Português](../pt-BR/desempenho.md)

Faster than MicroPython in every test, including viper mode, without having to declare types. On the simple loop, better performance than C++; on the sum, the same result. C++ still wins on Fibonacci, primes and the table.

## Conditions

- Board: ESP32 (ESP32-D0WD-V3, 240 MHz).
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

## Arduino Nano RP2040 Connect

Measured on the board (133 MHz) on 12/01/2026.

| Routine (ms) | Interpreted | Native |
|---|---:|---:|
| `DO 1+ LOOP` loop, 1 million | 1,571 | **567** |
| Fibonacci of 22 (recursive) | 389 | **159** |

## Repeat the test

The measurement programs (AIA-FORTH, C++ and MicroPython) and the results are in the package, in the `medicao\` folder. See [Getting started](getting-started.md).
