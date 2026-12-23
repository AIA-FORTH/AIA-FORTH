# C/C++ extensions

English · [Português](../pt-BR/extensoes.md)

AIA-FORTH is written so that almost everything is done in Forth, in modules. When the hardware demands microseconds, a special peripheral or a ready-made vendor library, the sensitive part enters as a **C or C++ extension**, compiled into the firmware. From the outside, it becomes ordinary Forth words, just like the others.

## How it works

- Each extension is a folder with a card (`extensao.json`), the C/C++ source (one file per chip family, if the hardware differs) and, optionally, the Forth part.
- The extension only sees the public header **`aia.h`** (API 1): pop and push the stack, check arguments, raise errors as `THROW`, access Forth memory with checking, and reserve pins.
- The extension's name becomes a board resource: `NEEDS NAME`, `S" NAME" HAS?` and `RESOURCES`.
- Board without the extension: the words exist anyway and give -310 when used.

## The rule

- **Sensors and accessories are Forth modules.** C/C++ only for what depends on microseconds or special hardware.
- **The protocol stays in Forth.** The extension delivers the pulses or the bytes; what they mean goes in a module on top of it.
- **Pins in a module `VARIABLE`,** written by the project's block 0, never fixed.

## Example: the `RMT` extension

The `RMT` extension generates and reads pulses with exact timing, with an optional carrier for an infrared LED. It comes in the firmware of the ESP32, the ESP32-C3 and the Arduino Nano RP2040 Connect, with the same words in all:

| Word | What it does |
|---|---|
| `RMT-TX-SETUP ( hz duty% pino -- )` | prepares sending; hz = 0 without a carrier (duty% from 1 to 99 anyway: `0 50 pino`) |
| `RMT-SEND ( a n -- )` | sends n cells: +µs high level, -µs low level |
| `RMT-TX-OFF` | turns sending off |
| `RMT-RX-SETUP ( fim-us pino -- )` | prepares reception |
| `RMT-LISTEN` | starts listening for a frame |
| `RMT-READ ( a cap -- n flag )` | flag -1: a frame of n cells arrived |
| `RMT-RX-OFF` | turns reception off |

On the ESP-Mosaico, sending was tested with the interaction board's infrared LED; reception was not.

On top of it, the `IR` module, in Forth, speaks the remote control protocols. See [Examples](examples.md#infrared).

## The `RGB` and `TOUCH` extensions (ESP-Mosaico)

| Word | What it does |
|---|---|
| `RGB-SETUP ( n pin -- )` | prepares a strip of n colored LEDs (1 to 64), all off |
| `RGB! ( r g b i -- )` | chooses the color of LED i, 0 to 255 each |
| `RGB-SHOW` | sends the colors to the LEDs |
| `RGB-OFF` | turns them off |
| `TOUCH@ ( pin -- flag )` | -1 while the finger is on the key; the first call prepares the key and gives 0 |
| `TOUCH-OFF` | releases the keys |

Complete example: [interaction board](mosaico.md#interaction-board).

## How to write an extension

The step by step, the full `aia.h` API, the extension template and the C/C++ rules are in the [AI guide](ai-guide.md#6-cc-extension-only-for-what-is-sensitive), section 6.
