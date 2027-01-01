# Modules

English · [Português](../pt-BR/modulos.md)

In AIA-FORTH, almost everything is done in **modules**: a sensor, an accessory, an application, a game. A module is Forth text between `MODULE NAME` and `END-MODULE`. You write it in the editor on the PC, send it to the board, test it and keep it. The board compiles the module to machine code right there, without reflashing the firmware.

## Two paths: with your AI or on your own

### With your AI (the fastest way)

You don't need to know Forth to have a module working today. The AI writes and you test on the board.

1. Give the AI the AI file for your board ([AI guide](ai-guide.md#how-to-put-your-ai-to-work-programming)). Recommended: an AI with access to your computer, which tests the module in `aia-forth.exe` before handing it over.
2. Say what you want, with what is connected and where:
   > "I have an MQ-2 gas sensor on pin 34 of an ESP32. I want a module that reads the level every 5 seconds and publishes to MQTT, on the topic casa/gas, when it goes above 2000."
3. Open the module in the editor and click **Save** (Ctrl+S). The editor writes the file on the PC and sends the module to the board's memory.
4. Test the words the AI created by typing in the editor's terminal. If there is an error, send the AI the error number and the line the editor marked in red. It fixes it, and you save again.
5. When it is good, click **INSTALL**, or **COMPILE-NATIVE** if you need speed. Done: the module comes back by itself every time the board powers on.

Even those who know Forth save time this way: the AI makes the draft and you review it. Ask for explanations too ("what does line 4 do?"). It is a good way to learn Forth.

### On your own

- **Already know Forth?** Read the [Glossary](glossary.md) from section 11 on and the "Cautions for those coming from other Forths" table in the [AI guide](ai-guide.md#3-additional-aia-forth-commands-beyond-ans). The rest is standard Forth (ANS).
- **Curious, just starting?** Build the first module below. Then type the examples in sections 1 to 8 of the [Glossary](glossary.md), on the PC (no board) or on the board.

## The first module: blinking the LED

```forth
\ BLINK: blinks an LED.  Project block 0:  2 LED-PIN !
MODULE BLINK
NEEDS GPIO
VARIABLE LED-PIN
: LED-ON   ( -- )  -1 LED-PIN @ GPIO! ;
: LED-OFF  ( -- )   0 LED-PIN @ GPIO! ;
: BLINK  ( n -- )                 \ blinks n times
  LED-PIN @ GPIO-OUTPUT
  0 ?DO  LED-ON 200 MS  LED-OFF 200 MS  LOOP ;
END-MODULE
```

1. In the editor, click **New module**, name it `BLINK`, paste the text and click **Save** (Ctrl+S).
2. Say which pin the LED is on:
   - ESP32 DevKit: `2 LED-PIN !`
   - ESP32-C3 SuperMini: `8 LED-PIN !` (on this board the LED lights with 0: `LED-ON` turns it off, but `BLINK` still blinks the same)
   - Arduino Nano RP2040 Connect: `6 LED-PIN !`
3. Type `5 BLINK`. The LED blinks 5 times.
4. Like it? Click **INSTALL**. The next time the board powers on, `BLINK` will already be there.
5. For the pin to come back by itself too, put `2 LED-PIN !` (with your board's number) in block 0. See below.

Note three habits that hold for every module:
- **Words in English and in capitals,** with the subject first (`LED-ON`, `LED-OFF`).
- **`NEEDS` on the second line:** on a board without the resource, loading stops there and nothing is left half done.
- **The pin in a `VARIABLE`,** never fixed in the module.

## The life cycle of a module

| Step | How | What happens |
|---|---|---|
| Write | in the editor, file `name.fs` (the module name in lowercase) | — |
| Send | **Save** button (Ctrl+S) | writes the file on the PC and sends the module to the board's memory (RAM); on the board, nothing is written to flash |
| Test | type the words in the terminal; **▶ Run** (Ctrl+Enter) sends only the line or the definition where the cursor is; `CATCH` shows an error's code | `' LUX-START CATCH .` → `-297` (sensor off) |
| Fix | edit and save again | the new version replaces the previous one; on error, the line turns red and the previous one stays in force |
| Keep | **INSTALL** | writes the tested text to flash and puts the module in boot |
| Speed up | **COMPILE-NATIVE** | writes text + machine code; at boot, it already comes back native |
| View | `MODULES`, `LIST-MODULE name`, `SEE word` | what is loaded, installed, stored and native |
| Remove from boot | `UNINSTALL name` | leaves boot; the text and the native code stay stored |
| Delete | `DELETE-MODULE name` | deletes the stored module |

Only what is between `MODULE` and `END-MODULE` goes to the board on **Save**. The rest of the file is scratch (it appears dimmed); to run a line of it, use **▶ Run**.

## Pins and calibration in block 0

**Block 0** is the board's parameter file, like an `.INI`. At boot, the board loads the base first, then the installed modules and, **last, block 0**. Therefore:

- the module declares the variable: `VARIABLE LDR-PIN`;
- block 0 writes the number: `26 LDR-PIN !  30 LDR-DARK !`.

This way the same module serves any board and any assembly: only block 0 changes. Block 0 is only written after being tested. If it has an error, the board refuses it and the old one stays. Details in the [Glossary](glossary.md#12-blocks-the-boards-parameters).

## The same module on any board

| Word | Use |
|---|---|
| `NEEDS RESOURCE` | second line of the module: without the resource, it stops with -311 |
| `S" RESOURCE" HAS?` | decides on the spot: `IF ... ELSE ... THEN` |
| `RESOURCES` | shows what this board has |

A word for a resource the board does not have exists anyway and gives -310 when used. Each board's resources are in [Boards](boards.md).

## Overlay: memory only while in use

A large routine of occasional use (calibrating, diagnosing all the sensors, generating a report) does not need to occupy memory all the time. It stays stored in flash and only enters when it is used.

```forth
\ 1) store the module outside boot
MODULE GASCAL
NEEDS ADC
VARIABLE GASCAL-PIN
: GASCAL-MEASURE  ( -- average )  0  64 0 DO  GASCAL-PIN @ ADC@ +  5 MS  LOOP  64 / ;
END-MODULE
INSTALL GASCAL
UNINSTALL GASCAL

\ 2) in the program: the result variable exists BEFORE the overlay
VARIABLE GAS-ZERO
: CALIBRATE  ( pin -- )
  S" OVERLAY GASCAL  GASCAL-PIN !  GASCAL-MEASURE GAS-ZERO !  END-OVERLAY" EVALUATE ;
```

`26 CALIBRATE GAS-ZERO @ .` → `741`. Afterwards, `GASCAL-MEASURE` no longer exists and the memory is back in full.

Rules:
- the result goes to a variable created **before** the `OVERLAY` (or to a block or file);
- inside a definition, `OVERLAY` only with `EVALUATE`;
- up to 4 overlays, one inside the other;
- `END-OVERLAY` never from inside the overlay itself (-282).

The price is the time to load the module from flash each time: 0.05 to 0.15 s on the ESP32. If the module was stored with `COMPILE-NATIVE`, it already enters native.

## Applications: `RUN` and `CHAIN`

A module with the word `MAIN` is an **application**.

- `RUN name` is a **call**: it loads the module, runs `MAIN` and gives the memory back. The caller continues.
- `CHAIN name` is a **swap**: the module that is running leaves memory and the next one enters in its place. It serves to split a large program into parts, like the stages of a game, and always occupies the memory of a single module.
- The data stack passes from one module to the next: this is how the score, the lives and the level travel. Variables created before the first `RUN` also remain valid.
- Both work at the prompt and inside definitions, also in native code.

```forth
MODULE STAGE1
: MAIN  ( score -- score )  10 +  ." stage 1 cleared "  CHAIN STAGE2 ;
END-MODULE

MODULE STAGE2
: MAIN  20 +  ." stage 2 "  RUN BONUS  ." back "  CHAIN FINALE ;
END-MODULE

MODULE FINALE
: MAIN  ." the end, score " . ;
END-MODULE

0 RUN STAGE1        \ stage 1, stage 2 (which calls BONUS and returns), the end
```

Each module is stored as usual: `COMPILE-NATIVE name` and then `UNINSTALL name`.

Measured on the ESP32:

| | STAGE1 | STAGE2 |
|---|---:|---:|
| Text | 272 bytes | 317 bytes |
| Native code | 1,691 bytes | 2,223 bytes |
| Forth memory while loaded | 336 bytes | 632 bytes |
| Load | about 100 ms | about 100 ms |
| Interpreted run | 2,041 ms | 1,871 ms |
| Native run | 10 ms | 218 ms |

That was 400 loads and unloads in a row, always native and without losing memory.

## The catalog over the network (ESP32 and ESP32-C3)

The catalog is a folder served over HTTP on your network, with:
- `catalog.txt`: on each line, the module name and a short description (lines with `\` or `#` are comments);
- a `name.fs` for each module.

The package's `modulos` folder is already in this format. To serve it from your PC, run, inside it:

```
python -m http.server 8377
```

On the board, with Wi-Fi on (see [Connecting the board to Wi-Fi](wifi.md)):

```forth
S" http://address-of-your-pc:8377" CATALOG-SERVER
APPS
```

| Word | What it does |
|---|---|
| `CATALOG-SERVER ( a n -- )` | stores the catalog address |
| `CATALOG` | shows the server's list and what is already on the board |
| `DOWNLOAD name` | fetches `name.fs`, loads, compiles and stores it |
| `APPS` | menu: choose by number; it fetches if needed, runs and returns to the menu |

Use the catalog only on your local network: it is plain HTTP.

The Nano RP2040 Connect cannot download over the network (`DOWNLOAD` gives **-304**), and the ESP-Mosaico does not have the catalog either. On both, choose the modules in the installer or send them from the [editor](editor.md).

## Writing a module for the catalog

```forth
MODULE PRIMES
: COUNT-PRIMES  ( n -- k )  ... ;
: MAIN  ( -- )  ... ;      \ the word that RUN and APPS call
END-MODULE
```

- File `primes.fs`, in lowercase.
- One line in `catalog.txt`: `PRIMES  counts the prime numbers`. If the module needs a resource or accessory, say so in the description: `(needs I2C and a BH1750)`.
- Follow the delivery list in the [AI guide](ai-guide.md#9-what-to-deliver-the-ais-checklist). It holds for people too.

## When the stored native code does not match

New firmware, changed text or a corrupted file: the board warns you and runs the module interpreted, with the same result. To rebuild the native code, use `COMPILE-NATIVE name` with the module loaded. If it came from the catalog, `DOWNLOAD name` again.

## Boards that talk to each other: PEERS and PEERS-CALL

One board runs words on another over radio, with no router: the ESP32 or the S3 is the "brain", and the smaller boards measure and act. Both modules are Forth: you read, change and load them again in seconds, without rebuilding the firmware.

It works on the ESP32, the ESP32-C3 and the [ESP-Mosaico](boards/esp-mosaico.md#examples) (ESP-NOW radio). The Arduino Nano RP2040 Connect does not have this radio.

- `PEERS` (3,020 bytes): **answers**. It goes on every board in the group.
- `PEERS-CALL` (4,016 bytes): **calls** (`REMOTE`). It goes on the board that commands, together with `PEERS`.

### Mind the memory: see how much is left before choosing the board

**Whoever builds the project needs to know the board's memory limit.** The modules occupy Forth memory, and what is left is the room for your program. Measured on the boards, with `UNUSED .`:

| Board | Free without modules | With `PEERS` (answers) | With `PEERS` + `PEERS-CALL` (calls) | When |
|---|---|---|---|---|
| ESP32 | 30,416 bytes | **27,396 bytes** | **23,356 bytes** | December 9, 2026, before version 1.1 |
| ESP32-C3 | 31,260 bytes | about 28,200 bytes (calculated) | **24,200 bytes** | December 29, 2026 |

- **The ESP32-C3 can call too.** With both modules, about 24 KB is left for your program, almost the same as on the ESP32.
- On another board, do the math on the spot: `UNUSED .` before, load the module, `UNUSED .` after.
- `PEERS` stays loaded while it answers (the radio is served all the time), so it does not work as an overlay. With `PEERS` on inside an overlay, `END-OVERLAY` refuses with -314: call `PEERS-OFF` first.

### Example

On the board that answers (`sensor`):

```forth
S" group-1-password" PEER-KEY
S" sensor" PEER-NAME
VARIABLE READING 0 READING ! : MEASURE 1 READING +! READING @ 100 * ;
0 PEERS-ON
```

On the board that calls, with `PEERS` and `PEERS-CALL` loaded, the same password and `0 PEERS-ON`:

```forth
REMOTE sensor MEASURE .
100  ok
```

Each call takes about 22 ms (ESP32 calling the C3). On December 29, 2026, with the C3 calling the ESP32, 20 calls in a row took 0.5 to 0.7 s. The words are in the [Glossary](glossary.md#boards-that-talk-to-each-other-peers-and-peers-call).

## When you need C or C++

Almost never. Sensors, accessories and protocols stay in Forth. C/C++ only for what depends on microseconds or special hardware. See [C/C++ extensions](extensions.md).
