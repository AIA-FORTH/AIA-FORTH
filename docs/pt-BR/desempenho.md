# Desempenho

[English](../en/benchmarks.md) · Português

Mais rápido que o MicroPython em todos os testes, inclusive no modo viper, sem precisar declarar tipos. No laço simples, melhor performance que o C++; na soma, mesmo resultado que ele. O C++ ainda ganha em Fibonacci, primos e tabela.

## Condições

- Placa: ESP32 (ESP32-D0WD-V3, 240 MHz).
- Medido na placa em 12/11/2026, com o firmware dessa data; MicroPython 1.29.0.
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

## ESP-Mosaico: AIA-FORTH e Lua

8 rainhas, as 92 soluções, mesmo método nas duas linguagens, só o cálculo. Medido no Mosaico em 23/12/2026, com o firmware v19.

| | Medidas | Mediana (ms) |
|---|---:|---:|
| **AIA-FORTH nativo** | 12 | **18,4** |
| AIA-FORTH interpretado | 9 | 181,7 |
| Lua | 12 | 306,5 |

Neste cálculo, o nativo é 16,7 vezes mais rápido que o Lua. Os dois programas, o que o teste não mede e a memória de cada um: [Mosaico](mosaico.md#desempenho-o-mesmo-cálculo-em-aia-forth-e-em-lua).

Com programas escritos pela IA da própria placa, sem nenhuma correção nossa, a diferença era menor em 23/12: 74,8 ms no nativo, 227,6 no Lua e 256,7 no interpretado. Com as instruções novas da IA, em 26/12, o nativo dela caiu para [20,1 ms](mosaico-ia-da-placa.md#para-o-programa-ficar-rápido). [Detalhes](mosaico.md#os-mesmos-programas-escritos-pela-ia-da-placa).

## ESP32-C3

Ainda sem tabela: as medidas com o gerador de código novo, de 23/12/2026, não foram feitas nessa placa.

## Arduino Nano RP2040 Connect

Medido na placa (133 MHz) em 01/12/2026.

| Rotina (ms) | Interpretado | Nativo |
|---|---:|---:|
| Laço `DO 1+ LOOP`, 1 milhão | 1.571 | **567** |
| Fibonacci de 22 (recursivo) | 389 | **159** |

## Repita o teste

Os programas do ESP32 (AIA-FORTH, C++ e MicroPython) e os resultados estão no pacote, na pasta `medicao\`. Veja [Comece aqui](comece.md). Os do Mosaico estão na [página dele](mosaico.md#desempenho-o-mesmo-cálculo-em-aia-forth-e-em-lua).
