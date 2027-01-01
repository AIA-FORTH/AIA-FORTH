# ESP32

[← All boards](../boards.md) · English · [Português](../../pt-BR/placas/esp32.md)

The most common board, with plenty of room for programs and for games shown on the computer screen.

**Status:** ready to download, version 1.1, in Portuguese and in English.

[Download](#download) · [Install](#install) · [Editor](#editor) · [Wi-Fi](#wi-fi) · [Pins](#pins) · [Features and limits](#features-and-limits) · [Examples](#examples)

| | |
|---|---|
| Board | ordinary ESP32 DevKit (tested with ESP32-D0WD-V3) |
| Chip | Espressif ESP32 |
| Architecture | Xtensa LX6, 32-bit, two cores, 240 MHz |
| Chip RAM | 520 KB |
| Flash | 4 MB |
| Forth memory (dictionary) | 56 KB |
| Flash layout | program 2 MB · machine code 512 KB · files (modules, blocks) 1,408 KB |
| Connection to the PC | the board's USB-serial (CP2102 on the tested board), at 1,500,000 baud |
| Radio | Wi-Fi 2.4 GHz and Bluetooth LE |

## Download

| File | What for |
|---|---|
| [AIA-FORTH-1.1-Windows.zip](https://github.com/AIA-FORTH/AIA-FORTH/releases/download/v1.1/AIA-FORTH-1.1-Windows.zip) | the Windows installer, with the editor and the modules. A single file for all boards and both languages: it asks for the language and the board |
| [Installation page](https://aia-forth.github.io/AIA-FORTH/) | installs from Chrome or Edge, with nothing to download |
| [File for your AI](../ai/aia-forth-for-ai-esp32.md) | teaches your AI to program this board ([how to use it](../ai-guide.md)) |

The sha256 of the zip is on the [Releases](https://github.com/AIA-FORTH/AIA-FORTH/releases) page.

## Install

### On Windows

Unzip the package, plug the board into USB and run `install.bat`. Choose the language and, in the list of boards, **ESP32**. The steps common to all boards, with the safety copy, are in [Getting started](../getting-started.md#on-windows).

What is specific to this board:

- **Installing erases the board.** The installer copies the whole flash first. To keep modules, blocks and networks, run `update.bat`.
- If the port does not appear, install the Silicon Labs **CP210x** driver.
- The installer asks whether you want **Bluetooth**. Just pressing Enter leaves it off, with Wi-Fi.
- New board, nothing to keep: `install.bat --no-copy`.

### In the browser

Open the [installation page](https://aia-forth.github.io/AIA-FORTH/) in Chrome or Edge, click **Install on the board** and choose the port **CP2102** or **CH340**. Then **Update** keeps modules, blocks and networks; **Install from scratch** erases everything.

The page checks what it wrote and tests the board, but it **does not copy the board first** and does not install modules. Step by step: [Getting started](../getting-started.md#in-the-browser).

### If the board does not respond

Hold **BOOT**, press and release **EN** (the DevKit's reset), release BOOT and try again.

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
| GPIO 4, 13, 14, 16 to 19, 23, 25 to 27 | free |
| GPIO 21 and 22 | I2C: SDA on 21 and SCL on 22, fixed; free if you do not use I2C |
| GPIO 32 to 39 | with ADC |
| GPIO 34 to 39 | input only (no output and no internal resistor) |
| GPIO 0, 2, 5, 12, 15 | read at boot: free, but do not force a level when powering the board (GPIO 12 high at boot prevents the board from starting) |
| GPIO 0 | is also the BOOT button (held 5 s, opens the board's own network): avoid it in the program |
| GPIO 1 and 3 | USB-serial console: the board refuses their use (error -295) |
| GPIO 6 to 11 | flash: the board refuses their use (error -295) |

`n GPIO-VALID? .` checks a pin. A pin already in use by PWM, ADC or infrared refuses another use (error -296).

**Wiring cautions**
- The pins work at 3.3 V.
- Motor, servo, relay and power LED go through a transistor or driver, with their own supply. A servo powered by the board brings its power down.
- A load made for pulses (such as an infrared LED) must not be wired directly: use `RMT-SEND`, not `1 n GPIO!`.

## Features and limits

| Feature | On the ESP32 |
|---|---|
| Full Forth: base, blocks, modules, `INSTALL`, `RELOAD`, `UNINSTALL` | yes |
| `COMPILE-NATIVE`: Xtensa machine code generated on the board itself | yes; the base comes compiled at installation (131 words) |
| Overlay: a module stored in flash, already as machine code, that enters only when used | yes |
| `RUN` and `CHAIN` | yes |
| Module catalog over the network (`CATALOG`, `DOWNLOAD`, `APPS`, `n APP`) | yes |
| Wi-Fi, with automatic reconnection | yes |
| The board's own network: connect the board to Wi-Fi from a phone, with no cable and no app | yes |
| Bluetooth LE in the program | yes, off by default; the installer asks |
| Radio between boards (`PEERS` and `PEERS-CALL`, ESP-NOW) | yes |
| Windows editor over Wi-Fi, with a password | yes |
| Forth console over the network (TCP, port 23, with password) | yes |
| MQTT (client; talks to any broker, such as Home Assistant's) | yes |
| Infrared and pulses (RMT): transmit and receive | yes |
| GPIO, ADC, PWM and I2C | yes |
| Virtual screen (`SCREEN`): games and drawings in an editor window, with no real display | yes |
| Messages in Portuguese or English, chosen at installation | yes |

Performance was measured on the ESP32: native code beats MicroPython in every test and ties or beats C++ on the loop and the sum. [Full table](../benchmarks.md).

**Limits and how to deal with them**

| Characteristic | How to deal with it |
|---|---|
| Wi-Fi and Bluetooth are not on at the same time | pick one at a time: `0 BOOT-WIFI -1 BOOT-BLE` turns Bluetooth on at the next boot; to go back, `0 BOOT-BLE -1 BOOT-WIFI` |
| ADC only on GPIO 32 to 39 (the chip's other channels compete with Wi-Fi) | connect analog sensors to those pins |
| The board's own network takes about 20 KB of RAM while it is open | it opens only when needed and closes by itself; the memory comes back when it closes |
| Needs the board's USB-serial driver (CP210x on the tested board) | install once on the PC |
| Network console: one user at a time, unencrypted | use only on the local network |
| Firmware update only over USB | `update.bat` or the installation page |

With 56 KB of Forth and 1.4 MB of files, large programs fit; overlay remains available to split applications into parts.

**What is still missing**

| Subject | Status on January 1, 2027 |
|---|---|
| installation in English | tested only on the PC, with a simulated board. In Portuguese, the single installer installed from scratch on a real board on January 1, 2027 |
| Bluetooth chosen in the installer | not tested on the board |
| I2C | not tested with an accessory connected |
| boards with the CH340 USB chip | not tested; the test board uses the CP2102 |
| messages when the board starts | the new text was checked only on the PC |

## Examples

The **NOVA** game runs entirely on the ESP32, in five modules (opening, asteroids, landing, mothership and ending) that take turns in memory with `CHAIN`: only one part is loaded at a time. The image appears in an editor window, with no real display; the keyboard arrows reach the board as keys. 278 of the game's 280 words run as machine code, at 16 to 20 frames per second. The catalog also brings BREAKOUT, ROCKET and RACE, downloaded over the network with `DOWNLOAD`.

Also: [infrared](../examples.md#infrared), [blinking an LED](../modules.md#the-first-module-blinking-the-led) and [boards that talk over radio](../modules.md#boards-that-talk-to-each-other-peers-and-peers-call).
