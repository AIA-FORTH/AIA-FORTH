# Placas

[English](../en/boards.md) · Português

## Escolha a sua placa

Toque no nome da placa: a página dela traz o download, a instalação, o Wi-Fi, os pinos, os limites e os exemplos.

| Placa | Situação | Baixar | Boa para |
|---|---|---|---|
| <a id="esp-mosaico-esp32-s31"></a>**[ESP-Mosaico (ESP32-S31)](placas/esp-mosaico.md)** | **pronta para baixar** | [português](https://github.com/AIA-FORTH/AIA-FORTH/releases/download/v22/AIA-FORTH-Mosaico-v22-pt.zip) · [inglês](https://github.com/AIA-FORTH/AIA-FORTH/releases/download/v22/AIA-FORTH-Mosaico-v22-en.zip) | tela de toque, aplicativos com ícone e IA na própria placa |
| <a id="esp32"></a>**[ESP32](placas/esp32.md)** | **em testes** | — | programas grandes, jogos com tela no computador, Wi-Fi |
| <a id="esp32-c3-supermini"></a>**[ESP32-C3 SuperMini](placas/esp32-c3.md)** | **em testes** | — | pequena e barata, para automação da casa |
| <a id="arduino-nano-rp2040-connect"></a>**[Arduino Nano RP2040 Connect](placas/nano-rp2040.md)** | **em testes** | — | sensor de movimento e microfone na placa |
| <a id="esp32-s3"></a>ESP32-S3 | prevista | — |  |

**Pronta para baixar:** pacote publicado e testado na placa. **Em testes:** o AIA-FORTH já roda na placa, mas o pacote ainda não foi publicado. **Prevista:** ainda não começou.

## O que cada placa tem

| | ESP32 | ESP32-C3 SuperMini | Arduino Nano RP2040 Connect | ESP-Mosaico (ESP32-S31) | ESP32-S3 |
|---|:---:|:---:|:---:|:---:|:---:|
| **Situação** | em testes | em testes | em testes | **pronta para baixar** | prevista |
| Arquitetura | Xtensa | RISC-V | ARM Cortex-M0+ | RISC-V | Xtensa |
| Forth completo: base, módulos, blocos, `INSTALL`, `RELOAD`, `UNINSTALL` | ✔ | ✔ | ✔ | ✔ | |
| `COMPILE-NATIVE`: código de máquina gerado na própria placa | ✔ | ✔ | ✔ | ✔ | |
| Overlay, `RUN` e `CHAIN` | ✔ | ✔ | ✔ | só `RUN` conferido | |
| Catálogo de módulos pela rede | ✔ | ✔ | | | |
| Wi-Fi e MQTT | ✔ | ✔ | ✔ | | |
| Console Forth pela rede | ✔ | ✔ | | | |
| GPIO, ADC e PWM | ✔ | ✔ | ✔ | ✔ (nos encaixes) | |
| I2C | ✔ | ✔ | ✔ | | |
| Pulsos com tempo exato: infravermelho, ultrassom (extensão `RMT`) | ✔ | ✔ | ✔ | ✔ (envio) | |
| LEDs coloridos e teclas de toque (`RGB`, `TOUCH`) | | | | ✔ | |
| Rádio entre placas (`PEERS`) | ✔ | ✔ | | ✔ | |
| Bluetooth (BLE) | ✔ | ✔ | | | |
| Sensor de movimento e microfone na placa | | | ✔ | | |
| Tela de toque, aplicativos com ícone e IA da própria placa que programa em Forth | | | | ✔ | |
| Aplicação real | jogos com tela virtual (NOVA) | ILLUMINARE (Home Assistant → MQTT → placa → infravermelho) | | o Mosaico liga e desliga LEDs de uma ESP32 por botões na tela (`PEERS`) | |

## Um AIA-FORTH para todas as placas

O AIA-FORTH tem um núcleo só, comum a todas as placas. O que é de uma placa (pinos, rádio, sensores) fica numa parte própria dela.

- **Uma correção vale para todas as placas.** O que é consertado uma vez chega ao ESP32, ao ESP32-C3, à Nano RP2040 Connect e ao Forth do PC.
- **O mesmo programa roda em qualquer placa.** Mesmas palavras, mesma base, mesmas mensagens.
- **Cada placa tem o seu pacote.** O instalador reconhece a placa ligada antes de gravar. A linguagem é a mesma em todas.

### Toda palavra existe em toda placa

Se a placa não tem o recurso, a palavra existe assim mesmo e só dá erro (-310) quando é usada. O programa carrega e o resto roda. Um programa feito para a Nano roda no ESP32-C3 e só para na linha que usa o microfone.

| Palavra | O que faz |
|---|---|
| `RESOURCES` | mostra os recursos desta placa |
| `S" MIC" HAS?` | deixa verdadeiro ou falso na pilha, para o programa decidir |
| `NEEDS MIC` | no começo de um módulo ou bloco: sem o recurso, para ali (-311) e nada do módulo fica carregado; para acessórios (como um sensor no I2C), confere também se ele responde |

Recursos de cada placa:

| Placa | `RESOURCES` |
|---|---|
| ESP32 | `GPIO ADC PWM WIFI NET MQTT BLE I2C RMT` |
| ESP32-C3 SuperMini | `GPIO ADC PWM WIFI NET MQTT BLE I2C RMT` |
| Arduino Nano RP2040 Connect | `GPIO ADC PWM WIFI MQTT I2C MIC RMT` |
| ESP-Mosaico (ESP32-S31) | `MOSAICO SCREEN GPIO ADC PWM` e as extensões `PEER RGB RMT TOUCH` |
