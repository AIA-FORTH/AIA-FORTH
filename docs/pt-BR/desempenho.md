# Desempenho

[English](../en/benchmarks.md) · Português

Mais rápido que o MicroPython em todos os testes, inclusive no modo viper, sem precisar declarar tipos. No laço simples, melhor performance que o C++; na soma, mesmo resultado que ele. O C++ ainda ganha em Fibonacci, primos e tabela.

## Condições

- Placa: ESP32 (ESP32-D0WD-V3, 240 MHz).
- Cada rotina medida 5 vezes; vale a mediana.
- Os mesmos algoritmos nas três linguagens.

## Resultados

| Rotina (ms) | C++ | AIA-FORTH nativo | MicroPython viper |
|---|---:|---:|---:|
| Laço vazio, 1 milhão | 21 | **8** | 88 |
| Soma de 1 milhão | 8 | **8** | 107 |
| Fibonacci de 22 (recursivo) | 4 | **35** | 310 |
| Primos até 20.000 | 866 | **4.005** | 8.611 |
| Tabela de 64 quadrados × 5.000 | 6 | **9** | 79 |


Tempos em milissegundos; menor é melhor.

## Arduino Nano RP2040 Connect

Medido na placa (133 MHz) em 01/12/2026.

| Rotina (ms) | Interpretado | Nativo |
|---|---:|---:|
| Laço `DO 1+ LOOP`, 1 milhão | 1.571 | **567** |
| Fibonacci de 22 (recursivo) | 389 | **159** |

## Repita o teste

Os programas de medição (AIA-FORTH, C++ e MicroPython) e os resultados estão no pacote, na pasta `medicao\`. Veja [Comece aqui](comece.md).
