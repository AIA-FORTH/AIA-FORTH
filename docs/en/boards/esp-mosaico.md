# ESP-Mosaico (ESP32-S31)

[← All boards](../boards.md) · English · [Português](../../pt-BR/placas/esp-mosaico.md)

Espressif's board with a touch screen. AIA-FORTH runs inside the factory firmware, next to Lua, and the board's own AI programs in Forth. Nothing of the original firmware is removed.

**Status:** ready to download, version v22, in Portuguese and in English.

[Download](#download) · [Install](#install) · [Wi-Fi](#wi-fi) · [Pins](#pins) · [Features and limits](#features-and-limits) · [Examples](#examples)

| | |
|---|---|
| Board | ESP-Mosaico, from Espressif: modular board with a touch screen and side connectors |
| Chip | Espressif ESP32-S31, RISC-V |
| Forth memory (dictionary) | 128 KB |
| Where programs and modules live | the board's NAND memory, in the `/aia` folder |

## Download

| Package | File |
|---|---|
| English | [AIA-FORTH-Mosaico-v22-en.zip](https://github.com/AIA-FORTH/AIA-FORTH/releases/download/v22/AIA-FORTH-Mosaico-v22-en.zip) |
| Portuguese | [AIA-FORTH-Mosaico-v22-pt.zip](https://github.com/AIA-FORTH/AIA-FORTH/releases/download/v22/AIA-FORTH-Mosaico-v22-pt.zip) |

You can also start from the [installer for the four boards](https://github.com/AIA-FORTH/AIA-FORTH/releases/download/v1.1/AIA-FORTH-1.1-Windows.zip): choose the language and **ESP-Mosaico**, and it opens the Mosaico's own installer, in the same language.

The installer, the editor, the programs and the messages come in the language of the package. The Mosaico's own menus are Espressif's and stay in English in both. The sha256 of each zip is on the [Releases](https://github.com/AIA-FORTH/AIA-FORTH/releases) page.

## Install

> [!IMPORTANT]
> **The installation on the ESP-Mosaico was tested on a real board on December 26, 2026**, starting from the factory state,
> including going back to how it was. It was one board only: **back up your ESP-Mosaico first**, the whole flash (16 MB) and
> also the files in the NAND memory (apps, programs, conversations and photos). The installer copies both. Step by step:
> [backup, installation and restore](../mosaico-howto.md). The backup contains the Wi-Fi passwords: keep it somewhere safe.

It takes about 20 minutes, mostly for the safety copy. No driver needed. The Mosaico must have the 0.6.0 factory firmware; the installer checks.

The installer checks the firmware version, copies the whole flash twice, compares the copies and only then asks whether it may write. It writes the program and the screens; the Wi-Fi and the AI key stay as they are.

- **Going back to what it was:** `restore.bat`, from the copy.
- **Removing only the icon and the AI instructions:** `forth --uninstall`. To bring them back: `forth --reinstall`.

**Your files.** Apps, programs, conversations and photos live in another memory, the NAND, outside the flash copy. The installer copies these files over Wi-Fi before writing, checks them afterwards and puts them back if any is missing. So connect the Mosaico to the same network as the computer before you start.

Why so careful: the factory firmware formats the NAND when it cannot open it, and that happens after about 128 MB have been written, with or without AIA-FORTH. We reproduced the cause on the PC, with the same code, and the AIA-FORTH firmware has fixed it since v20. Going back to an earlier firmware loses the fix: copy your files first.

## Wi-Fi

It is set on its own screen: **Settings > Network**. Connect the Mosaico to the same network as the computer before installing. The installer never asks for or writes a password.

## Pins

The pin words are the same as on the other boards: `GPIO-INPUT GPIO-PULLUP GPIO-PULLDOWN GPIO-OUTPUT GPIO! GPIO@ GPIO-VALID? ADC@ ADC-MV@ ADC-OFF PWM-SETUP PWM! PWM-STOP`.

Only the pins of the two side connectors are valid (2 × 10 pins, 2.54 mm pitch, the jumper-wire kind):

| Connector | Pins (GPIO) |
|---|---|
| Left | 4, 12, 13, 15, 16, 17, 18, 19, 48, 53, 55 |
| Right | 5, 10, 11, 38, 46, 47 |

Any other pin gives **-295**. The ones the Mosaico uses are left out:

| Pins | Use on the Mosaico |
|---|---|
| 14 and 39 | choose the address of the attached board |
| 0 and 1 | I2C of the attached boards |
| 33 and 34 | USB |
| 37, 40, 49, 52 and 54 | audio, on the right connector |
| 58 and 59 | serial |

## Features and limits

| Feature | On the Mosaico |
|---|---|
| Full Forth: base, modules, `NEEDS`, `INSTALL`, `RELOAD`, `UNINSTALL` | yes |
| `COMPILE-NATIVE`: RISC-V machine code generated on the board itself | yes; 72 KB for the code. `COMPILE-NATIVE BASE`: not tested |
| Overlay, `RUN` and `CHAIN` | `RUN`: yes; overlay and `CHAIN`: not checked on this board |
| GPIO, ADC and PWM | yes, on the side connector pins |
| Radio between boards (`PEERS` and `PEERS-CALL`, ESP-NOW) | yes |
| Screen and touch (`SCREEN-*`: drawing at 320 × 240, touch and keys) | yes |
| Apps in the board's menu | yes |
| The board's own AI writing, testing and saving Forth programs | yes |
| Colored LEDs (`RGB`), touch keys (`TOUCH`) and infrared (`RMT`, sending) | yes, with the interaction board |
| I2C, Wi-Fi, MQTT and BLE from Forth | no: the words exist and give -310 |

**Speed.** We asked the board's AI for the same programs in both languages and measured them, with no corrections:

| Program written by the board's AI | Lua | AIA-FORTH native | Difference |
|---|---:|---:|---:|
| 8 queens, 92 solutions | 228 ms | **18.5 ms** | **12 times faster** |
| sorting 200 numbers | 26 ms | **7.4 ms** | **3.5 times** |
| Collatz up to 2999 | 763 ms | **26 ms** | **29 times** |
| primes up to 8192 | 31 ms | **1.8 ms** | **17 times** |

Calculation only, firmware v22, December 26 and 27, 2026. For AIA-FORTH, three programs written by the AI for each task; the table shows the one in the middle. The result changes with what the AI writes: in sorting, from 1.9 to 7.4 ms. [How it was measured, the programs and the limits](../mosaico-board-ai.md#to-make-the-program-fast).

**Limits and how to deal with them**

| Characteristic | How to deal with it |
|---|---|
| Attached board: before touching a pin, AIA-FORTH asks for the connector from the firmware's module manager (the same one the camera and the interaction app use) | if another program holds the connector, the word gives **-296** and touches nothing; the camera keeps the left connector from startup |
| After 10 s without a command, AIA-FORTH gives the connector back | the pins stay as they were (a lit LED stays lit) |
| Empty connector, with jumper wires | the pin is used directly |
| PWM | up to 2 pins at the same time (the firmware uses the other timers) |
| ADC | a single range, up to about 1 V |
| Interaction board: the keys are touch keys | use `TOUCH@`; `GPIO@` does not see them |

**What is still missing**

| Subject | Status on January 1, 2027 |
|---|---|
| installer packages | the two v22 packages (English and Portuguese) were installed on a real board on December 27, 2026, over an existing AIA-FORTH, choosing modules. On January 1, 2027, the Portuguese package was installed on the same board through the four-board installer, and the Windows editor was tested over the cable. Starting from the factory state was tested on the board with v21. It was one board only |
| `put-back.bat` | tested only on the PC, with a simulated board |
| overlay and `CHAIN` | not checked on the Mosaico; `RUN` was tested on the board on December 26, 2026 |
| browser editor, over the cable | does not work with the Mosaico yet; use the Windows one |
| network address | after a restart, the Mosaico may get a different address from the router. The fix comes in the next version |
| I2C, Wi-Fi, MQTT and BLE from Forth | the words exist and give -310 |

## Examples

**Four ways to program:** the USB console, the editor on the PC, your computer's AI, or the [board's own AI](../mosaico-board-ai.md).

**Apps:** the AIA-FORTH app in the menu lists the `.fs` files and runs each one with a tap. The **+ ICON** button puts a program in the menu as an app of its own (tap again to remove). There are 10 places for your programs, on two screens of the menu, and each one can have its own drawing. [How to do it](../mosaico.md#apps-with-icons).

**Interaction board, on the right connector:**

```forth
46 ADC@ .   46 ADC-MV@ .        \ light: reading and millivolts
5 GPIO@ .                       \ presence: -1 = movement
11 TOUCH@ .  10 TOUCH@ .        \ keys: -1 = finger on the key
6 38 RGB-SETUP  255 0 0 0 RGB!  RGB-SHOW   \ first LED in red
```

**The Mosaico commands an ESP32 over radio.** With `PEERS` on both boards and `PEERS-CALL` on the Mosaico, each button on the screen runs a word on the ESP32:

```forth
REMOTE esp32 RED-ON
REMOTE esp32 RED-OFF
```

Measured in both directions, Mosaico ↔ ESP32: 20 calls in 655 ms (Mosaico → ESP32) and in 727 ms (ESP32 → Mosaico). See [Boards that talk to each other](../modules.md#boards-that-talk-to-each-other-peers-and-peers-call).

More: [performance, apps with icons, screen and touch](../mosaico.md).
