# Arduino Nano RP2040 Connect

[← All boards](../boards.md) · English · [Português](../../pt-BR/placas/nano-rp2040.md)

It comes with a motion sensor and a microphone on the board itself.

**Status:** in testing. AIA-FORTH already runs on this board; its installer is not ready yet.

[Download](#download) · [Install](#install) · [Wi-Fi](#wi-fi) · [Pins](#pins) · [Features and limits](#features-and-limits) · [Examples](#examples)

| | |
|---|---|
| Board | Arduino Nano RP2040 Connect |
| Chip | Raspberry Pi RP2040, 133 MHz |
| Architecture | ARM Cortex-M0+, 32-bit, two cores |
| Chip RAM | 264 KB |
| Flash | 16 MB |
| Forth memory (dictionary) | 80 KB |
| Connection to the PC | the chip's own USB (needs no driver) |
| Radio | Wi-Fi 2.4 GHz through the u-blox NINA-W102 module |
| On the board | LSM6DSOX motion sensor (accelerometer, gyroscope and temperature) and microphone |

## Download

The package for this board has not been published yet. When it is ready, it will appear here and in the table [Choose your board](../boards.md), one in Portuguese and one in English.

## Install

Once the package is out:

Unzip the package, plug the board into USB and run `install.bat`. The steps common to all boards, with the safety copy, are in [Getting started](../getting-started.md#install).

What is specific to this board:

- No driver needed: it uses the chip's own USB.
- If the board does not respond: connect a wire between the **REC** and **GND** pins, press and release **RESET**, remove the wire and run again.

## Wi-Fi

Over USB, in the editor:

```forth
S" my-network" S" my-password" WIFI-JOIN
```

The board connects, stores the network and answers in text. From then on, it connects by itself at power-on.

## Pins

The number used in the words is the RP2040 GPIO, as on the other boards.

| Board | D0 | D1 | D2 | D3 | D4 | D5 | D6 | D7 | D8 | D9 | D10 | D11 | D12 | D13 (LED) | A0 | A1 | A2 | A3 | A4/SDA | A5/SCL |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| GPIO | 1 | 0 | 25 | 15 | 16 | 17 | 18 | 19 | 20 | 21 | 5 | 7 | 4 | 6 | 26 | 27 | 28 | 29 | 12 | 13 |

- ADC: A0 to A3 (GPIO 26 to 29), 12 bits, `ADC-MV@` from 0 to 3300 mV.
- PWM: two pins of the same block (GPIO 2n and 2n+1) share the frequency.
- The pins work at 3.3 V.

## Features and limits

| Feature | On the Nano RP2040 Connect |
|---|---|
| Full Forth: base, blocks, modules, `INSTALL`, `RELOAD`, `UNINSTALL` | yes |
| `COMPILE-NATIVE`: ARM Thumb machine code generated on the board itself | yes; the base comes compiled at installation (127 words) |
| Wi-Fi and MQTT | yes |
| GPIO, ADC and PWM | yes |
| I2C | yes |
| Motion sensor | yes, through the catalog's `IMU` module |
| Microphone | yes: `MIC-START`, `MIC-LEVEL`, `MIC-READ`, `MIC-STOP` |
| Exact-timing pulses (`RMT` extension): infrared through the `IR` module | yes |
| Messages in Portuguese or English, chosen at installation | yes |

**Limits and how to deal with them**

| Characteristic | How to deal with it |
|---|---|
| The microphone filter takes a fixed 48 KB of RAM | that is why the Forth memory is 80 KB |
| MQTT publishes with QoS 0 | it subscribes with QoS 0 or 1 |
| The network is served while Forth waits for a key, in `PAUSE` and in `MS` | in long loops, call `PAUSE` |

## Examples

Motion sensor and microphone:

```forth
IMU-START IMU-SHOW         \ acceleration, rotation and temperature
MIC-START 500 MIC-LEVEL . .  MIC-STOP   \ peak and average of the sound
```

The sensor's words: [`IMU` module](../examples.md#motion-sensor). Also: [infrared](../examples.md#infrared).
