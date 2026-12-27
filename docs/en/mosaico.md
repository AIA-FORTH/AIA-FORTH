# AIA-FORTH on the ESP-Mosaico

English · [Português](../pt-BR/mosaico.md)

AIA-FORTH runs **inside the factory firmware** of the ESP-Mosaico (ESP32-S31, RISC-V), next to Lua. The screen, the camera, Lua, the apps and the board's AI keep working. What comes in is a language that you test word by word, that becomes machine code on the board itself, and that the Mosaico's AI already knows how to use.

> [!IMPORTANT]
> **The installation on the ESP-Mosaico was tested on a real board on December 26, 2026**, starting from the factory state,
> including going back to how it was. It was one board only: **back up your ESP-Mosaico first**, the whole flash (16 MB) and
> also the files in the NAND memory (apps, programs, conversations and photos). The installer copies both. Step by step:
> [backup, installation and restore](mosaico-howto.md). The backup contains the Wi-Fi passwords: keep it somewhere safe.

| | |
|---|---|
| Espressif firmware | 0.6.0 |
| AIA-FORTH firmware | v22, written and tested on the board on December 26, 2026, in English and in Portuguese |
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

Repeated on the same day with v21: 19.25 ms native and 305.2 ms in Lua.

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

### The same programs, written by the board's AI

The numbers above come from programs written carefully for the comparison. What if the Mosaico's own AI writes them? On December 23, 2026, with v20, it was given the same request for both languages. The programs were measured with no change at all and no request for fixes:

| 8 queens, programs by the AI | Median (12 measurements) | Lowest and highest |
|---|---:|---:|
| **AIA-FORTH native** | **74.8 ms** | 74.0 and 77.8 |
| Lua | 227.6 ms | 222.2 and 229.8 |
| AIA-FORTH interpreted | 256.7 ms | 256.0 and 259.0 |

- **Running,** native code beats Lua by 3 times. With the AI's new instructions, measured on December 26, it wins by [11 times](mosaico-board-ai.md#to-make-the-program-fast). Without `COMPILE-NATIVE`, Lua wins by a little.
- **Writing it** was easier for the AI in Lua: 15.5 s, against 50.8 s in AIA-FORTH, where it made two mistakes and fixed them by itself.
- **Size:** the Lua file is smaller (456 against 555 bytes); once loaded, AIA-FORTH takes less RAM (668 against 1,509 bytes). Native code uses another 1,216 bytes of flash, measured in the emulator.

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
- **Endless recursion stops too.** Since v21, `: F RECURSE ;` gives -5 in native code, just as when interpreted; before, it froze the board.
- **An endless loop stops** with the `aia_forth_stop` tool, in native code too.
- If the board goes down because of a serious error, modules run interpreted on the next start.

The code generator is the RISC-V family one, the same as on the ESP32-C3. How to use it: [Glossary](glossary.md#15-compile-native-machine-code-on-the-board).

## Programming the Mosaico

1. **On the USB console:** `forth 2 3 + .` → `5  ok`. Each line takes up to 31 words; a longer program goes in a file.
2. **With a file:** write in the editor on the PC, test in `aia-forth.exe` and send the `.fs` to the `/aia` folder through the board's page in the browser. On the screen, the **AIA-FORTH** icon lists the files and runs each one with a tap.
3. **With the AI on your computer:** give it the [AI file for the Mosaico](ai/aia-forth-for-ai-mosaico.md). It writes and tests on the PC before you put the program on the board. [Text ready for the request](ai-guide.md#text-ready-to-give-your-ai).
4. **With the board's own AI:** see below.

### The board's AI programs in Forth

How to ask for a program that is right and fast, with the exact requests and the measurements: [The ESP-Mosaico's AI programming in AIA-FORTH](mosaico-board-ai.md).

The firmware gives the Mosaico's AI the guide, the glossary and five tools:

| Tool | What it does |
|---|---|
| `aia_forth_eval` | runs a piece of Forth and returns what was printed, with the error, if any |
| `aia_forth_stop` | stops a program that is still running |
| `aia_forth_restart` | restarts Forth |
| `aia_forth_app_save` | saves the program as an app with an icon |
| `aia_forth_app_menu` | lists the saved apps and puts each one on the menu or takes it off |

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

**The limit:** a whole game in a single request fails. Ask for it in parts. The AI uses Espressif's free service, which has a weekly quota.

## Apps with icons

A Forth program becomes an app in three ways:

1. **On the screen:** the **+ ICON** button, next to the file in the AIA-FORTH list (tap again to remove).
2. **Through the board's AI:** the `aia_forth_app_save` tool.
3. **In Forth:** `S" game.fs" S" game.icon" SAVE-APP`. The first name is the program, in the `/aia` folder; the second is the icon drawing. In the PC editor, it is the command *Put this program in the Mosaico menu*.

### The menu: 11 places

The menu has **four screens**; swipe sideways. Forth programs start on the third one, next to Interaction, and continue on the fourth. There are 11 places: one for the AIA-FORTH app and 10 for your programs.

- **A full menu does not lose programs.** A new program from the AI is saved, off the menu, and the answer says so. Take one off the menu to make room.
- **Saving the same program again** does not use another place.
- **Every saved program**, on or off the menu, appears in the list of the AIA-FORTH app.
- **When opened**, the program starts with an empty stack: whatever was left behind in the console does not get in the way.
- **Leaving:** swipe up from the small bar at the bottom, as in the factory apps.
- **Removing:** `remove_app`, the normal Mosaico way.

### Drawing the icon

The drawing is a text file that uses the same words as the screen, in an area of 96 × 96 points:

```forth
1 SCREEN-CLEAR
20 20 56 56 14 SCREEN-RECT
36 36 24 24 4 SCREEN-RECT
```

Save it as `game.icon`, next to `game.fs`. The board's AI can draw too. With no drawing, or a faulty one, the AIA-FORTH logo is used. Only `SCREEN-CLEAR` and `SCREEN-RECT` are read: the file does not run as a program, so a bad drawing cannot freeze the board.

## Screen and touch

The Forth screen has 320 × 240 points and 16 colors; the board scales it to the real screen. These are the same words as the [virtual screen](glossary.md#29-screen-and-touch) of the other boards, plus `SCREEN-TOUCH`.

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

- **Going back to what it was:** `restore.bat`, from the copy.
- **Removing only the icon and the AI instructions:** `forth --uninstall`. To bring them back: `forth --reinstall`.

**Your files.** Apps, programs, conversations and photos live in another memory, the NAND, outside the flash copy. The installer copies these files over Wi-Fi before writing, checks them afterwards and puts them back if any is missing. So connect the Mosaico to the same network as the computer before you start.

Why so careful: the factory firmware formats the NAND when it cannot open it, and that happens after about 128 MB have been written, with or without AIA-FORTH. We reproduced the cause on the PC, with the same code, and the AIA-FORTH firmware has fixed it since v20. Going back to an earlier firmware loses the fix: copy your files first.

## What is still missing

| Subject | Status on December 26, 2026 |
|---|---|
| installer packages with v22 | the firmware inside them was tested on a real board; the packages themselves, only on the PC, with a simulated board. The previous package (v21) was installed on a real board on December 26, 2026 |
| choosing modules during the installation, and `put-back.bat` | tested only on the PC, with a simulated board |
| overlay and `CHAIN` | not checked on the Mosaico; `RUN` was tested on the board on December 26, 2026 |
| browser editor, over the cable | tested only with a simulated Mosaico on the PC |
| I2C, Wi-Fi, MQTT and BLE from Forth | the words exist and give -310 |
