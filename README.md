# AIA-FORTH

**Makes the board understand you and your AI in real time.**

*Artificial Intelligence Assisted Forth*: a Forth system that runs inside microcontrollers (ESP32, ESP32-C3, ESP-Mosaico and Arduino Nano RP2040 Connect), with an editor on your computer, so that you and your AI can program the board together. Write, test, fix and [compile to machine code](docs/en/benchmarks.md) **on the board itself**, without rebuilding or reflashing the firmware.

English · [Português](README.pt-BR.md)

**You don't need to know Forth. With the AI file, your AI does.**

## On Espressif's ESP-Mosaico

AIA-FORTH runs inside the Mosaico's factory firmware, next to Lua. The board's own AI writes, tests, fixes and saves programs in Forth, which become apps on the screen, with an icon it draws itself.

We asked the board's AI for the same programs in both languages and measured them, with no corrections:

| Program written by the board's AI | Lua | AIA-FORTH native | Difference |
|---|---:|---:|---:|
| 8 queens, 92 solutions | 228 ms | **18.5 ms** | **12 times faster** |
| sorting 200 numbers | 26 ms | **7.4 ms** | **3.5 times** |
| Collatz up to 2999 | 763 ms | **26 ms** | **29 times** |
| primes up to 8192 | 31 ms | **1.8 ms** | **17 times** |

Calculation only, firmware v22, December 26 and 27, 2026. For AIA-FORTH, three programs written by the AI for each task; the table shows the one in the middle. The result changes with what the AI writes: in sorting, from 1.9 to 7.4 ms. [How it was measured, the programs and the limits](docs/en/mosaico-board-ai.md#to-make-the-program-fast).

In another comparison, with both queens programs written by us using the same method, on December 23: 18.4 ms in native AIA-FORTH, 181.7 ms interpreted and 306.5 ms in Lua. [Both programs](docs/en/mosaico.md).

> [!IMPORTANT]
> **The installation on the ESP-Mosaico was tested on a real board on December 26, 2026**, starting from the factory state,
> including going back to how it was. It was one board only: **back up your ESP-Mosaico first**, the whole flash (16 MB) and
> also the files in the NAND memory (apps, programs, conversations and photos). The installer copies both. Step by step:
> [backup, installation and restore](docs/en/mosaico-howto.md). The backup contains the Wi-Fi passwords: keep it somewhere safe.

**Read the programs:** [Pong, the modules, the examples and the benchmarks](source/README.md), all as source code.

## What you can do

- **Fix things in seconds:** send only the corrected word. Everything else stays as it was. No rebuilding, no reflashing.
- **Machine code built on the board:** the same sum that took 2 seconds now takes 8 milliseconds. [See the numbers](docs/en/benchmarks.md).
- **Big program, small board:** parts of the program are loaded into memory, run, and leave, giving back every byte. [See the NOVA game](docs/en/examples.md#nova-a-whole-game-inside-the-esp32).
- **The AI talks to the board:** in text, with ordinary Forth words, or in compact packets checked by the open [AIA-BYTE](docs/en/aia-byte.md) protocol. Also over MCP, through Wi-Fi.
- **No cable:** over Wi-Fi, `RUN` followed by the name of a program stored on the board loads the program and starts it.
- **Connected home:** Wi-Fi, Bluetooth, MQTT and Home Assistant. [See ILLUMINARE](docs/en/illuminare.md).

## Two ways to program

- **With your AI (the fastest way).** Give the AI the AI file for your board and say what you want: "a module for the gas sensor on pin 34 that reports over MQTT when it goes over the limit". Recommended: an AI with access to your computer, which tests the module in `aia-forth.exe` before handing it over. [How to do it](docs/en/ai-guide.md#how-to-put-your-ai-to-work-programming).
- **On your own.** If you know Forth, go straight to what AIA-FORTH adds; if you are just starting, build the first module, a blinking LED. [Both paths](docs/en/modules.md#two-paths-with-your-ai-or-on-your-own).

## Getting started

1. Download the ESP-Mosaico package from the [Releases](https://github.com/AIA-FORTH/AIA-FORTH/releases) page. There are two: `en` is all in English, `pt` is all in Portuguese.
2. Extract the whole zip, plug the board into USB and run `install.bat`. It installs by itself everything the PC needs.
3. Open the shortcut **AIA-FORTH (editor)**, choose the board and type `2 3 + .` → `5  ok`

The package available now is for the ESP-Mosaico. The one for the ESP32 comes next.

Requirements, Wi-Fi and troubleshooting: [Getting started](docs/en/getting-started.md).

## Forth in four lines

Forth works with a **stack** and with **words**. Values come first, the action after:

```forth
2 3 + .                 \ prints 5
: SQUARE  DUP * ;       \ creates the word SQUARE
7 SQUARE .              \ prints 49
```

## More details

- **Learning:** from zero to a module stored on the board. [Programming in Forth](docs/en/programming.md).
- **Performance:** on the ESP32, faster than MicroPython in every test, including viper mode. [Full table and how to repeat it](docs/en/benchmarks.md).
- **Boards:** ESP32, ESP32-C3, Arduino Nano RP2040 Connect and ESP-Mosaico supported. [Features, pins and setup](docs/en/boards.md).
- **Examples:** the NOVA game, [ILLUMINARE](docs/en/illuminare.md) and Catch. [How they work](docs/en/examples.md).
- **Glossary:** every word, with an example and its result. [Glossary](docs/en/glossary.md).
- **Modules:** writing, testing, storing, overlay, `RUN`, `CHAIN` and catalog. [Modules](docs/en/modules.md).
- **AI protocol:** [AIA-BYTE](docs/en/aia-byte.md).
- **For your AI to write programs:** [AI guide](docs/en/ai-guide.md), with Forth modules and [C/C++ extensions](docs/en/extensions.md).

## License and distribution

AIA-FORTH is distributed in components:

| Component | How it is distributed | License |
|---|---|---|
| Firmware (system core) | precompiled binary for each board | [free for personal use, study and research; commercial use with permission](LICENSE.md) |
| Forth base, modules, examples and measurement programs | [source code in this repository](source/README.md) | [MIT](LICENSE-MIT.txt) |
| Installer and editor | in each installation package | [MIT](LICENSE-MIT.txt) |
| Third-party components | in each installation package | [each one has its own license](LICENSE.md#third-party-components) |
| Documentation | in this repository | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) |
| AIA-BYTE protocol specification | in this repository | open: any client, AI or tool may implement it |

What you write in Forth (words, modules and applications) is yours and does not have to be published.

**Firmware:** free for personal use, study and research. For commercial use, ask for permission: aiaforth.dev@gmail.com. Permission does not mean payment: for microenterprises and small projects, it can be free of charge.

## In good company

Forth has been around for more than 50 years because many people did not let the idea die. I thank those projects, especially **ESP32forth**, **Mecrisp** and **zeptoforth**, which inspired me.

It follows the Forth 2012 standard, with the differences documented in [compatibility](docs/en/compatibility.md).

## Author

Created by Fernando, from Curitiba, Brazil, who met Forth on an Atari in the 1980s and came back to it decades later to build a robot. Developed with the help of Claude and ChatGPT. [The full story](docs/en/about.md)

Contact: aiaforth.dev@gmail.com
