# ILLUMINARE: a 2011 light panel in Home Assistant

English · [Português](../pt-BR/illuminare.md)

The panel that controls the living room lights is from 2011. It has no network: it only obeys an infrared remote control. An ESP32-C3 SuperMini board with AIA-FORTH sits in front of it, receives orders from Home Assistant over Wi-Fi and plays the part of the remote.

It is the first real application of AIA-FORTH. Approved on the breadboard on November 8, 2026 and, on December 22, 2026, on the final board: soldered, in its case, on a USB power supply and with no computer.

## The central idea: the message is already the program

```
 Home Assistant   →   MQTT broker   →   ESP32-C3 (AIA-FORTH)   →   panel
 "Scene 3" button      "3 SCENE"         runs  3 SCENE              infrared
                                         answers "ok 3 SCENE"
```

Home Assistant publishes the text `3 SCENE`. To the board, that is a line of Forth: it runs it and answers. There is no message table to translate. A new command is a new word.

The heart of the program:

```forth
: RUN-COMMAND
    -1 BOARD-LED!
    2DUP COMMAND-SIZE ! COMMAND-ADDR !
    ['] EVALUATE CATCH RESULT !
    CLEAR-STACK
    REPORT
    0 RED-LED!  0 BOARD-LED! ;
```

`EVALUATE` runs the received text; `CATCH` picks up any error. A wrong command becomes an answer, not a crash.

## Commands

| Word | What it does on the panel |
|---|---|
| `POWER` | off: turns on at the last scene; on: turns off |
| `1 SCENE` to `8 SCENE` | goes to that scene |
| `NEXT-SCENE` | moves one scene forward |
| `SLEEP-TIMER` | advances the turn-off time |
| `n SEND-COMMAND` | sends code `n` (0 to 63), for testing |

| Sent | Answer |
|---|---|
| `3 SCENE` | `ok 3 SCENE` |
| `9 SCENE` | `error -24 9 SCENE` (scene does not exist) |
| `POWR` | `error -13 POWR` (unknown word) |

In automations, prefer scenes: `3 SCENE` always gives scene 3, while `POWER` toggles.

## From the code to infrared

The panel understands the RC5 protocol, with a 36 kHz carrier. Each frame has 14 bits, and each bit is two halves of 889 µs, one on and one off. The program builds the frame in small words:

```forth
: ADD-BIT  IF 0 ADD-HALF -1 ADD-HALF ELSE -1 ADD-HALF 0 ADD-HALF THEN ;

: BUILD-FRAME
    0 FRAME-SIZE !
    14 0 DO  DUP 13 I - RSHIFT 1 AND ADD-BIT  LOOP
    DROP ;
```

The [`RMT`](extensions.md#example-the-rmt-extension) extension takes care of the exact pulse timing. Each command goes 13 times, one every 114 ms, and the program waits 5 s between commands, because the panel needs it. The whole program is interpreted: speed makes no difference here.

## The circuit

| C3 pin | Connected to | Use |
|---|---|---|
| GPIO 3 | 150 Ω → base of a 2N2222A | infrared LED, with 10 Ω 1 W on 5 V |
| GPIO 0 | red LED, through 470 Ω | on while sending |
| GPIO 4 | yellow LED, through 470 Ω | on: MQTT connected; blinking: Wi-Fi only |
| GPIO 1 | button to GND | tap: restarts; 10 s: erases the stored Wi-Fi |
| GPIO 8 | the board's own LED | on while running a command |
| GPIO 2 | infrared receiver | for learning codes (pending, below) |

A 10 kΩ resistor ties the base of the transistor to GND, so that the LED stays off while the board starts. **Never type `1 3 GPIO!`:** the infrared LED is meant for pulses and would overheat.

## In Home Assistant

Example for `configuration.yaml`; repeat the button for each scene:

```yaml
mqtt:
  button:
    - name: "Panel: on/off"
      command_topic: "illuminare/command"
      payload_press: "POWER"
      retain: false
    - name: "Panel: scene 3"
      command_topic: "illuminare/command"
      payload_press: "3 SCENE"
      retain: false
  sensor:
    - name: "Panel: answer"
      state_topic: "illuminare/result"
```

**Never use `retain: true` on commands.** The broker would deliver the command again at each reconnection, and the lights would change on their own after a power cut.

**Security:** whoever publishes to the command topic runs Forth on the board. Protect the broker with a password and use it only on the local network.

## Starting on its own

Two modules are in the startup list: `ILLUMINARE` and a starter that only calls the main loop:

```forth
MODULE START-ILLUMINARE
RUN-ILLUMINARE
END-MODULE
```

After a power cut, the board comes back, connects and keeps serving. If MQTT goes 10 minutes without connecting while Wi-Fi is fine, it restarts itself.

## Tested and pending

| | Status |
|---|---|
| Home Assistant turning scenes on and off, on the final board | tested on December 22, 2026 |
| Wi-Fi, MQTT, LEDs and infrared on the final board | tested on December 22, 2026 |
| Program on the PC, with simulated parts | tested: frames, repetitions, waits, errors and button |
| Infrared receiver | pending: it picked up no signal; sending does not depend on it |
| Button restarting the final board | the presses were read; the restart is still to be checked |
| Notice that the board went offline | does not exist: the board only reports when it connects |

The board does not know whether the light came on, because the panel does not answer. `ok` means that the signal was sent.
