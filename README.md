# AIA-FORTH

**Makes the board understand you and your AI in real time.**

*Artificial Intelligence Assisted Forth*: a Forth system that runs inside microcontrollers (ESP32, ESP32-C3 and Arduino Nano RP2040 Connect), with an editor on your computer, so that you and your AI can program the board together. Write, test, fix and [compile to machine code](docs/en/benchmarks.md) **on the board itself**, without rebuilding or reflashing the firmware.

English · [Português](README.pt-BR.md)

<!-- Real GIF: editor + board, one word tested, fixed and stored; switch from one NOVA stage to the next. [A PREENCHER] -->

**You don't need to know Forth. With the AI file, your AI does.**

## What you can do

- **Fix things in seconds:** send only the corrected word. Everything else stays as it was. No rebuilding, no reflashing.
- **Machine code built on the board:** the same sum that took 2 seconds now takes 8 milliseconds. [See the numbers](docs/en/benchmarks.md).
- **Big program, small board:** parts of the program are loaded into memory, run, and leave, giving back every byte. [See the NOVA game](docs/en/examples.md#nova-a-whole-game-inside-the-esp32).
- **The AI talks to the board:** in text, with ordinary Forth words, or in compact packets checked by the open [AIA-BYTE](docs/en/aia-byte.md) protocol. Also over MCP, through Wi-Fi.
- **No cable:** over Wi-Fi, `RUN` followed by the name of a program stored on the board loads the program and starts it.
- **Connected home:** Wi-Fi, Bluetooth, MQTT and Home Assistant. [See ILLUMINARE](docs/en/examples.md#illuminare-a-2011-panel-run-by-home-assistant).

## Two ways to program

- **With your AI (the fastest way).** Give the AI the AI file for your board and say what you want: "a module for the gas sensor on pin 34 that reports over MQTT when it goes over the limit". Recommended: an AI with access to your computer, which tests the module in `aia-forth.exe` before handing it over. [How to do it](docs/en/ai-guide.md#how-to-put-your-ai-to-work-programming).
- **On your own.** If you know Forth, go straight to what AIA-FORTH adds; if you are just starting, build the first module, a blinking LED. [Both paths](docs/en/modules.md#two-paths-with-your-ai-or-on-your-own).

## Getting started

1. Install the Python packages: `python -m pip install esptool pyserial`
2. Download and unpack the AIA-FORTH package. [A PREENCHER: link da página de Releases]
3. Plug the board into USB and run `instalar.bat`.
4. Run `abrir_editor.bat`, choose the board and type `2 3 + .` → `5  ok`

Requirements, Wi-Fi and troubleshooting: [Getting started](docs/en/getting-started.md).

## Forth in four lines

Forth works with a **stack** and with **words**. Values come first, the action after:

```forth
2 3 + .                 \ prints 5
: SQUARE  DUP * ;       \ creates the word SQUARE
7 SQUARE .              \ prints 49
```

## More details

- **Performance:** faster than MicroPython in every test, including viper mode. [Full table and how to repeat it](docs/en/benchmarks.md).
- **Boards:** ESP32, ESP32-C3, Arduino Nano RP2040 Connect and ESP-Mosaico supported. [Features, pins and setup](docs/en/boards.md).
- **Examples:** the NOVA game and ILLUMINARE. [How they work](docs/en/examples.md).
- **Glossary:** every word, with an example and its result. [Glossary](docs/en/glossary.md).
- **Modules:** writing, testing, storing, overlay, `RUN`, `CHAIN` and catalog. [Modules](docs/en/modules.md).
- **AI protocol:** [AIA-BYTE](docs/en/aia-byte.md).
- **For your AI to write programs:** [AI guide](docs/en/ai-guide.md), with Forth modules and [C/C++ extensions](docs/en/extensions.md).

## License and distribution

AIA-FORTH is distributed in components:

| Component | How it is distributed | License |
|---|---|---|
| Firmware (system core) | precompiled binary for each board | free for personal use; commercial use under license |
| Forth base, modules, examples and measurement programs | source code in this repository | MIT |
| Documentation | in this repository | [A PREENCHER] |
| AIA-BYTE protocol specification | in this repository | open: any client, AI or tool may implement it |

What you write in Forth (words, modules and applications) is yours and does not have to be published.

Commercial licensing: aiaforth.dev@gmail.com

## In good company

Forth has been around for more than 50 years because many people did not let the idea die. I thank those projects, especially **ESP32forth**, **Mecrisp** and **zeptoforth**, which inspired me.

It follows the Forth 2012 standard, with the differences documented in [compatibility](docs/en/compatibility.md). <!-- [A PREENCHER] -->

## Author

Created by Fernando, from Curitiba, Brazil, who met Forth on an Atari in the 1980s and came back to it decades later to build a robot. Developed with the help of Claude and ChatGPT. [The full story](docs/en/about.md) <!-- [A PREENCHER] -->

Contact: aiaforth.dev@gmail.com
