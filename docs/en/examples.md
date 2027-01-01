# Real examples

English · [Português](../pt-BR/exemplos.md)

Each example here can be requested from an AI: give it the AI file for your board ([AI guide](ai-guide.md#how-to-put-your-ai-to-work-programming)) and describe what you want.

**The source of these programs:** [source folder](../../source/README.md).

## NOVA: a whole game inside the ESP32

A spaceship game in five parts: opening, asteroid belt, landing, mothership and an ending with the high score.

- It runs entirely inside the ESP32. The image appears in an editor window on the computer (the "virtual screen"), with no display connected to the board, and the keyboard arrows control the ship.
- The five parts take turns in memory with `CHAIN`: only one is loaded at a time. This is how a large program fits on a small board.
- 278 of the game's 280 words run as machine code generated on the board itself, at 16 to 20 frames per second.

## ILLUMINARE: a 2011 panel run by Home Assistant

The control panel for the living room lights dates from 2011: it has no network and only obeys an infrared remote control.

- An ESP32-C3 board with AIA-FORTH sits in front of it, playing the role of the remote control.
- Home Assistant sends the command over Wi-Fi (MQTT), for example "on" or "scene 3", and the board sends the infrared signal to the panel.
- The program is all in Forth, and the board works on its own, without a computer.
- Approved on the final board on December 22, 2026.

The circuit, the program and the Home Assistant configuration: [ILLUMINARE](illuminare.md).

## Catch: a game made by the Mosaico's AI

The board's own AI received the request as text, wrote the game in Forth, tested it, fixed it and saved it as an app with an icon, in 70 seconds. The request and the program, unchanged: [Mosaico](mosaico.md#the-boards-ai-programs-in-forth).

## A program that adapts to the board

The same module runs on any board. With `NEEDS`, it only loads where the resource exists; with `HAS?`, it decides by itself.

```forth
MODULE SOUND
NEEDS MIC                  \ no microphone: stops here (-311)
: LISTEN  ( -- )  MIC-START 500 MIC-LEVEL . . CR MIC-STOP ;
END-MODULE
```

```forth
: SENSE  ( -- )
  S" MIC" HAS? IF  MIC-START 500 MIC-LEVEL . . MIC-STOP
  ELSE  ." this board has no microphone" CR  THEN ;
```

## Motion sensor

The catalog's `IMU` module reads the LSM6DSOX sensor over I2C. On the Arduino Nano RP2040 Connect it comes on the board; on the others, it works with the sensor wired to the I2C.

```forth
IMU-START 500 MS IMU-SHOW
```

| Word | What it returns |
|---|---|
| `IMU-ACCEL ( -- x y z )` | acceleration in mg (1000 = 1 g) |
| `IMU-GYRO ( -- x y z )` | rotation in thousandths of a degree per second |
| `IMU-TEMP ( -- c )` | temperature in hundredths of a degree |

## Infrared

The catalog's `IR` module sends and learns remote control signals (NEC and RC5 protocols), on top of the `RMT` extension. It works on every board that has `RMT` (ESP32, ESP32-C3 and Arduino Nano RP2040 Connect). It needs an infrared LED (with a transistor) on one pin and, to learn, a receiver (TSOP or VS1838) on another.

```forth
38000 33 25 IR-TX          \ 38 kHz carrier on pin 25
5 12 IR-NEC-SEND           \ address 5, command 12
```

| Word | What it does |
|---|---|
| `IR-TX ( hz duty% pin -- )` | prepares sending (38000 33 for NEC, 36000 33 for RC5) |
| `IR-NEC-SEND ( address command -- )` | builds and sends a NEC frame |
| `IR-RC5-FRAME ( address command -- )` | builds an RC5 frame |
| `IR-LEARN ( end-us pin ms -- n )` | waits for a remote control signal for up to ms |
| `IR-NEC-DECODE ( -- address command -1 \| 0 )` | reads the learned frame as NEC |
| `IR-SHOW` | shows the frame |

The pins come from the project's block 0, never from the module.
