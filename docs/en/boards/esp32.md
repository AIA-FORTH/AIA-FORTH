# ESP32

[← All boards](../boards.md) · English · [Português](../../pt-BR/placas/esp32.md)

The most common board, with plenty of room for programs and for games shown on the computer screen.

**Status:** in testing. AIA-FORTH already runs on this board; the package has yet to be published.

[Download](#download) · [Install](#install) · [Wi-Fi](#wi-fi) · [Pins](#pins) · [Features and limits](#features-and-limits) · [Examples](#examples)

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

The package for this board has not been published yet. When it is ready, it will appear here and in the table [Choose your board](../boards.md), one in Portuguese and one in English.

## Install

Once the package is out:

Unzip the package, plug the board into USB and run `install.bat`. The steps common to all boards, with the safety copy, are in [Getting started](../getting-started.md#install).

What is specific to this board:

- **Installing erases the board.** The installer copies the whole flash first.
- If the port does not appear, install the Silicon Labs **CP210x** driver.
- If the board does not respond: hold **BOOT**, press and release **EN** (the DevKit's reset), release BOOT and run again.
- New board, nothing to keep: `install.bat --no-copy`.

## Wi-Fi

Two ways, with no Forth typing:

- **Over the cable:** run `wifi.bat`. The board scans the networks; you pick yours by number and type the password.
- **From the phone, with no cable and no app:** the board opens its own network, **AIA-FORTH-XXXXXX**. Join it, pick your network on the page that appears and type the password.

To open the board's own network right away, hold the **BOOT** button for 5 seconds with the board powered.

Step by step, board password, MQTT and Forth commands: [Connecting the board to Wi-Fi](../wifi.md).

## Pins

| Pin | Use |
|---|---|
| GPIO 4, 13, 14, 16 to 19, 21 to 23, 25 to 27 | free |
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
| `COMPILE-NATIVE`: Xtensa machine code generated on the board itself | yes; the base comes compiled at installation (127 words) |
| Overlay: a module stored in flash, already as machine code, that enters only when used | yes |
| `RUN` and `CHAIN` | yes |
| Module catalog over the network (`CATALOG`, `DOWNLOAD`, `APPS`, `n APP`) | yes |
| Wi-Fi, with automatic reconnection | yes |
| The board's own network: connect the board to Wi-Fi from a phone, with no cable and no app | yes |
| Bluetooth LE in the program | yes, off from the factory (`-1 BOOT-BLE`) |
| Forth console over the network (TCP, port 23, with password) | yes |
| MQTT (client; talks to any broker, such as Home Assistant's) | yes |
| Infrared and pulses (RMT): transmit and receive | yes |
| GPIO, ADC, PWM | yes |
| Virtual screen (`SCREEN`): games and drawings in an editor window, with no real display | yes |
| Messages in Portuguese or English, chosen at installation | yes |

Performance was measured on the ESP32: native code beats MicroPython in every test and ties or beats C++ on the loop and the sum. [Full table](../benchmarks.md).

**Limits and how to deal with them**

| Characteristic | How to deal with it |
|---|---|
| ADC only on GPIO 32 to 39 (the chip's other channels compete with Wi-Fi) | connect analog sensors to those pins |
| The board's own network takes about 20 KB of RAM while it is open | it opens only when needed and closes by itself; the memory comes back when it closes |
| Needs the board's USB-serial driver (CP210x on the tested board) | install once on the PC |
| Network console: one user at a time, unencrypted | use only on the local network |
| Firmware update over USB | `install.bat` |

With 56 KB of Forth and 1.4 MB of files, large programs fit; overlay remains available to split applications into parts.

## Examples

The **NOVA** game runs entirely on the ESP32, in five modules (opening, asteroids, landing, mothership and ending) that take turns in memory with `CHAIN`: only one part is loaded at a time. The image appears in an editor window, with no real display; the keyboard arrows reach the board as keys. 278 of the game's 280 words run as machine code, at 16 to 20 frames per second. The catalog also brings BREAKOUT, ROCKET and RACE, downloaded over the network with `DOWNLOAD`.

Also: [infrared](../examples.md#infrared), [blinking an LED](../modules.md#the-first-module-blinking-the-led) and [boards that talk over radio](../modules.md#boards-that-talk-to-each-other-peers-and-peers-call).
