# The story of AIA-FORTH

English · [Português](../pt-BR/sobre.md)

## A forty-year dream

Fernando, a systems analyst from Curitiba, met Forth between 1986 and 1988, through the book *Starting Forth* by Leo Brodie, on an Atari. The language fascinated him, but the implementation he had did not match the book, and he never managed to do anything practical with it.

## The return, with a robot

In 2026 he came back to Forth to build a robotic arm with an ESP32. He got far: he learned the stack, created his first words and calibrated the base servo. But the tools of the day made him give up three times: a whole day just to find an editor that worked, crashes, behavior that did not match the standard. The arm went to C++, reluctantly. What remained was the wish: to have a Forth his own way.

## A Forth made with AI, to be used with AI

In October 2026 the project started over from scratch, with the help of Claude and ChatGPT. The name says what it is: **AIA-FORTH**, *Artificial Intelligence Assisted Forth*.

The rules came from the experience of someone who had given up before:
- what is in *Starting Forth* must work as written;
- fixing one word must not erase the others;
- testing on the board must take seconds, with no firmware rebuild;
- the installed program must come back on its own after power-off, with no tricks;
- only modules and small words, no monolithic program;
- the AI must be able to talk to the board, but the safety of the equipment never depends on it.

## Where it got to

- AIA-FORTH runs on the ESP32, the ESP32-C3, the Arduino Nano RP2040 Connect and the ESP-Mosaico, and generates machine code on the board itself. On the ESP32, it beats MicroPython in every [performance](benchmarks.md) test.
- On the [ESP-Mosaico](mosaico.md), it runs inside Espressif's firmware, and the board's AI programs in Forth on its own.
- The first real application, [ILLUMINARE](illuminare.md), controls the lights of the house through Home Assistant.
- The [NOVA](examples.md#nova-a-whole-game-inside-the-esp32) game shows a large program running on a small board.

And the robot, which started it all, is still on the horizon: now in Forth.
