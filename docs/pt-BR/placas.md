# Placas

[English](../en/boards.md) · Português

## Escolha a sua placa

Toque no nome da placa: a página dela traz o download, a instalação, o Wi-Fi, os pinos, os limites e os exemplos.

**Um instalador para as quatro placas:** [baixar o instalador do Windows](https://github.com/AIA-FORTH/AIA-FORTH/releases/download/v1.1/AIA-FORTH-1.1-Windows.zip). Ele pergunta a língua (português ou inglês), depois a placa, e daí em diante só o que vale para ela.

| Placa | Situação | Como instalar | Boa para |
|---|---|---|---|
| <a id="esp-mosaico-esp32-s31"></a>**[ESP-Mosaico (ESP32-S31)](placas/esp-mosaico.md)** | **pronta para baixar** (v22) | [pelo Windows](placas/esp-mosaico.md#instalar) | tela de toque, aplicativos com ícone e IA na própria placa |
| <a id="esp32"></a>**[ESP32](placas/esp32.md)** | **pronta para baixar** (1.1) | [pelo Windows](placas/esp32.md#pelo-windows) ou [pelo navegador](placas/esp32.md#pelo-navegador) | programas grandes, jogos com tela no computador, Wi-Fi |
| <a id="esp32-c3-supermini"></a>**[ESP32-C3 SuperMini](placas/esp32-c3.md)** | **pronta para baixar** (1.1) | [pelo Windows](placas/esp32-c3.md#pelo-windows) ou [pelo navegador](placas/esp32-c3.md#pelo-navegador) | pequena e barata, para automação da casa |
| <a id="arduino-nano-rp2040-connect"></a>**[Arduino Nano RP2040 Connect](placas/nano-rp2040.md)** | **pronta para baixar** (1.1) | [pelo Windows](placas/nano-rp2040.md#instalar) | sensor de movimento e microfone na placa |
| <a id="esp32-s3"></a>ESP32-S3 | prevista | — |  |

**Pronta para baixar:** o pacote está publicado. O que ainda não foi testado está escrito na página de cada placa. **Prevista:** ainda não começou.

## O que cada placa tem

| | ESP32 | ESP32-C3 SuperMini | Arduino Nano RP2040 Connect | ESP-Mosaico (ESP32-S31) | ESP32-S3 |
|---|:---:|:---:|:---:|:---:|:---:|
| **Situação** | **pronta para baixar** | **pronta para baixar** | **pronta para baixar** | **pronta para baixar** | prevista |
| Versão do AIA-FORTH | 1.1 | 1.1 | 1.1 | v22 | |
| Instalar pelo Windows, com cópia de segurança | ✔ | ✔ | ✔ (a cópia pede o driver WinUSB) | ✔ | |
| Instalar pelo navegador | ✔ | ✔ | | | |
| Arquitetura | Xtensa | RISC-V | ARM Cortex-M0+ | RISC-V | Xtensa |
| Forth completo: base, módulos, blocos, `INSTALL`, `RELOAD`, `UNINSTALL` | ✔ | ✔ | ✔ | ✔ | |
| `COMPILE-NATIVE`: código de máquina gerado na própria placa | ✔ | ✔ | ✔ | ✔ | |
| Overlay, `RUN` e `CHAIN` | ✔ | ✔ | ✔ | só `RUN` conferido | |
| Catálogo de módulos pela rede | ✔ | ✔ | | | |
| Wi-Fi e MQTT | ✔ | ✔ | ✔ | | |
| Console Forth pela rede, com senha | ✔ | ✔ | ✔ (módulo NINA 1.6.0 ou mais novo) | | |
| Editor do Windows pelo Wi-Fi | ✔ | ✔ | ✔ (módulo NINA 1.6.0 ou mais novo) | | |
| Rede própria da placa: ligar no Wi-Fi pelo celular | ✔ | ✔ | | | |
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
- **Um instalador só.** Ele pergunta a placa e, antes de gravar, confere se a que está ligada é mesmo ela. A linguagem é a mesma em todas.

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
| ESP32 | `GPIO ADC PWM WIFI NET MQTT BLE I2C RMT PEER` |
| ESP32-C3 SuperMini | `GPIO ADC PWM WIFI NET MQTT BLE I2C RMT PEER` |
| Arduino Nano RP2040 Connect | `GPIO ADC PWM WIFI MQTT I2C MIC RMT`, e `NET` com o módulo de Wi-Fi (NINA) 1.6.0 ou mais novo |
| ESP-Mosaico (ESP32-S31) | `MOSAICO SCREEN GPIO ADC PWM` e as extensões `PEER RGB RMT TOUCH` |
