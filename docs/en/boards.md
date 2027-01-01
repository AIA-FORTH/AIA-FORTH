# Boards

English · [Português](../pt-BR/placas.md)

## Choose your board

Click the board's name: its page has the download, installation, Wi-Fi, pins, limits and examples.

**One installer for all four boards:** [download the Windows installer](https://github.com/AIA-FORTH/AIA-FORTH/releases/download/v1.1/AIA-FORTH-1.1-Windows.zip). It asks for the language (English or Portuguese), then the board, and from there on only what applies to that board.

| Board | Status | How to install | Good for |
|---|---|---|---|
| <a id="esp-mosaico-esp32-s31"></a>**[ESP-Mosaico (ESP32-S31)](boards/esp-mosaico.md)** | **ready to download** (v22) | [on Windows](boards/esp-mosaico.md#install) | touch screen, apps with icons and AI on the board itself |
| <a id="esp32"></a>**[ESP32](boards/esp32.md)** | **ready to download** (1.1) | [on Windows](boards/esp32.md#on-windows) or [in the browser](boards/esp32.md#in-the-browser) | large programs, games on the computer screen, Wi-Fi |
| <a id="esp32-c3-supermini"></a>**[ESP32-C3 SuperMini](boards/esp32-c3.md)** | **ready to download** (1.1) | [on Windows](boards/esp32-c3.md#on-windows) or [in the browser](boards/esp32-c3.md#in-the-browser) | small and cheap, for home automation |
| <a id="arduino-nano-rp2040-connect"></a>**[Arduino Nano RP2040 Connect](boards/nano-rp2040.md)** | **ready to download** (1.1) | [on Windows](boards/nano-rp2040.md#install) | motion sensor and microphone on the board |
| <a id="esp32-s3"></a>ESP32-S3 | planned | — |  |

**Ready to download:** the package is published. Anything that has not been tested yet is listed on each board's page. **Planned:** not started yet.

## What each board has

| | ESP32 | ESP32-C3 SuperMini | Arduino Nano RP2040 Connect | ESP-Mosaico (ESP32-S31) | ESP32-S3 |
|---|:---:|:---:|:---:|:---:|:---:|
| **Status** | **ready to download** | **ready to download** | **ready to download** | **ready to download** | planned |
| AIA-FORTH version | 1.1 | 1.1 | 1.1 | v22 | |
| Install on Windows, with a safety copy | ✔ | ✔ | ✔ (the copy needs the WinUSB driver) | ✔ | |
| Install in the browser | ✔ | ✔ | | | |
| Architecture | Xtensa | RISC-V | ARM Cortex-M0+ | RISC-V | Xtensa |
| Full Forth: base, modules, blocks, `INSTALL`, `RELOAD`, `UNINSTALL` | ✔ | ✔ | ✔ | ✔ | |
| `COMPILE-NATIVE`: machine code generated on the board itself | ✔ | ✔ | ✔ | ✔ | |
| Overlay, `RUN` and `CHAIN` | ✔ | ✔ | ✔ | only `RUN` checked | |
| Module catalog over the network | ✔ | ✔ | | | |
| Wi-Fi and MQTT | ✔ | ✔ | ✔ | | |
| Forth console over the network, with a password | ✔ | ✔ | ✔ (NINA module 1.6.0 or newer) | | |
| Windows editor over Wi-Fi | ✔ | ✔ | ✔ (NINA module 1.6.0 or newer) | | |
| The board's own network: Wi-Fi setup from a phone | ✔ | ✔ | | | |
| GPIO, ADC and PWM | ✔ | ✔ | ✔ | ✔ (on the side connectors) | |
| I2C | ✔ | ✔ | ✔ | | |
| Exact-timing pulses: infrared, ultrasound (`RMT` extension) | ✔ | ✔ | ✔ | ✔ (sending) | |
| Colored LEDs and touch keys (`RGB`, `TOUCH`) | | | | ✔ | |
| Radio between boards (`PEERS`) | ✔ | ✔ | | ✔ | |
| Bluetooth (BLE) | ✔ | ✔ | | | |
| Motion sensor and microphone on the board | | | ✔ | | |
| Touch screen, apps with icons and the board's own AI that programs in Forth | | | | ✔ | |
| Real application | games with a virtual screen (NOVA) | ILLUMINARE (Home Assistant → MQTT → board → infrared) | | the Mosaico turns the LEDs of an ESP32 on and off with buttons on the screen (`PEERS`) | |

## One AIA-FORTH for all boards

AIA-FORTH has a single core, common to all boards. What belongs to one board (pins, radio, sensors) lives in a part of its own.

- **One fix holds for all boards.** What is fixed once reaches the ESP32, the ESP32-C3, the Nano RP2040 Connect and the PC's Forth.
- **The same program runs on any board.** Same words, same base, same messages.
- **A single installer.** It asks which board you have and, before writing, checks that the connected one matches. The language is the same on all of them.

### Every word exists on every board

If the board does not have the resource, the word exists anyway and only gives an error (-310) when it is used. The program loads and the rest runs. A program made for the Nano runs on the ESP32-C3 and only stops at the line that uses the microphone.

| Word | What it does |
|---|---|
| `RESOURCES` | shows this board's resources |
| `S" MIC" HAS?` | leaves true or false on the stack, for the program to decide |
| `NEEDS MIC` | at the start of a module or block: without the resource, it stops there (-311) and nothing of the module stays loaded; for accessories (such as a sensor on the I2C), it also checks that it responds |

Each board's resources:

| Board | `RESOURCES` |
|---|---|
| ESP32 | `GPIO ADC PWM WIFI NET MQTT BLE I2C RMT PEER` |
| ESP32-C3 SuperMini | `GPIO ADC PWM WIFI NET MQTT BLE I2C RMT PEER` |
| Arduino Nano RP2040 Connect | `GPIO ADC PWM WIFI MQTT I2C MIC RMT`, plus `NET` with Wi-Fi module (NINA) 1.6.0 or newer |
| ESP-Mosaico (ESP32-S31) | `MOSAICO SCREEN GPIO ADC PWM` and the extensions `PEER RGB RMT TOUCH` |
