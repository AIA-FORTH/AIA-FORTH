# Getting started

English · [Português](../pt-BR/comece.md)

## What you need

| Item | Minimum version |
|---|---|
| Windows | 10, 64-bit |
| Python | 3.13 (with tkinter, which comes with the python.org installer) |
| esptool | 5.2.0 |
| pyserial | 3.5 |
| USB driver | CP210x for ESP32 with the CP2102 chip; the ESP32-C3 and the Nano RP2040 Connect do not need one |
| Board | ESP32, ESP32-C3 SuperMini or Arduino Nano RP2040 Connect, with a USB data cable |

You need neither Arduino nor a compiler. Linux and Mac: planned.

## What comes in the package

| Folder / file | Contents |
|---|---|
| `firmware\esp32\`, `firmware\esp32c3\` | the firmware for each board, as a single image |
| `editor\` | the AIA-FORTH editor and console |
| `idiomas\` | the messages in English and Portuguese |
| `base\base.fs` | the AIA-FORTH base, in Forth |
| `modulos\` | modules and examples: virtual screen, games (NOVA, BREAKOUT, FOGUETE, CORRIDA) and demos |
| `medicao\` | measurement programs (AIA-FORTH, C++ and MicroPython) and results |
| `aia-forth.exe` | AIA-FORTH on the PC, without a board |
| `instalar.bat` | the installer |
| `abrir_editor.bat` | opens the editor |

## Install

1. Install the Python packages:
   ```
   python -m pip install esptool pyserial
   ```
2. Unpack the package.
3. Plug the board into USB.
4. Run `instalar.bat` (in Portuguese: `instalar.bat --idioma pt`).
   The installer recognizes whether it is an ESP32, ESP32-C3 or Arduino Nano RP2040 Connect, keeps a copy of the board's flash in `copias-flash\`, asks before erasing (answer `S`), writes the firmware, the messages and the file area, and compiles the base to machine code. It ends with `Instalado`.
5. Run `abrir_editor.bat` and choose **Board on COMx** in the bottom bar.
6. Type:
   ```forth
   2 3 + .
   ```
   The board answers `5  ok`.

Without a board: in the editor, choose the PC target (`aia-forth.exe`).

### Installer options

| Situation | Command |
|---|---|
| More than one board plugged in | `instalar.bat --porta COM9` |
| New board, nothing to keep | `instalar.bat --sem-copia` |

## What now?

- **With your AI:** give it the AI file for your board and ask for the module you want. Recommended: an AI with access to your computer, which tests before handing over. [How to do it](ai-guide.md#how-to-put-your-ai-to-work-programming).
- **On your own:** build the [first module](modules.md#the-first-module-blinking-the-led), a blinking LED, and then follow the [Glossary](glossary.md).

## Turning on Wi-Fi and MQTT

One line for each, on any board:

```forth
S" my-network" S" my-password" WIFI-JOIN
S" user@broker.local" S" password" MQTT-JOIN
```

The board connects, stores the settings by itself and answers in text, in the installed language ("Wi-Fi connected", "wrong password", "network not found"). From then on, it connects by itself at power-on. At any time, `.WIFI` and `.MQTT` show the state.

In `MQTT-JOIN`, the user goes in the address (`user@server`). Broker without login: `S" broker.local" S" " MQTT-JOIN`.

**At most two typed `S"` on the same line.** The Forth 2012 standard gives the typed `S"` two areas; the third writes over the first. And leave a space after the `S"`.

On an ESP32-C3 with no stored network, the board comes up in Bluetooth configuration mode: see [Boards](boards.md).

## Updating AIA-FORTH

Run `instalar.bat` again. **The installation erases everything on the board**; before that, it copies the whole flash to `copias-flash\`, including the Wi-Fi passwords. Keep that copy somewhere safe or delete it.

After updating, run `COMPILE-NATIVE` again on your native modules: a new firmware is a new core, and until then they run interpreted (the board warns you).

<!-- Updating without erasing the programs: goes here once it is in the package. -->

## If it does not work

| Problem | What to do |
|---|---|
| The board does not respond to the installer | hold BOOT, press and release RESET, release BOOT and run again |
| The Nano RP2040 Connect does not respond | connect a wire between REC and GND, press and release RESET, remove the wire and run again |
| The port does not appear (ESP32) | install the CP210x driver |
| Cable not recognized | use a USB data cable, not a charge-only one |

[A PREENCHER: link do Releases quando o repositório for publicado.]
