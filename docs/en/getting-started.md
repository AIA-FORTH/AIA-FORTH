# Getting started

English · [Português](../pt-BR/comece.md)

What is here applies to **every board**. What belongs only to yours is on its own page.

**1.** [Choose your board](boards.md). **2.** Install, [on Windows](#on-windows) or [in the browser](#in-the-browser). **3.** Type the first word.

## What you need

- **Windows** 10 or newer, 64-bit. The Linux version comes later.
- One of the four [boards](boards.md): ESP32, ESP32-C3 SuperMini, Arduino Nano RP2040 Connect or ESP-Mosaico. Without a board, you can install on the PC only and start programming.
- A USB **data** cable (some cables only charge).

That is all. The package brings the rest and `install.bat` installs it by itself, with no internet: the official
**Python 3.13** (only if the PC does not have it; no administrator password), **esptool** and **pyserial**, and the
**editor**, in Python and in the browser. No Arduino and no compiler.

**One installer for all four boards.** The same file contains English and Portuguese. Every command also has a Portuguese name (`install.bat` and `instalar.bat` do the same thing); this page uses the English names.

## Install

| Board | On Windows | In the browser |
|---|---|---|
| ESP32 | yes | yes |
| ESP32-C3 SuperMini | yes | yes |
| Arduino Nano RP2040 Connect | yes | no: the page has a button that downloads the Windows installer |
| ESP-Mosaico | yes, with its own installer | no |

When in doubt, use the Windows one: it copies the board before writing, lets you choose the modules and installs the editor too.

### On Windows

1. [Download the installer](https://github.com/AIA-FORTH/AIA-FORTH/releases/download/v1.1/AIA-FORTH-1.1-Windows.zip) and unzip the whole file into a folder.
2. Plug the board into USB (or none, to install on the PC only).
3. Run `install.bat`.
4. Answer the questions, in this order:
   - the **language**: English or Portuguese;
   - the **board**: ESP32, ESP32-C3, Nano RP2040 Connect or ESP-Mosaico;
   - whatever applies to the board you chose, such as the modules, Bluetooth and Wi-Fi.

If you choose the **ESP-Mosaico**, its own installer opens, in the same language. The rest is as described on [its page](boards/esp-mosaico.md#install).

The installer:
- installs AIA-FORTH on the PC (`Documents\AIA-FORTH`), with the shortcuts **AIA-FORTH (editor)** and **AIA-FORTH (browser)**;
- **copies the board's whole flash**, reading it twice and checking by sha256 that the readings are equal
  (without two equal readings, it stops without erasing anything);
- **asks before writing**: type `YES` (in the Portuguese package, `SIM`);
- checks that the connected board is the one you chose, writes, **checks every byte written** and tests `2 3 + .` on the board;
- if something fails after writing has started, it offers to put the board back as it was, from the copy.

It ends with `Installed and tested`. The flash copy holds the Wi-Fi passwords: keep it somewhere safe.

On the Nano, the copy and the check of every byte need a [driver](boards/nano-rp2040.md#driver-for-the-copy).

### In the browser

Only for the **ESP32** and the **ESP32-C3**, in Chrome or Edge, on a computer. There is nothing to download.

1. Plug the board into USB and close the editor and any other program that uses its port.
2. Open the [installation page](https://aia-forth.github.io/AIA-FORTH/), in English or in Portuguese.
3. Click **Install on the board**. The browser shows the list of ports: choose the one for your board and click **Connect**. The ESP32 appears as **CP2102** or **CH340**; the ESP32-C3, as **USB JTAG/serial debug unit**.
4. Choose **Update** or **Install from scratch**. **Update** appears only if the board already has AIA-FORTH: it replaces the program and keeps modules, blocks and networks. **Install from scratch** erases everything.
5. Wait until the page says it has finished. It writes to the board, checks it, restarts it and runs the test.

**The page does not copy the board before writing.** If there is anything on the board you want to keep, use the Windows installer. The page does not ask about modules either: send the ones you want later, from the [editor](editor.md).

### What changes on each board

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

- **With your AI:** give it the AI file for your board (in the package, folder `ia`, or in the [AI guide](ai-guide.md#how-to-put-your-ai-to-work-programming)) and ask for the module you
  want. Recommended: an AI with access to your computer, which tests on the PC before handing over.
  [How to do it](ai-guide.md#how-to-put-your-ai-to-work-programming). On the Mosaico, the board's own AI already knows AIA-FORTH too.
- **On your own:** build the [first module](modules.md#the-first-module-blinking-the-led), a blinking LED, and then
  follow the [Glossary](glossary.md).
- **Learn step by step:** [Programming in Forth](programming.md), with examples to type on the PC or on the board.

## Updating

Unzip the new package and run its `update.bat`. It makes the same double copy and replaces only the program
and the messages. **Modules, blocks and saved networks stay.** Modules that were stored as machine code are still on the board; they
are only slower until you use `COMPILE-NATIVE` again.

- **ESP32, ESP32-C3 and Nano:** the board keeps the language it had. The ESP32 and the ESP32-C3 can also be updated [in the browser](#in-the-browser), without the copy.
- **ESP-Mosaico:** AIA-FORTH gets the language of the Mosaico's package. To change the language, run the update of the package in the other language (in the Portuguese one, `atualizar.bat`).

## Putting the board back as it was

Each copy goes in `Documents\AIA-FORTH\copias-flash\`, in its own folder with the file `HOW-TO-GO-BACK.txt`:

```powershell
.\restore.bat "copias-flash\<board>-<mac>-<date>"
```

`restore.bat` checks the copy's sha256 and the board's MAC (on the Nano, its serial number), asks, and checks what it wrote.

## If it does not work

| Problem | What to do |
|---|---|
| The port does not appear | use a USB data cable, not a charge-only one; on the ESP32, install the CP210x driver; on the Nano, use the [wire between REC and GND](boards/nano-rp2040.md#if-the-board-does-not-show-up) |
| In the browser, the port is busy | close the editor and any other program using the board, and try again |
| The board does not respond to the installer | use the buttons as described on [your board's page](boards.md), under Install |
| The Mosaico's USB got stuck while reading ("Write timeout") | nothing was written: press POWER, wait for the screen and run again |
| The Mosaico does not start | while off, hold BOOT and tap POWER (black screen = download mode) and run `restore.bat` |

The README of each package has all of this in detail.
