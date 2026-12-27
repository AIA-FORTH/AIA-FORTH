# AIA-FORTH for AI — ESP-Mosaico (single file)

English · [Português](../../pt-BR/ia/aia-forth-para-ia-mosaico.md)

Version 1 · 26/12/2026 (day/month) · AIA-FORTH firmware v22 for the ESP-Mosaico (ESP32-S31). Word list checked with `WORDS` in
`aia-forth.exe` and with the firmware source.

You, the AI, are going to write a program in **AIA-FORTH** for the **ESP-Mosaico** board. AIA-FORTH follows ANS Forth, but **it is not
gforth, Mecrisp or SwiftForth**. This file has everything you need. Do not use your memory of other Forths: **if a word is not in
section 3 or 4, it does not exist.**

This file is for an AI outside the board: on the computer or in the browser. The board's own AI already has its instructions.

---

## 0. Obligations (read before writing a single line)

1. **Work in this order:** write → test on the PC (section 8) → fix → deliver. Only then does the user put it on the board.
2. **Only words from sections 3 and 4**, plus those your own program defines. Before using a word, check its stack effect here.
   Never guess the order of the arguments.
3. **A stack comment on every word you define** `( input -- output )`, and **a stack comment at the end of each line** of the body,
   showing what is on the stack after that line (see the templates in section 7).
4. **In the words you write, at most 3 of your own items in play at the same time.** More than that: split into smaller words or keep
   values in `VARIABLE`s. This **does not limit** calling a ready-made word that takes 5 arguments, such as `SCREEN-RECT`: build the
   arguments right before the call.
5. **Do not say "done" or "tested" without testing the Forth.** Testing a Python or JavaScript version **does not count**.
6. **Stop and ask the user, instead of deciding alone,** when:
   - the request conflicts with a rule in this file (a password in a file, for example);
   - a word is missing to do what was asked (say which, with the stack effect it would have);
   - the request needs something the Mosaico's Forth does not have: sound, camera, Wi-Fi, MQTT, I2C or Bluetooth.

   **A value that is just an adjustment** (color, time, speed, size) **is not a reason to stop:** choose a reasonable value and list it
   in the delivery.
7. **If you act on the user's computer:** write only in the project folder they indicated; never delete files; **never flash firmware,
   never open the serial port and never send anything to the board without their "go ahead".** Testing in the PC's `aia-forth.exe` is
   allowed and expected.
8. **Tell the truth about what you did:** separate what was tested on the PC, what is left to check on the board and what is an
   assumption.

---

## 1. Construction rules

1. **Words in English, in capitals,** with a subject prefix: `BALL-MOVE`, `SCORE-DRAW`. Even if the user writes in another language,
   **the word's name is in English**. Comments and screen texts can be in another language, **without accents**.
2. **One program per file.** File name only with lowercase unaccented letters, digits, `-` and `_`: `tap.fs`.
3. **`NEEDS RESOURCE` before everything**, one per line: `NEEDS SCREEN`, `NEEDS RGB`, `NEEDS ADC`. Without the resource, the program
   stops right there with a clear message (-311). `NEEDS` is only for a **board resource** (section 4), not for another module.
4. **Pins and adjustments at the start of the file,** with a name: `CONSTANT` for what the board fixes (the sensor's pin), `VARIABLE` for
   what the person will want to adjust.
5. **The main word is called `MAIN`** and the program's last line is `MAIN`.
6. **`MAIN` sets every variable to its initial value.** The program can be opened again without restarting the Forth.
7. **Memory created with `ALLOT` does not come zeroed.** Zero it with `ERASE` right afterwards.
8. **Every long loop calls `MS`** (`30 MS` in a game). It lets the rest of the board run and the program be stopped.
9. **In a loop, the stack ends each turn as it started.** One forgotten number per turn fills the stack, and the program crashes after a
   while.
10. **Modular program:** short words (1 to 5 lines), each with one task.
11. **Never clear the whole stack** (`BEGIN DEPTH WHILE DROP REPEAT` or similar).
12. **Prefer the simplest thing that meets the request.** An architecture nobody asked for only after asking.
13. 32-bit integers. **There is no floating point.** Use `*/` for scaling (`value 6 19000 */`).
14. **A password never goes in a file** and you never invent one. The radio group's (`PEER-KEY`) is typed by the user, on the board.

---

## 2. Format: program or module

**Program** (game, demonstration, app with an icon): the usual case. The file runs when the person taps it.

```forth
\ hello.fs
NEEDS SCREEN
: MAIN ( -- )
  1 SCREEN-CLEAR                          \ ( )
  100 110 S" HELLO" 15 SCREEN-TEXT        \ ( )
  SCREEN-SHOW ;                           \ ( )
MAIN
```

**Module** (new words that stay on the board and come back by themselves when it turns on): only if the user asks. The file starts with
`MODULE`, has the `NEEDS` on the second line and does **not** call `MAIN` at the end.

```forth
MODULE LAMP
NEEDS GPIO
VARIABLE LAMP-PIN  4 LAMP-PIN !           \ adjust: the pin the lamp is on
: LAMP-ON ( -- )   LAMP-PIN @ GPIO-OUTPUT  1 LAMP-PIN @ GPIO! ;   \ ( )
: LAMP-OFF ( -- )  LAMP-PIN @ GPIO-OUTPUT  0 LAMP-PIN @ GPIO! ;   \ ( )
END-MODULE
```

The Forth memory on the Mosaico is 128 KB. A module larger than 16 KB does not get through the console: split it.

---

## 3. Core words (all boards)

Words listed without a stack effect follow ANS Forth (e.g.: `+ ( a b -- a+b )`, `. ( n -- )`).
Notation: `n` number, `u` unsigned, `flag` (-1 true, 0 false), `a` address, `a n` text,
`x` anything, `R:` return stack. The top of the stack is the rightmost item.

### 3.1 Stack
| Word | Stack |
|---|---|
| `DUP` | `( x -- x x )` |
| `DROP` | `( x -- )` |
| `SWAP` | `( a b -- b a )` |
| `OVER` | `( a b -- a b a )` |
| `ROT` | `( a b c -- b c a )` |
| `NIP` | `( a b -- b )` |
| `TUCK` | `( a b -- b a b )` |
| `PICK` | `( ... n -- ... x )` 0 = top (`0 PICK` = `DUP`, `1 PICK` = `OVER`) |
| `ROLL` | `( ... n -- ... )` avoid |
| `?DUP` | `( x -- x x | 0 )` |
| `2DUP` `2DROP` `2SWAP` `2OVER` | pairs |
| `DEPTH` | `( -- n )` |
| `>R` | `( x -- )  R: ( -- x )` |
| `R>` | `( -- x )  R: ( x -- )` |
| `R@` | `( -- x )  R: ( x -- x )` only the **top** of the return stack |
| `2>R` `2R>` `2R@` | pairs on the return stack |

**Return stack:** only the top is accessible (`R@`). There is no `R1@`, `R2@`. Inside a word, every
`>R` needs its `R>` (the compiler refuses the imbalance, errors -291 to -293). Inside `DO ... LOOP`
do not use `>R`/`R>` that cross the loop.

### 3.2 Arithmetic and comparisons
`+ - * / MOD /MOD */ */MOD NEGATE ABS MIN MAX 1+ 1- 2* 2/ AND OR XOR INVERT LSHIFT RSHIFT`
`M* UM* UM/MOD SM/REM FM/MOD S>D`

`*/` `( a b c -- a*b/c )` with a 64-bit intermediate result (good for scaling).

Comparisons, all `( a b -- flag )`: `= <> < > U< U> >= <= U>= U<=`
With zero, `( a -- flag )`: `0= 0<> 0< 0>`
`WITHIN ( n lo hi -- flag )` true if lo <= n < hi. `TRUE` `FALSE`.

### 3.3 Memory and data
| Word | Stack |
|---|---|
| `@` `!` | `( a -- x )` `( x a -- )` |
| `C@` `C!` `+!` `2@` `2!` | byte, add to memory, pairs |
| `CELLS` `CELL+` `CHARS` `CHAR+` `ALIGN` `ALIGNED` | sizes (1 cell = 4 bytes) |
| `HERE` `ALLOT` `,` `C,` `UNUSED` | dictionary |
| `VARIABLE name` | creates `( -- a )` |
| `CONSTANT name` | `( x -- )` creates `( -- x )` |
| `VALUE name` · `x TO name` | a value changed with `TO` |
| `CREATE name` | creates `( -- a )`; use with `ALLOT` or `,` |
| `BUFFER: name` | `( u -- )` area of u bytes |
| `FILL ( a u c -- )` `ERASE ( a u -- )` `BLANK` `MOVE ( from to u -- )` `CMOVE` `CMOVE>` | memory blocks |
| `DEFER name` · `' x IS name` · `DEFER@` `DEFER!` `ACTION-OF` | swappable word |

Vector: `CREATE ARM-POS 6 CELLS ALLOT` and item i is at `ARM-POS i CELLS +`.

### 3.4 Control (only inside `: ... ;`)
`IF ... THEN` · `IF ... ELSE ... THEN` (there is no `ENDIF`)
`BEGIN ... UNTIL` `( flag -- )` · `BEGIN ... WHILE ... REPEAT` · `BEGIN ... AGAIN`
`limit start DO ... LOOP` · `?DO` · `+LOOP ( n -- )` · `I` `J` (there is no `K`) · `LEAVE` · `UNLOOP` · `EXIT`
`CASE  x OF ... ENDOF  ...  ENDCASE` · `RECURSE`

### 3.5 Defining words
`: name ... ;` · `:NONAME` · `IMMEDIATE` · `CREATE ... DOES>` · `'` · `[']` · `EXECUTE` · `LITERAL`
`POSTPONE` · `[` `]` · `STATE` · `MARKER` · `FORGET` · `FIND` · `COMPILE,`

### 3.6 Errors
`CATCH ( xt -- 0 | error )` · `THROW ( n -- )` · `ABORT` · `ABORT" text"`
After an error on the line, the stack goes back to the size it had before the line.

### 3.7 Text and numbers
`.` `U.` `.R ( n width -- )` `U.R` `.S` `?` `EMIT` `CR` `SPACE` `SPACES` `TYPE ( a n -- )` `PAGE`
`." text"` (inside `:`) · `.( text)` · `S" text"` → `( -- a n )` · `S\" text"` · `C" text"`
`CHAR x` · `[CHAR] x` · `BL` · `COUNT` · `COMPARE ( a1 n1 a2 n2 -- n )` · `SEARCH` · `/STRING` · `-TRAILING`
`<# # #S #> HOLD HOLDS SIGN` · `>NUMBER` · `BASE` `DECIMAL` `HEX`
`KEY` `KEY?` `ACCEPT` `PARSE` `PARSE-NAME` `WORD` `EVALUATE ( a n -- )` `PAD`

### 3.8 Files, modules and blocks
`INCLUDE name.fs` · `INCLUDED` · `OPEN-FILE CREATE-FILE CLOSE-FILE READ-FILE READ-LINE WRITE-FILE WRITE-LINE DELETE-FILE RENAME-FILE FILE-SIZE FILE-POSITION REPOSITION-FILE R/O W/O R/W BIN`
`MODULE name` `END-MODULE` `INSTALL name` `UNINSTALL name` `RELOAD` `MODULES` `LIST-MODULE name`
`OVERLAY name` ... `END-OVERLAY` (inside a definition, only via `EVALUATE`) · `RUN name` · `COMPILE-NATIVE name`
`BLOCK BUFFER UPDATE FLUSH SAVE-BUFFERS EMPTY-BUFFERS LOAD THRU LIST SCR BLK`
`NEEDS name` · `HAS? ( a n -- flag )` · `RESOURCES`
`CHAIN name` (inside a `RUN`: the current module leaves and the next one comes in, running its `MAIN`; the stack carries over)
`APPS` lists the applications · `n APP ( n -- )` runs item n · `USE file` switches the blocks file
**These erase things: use them only if the user asks, in those words.** `DELETE name` (only a loose word) ·
`DELETE-MODULE name` (the stored module, text and native) · `UNINSTALL-NATIVE name` (only the native) · `FACTORY-RESET`

### 3.9 Time
`MS ( u -- )` waits u ms **while yielding** · `PAUSE` yields once · `MS-TICKS ( -- u )` ms since boot.
`IDLE-HOOK ( -- a )` variable holding the word that runs while the board waits (prompt, `MS`, `PAUSE`);
`PEERS-ON` uses it. Do not change it while `PEERS` is on.

### 3.10 Other core words
`\ text` comment to the end of the line · `( text)` comment · `SEE name` shows the definition · `WORDS`
`DUMP ( a n -- )` memory in hexadecimal · `LATEST ( -- a )` header of the last word created
Plain ANS Forth: `>BODY` `SLITERAL` `SOURCE` `SOURCE-ID` `>IN` `REFILL` `SAVE-INPUT` `RESTORE-INPUT`
`ENVIRONMENT?` `QUIT` · `BYE` on the PC, leaves `aia-forth.exe`; on the board, restarts the Forth: do not use it in a program
The AIs' compact channel (AIA-BYTE), **do not use in a program**: `CODES` `SIGNATURE` `COMPACT-ON`
`COMPACT-OFF` `COMPACT-MAX`

---

## 4. ESP-Mosaico board words

Resources of the Mosaico (`RESOURCES`): `MOSAICO SCREEN GPIO ADC PWM PEER RGB RMT TOUCH`. Pins by GPIO number.
Invalid pin or value: -295; pin in use: -296; missing resource: -310.

### 4.1 Screen and touch (`NEEDS SCREEN`)
The screen has **320 × 240** points: x from 0 to 319, y from 0 to 239, with 0 0 at the top left corner. The board scales it to the real
screen.

| Word | Stack | Note |
|---|---|---|
| `SCREEN-CLEAR` | `( color -- )` | paints the whole screen |
| `SCREEN-RECT` | `( x y w h color -- )` | filled rectangle; what falls outside the screen is cut |
| `SCREEN-TEXT` | `( x y a n color -- )` | up to 127 letters, no accents; each letter is about 6 × 10 points |
| `SCREEN-SHOW` | `( -- )` | shows what was drawn; once at the end of each frame |
| `SCREEN-TOUCH` | `( -- x y true \| false )` | where the finger is now |
| `SCREEN-KEY` | `( -- c )` | the touch as a key, or 0; does not wait |
| `SCREEN-BEEP` | `( hz ms -- )` | accepted, but makes **no sound** on the Mosaico yet |
| `SAVE-APP` | `( a1 n1 a2 n2 -- )` | puts a program from the `/aia` folder on the menu, with a drawing as its icon: `S" tap.fs" S" tap.icon" SAVE-APP` |

**Colors:** 0 black, 1 blue, 2 green, 3 cyan, 4 red, 5 magenta, 6 brown, 7 light gray, 8 dark gray, 9 light blue, 10 light green,
11 light cyan, 12 light red, 13 pink, 14 yellow, 15 white.

**`SCREEN-KEY` keys:** left third of the screen = `a`, right third = `d`; in the middle, top = `w`, bottom = `s`, center = space. A finger
held still repeats the key. Compare with `[CHAR] a =` and `BL =`.

**A number on the screen:** convert it first. `10 10 SCORE @ 0 <# #S #> 15 SCREEN-TEXT`.

**How to draw a game:** the whole screen only once; then, on each turn, erase what moved (with the background color), draw it in the new
place, `SCREEN-SHOW` and `30 MS`.

**New touch or finger held still?** `SCREEN-TOUCH` only says where the finger is. To react once per touch, keep whether it was already on
the screen on the previous turn (template in section 7.1).

### 4.2 Pins of the side slots
Only these are valid. Left: **4, 12, 13, 15, 16, 17, 18, 19, 48, 53, 55**. Right: **5, 10, 11, 38, 46, 47**. Any other pin gives -295. If the
camera or a factory app is using the slot, it gives -296: ask the user to close the app.

| Word | Stack | Note |
|---|---|---|
| `GPIO-OUTPUT` `GPIO-INPUT` `GPIO-PULLUP` `GPIO-PULLDOWN` | `( pin -- )` | mode |
| `GPIO!` | `( value pin -- )` | 0 turns off, anything else turns on |
| `GPIO@` | `( pin -- flag )` | |
| `GPIO-VALID?` | `( pin -- flag )` | |
| `ADC@` | `( pin -- n )` | raw reading; **goes above 60000**, not 0 to 4095 as on the ESP32 |
| `ADC-MV@` | `( pin -- mV )` | |
| `ADC-OFF` | `( -- )` | releases the reading pins |
| `PWM-SETUP` | `( freq bits pin -- )` | at most **2** pins with PWM at the same time |
| `PWM!` | `( value pin -- )` | 0 to 2^bits-1 |
| `PWM-STOP` | `( pin -- )` | |

**The pins go back to the board** about 10 seconds after the program ends. To keep an output on, the program keeps running.

### 4.3 Interaction board, in the **right** slot
| Part | How to use it |
|---|---|
| 6 color LEDs, pin 38 (`NEEDS RGB`) | `6 38 RGB-SETUP`, then `RGB!` for each LED and `RGB-SHOW` |
| 2 touch keys, pins 11 (bottom) and 10 (top) (`NEEDS TOUCH`) | `11 TOUCH@` · `10 TOUCH@`; `GPIO@` does not see the finger |
| light sensor, pin 46 (`NEEDS ADC`) | `46 ADC@`: higher = darker (about 44700 in a lit room, 63000 covered) |
| motion sensor, pin 5 (`NEEDS GPIO`) | `5 GPIO@`: -1 = motion; it is very sensitive |
| infrared LED, pin 47 (`NEEDS RMT`) | `38000 33 47 RMT-TX-SETUP`, then `RMT-SEND` |

| Word | Stack | Note |
|---|---|---|
| `RGB-SETUP` | `( n pin -- )` | n LEDs, up to 64 |
| `RGB!` | `( r g b i -- )` | color of LED i; r, g and b from 0 to 255; i from 0 to 5 |
| `RGB-SHOW` `RGB-OFF` | `( -- )` | lights what was chosen · turns off and releases the pin |
| `TOUCH@` | `( pin -- flag )` | -1 with the finger; the first call sets the key up and answers 0 |
| `TOUCH-OFF` | `( -- )` | releases the keys |
| `RMT-TX-SETUP` | `( hz duty% pin -- )` | |
| `RMT-SEND` | `( a n -- )` | n cells in µs: positive = on, negative = off |
| `RMT-TX-OFF` | `( -- )` | |

From the bottom up, as seen on the board, the LEDs are i = 0, 1, 2, 3, 5, 4.
`RMT-RX-SETUP ( us pin -- )`, `RMT-LISTEN ( -- )`, `RMT-READ ( a cap -- n flag )` and `RMT-RX-OFF ( -- )` receive pulses; **receiving was not
tested on the Mosaico**.

### 4.4 Other board words
`HEAP-FREE ( -- n )` · `RESET-REASON ( -- n )` · `.RESET-REASON ( -- )`

### 4.5 Boards that talk over the radio: modules `PEERS` and `PEERS-CALL`
The Mosaico runs words on another AIA-FORTH board, with no router in between, and the other one runs words on it. `PEERS` answers;
`PEERS-CALL` calls. They must be installed on the Mosaico: ask the user.

| Word | Stack | Note |
|---|---|---|
| `PEER-KEY` | `( a n -- )` | the group password; **the user types it**, never in a file |
| `PEER-KEY?` | `( -- flag )` | 0: the password is missing |
| `PEER-NAME` | `( a n -- )` | this board's name, up to 16 letters |
| `PEERS-ON` | `( channel -- )` | turns the radio on; 0 = current channel |
| `PEERS-OFF` `PEERS` | `( -- )` | turns it off · lists the neighbor boards |
| `REMOTE` | `( -- results )` | `REMOTE kitchen TEMPERATURE` runs the word on the other board |
| `REMOTE-N` | `( x1..xn n -- results )` | the same, carrying n numbers: `7 1 REMOTE-N kitchen TRIPLE` |
| `PEER-LOOKUP` | `( a n -- peer# )` | finds a neighbor by name |
| `PEER-TIMEOUT` | `( -- a )` | variable: wait per try, in ms (1000; 3 tries) |

Neighbor that does not answer: -312; unknown name: -313. Handle them with `CATCH`. Wait a few seconds between `PEERS-ON` and the first
call. Underneath are `PEER-START` `PEER-STOP` `PEER-SEND` `PEER-RECV` `PEER-MAC` `PEER-BOARD` `PEER-FORGET`: use the modules, not these.

### 4.6 Words that exist but are of no use on the Mosaico
They give -310: `WIFI-*` `.WIFI` `MQTT-*` `.MQTT` `NET-*` `I2C-*` `BLE-*` `MIC-*` `BOOT-*`. The board's Wi-Fi is set on its own screen
(*Settings > Network*), not from Forth. The network catalog (`CATALOG` `CATALOG-SERVER` `DOWNLOAD`) does not exist on the Mosaico either.

---

## 5. Words that do NOT exist in AIA-FORTH

| Does not exist | Use |
|---|---|
| `R1@` `R2@` (read deep into the return stack) | keep in a `VARIABLE`, or reorganize: only the top (`R@`) is accessible |
| `-ROT` | `ROT ROT` |
| `NOT` | `0=` |
| `ENDIF` | `THEN` |
| `CELL` `CELL-` | `1 CELLS` · `1 CELLS -` |
| `2VARIABLE` `2CONSTANT` | `CREATE name 2 CELLS ALLOT` |
| `D+` `D.` and double numbers in general | work in 32 bits (`*/` for scaling) |
| `K` | keep the outer index in a `VARIABLE` |
| `FOR ... NEXT` | `n 0 DO ... LOOP` |
| `LOCALS|` `{ ... }` (local variables) | `VARIABLE` or smaller words |
| `BOUNDS` | `OVER + SWAP` |
| `ON` `OFF` | `TRUE name !` · `FALSE name !` |
| `0>=` | `0< 0=` |
| `?LEAVE` | `IF LEAVE THEN` |
| `UNDER+` `2ROT` `PERFORM` `NOOP` `UMIN` `TIMES` | write them with the words from section 3 |
| `F.` `F+` and all floating point | integers |
| `ALLOCATE` `FREE` | `CREATE ... ALLOT` or `BUFFER:` |
| `[IF]` `[ELSE]` `[THEN]` | `HAS?` at run time |
| `SQRT` | write your own, in integers |
| `SERVO-*` `MOTOR-*` `DELAY` | there is no ready-made library: write it with `PWM-SETUP`, `PWM!`, `MS` |

Common AI mistakes on the Mosaico: getting the order of `SCREEN-RECT` wrong (it is `x y w h color`, color last), forgetting
`SCREEN-SHOW` (nothing appears) and using `IF`, `DO` or `BEGIN` outside `: ... ;`.

---

## 6. How to write without getting the stack wrong

- **One word, one task, up to 3 items.** If you need 4 or more, create helper words.
- **A stack comment at the end of each line** of the body. When finished, the last line must match the
  right side of the word's comment.
- **Both sides of the `IF`** leave the stack the same. Each turn of the loop leaves the stack the same.
- **A value used in several parts of the word** (an arm number, for example): keep it in a
  `VARIABLE` (`ARM-ID !` at the start, `ARM-ID @` where needed) instead of a repeated `2 PICK`.
- **Careful with `DUP` + `PICK`:** `DUP 90 0 2 PICK ARM-MOVE` leaves one item too many. Do the count.

---

## 7. Complete templates (tested in `aia-forth.exe` with the simulator from section 8)

### 7.1 Screen and touch: `tap.fs`
A square that changes color at each new touch.

```forth
\ tap.fs - a square that changes color at each new touch
NEEDS SCREEN
VARIABLE TAP-COLOR                   \ 1 to 15
VARIABLE TAP-DOWN                    \ was the finger down in the last frame?
: TAP-DRAW ( -- )
  110 70 100 100 TAP-COLOR @         \ ( x y w h color )
  SCREEN-RECT SCREEN-SHOW ;          \ ( )
: TAP-FINGER ( -- flag )
  SCREEN-TOUCH                       \ ( x y true | false )
  IF 2DROP TRUE ELSE FALSE THEN ;    \ ( flag )
: TAP-NEW? ( -- flag )               \ true only when the finger arrives
  TAP-FINGER DUP                     \ ( down down )
  TAP-DOWN @ 0= AND                  \ ( down new )
  SWAP TAP-DOWN ! ;                  \ ( new )
: TAP-NEXT ( -- )
  TAP-COLOR @ 15 MOD 1+ TAP-COLOR !  \ ( )
  TAP-DRAW ;                         \ ( )
: MAIN ( -- )
  4 TAP-COLOR !  FALSE TAP-DOWN !    \ ( )
  0 SCREEN-CLEAR TAP-DRAW            \ ( )
  BEGIN
    TAP-NEW? IF TAP-NEXT THEN        \ ( )
    30 MS                            \ ( ) yields; the program can be stopped here
  AGAIN ;
MAIN
```

### 7.2 Interaction board: `light.fs`
The darker the room, the more blue LEDs light up.

```forth
\ light.fs - interaction board: the darker the room, the more LEDs light up
NEEDS RGB
NEEDS ADC
38 CONSTANT LIGHT-LED-PIN            \ fixed by the interaction board
46 CONSTANT LIGHT-SENSOR-PIN
VARIABLE LIGHT-BRIGHT  44000 LIGHT-BRIGHT !   \ adjust: reading in a lit room
VARIABLE LIGHT-DARK    63000 LIGHT-DARK !     \ adjust: reading when covered
: LIGHT-LEVEL ( -- n )               \ 0 (bright) to 6 (dark)
  LIGHT-SENSOR-PIN ADC@ LIGHT-BRIGHT @ -              \ ( above )
  6 LIGHT-DARK @ LIGHT-BRIGHT @ - */                  \ ( n )
  0 MAX 6 MIN ;                                       \ ( n )
: LIGHT-LED ( on? i -- )
  SWAP IF >R 0 0 60 R> ELSE >R 0 0 0 R> THEN          \ ( r g b i )
  RGB! ;                                              \ ( )
: LIGHT-SHOW ( n -- )
  6 0 DO I OVER < I LIGHT-LED LOOP                    \ ( n )
  DROP RGB-SHOW ;                                     \ ( )
: MAIN ( -- )
  6 LIGHT-LED-PIN RGB-SETUP                           \ ( )
  BEGIN LIGHT-LEVEL LIGHT-SHOW 100 MS AGAIN ;
MAIN
```

---

## 8. How to test (mandatory before saying "done")

### 8.1 If you run programs on the user's computer
`aia-forth.exe` (in the package folder) is the same Forth as the board's, running on the PC. The PC has no such screen or pins, so first
load the simulator below: it **shows** each drawing order, imitates the finger on the screen and stops the program after 8 frames. Save it
as `simula-mosaico.fs`:

```forth
\ Simulated ESP-Mosaico for testing on the PC (aia-forth.exe)
: NEEDS ( "name" -- )  PARSE-NAME 2DROP ;   \ every resource is simulated
VARIABLE SIM-FRAME  0 SIM-FRAME !
VARIABLE SIM-LAST   8 SIM-LAST !            \ the program is stopped after 8 frames
\ the finger in each frame: x , y ,   ( -1 , -1 , = no finger )
CREATE SIM-FINGER
  -1 , -1 ,  160 , 120 ,  160 , 120 ,  -1 , -1 ,
  20 , 120 ,  -1 , -1 ,  300 , 120 ,  -1 , -1 ,
: SIM-SPOT ( -- a )  SIM-FRAME @ 8 MOD 2* CELLS SIM-FINGER + ;
: SCREEN-TOUCH ( -- x y true | false )
  SIM-SPOT @ 0< IF FALSE ELSE SIM-SPOT @ SIM-SPOT CELL+ @ TRUE THEN ;
: SIM-ZONE ( x y -- c )
  OVER 107 < IF 2DROP [CHAR] a EXIT THEN
  OVER 212 > IF 2DROP [CHAR] d EXIT THEN
  NIP DUP 80 < IF DROP [CHAR] w EXIT THEN
  160 < IF BL ELSE [CHAR] s THEN ;
VARIABLE SIM-KEY-FRAME  -1 SIM-KEY-FRAME !   \ one key per frame
: SCREEN-KEY ( -- c )
  SIM-FRAME @ SIM-KEY-FRAME @ = IF 0 EXIT THEN  SIM-FRAME @ SIM-KEY-FRAME !
  SCREEN-TOUCH IF SIM-ZONE ELSE 0 THEN ;
: SCREEN-CLEAR ( color -- )  ." [CLEAR " . ." ]" CR ;
: SCREEN-RECT ( x y w h color -- )
  ." [RECT color " . ." h " . ." w " . ." y " . ." x " . ." ]" CR ;
: SCREEN-TEXT ( x y a n color -- )
  ." [TEXT color " . TYPE ."  y " . ." x " . ." ]" CR ;
: SCREEN-SHOW ( -- )  ." [SHOW]" CR ;
: SCREEN-BEEP ( hz ms -- )  2DROP ;
: MS ( u -- )                                \ one frame; shows the depth of the stack
  DROP  ." -- frame " SIM-FRAME @ . ." depth " DEPTH . CR
  1 SIM-FRAME +!  SIM-FRAME @ SIM-LAST @ >= IF -28 THROW THEN ;
\ interaction board
: ADC@ ( pin -- value )  DROP 50000 ;
: GPIO@ ( pin -- flag )  DROP TRUE ;
: TOUCH@ ( pin -- flag )  11 = ;             \ the bottom key is always touched
: TOUCH-OFF ( -- ) ;
: RGB-SETUP ( n pin -- )  ." [RGB-SETUP pin " . ." leds " . ." ]" CR ;
: RGB! ( r g b i -- )  ." [RGB! led " . ." b " . ." g " . ." r " . ." ]" CR ;
: RGB-SHOW ( -- )  ." [RGB-SHOW]" CR ;
: RGB-OFF ( -- )  ." [RGB-OFF]" CR ;
```

For another board word, add a simulation in the same style, with the same stack effect as in section 4. Change the `SIM-FINGER` table so the
finger goes where your program expects it, and `SIM-LAST` to run more frames.

Run it, in the files' folder (the program reads commands from its input):

```
(echo INCLUDE simula-mosaico.fs & echo INCLUDE tap.fs & echo .S & echo BYE) | aia-forth.exe
```

**It passes when:**
- the number after `depth` is the **same in every frame**. If it grows (1, 2, 3...), your loop forgets a number on the stack;
- the drawings and colors are the expected ones, and each frame that draws ends in `[SHOW]`;
- the only line with `?` is the last one, `MAIN ?` with code **-28**: it is the simulator stopping the program. Any other `?` is an error.

Also test the words one by one, with `.S` after each one.

### 8.2 If you do not run programs (chat in the browser)
Do the test on paper: for each word, write the stack after each line (as in the templates) and check each word used against sections 3 and
4. In the delivery, say clearly: **"not tested in aia-forth.exe; checked on paper only"**.

### 8.3 What the PC does not show
The real size of things on the screen, the speed, the real touch and the sensors. Tell the user what to look at on the board.

---

## 9. Delivery format

1. The complete `.fs` file, with its name before it.
2. The AIA-FORTH words you used, each with its stack effect **copied from this file**.
3. The test result (the output of `aia-forth.exe`) or the sentence from section 8.2.
4. The values you chose on your own and where to change each one.
5. What the user does now:
   1. open the file in the AIA-FORTH editor, with the Mosaico connected by the USB cable;
   2. menu **File > Send this file to the board's flash**;
   3. on the Mosaico's screen, tap the **AIA-FORTH** icon and then the program's name;
   4. if they like it, tap **+ ICON** next to the name, so it becomes an app on the menu.

**Its own icon,** if the user asks: a `tap.icon` file next to `tap.fs`, 96 × 96 points, **only** with `SCREEN-CLEAR` and `SCREEN-RECT` and
written numbers, no variables or loops:

```forth
1 SCREEN-CLEAR
20 20 56 56 14 SCREEN-RECT
```

**More speed,** in calculation, search or sorting programs (games and drawing do not need it):
1. In the innermost loop, do not call your own words: a call costs about 120 instructions, a calculation 4 to 9. Write it in place: `I CELLS Q + @`.
2. When the result is right, run on the board `COMPILE-NATIVE name` for **every** word made with `:`, none left out, and test again.
3. Recursion with `RECURSE`. In the loop avoid `EXECUTE`, `DEFER`, `DOES>`, `CATCH` and `*/`.
4. Do not use the name of a word that exists (`ABS`, `FILL`, `ERASE`, `KEY`). To clear an array, `ERASE` or `FILL`.
5. Leave the loop as soon as the answer is known: `UNLOOP EXIT` or `LEAVE`.

Do not deliver a program in another language saying it is Forth.
