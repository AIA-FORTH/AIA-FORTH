# AI guide: writing a Forth module or a C/C++ extension

English · [Português](../pt-BR/guia-para-ia.md)

## How to put your AI to work programming

**You don't need to know Forth. With the AI file, your AI does.**

Give the AI the **AI file** for your board, together with your request. It is a single file with everything it needs: the obligations, all the words with their stack effects, the words that **do not** exist in AIA-FORTH (with the replacement for each), a template module, a board simulator for testing on the PC and the delivery format.

| Board | AI file |
|---|---|
| ESP32 | [aia-forth-for-ai-esp32.md](ai/aia-forth-for-ai-esp32.md) |
| ESP-Mosaico (ESP32-S31) | [aia-forth-for-ai-mosaico.md](ai/aia-forth-for-ai-mosaico.md) |
| ESP32-C3 SuperMini | [aia-forth-for-ai-esp32-c3.md](ai/aia-forth-for-ai-esp32-c3.md) |
| Arduino Nano RP2040 Connect | [aia-forth-for-ai-nano.md](ai/aia-forth-for-ai-nano.md) |

The file also comes in the installation package, in the `ia` folder.

### Text ready to give your AI

Attach the AI file (or say which folder it is in), copy the text below and change only the first line:

```
What I want: a game where I tap a square that runs away, with the score on the screen.

Write it in AIA-FORTH for my board. I am not a programmer.
1. Before writing, read the whole AI file I gave you. It says which words exist, which do not and how to test.
   Do not use what you know from other Forths.
2. Work in this order: write, test on the PC with aia-forth.exe and the simulator in the file, fix, deliver.
3. You may: read the AIA-FORTH files, create files in this project's folder and run aia-forth.exe.
4. You may not, without my "go ahead": send a program to the board, open the serial port, flash firmware, delete files.
5. Never write a password in a file and never invent one.
6. If a word is missing or the board does not have what I asked for, stop and tell me. Do not improvise.
7. At the end, say what you tested on the PC, what I need to check on the board and the steps to put the program on it.
Answer in plain English, without technical terms.
```

A program always takes this path: **the AI writes → tests on the PC → you put it on the board and check → only then store it for good.**

**On the ESP-Mosaico there are two possible AIs.** The board's own AI writes and tests right on it, and is good for small programs
([how to ask](mosaico-board-ai.md)). For a larger program, use the AI on your computer with the file above.

### Recommended: an AI with access to your computer

Antigravity, Claude Code, Codex, Cursor and similar. The AI reads the file, writes the module, runs it in `aia-forth.exe` with the simulated board, fixes it and only then delivers.

### Prefer the most obedient mode

To write modules, a fast model with **low reasoning effort** tends to do better than the most "thinking" one: it follows the AI file to the letter and delivers the simplest thing that meets the request. In tests, the free model at the lowest effort delivered the simplest and most faithful code; a stronger reasoning model got the syntax right but invented an architecture nobody asked for and brought defects with it. If your AI lets you choose, start with the fast mode and only raise the effort if it gets stuck.

### AI in the browser

Attach the file to the conversation. The AI checks the module on paper only and says so in the delivery. Before sending it to the board, run the module in `aia-forth.exe` with the board simulator (section 8 of the AI file) and take the errors back to the AI.

### Why testing makes a difference

The same request (the modules of a robot: servo, arm, tricycle, MQTT and block 0) was given to three AIs, and each delivery was checked in `aia-forth.exe`:

| AI | Result |
|---|---|
| with access to the computer, testing in `aia-forth.exe` | correct, simple and faithful to the request |
| with access to the computer, testing in `aia-forth.exe` | correct syntax and passing tests, but an overly complicated design and 3 behavior defects |
| in the browser, checking on paper only | 7 defects; after the fix, still 1 silent one (the MQTT command arrived and was not executed) |

Testing catches syntax and stack errors; the simple design comes from the rules in the AI file ("prefer the simplest", "the command word acts immediately").

### The AI's safety on your computer

The file tells the AI to write only in the project folder, never delete files and never flash firmware or open the serial port without your "go ahead".

## Reference for readers

The rest of this page is the reference for people: rules, hardware words, Forth examples and C/C++ extensions. C/C++ hook version: **`aia.h` API 1**.

---

## 1. What AIA-FORTH is, in 10 lines

- A **Forth** system (ANS standard) for microcontrollers: ESP32, ESP32-C3, Nano RP2040 Connect (and others on the way).
- **A single AIA-FORTH:** the same program runs on any board; only the pin numbers change.
- Three layers:
  1. **C core** (each board's part in C++, because of the Arduino libraries): interpreter, compiler, `COMPILE-NATIVE` (generates machine code on the board).
  2. **Base** (Forth, open): `IF`, `DO`, `VARIABLE`, `.`, blocks...
  3. **Modules** (Forth, open): sensors, accessories, applications. **This is where almost everything is done.**
- Hardware that demands microseconds or a special peripheral enters as a **C/C++ extension** (section 6),
  compiled into the firmware. From the outside, it becomes ordinary Forth words.
- **32-bit** cell; true = **-1**, false = **0**; upper case = lower case.

## 2. Golden rules (valid for both paths)

1. **Forth whenever possible.** C/C++ only for what is sensitive: microsecond pulses, video, radio,
   a ready-made vendor library.
2. **Words in English, in capitals,** with a subject prefix: `GAS-LEVEL`, `LUX-START`, `IR-SEND`.
3. **The unit is the module:** `MODULE NAME` ... `END-MODULE`. File `name.fs` (lowercase).
4. **Pins and calibration are never fixed in the module.** The module declares a `VARIABLE` (e.g.: `LDR-PIN`);
   the project's **block 0** (the board's ".INI") writes the number: `26 LDR-PIN !`.
   Reason: at boot, modules load **before** block 0; a constant from block 0 would not exist yet.
5. **`NEEDS RESOURCE` on the second line** of the module (`NEEDS ADC`, `NEEDS I2C`, `NEEDS RMT`): without the
   resource, loading stops with -311 and nothing of the module is left half done. `RESOURCES` shows the resources.
6. **Errors by code, with `THROW`** (table in section 7). No text in C; in Forth, text only to show a result.
7. **Never hang the board:** a long loop calls `PAUSE` (or `MS`, which already yields). Wi-Fi, MQTT and
   console keep being served.
8. **Stack comment on every word:** `( input -- output )`.

## 3. Additional AIA-FORTH commands (beyond ANS)

AIA-FORTH follows ANS; below is what it has in addition. The full description of each word is in the glossary.

| Subject | In AIA-FORTH |
|---|---|
| Module | `MODULE NAME` ... `END-MODULE`; `INSTALL NAME` writes to flash and puts it in boot; `UNINSTALL NAME` takes it out of boot (the file stays, for `OVERLAY`/`RUN`) |
| Native | `COMPILE-NATIVE NAME`: after testing, it becomes machine code and is stored (text together) |
| Overlay | `OVERLAY NAME` loads a stored module; `END-OVERLAY` gives all the memory back. Inside a definition, through `EVALUATE` (section 5.4) |
| Application | module with the word `MAIN`; `RUN NAME` = overlay + `MAIN` + give back; `CHAIN NAME` swaps module (stages) |
| Resources | `NEEDS X` (stops loading), `S" X" HAS? ( -- flag )`, `RESOURCES` |
| Time | `MS ( u -- )` waits while yielding; `MS-TICKS ( -- u )` milliseconds since boot; `PAUSE` |
| Errors | `CATCH`/`THROW`; an error **does not clear** the stack (it goes back to what it was before the line) |
| Return stack | `>R`/`R>` checked: imbalance is refused at compile time (-291 to -293) |

**Cautions for those coming from other Forths:**

| Subject | In AIA-FORTH |
|---|---|
| Do not exist | `FOR NEXT` (use `DO LOOP`), `REMEMBER`/autoexec (use `INSTALL`), editor on the board |
| `S"` | two text areas: a word gets **at most two** typed `S"` texts |
| `I`, `J`, `DO` | only inside `: ... ;` |

## 4. Hardware words (the same on all boards)

Pins by the **chip number** (GPIO). Board without the resource: the word exists and gives **-310** when used.

| Word | Stack | Note |
|---|---|---|
| `GPIO-OUTPUT` `GPIO-INPUT` `GPIO-PULLUP` `GPIO-PULLDOWN` | `( pin -- )` | |
| `GPIO!` | `( value pin -- )` | 0 = low |
| `GPIO@` | `( pin -- flag )` | -1 high, 0 low |
| `GPIO-VALID?` | `( pin -- flag )` | can the pin be used on this board? |
| `ADC@` | `( pin -- 0..4095 )` | Nano: GPIO 26..29 (A0..A3) |
| `ADC-MV@` | `( pin -- mV )` | |
| `ADC-OFF` | `( -- )` | releases the ADC pins |
| `PWM-SETUP` | `( freq bits pin -- )` | |
| `PWM!` | `( value pin -- )` | 0 .. 2^bits-1 |
| `PWM-STOP` | `( pin -- )` | |
| `I2C-OPEN` | `( hz -- )` | 100000 or 400000 |
| `I2C-FOUND?` | `( addr -- flag )` | does anyone answer at that (7-bit) address? |
| `I2C-WRITE` `I2C-READ` | `( a n addr -- )` | n bytes from/to memory |
| `I2C-REG!` | `( value reg addr -- )` | 8-bit register |
| `I2C-REG@` | `( reg addr -- value )` | |
| `RMT-TX-SETUP` | `( hz duty% pin -- )` | exact pulses; hz = 0 without carrier, duty% always from 1 to 99 (`0 50 pin`) (RMT extension) |
| `RMT-SEND` | `( a n -- )` | n cells: +µs high, -µs low; waits until finished |
| `RMT-RX-SETUP` `RMT-LISTEN` `RMT-READ` | `( end-us pin -- )` `( -- )` `( a cap -- n flag )` | receiving a frame |
| `RMT-TX-OFF` `RMT-RX-OFF` | `( -- )` | |
| `RGB-SETUP` `RGB!` `RGB-SHOW` `RGB-OFF` | `( n pin -- )` `( r g b i -- )` `( -- )` `( -- )` | colored LEDs; only on the ESP-Mosaico |
| `TOUCH@` `TOUCH-OFF` | `( pin -- flag )` `( -- )` | touch keys; only on the ESP-Mosaico |
| `SCREEN-CLEAR` `SCREEN-RECT` `SCREEN-TEXT` `SCREEN-SHOW` | `( color -- )` `( x y width height color -- )` `( x y a n color -- )` `( -- )` | 320 × 240 screen, 16 colors; `SCREEN-SHOW` once per frame. On the Mosaico, `NEEDS SCREEN`; on the other boards, the `SCREEN` module |
| `SCREEN-TOUCH` | `( -- x y true \| false )` | finger on the screen; ESP-Mosaico only |
| `SAVE-APP` | `( a1 n1 a2 n2 -- )` | puts a `.fs` file on the menu, with its icon; ESP-Mosaico only |
| `RECURSE` | inside a definition | the word calls itself; using its own name gives -13. As the last word, down to about 60 levels; for more, `BEGIN` |
| `WIFI-JOIN` `.WIFI` `MQTT-JOIN` `MQTT-PUB` `MQTT-SUB` `MQTT-READ` | see the glossary | network |

## 5. Forth examples (all tested on the board)

### 5.1 Analog sensor: LDR (light)

```forth
\ LDR: ambient light through a divider with an LDR on an ADC pin.
\ Project block 0:  26 LDR-PIN !  30 LDR-DARK !
MODULE LDR
NEEDS ADC
VARIABLE LDR-PIN
VARIABLE LDR-DARK  0 LDR-DARK !
: LDR-RAW  ( -- n )  LDR-PIN @ ADC@ ;
: LDR-MV  ( -- mv )  LDR-PIN @ ADC-MV@ ;
: LDR-PERCENT  ( -- 0..100 )  LDR-RAW 100 4095 */ ;
: LDR-DARK?  ( -- flag )  LDR-PERCENT LDR-DARK @ < ;
END-MODULE
```
On the board: `26 LDR-PIN !  30 LDR-DARK !` and `LDR-RAW . LDR-MV . LDR-PERCENT . LDR-DARK? .` → `152 189 7 -1`.
The same mold serves the gas sensor (MQ-2/MQ-135) and the SCT-013 clamp (this one with many readings per cycle).

### 5.2 I2C sensor: BH1750 (lux)

```forth
\ LUX: BH1750 light sensor on the I2C, address 23 (hex) = 35.
MODULE LUX
NEEDS I2C
35 CONSTANT LUX-ADDR
CREATE LUX-BUF 2 ALLOT
: LUX-CMD  ( byte -- )  LUX-BUF C!  LUX-BUF 1 LUX-ADDR I2C-WRITE ;
: LUX-START  ( -- )  100000 I2C-OPEN  LUX-ADDR I2C-FOUND? 0= IF -297 THROW THEN  1 LUX-CMD  16 LUX-CMD ;
: LUX@  ( -- lux )  LUX-BUF 2 LUX-ADDR I2C-READ  LUX-BUF C@ 8 LSHIFT LUX-BUF 1+ C@ OR  10 12 */ ;
END-MODULE
```
Without the sensor connected: `' LUX-START CATCH .` → `-297` (the program goes on). The same mold holds for the
RTC clock (DS3231, 0x68), the 16×2 LCD with an I2C board (PCF8574, 0x27) and the motion sensor (see `imu.fs`).
The sensor's address belongs to the chip itself, so it can be a constant; the pin cannot.

### 5.3 Application with `MAIN`, run by `RUN`

```forth
MODULE REPORT
NEEDS ADC
: REPORT-LINE  ( pin -- )  DUP . ." mV " ADC-MV@ . CR ;
: MAIN  ( -- )  ." report" CR  26 REPORT-LINE  27 REPORT-LINE ;
END-MODULE
```
Store it without taking up memory: `INSTALL REPORT` and `UNINSTALL REPORT`. Run it whenever you want: `RUN REPORT`
(loads, runs `MAIN`, gives the memory back; after that `MAIN` no longer exists: -13).

### 5.4 Overlay: heavy, occasional routine, with the result saved beforehand

Typical use: calibrating, diagnosing all the sensors, generating a report. The routine stays in flash and only
takes memory while it runs.

```forth
\ 1) the heavy module, stored outside boot
MODULE GASCAL
NEEDS ADC
VARIABLE GASCAL-PIN
: GASCAL-MEASURE  ( -- average )  0  64 0 DO  GASCAL-PIN @ ADC@ +  5 MS  LOOP  64 / ;
END-MODULE
INSTALL GASCAL
UNINSTALL GASCAL

\ 2) in the resident program: the result variable exists BEFORE the overlay
VARIABLE GAS-ZERO
: CALIBRATE  ( pin -- )
  S" OVERLAY GASCAL  GASCAL-PIN !  GASCAL-MEASURE GAS-ZERO !  END-OVERLAY" EVALUATE ;
```
On the board: `26 CALIBRATE GAS-ZERO @ .` → `741`; afterwards, `GASCAL-MEASURE` no longer exists (-13) and the memory is back.
Rules: the result goes to a variable created **before** the `OVERLAY` (or a block/file); inside a
definition, `OVERLAY` only with `EVALUATE`; up to 4 overlays one inside the other; `END-OVERLAY` never from inside the overlay itself (-282).

### 5.5 Monitoring loop that does not hang the board

```forth
: MONITOR  ( -- )
  BEGIN
    LDR-PERCENT .  GAS-ZERO @ .  CR
    1000 MS                       \ waits 1 s while yielding (Wi-Fi, MQTT, console keep going)
  KEY? UNTIL ;                    \ any key stops it (the key is left for the console; KEY DROP consumes it)
```
On the board: one line per second (`13 741`) until a key arrives.

### 5.6 Protocol in Forth on top of the RMT extension: the `IR` module

The complete module is in `modulos/ir.fs` in the package (NEC, RC5, learn, decode). Excerpt:
```forth
: NEC-BIT  ( f -- )  560 IR+  IF -1690 ELSE -560 THEN IR+ ;
: NEC-BYTE  ( b -- )  8 0 DO DUP I RSHIFT 1 AND NEC-BIT LOOP DROP ;
```
On the board: `5 12 IR-NEC-FRAME IR-NEC-DECODE . . .` → `-1 12 5`; with the LED on pin 25,
`38000 33 25 IR-TX  5 12 IR-NEC-SEND` takes 68 ms. The HC-SR04 ultrasonic sensor follows the same path
(trigger pulse with `RMT-SEND`, echo measured with `RMT-READ`).

## 6. C/C++ extension (only for what is sensitive)

### 6.1 What exists

<!-- code-2 (014): the kit for compiling extensions (core as a precompiled library for each board + aia.h + compilar.py) is a decision in section 11 of DEFINICOES and is not yet in the package. -->
- Folder `extensoes/<NAME>/` with:
  - `extensao.json` (the card);
  - the `.c`/`.cpp` source (or the vendor's ready-made `.a` library);
  - optional: the Forth part (`.fs`), installed as a module.
- Compile: `python -I compilar.py --placa c3 --extensao extensoes/<NAME>`
  (boards: `c3`, `esp32`, `nano`). The `RMT` extension already comes in by itself; `--sem-rmt` leaves it out.
- The name becomes a resource: `NEEDS NAME`, `S" NAME" HAS?`, `RESOURCES`.
- The extension only includes **`aia.h`**. Nothing else of the core is visible.

### 6.2 The `extensao.json` card

```json
{
  "name": "DEMO",
  "version": "1.0.0",
  "api": 1,
  "description": "Minimal example of a C/C++ extension.",
  "boards": { "c3": ["demo.cpp"], "esp32": ["demo.cpp"], "nano": ["demo.cpp"] },
  "libraries": [],
  "words": [ "TWICE ( n -- 2n )", "SUM-CELLS ( addr n -- sum )" ]
}
```
- `name`: capitals, the same as the folder name. `api`: the version of `aia.h` used.
- `boards`: the accepted boards and each one's files (one `.cpp` per chip family, if the hardware differs; the `RMT` extension has `rmt_esp32.cpp` and `rmt_rp2040.cpp`).
- `libraries`: Arduino library folders, relative to the extension (e.g.: `["lib/LoRa"]`). A `.a` goes directly in `boards`.

### 6.3 The API (`aia.h`, version 1)

| Function | What for |
|---|---|
| `aia_args(t, in, out)` | **first line of every word**: checks in items on the stack and room for out |
| `aia_pop(t)`, `aia_push(t, v)` | pop and push the stack (`aia_cell` = int32) |
| `aia_throw(code)` | error, like `THROW` (does not return) |
| `aia_addr(a, bytes)` | C pointer to Forth memory, checked (-9 if outside) |
| `aia_fetch(a)`, `aia_store(a, v)` | checked `@` and `!` |
| `aia_text(a, n, dst, cap)` | Forth `( a n )` text to a C string |
| `aia_pin(t)` | pops a pin from the stack and checks it (-295) |
| `aia_pin_valid(p)` | can the pin be used on this board? |
| `aia_pin_claim(p, tag)`, `aia_pin_release(p)` | marks the pin as the extension's (GPIO/PWM/ADC refuse with -296) |

### 6.4 Complete template (tested: `extensoes/DEMO/demo.cpp`)

```cpp
#include "aia.h"

static void p_twice(aia_task *t) {
    aia_args(t, 1, 1);
    aia_push(t, 2 * aia_pop(t));
}
static void p_sum_cells(aia_task *t) {
    aia_args(t, 2, 1);
    aia_cell n = aia_pop(t), a = aia_pop(t);
    if (n < 0 || n > 4096) aia_throw(-295);   /* check the values BEFORE using them */
    aia_addr(a, n * 4);                       /* is the whole block in memory? */
    aia_cell soma = 0;
    for (aia_cell i = 0; i < n; ++i) soma += aia_fetch(a + 4 * i);
    aia_push(t, soma);
}
static void p_demo_pin(aia_task *t) { aia_args(t, 1, 0); aia_pin_claim(aia_pin(t), 1); }
static void p_demo_free(aia_task *t) { aia_args(t, 1, 0); aia_pin_release(aia_pin(t)); }

static const aia_word words[] = {
    { "TWICE", p_twice }, { "SUM-CELLS", p_sum_cells }, { "DEMO-PIN", p_demo_pin }, { "DEMO-FREE", p_demo_free },
};
AIA_EXTENSION(DEMO) = { AIA_API_VERSION, "DEMO", words, sizeof words / sizeof words[0], 0 };
```
On the board: `21 TWICE .` → `42`; `CREATE V 1 , 2 , 3 , 40 ,  V 4 SUM-CELLS .` → `46`; negative size → `-295`; empty stack → `-4`;
`25 DEMO-PIN` and then `25 GPIO-OUTPUT` → `-296`; nonexistent pin → `-295`.

### 6.5 C/C++ rules

1. Every word starts with `aia_args`, checks **all** the values and only then touches the hardware.
2. No text for the person: only error codes. No `Serial.print`.
3. **Static** buffers (no `malloc` inside words); maximum size checked (-298).
4. A word that waits (sending a frame) has a maximum time; a long wait is split up and controlled by Forth (with `PAUSE`).
5. Interrupts: only store data in `volatile` variables; the word hands it to Forth, with `noInterrupts()`/`interrupts()` around the read.
6. One file per chip family, guarded by `#if defined(ARDUINO_ARCH_ESP32)` or `#if defined(ARDUINO_ARCH_RP2040)`.
7. If the resource has **standard words** (today: `RMT-*`), use exactly the same names and stack effects: the Forth module runs the same on all boards.
8. The protocol (what the pulses or bytes mean) goes in a **Forth module** on top of the extension, not in C.

## 7. Error codes

| Code | When |
|---|---|
| -4 / -3 | stack empty / full |
| -9 | address outside memory |
| -13 | unknown word |
| -295 | invalid value or pin |
| -296 | busy, off or not yet prepared |
| -297 | the hardware (or the network) failed; nobody answered |
| -298 | too large / does not fit |
| -310 | this board does not have this resource |
| -311 | the module needs a resource the board does not have (`NEEDS`) |
| -280 to -284 | wrong use of `OVERLAY` |

## 8. How to test

1. **PC, without a board:** the package's `aia-forth.exe` runs Forth; hardware words give -310, the rest works.
2. **Board, through the editor (AIA-FORTH-CONSOLE):** open the `.fs` and **Save** (Ctrl+S): the module goes to the board's RAM; test each word with `CATCH`.
3. Always test: empty stack (-4), invalid value (-295), resource off (-296), accessory missing (-297), and an empty `.S` at the end.
4. Only then: `INSTALL NAME` and, if it is fast enough interpreted, nothing more; if you need speed, `COMPILE-NATIVE NAME`.

## 9. What to deliver (the AI's checklist)

- [ ] Forth module `name.fs`: comment header (what it is, wiring, block 0), `MODULE`, `NEEDS`, words with stack comments, `END-MODULE`.
- [ ] No fixed pin; `VARIABLE` + a line for block 0.
- [ ] Errors with the codes from section 7.
- [ ] Long loops with `MS` or `PAUSE`.
- [ ] If there is C/C++: folder with `extensao.json`, source per chip family, only `aia.h`, the rules of 6.5.
- [ ] Line for `catalog.txt`: `NAME  short description (needs ...)`.
- [ ] How to test on the board, with the expected results.
