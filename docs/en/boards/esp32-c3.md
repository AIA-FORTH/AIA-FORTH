# ESP32-C3 SuperMini

[← All boards](../boards.md) · English · [Português](../../pt-BR/placas/esp32-c3.md)

Small and cheap, for projects that stay on by themselves, such as home automation.

**Status:** ready to download, version 1.1, in Portuguese and in English. ILLUMINARE already uses it in a real home.

[Download](#download) · [Install](#install) · [Editor](#editor) · [Wi-Fi](#wi-fi) · [Pins](#pins) · [Features and limits](#features-and-limits) · [Examples](#examples)

| | |
|---|---|
| Board | ESP32-C3 SuperMini (small board, USB-C) |
| Chip | Espressif ESP32-C3 |
| Architecture | RISC-V, 32-bit, one core |
| Chip RAM | 400 KB |
| Flash | 4 MB |
| Forth memory (dictionary) | 48 KB |
| Flash layout | program 1.25 MB · machine code 512 KB · files (modules, blocks) about 2.1 MB |
| Connection to the PC | the chip's own USB (needs no driver) |
| Radio | Wi-Fi 2.4 GHz and Bluetooth LE |

## Download

| File | What for |
|---|---|
| [AIA-FORTH-1.1-Windows.zip](https://github.com/AIA-FORTH/AIA-FORTH/releases/download/v1.1/AIA-FORTH-1.1-Windows.zip) | the Windows installer, with the editor and the modules. A single file for all boards and both languages: it asks for the language and the board |
| [Installation page](https://aia-forth.github.io/AIA-FORTH/) | installs from Chrome or Edge, with nothing to download |
| [File for your AI](../ai/aia-forth-for-ai-esp32-c3.md) | teaches your AI to program this board ([how to use it](../ai-guide.md)) |

The sha256 of the zip is on the [Releases](https://github.com/AIA-FORTH/AIA-FORTH/releases) page.

## Install

### On Windows

Unzip the package, plug the board into USB and run `install.bat`. Choose the language and, in the list of boards, **ESP32-C3**. The steps common to all boards, with the safety copy, are in [Getting started](../getting-started.md#on-windows).

What is specific to this board:

- **Installing erases the board.** The installer copies the whole flash first. To keep modules, blocks and networks, run `update.bat`.
- No driver needed: it uses the chip's own USB.
- The installer asks whether you want **Bluetooth**. Just pressing Enter leaves it off, with Wi-Fi.

### In the browser

Open the [installation page](https://aia-forth.github.io/AIA-FORTH/) in Chrome or Edge, click **Install on the board** and choose the port **USB JTAG/serial debug unit**. Then **Update** keeps modules, blocks and networks; **Install from scratch** erases everything.

The page checks what it wrote and tests the board, but it **does not copy the board first** and does not install modules. Step by step: [Getting started](../getting-started.md#in-the-browser).

### If the board does not respond

Hold **BOOT**, press and release **RESET**, release BOOT and try again.

## Editor

Write the program on the computer, send it to the board and test it right there. Once it works, `INSTALL` stores it on the board.

- **Windows editor:** comes in the package (`open_editor.bat`). It talks to the board over the cable or, with **Board over Wi-Fi...**, over the network, using the board's password.
- **Browser editor:** on the installation page, the **Open the editor** button. It uses the cable.

[Get to know the editor](../editor.md).

## Wi-Fi

Two ways, with no Forth typing:

- **Over the cable:** run `wifi.bat`. The board scans the networks; you pick yours by number and type the password.
- **From the phone, with no cable and no app:** the board opens its own network, **AIA-FORTH-XXXXXX**. Join it, pick your network on the page that appears and type the password. If the page does not open by itself, type **4.3.2.1** in the phone's browser.

To open the board's own network right away, hold the **BOOT** button for 5 seconds with the board powered.

Step by step, board password, MQTT and Forth commands: [Connecting the board to Wi-Fi](../wifi.md).

## Pins

| Pin | Use |
|---|---|
| GPIO 0, 1, 3, 4 | free, with ADC |
| GPIO 2 | free, with ADC; read at boot: do not force a low level when powering on |
| GPIO 5, 6, 7, 10, 20, 21 | free, without ADC |
| GPIO 8 | board LED and I2C SDA; read at boot: do not force a low level when powering on |
| GPIO 9 | BOOT button (held 5 s, opens the board's own network) and I2C SCL: avoid it in the program except for I2C |
| GPIO 11 to 19 | reserved (flash and USB); the board refuses their use (error -295) |

The I2C pins are fixed: SDA on GPIO 8 and SCL on GPIO 9.

`n GPIO-VALID? .` checks a pin. A pin already in use by PWM, ADC or infrared refuses another use (error -296).

**Wiring cautions**
- The pins work at 3.3 V.
- Power loads (infrared LED, motor, relay) go through a transistor, never directly on the pin.
- A load made for pulses (such as an infrared LED) must not be wired directly: use `RMT-SEND`, not `1 n GPIO!`.

## Features and limits

| Feature | On the C3 |
|---|---|
| Full Forth: base, blocks, modules, `INSTALL`, `RELOAD`, `UNINSTALL` | yes |
| `COMPILE-NATIVE`: RISC-V machine code generated on the board itself | yes; the base comes compiled at installation (84 words) |
| Overlay: a module stored in flash, already as machine code, that enters only when used | yes |
| `RUN` and `CHAIN` | yes |
| Module catalog over the network (`CATALOG`, `DOWNLOAD`, `APPS`, `n APP`) | yes |
| Wi-Fi, with automatic reconnection | yes |
| The board's own network: connect the board to Wi-Fi from the phone, with no cable and no app | yes |
| Windows editor over Wi-Fi, with a password | yes |
| Forth console over the network (TCP, port 23, with password) | yes |
| MQTT (client; talks to any broker, such as Home Assistant's) | yes |
| Infrared and pulses (RMT): transmit and receive | yes |
| GPIO, ADC, PWM and I2C | yes |
| Radio between boards (`PEERS` and `PEERS-CALL`, ESP-NOW) | yes: it answers calls and makes them |
| Bluetooth LE (BLE) in the program | yes, off by default; the installer asks |
| Messages in Portuguese or English, chosen at installation | yes |

Measured on a test board on December 31, 2026, on version 1.1: 31,160 bytes free for your words, without modules. With the `IR` module in use, it was 28,504 on December 27, 2026. For larger programs, each part stays in flash and enters memory only when it runs.

MQTT without TLS, on December 22, 2026: 50 round-trip messages, all correct; reconnection on its own 11.7 s after the broker went down and 27 s after the Wi-Fi went down. MQTT with TLS: not tested.

**Limits and how to deal with them**

| Characteristic | How to deal with it |
|---|---|
| Wi-Fi and Bluetooth are not on at the same time (the chip's RAM cannot hold both) | pick one at a time: `0 BOOT-WIFI -1 BOOT-BLE` turns Bluetooth on at the next boot; to go back, `wifi.bat` |
| 48 KB of Forth memory | large modules stay stored and enter through overlay, `RUN` or `CHAIN` |
| Small antenna on the SuperMini | the firmware already uses the transmit power that works best on this board |
| Network console: one user at a time, unencrypted | use only on the local network |
| Firmware update only over USB | `update.bat` or the installation page |

Free system memory, measured on December 27, 2026: about 132,000 bytes with the radio idle, 71,300 with Wi-Fi and 45,000 with the board's own network open.

**What is still missing**

| Subject | Status on January 1, 2027 |
|---|---|
| installation in English | tested only on the PC, with a simulated board. In Portuguese, the single installer installed from scratch on a real board on January 1, 2027 |
| Bluetooth chosen in the installer | not tested on the board |
| I2C | not tested with an accessory connected |
| MQTT with TLS | not tested |
| editor over Wi-Fi | tested on the board on December 30, 2026; the adjustments made after that were tested on it only over the cable, on January 1, 2027 |
| page on the board's own network | used from a phone on December 31, 2026; whether it opens by itself was not checked |

## Examples

ILLUMINARE is the first application made entirely in AIA-FORTH. A C3 board controls a 2011 light panel that only obeys an infrared remote control. Home Assistant sends the command over MQTT (`POWER`, `3 SCENE`), the board runs the Forth words and sends the infrared signal to the panel. It has a button on the board and an LED that shows the network state, and it works on its own, plugged into a USB power supply, with no computer. It was approved on November 8, 2026 on the breadboard and on December 22, 2026 on the final board. How it was made: [ILLUMINARE](../illuminare.md).

Also: [infrared](../examples.md#infrared) and [blinking an LED](../modules.md#the-first-module-blinking-the-led).
