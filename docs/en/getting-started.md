# Getting started

English · [Português](../pt-BR/comece.md)

What is here applies to **every board**. What belongs only to yours is on its own page.

**1.** [Choose your board](boards.md) and download the package. **2.** Install. **3.** Type the first word.

## What you need

- **Windows** 10 or newer, 64-bit. The Linux version comes later.
- A [board with a package ready to download](boards.md). Today that is the ESP-Mosaico; the others are in testing. Without a board, you can install on the PC only and start programming.
- A USB **data** cable (some cables only charge).

That is all. The package brings the rest and `install.bat` installs it by itself, with no internet: the official
**Python 3.13** (only if the PC does not have it; no administrator password), **esptool** and **pyserial**, and the
**editor**, in Python and in the browser. No Arduino and no compiler.

**Each board has two packages, one per language.** The file name gives the board, the version and the language: `en` (English) or `pt` (Portuguese). This page uses the file names of the English package.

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

It ends with `Installed and tested`. The flash copy holds the Wi-Fi passwords: keep it somewhere safe.

**Check your board's page first.** On some boards, installing erases the board; on the Mosaico it does not.

| Board | What changes in the installation | Wi-Fi |
|---|---|---|
| [ESP-Mosaico (ESP32-S31)](boards/esp-mosaico.md) | [Install](boards/esp-mosaico.md#install) | [Wi-Fi](boards/esp-mosaico.md#wi-fi) |
| [ESP32](boards/esp32.md) | [Install](boards/esp32.md#install) | [Wi-Fi](boards/esp32.md#wi-fi) |
| [ESP32-C3 SuperMini](boards/esp32-c3.md) | [Install](boards/esp32-c3.md#install) | [Wi-Fi](boards/esp32-c3.md#wi-fi) |
| [Arduino Nano RP2040 Connect](boards/nano-rp2040.md) | [Install](boards/nano-rp2040.md#install) | [Wi-Fi](boards/nano-rp2040.md#wi-fi) |

More than one board plugged in: `install.bat --port COM9`.

### Choosing the modules

Before writing, `install.bat` shows the modules in the package and how much memory each one takes. You choose; it does the math and tells you what fits:

- **at boot:** the module is ready as soon as the board turns on;
- **outside:** it is stored in flash and enters memory only when used (`OVERLAY`);
- **does not fit:** it shows how much is missing, and does not write it.

Whatever a module needs comes along, and you are told about any resource the board does not have. To choose later or change your mind, run `modules.bat`. To see only the math, with no board: `modules.bat --plan c3`. Your own modules join the list if they are in the `meus-modulos` folder.

On the Mosaico, the choice is in [Procedure 2](mosaico-howto.md#procedure-2-installation).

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

Step by step, with images: [The AIA-FORTH editor](editor.md).

Both editors, the window one and the browser one, **read back what they sent and check it**: you see a message saying the copy is the same. If you press Stop in the middle of sending, the half-sent module is discarded and the previous version remains.

## What now?

- **With your AI:** give it the AI file (in the package, folder `ia`: the one for the ESP32 or for the ESP-Mosaico) and ask for the module you
  want. Recommended: an AI with access to your computer, which tests on the PC before handing over.
  [How to do it](ai-guide.md#how-to-put-your-ai-to-work-programming). On the Mosaico, the board's own AI already knows AIA-FORTH too.
- **On your own:** build the [first module](modules.md#the-first-module-blinking-the-led), a blinking LED, and then
  follow the [Glossary](glossary.md).
- **Learn step by step:** [Programming in Forth](programming.md), with examples to type on the PC or on the board.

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
| The port does not appear | use a USB data cable, not a charge-only one; on the ESP32, install the CP210x driver |
| The board does not respond to the installer | use the buttons as described on [your board's page](boards.md), under Install |
| The Mosaico's USB got stuck while reading ("Write timeout") | nothing was written: press POWER, wait for the screen and run again |
| The Mosaico does not start | while off, hold BOOT and tap POWER (black screen = download mode) and run `restore.bat` |

The README of each package has all of this in detail.
