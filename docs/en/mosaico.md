# AIA-FORTH on the ESP-Mosaico

English · [Português](../pt-BR/mosaico.md)

AIA-FORTH runs **inside the factory firmware** of the ESP-Mosaico (ESP32-S31, RISC-V), next to Lua. The screen, the camera, Lua, the apps and the board's AI keep working. What comes in is a language that you test word by word, that becomes machine code on the board itself, and that the Mosaico's AI already knows how to use.

| | |
|---|---|
| Espressif firmware | 0.6.0 |
| AIA-FORTH firmware measured here | v19, installed on December 23, 2026 |
| Forth memory | 128 KB, in PSRAM |
| Room for machine code | 72 KB |
| Where programs live | in the NAND memory, `/aia` folder |

Pins, limits and resources: [Boards](boards.md#esp-mosaico-esp32-s31).

## Performance: the same calculation in AIA-FORTH and in Lua

The 8 queens, all 92 solutions, with the same method in both languages. Calculation only, no screen. Measured on the Mosaico on December 23, 2026, with firmware v19, in three alternating rounds without restarting the board.

| 8 queens, 92 solutions | Measurements | Median | Lowest and highest |
|---|---:|---:|---:|
| **AIA-FORTH native** (`COMPILE-NATIVE`) | 12 | **18.4 ms** | 18.4 and 18.6 |
| AIA-FORTH interpreted | 9 | 181.7 ms | 181.3 and 185.0 |
| Lua from the factory firmware | 12 | 306.5 ms | 306.2 and 334.6 |

In this calculation, native code is **16.7 times faster than Lua** and 9.9 times faster than interpreted AIA-FORTH. It is a single test, of arithmetic and loops: it says nothing about drawing on the screen, networking or sound. In the previous version (v17), without native code, Lua won: 325 ms against 485 ms.

The program in AIA-FORTH:

```forth
CREATE Q 8 CELLS ALLOT
VARIABLE SOL
: SAFE? ( r c -- f )
  OVER 0 ?DO
    I CELLS Q + @ OVER - ABS
    DUP 0= SWAP 3 PICK I - = OR IF 2DROP UNLOOP FALSE EXIT THEN
  LOOP 2DROP TRUE ;
: FOUND ( -- ) 1 SOL +! ;
: TRY ( r -- )
  DUP 8 = IF DROP FOUND EXIT THEN
  8 0 DO
    DUP I SAFE? IF I OVER CELLS Q + ! DUP 1+ RECURSE THEN
  LOOP DROP ;
: SOLVE ( -- ) 0 SOL ! 0 TRY ;
: BENCH ( n -- ) MS-TICKS SWAP 0 DO SOLVE LOOP MS-TICKS SWAP - . SOL @ . ;
```

The same in Lua:

```lua
local system = require("system")
local q, sol = { 0, 0, 0, 0, 0, 0, 0, 0 }, 0
local function safe(r, c)
    for i = 0, r - 1 do
        local d = math.abs(q[i + 1] - c)
        if d == 0 or d == r - i then return false end
    end
    return true
end
local function found() sol = sol + 1 end
local function try(r)
    if r == 8 then found() return end
    for c = 0, 7 do
        if safe(r, c) then q[r + 1] = c try(r + 1) end
    end
end
local function solve() sol = 0 try(0) end
local t = system.millis()
for _ = 1, 5 do solve() end
print(system.millis() - t, sol)
```

To repeat it: store the first one as `queens.fs` in the `/aia` folder and, on the Mosaico's USB console:

```
forth INCLUDE queens.fs
forth 3 BENCH
forth COMPILE-NATIVE SAFE?
forth COMPILE-NATIVE FOUND
forth COMPILE-NATIVE TRY
forth COMPILE-NATIVE SOLVE
forth 20 BENCH
```

`BENCH` shows the total time and the number of solutions (92). Divide the time by the number of rounds.

### Memory

The two systems use memory in different ways, and overall Lua uses less on the Mosaico. Measured on December 23, 2026, with firmware v17:

| | AIA-FORTH | Lua |
|---|---:|---:|
| saved program, calculation only | 507 bytes | 745 bytes |
| extra memory with the calculation loaded | 568 bytes | about 2 KB |
| external memory (PSRAM) needed to run | 147,456 bytes, always reserved | about 80,500 bytes, only while a program runs |

## `COMPILE-NATIVE`: machine code on the board

`COMPILE-NATIVE` works on the Mosaico as on the other boards: write and test interpreted; once it is ready, compile. The result is the same; only the time changes.

- **A loose word** (`COMPILE-NATIVE SOLVE`) stays native until Forth restarts.
- **A module** (`COMPILE-NATIVE name`) is stored and comes back native after power-off. Checked on the board: 19.0 ms for the 8 queens, before and after restarting.
- **Errors are still errors.** A native word with an empty stack gives -4, and Forth stays alive.
- **An endless loop stops** with the `aia_forth_stop` tool, in native code too.
- If the board goes down because of a serious error, modules run interpreted on the next start.

The code generator is the RISC-V family one, the same as on the ESP32-C3. How to use it: [Glossary](glossary.md#15-compile-native-machine-code-on-the-board).

## Programming the Mosaico

1. **On the USB console:** `forth 2 3 + .` → `5  ok`. Each line takes up to 31 words; a longer program goes in a file.
2. **With a file:** write in the editor on the PC, test in `aia-forth.exe` and send the `.fs` to the `/aia` folder through the board's page in the browser. On the screen, the **AIA-FORTH** icon lists the files and runs each one with a tap.
3. **With the board's own AI:** see below.

### The board's AI programs in Forth

The firmware gives the Mosaico's AI the guide, the glossary and four tools:

| Tool | What it does |
|---|---|
| `aia_forth_eval` | runs a piece of Forth and returns what was printed, with the error, if any |
| `aia_forth_stop` | stops a program that is still running |
| `aia_forth_restart` | restarts Forth |
| `aia_forth_app_save` | saves the program as an app with an icon |

So it writes, tests on the board itself, reads the error, fixes it and only then saves. The request below was pasted into the Mosaico's Web Chat on December 22, 2026:

```
Use the aia_forth skill. Do not use other agents. Do not read guide.md or the glossary.
Write a short AIA-FORTH game, at most 30 lines, and save it with aia_forth_app_save: app_id "catch", display_name "Catch".
First line: NEEDS SCREEN. Last line: MAIN.
A red square is on the screen. When a new touch is inside the square, the square moves to another place and the score goes up by 1. A touch outside the square does nothing.
Show the score as a white bar at the top that grows with each point.
At 5 points, fill the screen with green. The next touch starts again.
If there is no random word, calculate the next place with simple arithmetic.
If this is too big for you, say so in one sentence and stop.
Answer in Portuguese, in one sentence.
```

In 70 seconds, the board's AI wrote, tested, solved a stack error on its own and saved this game, copied here unchanged. It was checked on the screen:

```forth
NEEDS SCREEN
VARIABLE SX VARIABLE SY VARIABLE SC VARIABLE SD VARIABLE TX VARIABLE TY VARIABLE TP VARIABLE TF VARIABLE ST
: RAND SD @ 9 * 13 + 255 AND SD ! ;
: NEWPOS RAND SD @ 37 * 7 MOD 40 * SX ! RAND SD @ 53 * 5 MOD 40 * 40 + SY ! ;
: TOUCH SCREEN-TOUCH IF TY ! TX ! -1 ELSE 0 THEN TF ! ;
: INBOX? TX @ SX @ >= TX @ SX @ 40 + < AND TY @ SY @ >= AND TY @ SY @ 40 + < AND ;
: FRAME 0 SCREEN-CLEAR SX @ SY @ 40 40 4 SCREEN-RECT 0 0 SC @ 20 * 10 15 SCREEN-RECT SCREEN-SHOW ;
: PLAY TF @ TP @ 0= AND IF INBOX? IF SC @ 1 + SC ! NEWPOS THEN THEN SC @ 5 >= IF 1 ST ! THEN ;
: RESET TF @ TP @ 0= AND IF 0 SC ! NEWPOS 0 ST ! THEN ;
: LOGIC TOUCH ST @ 0= IF FRAME PLAY ELSE 2 SCREEN-CLEAR RESET THEN TF @ TP ! SCREEN-SHOW ;
: GAME 0 SC ! 0 TP ! NEWPOS 0 ST ! BEGIN LOGIC 30 MS AGAIN ;
: MAIN GAME ;
MAIN
```

**Check what it makes.** An earlier program of its own, Tap, worked on the screen but left forgotten numbers on the stack at each touch; this only showed up when testing on the PC with `DEPTH .`, which should give 0.

**What helps:** ask for a small program, with a maximum number of lines; give the first line (`NEEDS SCREEN`) and the last (`MAIN`); say that `IF`, `DO` and `LOOP` only work inside a definition.

**The limit:** a whole game in a single request fails. Ask for it in parts. The AI uses Espressif's free service, which has a daily quota.

## Apps with icons

A Forth program becomes an app in two ways: the **+ ICON** button next to the file in the AIA-FORTH list (tap again to remove), or the AI's `aia_forth_app_save` tool.

- **Where they appear:** on the third page of the main screen, which has five places, next to Interaction. Beyond five, they go to the **Works** screen, *Installed* tab, together with the Lua apps.
- **Icon:** each app has its own copy, which the owner changes through the board's page.
- **Leaving:** drag up from the small bar at the bottom, as in the factory apps.
- **Removing:** `remove_app`, the Mosaico's normal way.

## Screen and touch

The Forth screen has 320 × 240 points and 16 colors; the board scales it to the real screen. These are the same words as the [virtual screen](glossary.md) of the other boards, plus `SCREEN-TOUCH`.

| Word | What it does |
|---|---|
| `SCREEN-CLEAR ( color -- )` | paints the whole screen |
| `SCREEN-RECT ( x y w h color -- )` | filled rectangle |
| `SCREEN-TEXT ( x y a n color -- )` | writes a text |
| `SCREEN-SHOW ( -- )` | shows what was drawn; once per frame |
| `SCREEN-TOUCH ( -- x y true \| false )` | where the finger is |
| `SCREEN-KEY ( -- c )` | the touch as a key: left `a`, right `d`, top `w`, bottom `s`, center space; 0 if there is none |

`SCREEN-BEEP` is accepted, but makes no sound on the Mosaico yet.

Colors: 0 black, 1 blue, 2 green, 3 cyan, 4 red, 5 magenta, 6 brown, 7 light gray, 8 dark gray, 9 light blue, 10 light green, 11 light cyan, 12 light red, 13 pink, 14 yellow, 15 white.

## Interaction board

With the interaction board on the **right** connector and its factory app closed, Forth commands all its parts. Tested on the board on December 11, 2026.

| Part | Words |
|---|---|
| 6 colored LEDs (pin 38) | `6 38 RGB-SETUP`, `( r g b i -- ) RGB!`, `RGB-SHOW`, `RGB-OFF` |
| 2 touch keys (pins 11 and 10) | `11 TOUCH@`, `10 TOUCH@` `( pin -- flag )`, `TOUCH-OFF` |
| infrared LED (pin 47) | `38000 33 47 RMT-TX-SETUP`, `RMT-SEND` |
| light sensor (pin 46) | `46 ADC@`: higher number = darker |
| presence sensor (pin 5) | `5 GPIO@`: -1 = movement |

The keys light the LEDs, one in green and the other in blue:

```forth
NEEDS RGB
NEEDS TOUCH
6 38 RGB-SETUP
: KEY-COLOR ( -- r g b )
  11 TOUCH@ IF 0 255 0 EXIT THEN
  10 TOUCH@ IF 0 0 255 EXIT THEN
  40 0 0 ;
: PAINT ( r g b -- )
  6 0 DO 2 PICK 2 PICK 2 PICK I RGB! LOOP DROP DROP DROP RGB-SHOW ;
: KEYS-DEMO ( -- )
  MS-TICKS 90000 +
  BEGIN KEY-COLOR PAINT 50 MS DUP MS-TICKS - 0< UNTIL
  DROP RGB-OFF TOUCH-OFF ;
KEYS-DEMO
```

## The Mosaico commands other boards

Over ESP-NOW radio, with no router in between, the Mosaico runs words on another board with AIA-FORTH and gets the result back:

```forth
REMOTE esp32 RED-ON          \ lights an LED wired to the ESP32
REMOTE esp32 MS-TICKS .      \ how many ms the other board has been on
```

Measured: 20 calls in 655 ms from the Mosaico to the ESP32. How to set it up: [Boards that talk to each other](modules.md#boards-that-talk-to-each-other-peers-and-peers-call).

## Installing, going back and removing

The installer checks the firmware version, copies the whole flash twice, compares the copies and only then asks whether it may write. It writes the program and the screens; the Wi-Fi and the AI key stay as they are. Step by step: [Getting started](getting-started.md).

- **Going back to what it was:** `restaurar.bat`, from the copy.
- **Removing only the icon and the AI instructions:** `forth --uninstall`. To bring them back: `forth --reinstall`.

**Copy your files before writing firmware.** On December 23, 2026, after a firmware write, the memory that holds the apps and conversations (NAND) came back empty, and the files were restored from the copy made beforehand. Download yours through the board's page.

## What is still missing

| Subject | Status on December 23, 2026 |
|---|---|
| `COMPILE-NATIVE` in the installer package | works on the board with v19; the package still carries the previous version |
| `COMPILE-NATIVE BASE` | not tested on the board |
| native code in programs with screen and radio, or made by the board's AI | not tested |
| overlay, `RUN` and `CHAIN` | not checked on the Mosaico |
| icon drawn by the AI | made, but not tested on the board; not in v19 |
| I2C, Wi-Fi, MQTT and BLE from Forth | the words exist and give -310 |
