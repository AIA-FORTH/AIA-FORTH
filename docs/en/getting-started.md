# Getting started

English · [Português](../pt-BR/comece.md)

Version 1.0 installs on **Windows** (10 or newer, 64-bit). The package available now is for the **ESP-Mosaico** (ESP32-S31), on the
[Releases](https://github.com/AIA-FORTH/AIA-FORTH/releases) page. The **ESP32** package comes next; what this page says about the ESP32 is for
that package. ESP32-C3, Arduino Nano RP2040 Connect and Linux come later.

**There are two Mosaico packages, one per language.** The name ends in `en` (English) or `pt` (Portuguese). The installer, the editor, the
programs and the AIA-FORTH messages on the board all come in the language of the package. The Mosaico's own menus are Espressif's and stay
in English in both. This page uses the file names of the English package.

> [!IMPORTANT]
> **The installation on the ESP-Mosaico was tested on a real board on December 26, 2026**, starting from the factory state,
> including going back to how it was. It was one board only: **back up your ESP-Mosaico first**, the whole flash (16 MB) and
> also the files in the NAND memory (apps, programs, conversations and photos). The installer copies both. Step by step:
> [backup, installation and restore](mosaico-howto.md). The backup contains the Wi-Fi passwords: keep it somewhere safe.

## What you need

- A USB **data** cable (some cables only charge).
- On an ESP32 with the CP2102 chip: the Silicon Labs CP210x driver. The Mosaico needs no driver.
- On the Mosaico: the Espressif factory firmware, version 0.6.0 (the installer checks).

That is all. The package brings the rest and `install.bat` installs it by itself, with no internet: the official
**Python 3.13** (only if the PC does not have it; no administrator password), **esptool** and **pyserial**, and the
**editor**, in Python and in the browser. No Arduino and no compiler.

## Install

1. Unzip the package for your board.
2. Plug the board into USB (or none, to install on the PC only).
3. Run `install.bat`.

The installer:
- installs AIA-FORTH on the PC (`Documents\AIA-FORTH`), with the shortcuts **AIA-FORTH (editor)** and **AIA-FORTH (browser)**;
- **copies the board's whole flash**, reading it twice and checking by sha256 that the readings are equal
  (without two equal readings, it stops without erasing anything);
- **asks before writing**: type `YES` (in the Portuguese package, `SIM`);
- writes, **checks every byte written** and tests `2 3 + .` on the board;
- if something fails after writing has started, it offers to put the board back as it was, from the copy.

It ends with `Installed and tested`. On the ESP32 it takes a few minutes; on the Mosaico, about 20 (mostly the 16 MB copy).

**On the ESP32, installing erases the board.** On the Mosaico it does not: the installer writes only the program and
the screens, and Wi-Fi, the AI key, apps and conversations stay. The flash copy holds the Wi-Fi passwords: keep it
somewhere safe.

### Installer options

| Situation | Command |
|---|---|
| More than one board plugged in | `install.bat --port COM9` |
| New ESP32, nothing to keep | `install.bat --no-copy` |

### Choosing the modules

On the Mosaico, the choice is in [Procedure 2](mosaico-howto.md#procedure-2-installation). On the ESP32:

Before writing, `install.bat` shows the modules in the package and how much memory each one takes. You choose; it does the math and tells you what fits:

- **at boot:** the module is ready as soon as the board turns on;
- **outside:** it is stored in flash and enters memory only when used (`OVERLAY`);
- **does not fit:** it shows how much is missing, and does not write it.

Whatever a module needs comes along, and you are told about any resource the board does not have. To choose later or change your mind, run `modules.bat`. To see only the math, with no board: `modules.bat --plan esp32`. Your own modules join the list if they are in the `meus-modulos` folder.

## First word

Open the shortcut **AIA-FORTH (editor)**, choose on the bottom bar the PC (`aia-forth.exe`) or the **Board on COMx**, and type:

```forth
2 3 + .
```

The answer is `5  ok`. On the Mosaico, also on the USB console: `forth 2 3 + .`, or through the **AIA-FORTH** icon on the screen.

## How you work

1. **Write** the program in the editor.
2. **Test it on the PC, without a board:** choose the PC (`aia-forth.exe`) on the bottom bar. It is the same AIA-FORTH as on the board.
3. **Send it to the board** when it works.

Both editors, the window one and the browser one, **read back what they sent and check it**: you see a message saying the copy is the same. If you press Stop in the middle of sending, the half-sent module is discarded and the previous version remains.

## What now?

- **With your AI:** give it the AI file (in the package, folder `ia`: the one for the ESP32 or for the ESP-Mosaico) and ask for the module you
  want. Recommended: an AI with access to your computer, which tests on the PC before handing over.
  [How to do it](ai-guide.md#how-to-put-your-ai-to-work-programming). On the Mosaico, the board's own AI already knows AIA-FORTH too.
- **On your own:** build the [first module](modules.md#the-first-module-blinking-the-led), a blinking LED, and then
  follow the [Glossary](glossary.md).
- **Learn step by step:** [Programming in Forth](programming.md), with examples to type on the PC or on the board.

## Turning on Wi-Fi

**ESP32, with no Forth typing:** at the end of the install, the installer asks whether to connect the board to
Wi-Fi; later, `wifi.bat` does the same. The board scans the networks, you pick yours by number and type the
password, which goes over the cable straight to the board and stays only there. Then comes the **board password**
(8 to 32 letters), which protects the board's own network and the console over the network.

**ESP32 from the phone, with no cable:** the board opens its own network **AIA-FORTH-XXXXXX**, protected by the board
password, when it has no saved network or the network is gone for 3 minutes (or with the BOOT button held for 5
seconds, or `WIFI-SETUP`). On the phone, join it and open `http://192.168.4.1`. Details in [Boards](boards.md).

**In Forth:**

```forth
S" my-network" S" my-password" WIFI-JOIN
S" user@broker.local" S" password" MQTT-JOIN
```

The board connects, stores the settings by itself and answers in the installed language. `.WIFI` and `.MQTT` show
the state. In `MQTT-JOIN`, the user goes in the address (`user@server`); broker without login:
`S" broker.local" S" " MQTT-JOIN`. **At most two typed `S"` on the same line** (the Forth 2012 standard gives the
typed `S"` two areas; the third writes over the first).

**Mosaico:** Wi-Fi is set on its own screen, *Settings > Network*. The installer never asks for or writes a password.

## Updating

Unzip the new package and run its `update.bat` (update). It makes the same double copy, replaces only the program
and the messages. On the Mosaico, AIA-FORTH gets the language of the package. **Modules, blocks and saved networks stay.** Modules compiled to
native code run interpreted until a new `COMPILE-NATIVE` (the board tells you). To change the language on the Mosaico, run the
`update` of the package in the other language (in the Portuguese one, `atualizar.bat`).

## Putting the board back as it was

Each copy goes in `Documents\AIA-FORTH\copias-flash\`, in its own folder with the file `HOW-TO-GO-BACK.txt`:

```powershell
.\restore.bat "copias-flash\<board>-<mac>-<date>"
```

`restore.bat` (restore) checks the copy's sha256 and the board's MAC, asks, and checks what it wrote.

## If it does not work

| Problem | What to do |
|---|---|
| The ESP32 does not respond to the installer | hold BOOT, press and release RESET, release BOOT and run again |
| The port does not appear (ESP32) | install the CP210x driver |
| The Mosaico's USB got stuck while reading ("Write timeout") | nothing was written: press POWER, wait for the screen and run again |
| The Mosaico does not start | while off, hold BOOT and tap POWER (black screen = download mode) and run `restore.bat` |
| Cable not recognized | use a USB data cable, not a charge-only one |

The README of each package has all of this in detail.
