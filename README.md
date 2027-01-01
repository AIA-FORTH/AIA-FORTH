**English** · [Português](README.pt-BR.md)

<img src="assets/aia-forth-logo.png" alt="AIA-FORTH" width="160">

# AIA-FORTH

**Makes the board understand you and your AI in real time.**

*Artificial Intelligence Assisted Forth*: a Forth system that runs inside microcontrollers (ESP32, ESP32-C3, ESP-Mosaico and Arduino Nano RP2040 Connect), with an editor on your computer, so that you and your AI can program the board together. Write, test, fix and [compile to machine code](docs/en/benchmarks.md) **on the board itself**, without rebuilding or reflashing the firmware.

**You don't need to know Forth. With the AI file, your AI does.**

## The editor: test on the PC, then on the board

<a href="docs/en/editor.md"><img src="assets/editor/editor-test-en.png" alt="AIA-FORTH editor: program, stack, modules and terminal in a single window" width="640"></a>

1. **Write and test on the PC**, with no board at all.
2. **Save** sends the program to the board's memory and checks that it arrived identical.
3. **Test and fix on the board.** On an error, the line turns red and the previous version remains valid.
4. **INSTALL** stores it in flash. **COMPILE-NATIVE** also stores machine code, built by the board itself.

[See the editor, step by step](docs/en/editor.md)

## Choose your board

**One installer for all four boards:** [download the Windows installer](https://github.com/AIA-FORTH/AIA-FORTH/releases/download/v1.1/AIA-FORTH-1.1-Windows.zip). It asks for the language (English or Portuguese), then the board, and from there on only what applies to that board.

| Board | Status | How to install | Good for |
|---|---|---|---|
| **[ESP-Mosaico (ESP32-S31)](docs/en/boards/esp-mosaico.md)** | **ready to download** (v22) | [on Windows](docs/en/boards/esp-mosaico.md#install) | touch screen, apps with icons and AI on the board itself |
| **[ESP32](docs/en/boards/esp32.md)** | **ready to download** (1.1) | [on Windows](docs/en/boards/esp32.md#on-windows) or [in the browser](docs/en/boards/esp32.md#in-the-browser) | large programs, games on the computer screen, Wi-Fi |
| **[ESP32-C3 SuperMini](docs/en/boards/esp32-c3.md)** | **ready to download** (1.1) | [on Windows](docs/en/boards/esp32-c3.md#on-windows) or [in the browser](docs/en/boards/esp32-c3.md#in-the-browser) | small and cheap, for home automation |
| **[Arduino Nano RP2040 Connect](docs/en/boards/nano-rp2040.md)** | **ready to download** (1.1) | [on Windows](docs/en/boards/nano-rp2040.md#install) | motion sensor and microphone on the board |
| ESP32-S3 | planned | — |  |

Click a board's name to open its page. Anything that has not been tested yet is listed there.

The Forth program is the same on all of them. [Compare the boards' features](docs/en/boards.md#what-each-board-has).

## What has been measured

- **On the ESP-Mosaico,** we asked the board's AI for the same programs in Lua and in AIA-FORTH. As machine code, AIA-FORTH was **3.5 to 29 times faster**, in four programs. [Table, programs and limits](docs/en/mosaico-board-ai.md#to-make-the-program-fast).
- **On the ESP32,** it was faster than MicroPython in every test, including viper mode. [Full table and how to repeat it](docs/en/benchmarks.md).
- **On the ESP32-C3,** [ILLUMINARE](docs/en/illuminare.md) controls the lights of a real home, with no computer.

**Read the programs:** [Pong, the modules, the examples and the benchmarks](source/README.md), all as source code.

## What you can do

- **Fix things in seconds:** send only the corrected word. Everything else stays as it was. No rebuilding, no reflashing.
- **Machine code built on the board:** the same sum that took 2 seconds now takes 8 milliseconds. [See the numbers](docs/en/benchmarks.md).
- **Big program, small board:** parts of the program are loaded into memory, run, and leave, giving back every byte. [See the NOVA game](docs/en/examples.md#nova-a-whole-game-inside-the-esp32).
- **The AI talks to the board:** in text, with ordinary Forth words, or in compact packets checked by the open [AIA-BYTE](docs/en/aia-byte.md) protocol.
- **No cable:** on the ESP32 and the ESP32-C3, the [Windows editor talks to the board over Wi-Fi](docs/en/editor.md#and-without-a-cable), with a password. Also over the network, `RUN` followed by the name of a program stored on the board loads the program and starts it.
- **Connected home:** Wi-Fi, Bluetooth, MQTT and Home Assistant. [See ILLUMINARE](docs/en/illuminare.md).

## Two ways to program

- **With your AI (the fastest way).** Give the AI the AI file for your board and say what you want: "a module for the gas sensor on pin 34 that reports over MQTT when it goes over the limit". Recommended: an AI with access to your computer, which tests the module in `aia-forth.exe` before handing it over. [How to do it](docs/en/ai-guide.md#how-to-put-your-ai-to-work-programming).
- **On your own.** If you know Forth, go straight to what AIA-FORTH adds; if you are just starting, build the first module, a blinking LED. [Both paths](docs/en/modules.md#two-paths-with-your-ai-or-on-your-own).

## Getting started

1. [Download the Windows installer](https://github.com/AIA-FORTH/AIA-FORTH/releases/download/v1.1/AIA-FORTH-1.1-Windows.zip). It is a single file for all four boards, in English and in Portuguese.
2. Extract the whole zip, plug the board into USB and run `install.bat`. Choose the language and the board. It installs by itself everything the PC needs.
3. Open the shortcut **AIA-FORTH (editor)**, choose the board and type `2 3 + .` → `5  ok`

The ESP32 and the ESP32-C3 can also be installed [from the browser](docs/en/getting-started.md#in-the-browser), with nothing to download. Requirements, safety copy and troubleshooting: [Getting started](docs/en/getting-started.md).

## Forth in four lines

Forth works with a **stack** and with **words**. Values come first, the action after:

```forth
2 3 + .                 \ prints 5
: SQUARE  DUP * ;       \ creates the word SQUARE
7 SQUARE .              \ prints 49
```

## More details

- **Learning:** from zero to a module stored on the board. [Programming in Forth](docs/en/programming.md).
- **Editor:** from the test on the PC to storing on the board, with images. [The editor](docs/en/editor.md).
- **Boards:** a page for each one, with pins and limits. [Boards](docs/en/boards.md).
- **Wi-Fi:** over the cable, or from the phone on the ESP32 and the ESP32-C3. [Connecting the board to Wi-Fi](docs/en/wifi.md).
- **ESP-Mosaico in detail:** performance, apps and the board's AI. [AIA-FORTH on the ESP-Mosaico](docs/en/mosaico.md).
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
