# Arduino Nano RP2040 Connect

[← All boards](../boards.md) · English · [Português](../../pt-BR/placas/nano-rp2040.md)

It comes with a motion sensor and a microphone on the board itself.

**Status:** ready to download, version 1.1, in Portuguese and in English.

[Download](#download) · [Install](#install) · [Editor](#editor) · [Wi-Fi](#wi-fi) · [Pins](#pins) · [Features and limits](#features-and-limits) · [Examples](#examples)

| | |
|---|---|
| Board | Arduino Nano RP2040 Connect |
| Chip | Raspberry Pi RP2040, 133 MHz |
| Architecture | ARM Cortex-M0+, 32-bit, two cores |
| Chip RAM | 264 KB |
| Flash | 16 MB |
| Forth memory (dictionary) | 80 KB; about 54 KB free with no modules |
| Connection to the PC | the chip's own USB |
| Radio | Wi-Fi 2.4 GHz through the u-blox NINA-W102 module |
| On the board | LSM6DSOX motion sensor (accelerometer, gyroscope and temperature) and microphone |

## Download

| File | What for |
|---|---|
| [AIA-FORTH-1.1-Windows.zip](https://github.com/AIA-FORTH/AIA-FORTH/releases/download/v1.1/AIA-FORTH-1.1-Windows.zip) | the Windows installer, with the editor and the modules. A single file for all boards and both languages: it asks for the language and the board |
| [File for your AI](../ai/aia-forth-for-ai-nano.md) | teaches your AI to program this board ([how to use it](../ai-guide.md)) |

The sha256 of the zip is on the [Releases](https://github.com/AIA-FORTH/AIA-FORTH/releases) page.

## Install

The Nano is installed from Windows. The installer finds the board and prepares it by itself: there is no drive to look for and no file to drag. On the browser [installation page](https://aia-forth.github.io/AIA-FORTH/), this board has only a button that downloads this same installer.

1. Unzip the package and plug the board into USB.
2. Run `install.bat` and choose the language and the board, **Nano RP2040 Connect**. It finds the board and puts it into bootloader mode by itself. Windows may open a window for a drive called `RPI-RP2`; leave it alone.
3. Wait for the safety copy. It reads the 16 MB twice, about 75 seconds each time.
4. Choose the modules and type `YES` to write.

At the end, the installer tests the board and offers to connect it to your Wi-Fi. What applies to every board is in [Getting started](../getting-started.md#install).

**Installing erases the board.** To change only the version and keep your modules, blocks and saved networks, run `update.bat`.

### Driver for the copy

The copy and the byte check need the WinUSB driver on the "RP2 Boot" interface. If Windows does not have it, the installer tells you and goes on only if you confirm. It then writes through the `RPI-RP2` drive, with no copy and no byte check. You can install the driver with [Zadig](https://zadig.akeo.ie/).

**Giving the board to someone else?** Without the driver, the installation does not wipe the whole memory: traces of the old files, including the Wi-Fi password, may remain. With the driver, the installer clears the whole file area.

### If the board does not show up

The Nano has no BOOT button. Connect a wire between the **REC** and **GND** pins, press and release **RESET**, remove the wire and try again. An interrupted write does not damage the board: the bootloader is built into the chip.

## Editor

The editor is the same one used with the other boards. Plug the Nano into USB and choose its port: it appears as **Nano RP2040 Connect** or **USB Serial Device**.

Write the program, send it to the board and test it there. Once it works, `INSTALL` stores it on the board. [Get to know the editor](../editor.md).

- **Over Wi-Fi, without the cable:** create the board password with `wifi.bat` (option 2) and, in the Windows editor, choose **Board over Wi-Fi...**. The browser editor uses the cable.
- The editor over Wi-Fi needs version **1.6.0 or newer** of the Wi-Fi module's firmware (NINA). To find out, type `RESOURCES`: if `NET` is listed, your board supports it. Without it, everything else works over the cable.
- `BYE` restarts the board and the USB connection drops for a moment. In the window editor, connect again.

## Wi-Fi

Over USB, in the editor:

```forth
S" my-network" S" my-password" WIFI-JOIN
```

The board connects, stores the network and answers in text. From then on, it connects by itself at power-on. The `wifi.bat` in the package does the same, asking you for each item. Step by step: [Connecting the board to Wi-Fi](../wifi.md).

The board remembers the last address it was given and asks the router for the same one when it restarts, so the editor can still find it. If the router refuses, the board takes another. `WIFI-FORGET` forgets the network and the address.

## Pins

The number used in the words is the RP2040 GPIO, as on the other boards.

| Board | D0 | D1 | D2 | D3 | D4 | D5 | D6 | D7 | D8 | D9 | D10 | D11 | D12 | D13 (LED) | A0 | A1 | A2 | A3 | A4/SDA | A5/SCL |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| GPIO | 1 | 0 | 25 | 15 | 16 | 17 | 18 | 19 | 20 | 21 | 5 | 7 | 4 | 6 | 26 | 27 | 28 | 29 | 12 | 13 |

- ADC: A0 to A3 (GPIO 26 to 29), 12 bits, `ADC-MV@` from 0 to 3300 mV.
- I2C: SDA on GPIO 12 (A4) and SCL on GPIO 13 (A5), fixed.
- PWM: two pins of the same block (GPIO 2n and 2n+1) share the frequency.
- The pins work at 3.3 V.

## Features and limits

| Feature | On the Nano RP2040 Connect |
|---|---|
| Full Forth: base, blocks, modules, `INSTALL`, `RELOAD`, `UNINSTALL` | yes |
| `COMPILE-NATIVE`: ARM Thumb machine code generated on the board itself | yes; the base comes compiled at installation (131 words) |
| Wi-Fi and MQTT | yes |
| Editor over Wi-Fi, with a password | yes, with NINA module 1.6.0 or newer |
| GPIO, ADC and PWM | yes |
| I2C | yes |
| Motion sensor | yes, through the `IMU` module, offered by the installer |
| Microphone | yes: `MIC-START`, `MIC-LEVEL`, `MIC-READ`, `MIC-STOP` |
| Exact-timing pulses (`RMT` extension): infrared through the `IR` module | yes |
| Messages in Portuguese or English, chosen at installation | yes |

**Limits and how to deal with them**

| Characteristic | How to deal with it |
|---|---|
| The microphone filter takes a fixed 48 KB of RAM | that is why the Forth memory is 80 KB |
| No Bluetooth, radio between boards (`PEER`) or network of its own (`WIFI-SETUP`) | the words exist and give error -310 only when used; `HAS?` tells you beforehand whether the resource is there |
| The editor over Wi-Fi (`NET-...`) depends on the version of the NINA module | check with `RESOURCES`; without `NET`, use the cable |
| A PC that leaves the network without closing the editor holds the connection for up to 45 seconds | after that, the board accepts the next one that connects |
| No modules over the network: `DOWNLOAD` and the catalog give error -304 | choose the modules in the installer or send them from the editor |
| MQTT without TLS only: `MQTT-CA` gives error -300 | use only on the local network |
| MQTT publishes with QoS 0 | it subscribes with QoS 0 or 1 |
| The network is served while Forth waits for a key, in `PAUSE` and in `MS` | in long loops, call `PAUSE` |

Measured on a test board on December 31, 2026, on version 1.1: 53,936 bytes free for your words, with the `IMU` module installed. In 40 restarts, the board always came back with the same network address.

On January 1, 2027, the single installer installed from scratch on a real board, and both editors were tested on it over the cable.

**What is still missing**

| Subject | Status on January 1, 2027 |
|---|---|
| editor over Wi-Fi | tested only in simulation: the test board's NINA module is version 1.5.0 |
| infrared | not tested on version 1.1 |
| installation without the WinUSB driver | not tested on the board |

## Examples

Motion sensor and microphone:

```forth
IMU-START 500 MS IMU-SHOW  \ acceleration, rotation and temperature
MIC-START 500 MIC-LEVEL . .  MIC-STOP   \ peak and average of the sound
```

The sensor's words: [`IMU` module](../examples.md#motion-sensor). Also: [infrared](../examples.md#infrared).
