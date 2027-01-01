# AIA-FORTH for AI — ESP32-C3 SuperMini (single file)

English · [Português](../../pt-BR/ia/aia-forth-para-ia-esp32-c3.md)

Version 1 · firmware 1.1 (2027-01-01). Every word exists on every board; one that uses a resource the board
lacks gives -310 (section 4.3).

You, the AI, are going to write a program in **AIA-FORTH**, a Forth system for microcontroller boards, here
on the **ESP32-C3 SuperMini**. It follows ANS Forth, but **it is not gforth, Mecrisp or SwiftForth**.
This file has everything you need. Do not rely on your memory of other Forths, of Arduino, or of the pins of
the standard ESP32: **if a word is not in section 3 or 4, it does not exist.**

---

## 0. Obligations (read before writing a single line)

1. **Only words from sections 3 and 4**, plus those your own program defines. Before using a word,
   check its stack effect here. Never guess the order of the arguments.
2. **A stack comment on every word you define** `( input -- output )`, and **a stack comment
   at the end of each line** of the body, showing what is on the stack after that line (see the template in
   section 7). This is how you find the errors yourself: if the count does not add up, the word is wrong.
3. **In the words you write, at most 3 of your own items in play at the same time.** More than that: split
   into smaller words or keep values in `VARIABLE`s. Avoid `PICK` with index 2 or more and `ROLL`.
   This **does not limit** calling a ready-made word that takes 4 or more arguments (`MQTT-READ`, `MQTT-PUB`):
   call it normally, building the arguments right before the call.
4. **Do not say "done" or "tested" without testing the Forth** (section 8). Testing a program in Python, a
   3D simulator or anything else **does not count** as testing the Forth.
5. **Stop and ask the user, instead of deciding alone,** when:
   - the request conflicts with a rule in this file (word in Portuguese, parameter outside block 0,
     password in a file, program without a module);
   - a word is missing to do what was asked (say which, with the stack effect it would have);
   - the requested hardware does not fit on the board (not enough pins, for example).

   **A value that is just an adjustment** (angle, time, speed, a pin not yet defined) **is not a reason to stop:**
   choose a reasonable value, put it in block 0 with the comment `\ PROVISIONAL` and list it in the delivery.
6. **If you act on the user's computer:** write only in the project folder they indicated; never delete
   files; never flash firmware to the board or open the serial port without their "go ahead". Testing in the
   PC's `aia-forth.exe` is allowed and expected.
7. **Tell the truth about what you did:** separate what was tested, what was not and what is an assumption.

---

## 1. Construction rules

1. **Words in English, in capitals,** with a subject prefix: `ARM-MOVE`, `GRIP-OPEN`, `ROVER-STOP`.
   Even if the user writes in Portuguese, **the word's name is in English**. Comments can be in
   any language.
2. **The unit is the module:** `MODULE NAME` ... `END-MODULE`, one per file `name.fs` (lowercase).
3. **`NEEDS RESOURCE` on the second line** (`NEEDS PWM`, `NEEDS WIFI`, `NEEDS MQTT`...). `NEEDS` is only for a
   **board resource** (section 4), not for another module.
4. **A module that uses words from another module** says so in a comment right below the `NEEDS`:
   `\ uses: SERVO`. The module used must be loaded first.
5. **Pins, limits and calibration are never fixed in the module.** The module declares a `VARIABLE` (e.g.: `ARM-PIN-BASE`)
   or an area (`CREATE ARM-PINS 6 CELLS ALLOT`) and **block 0** writes the numbers. Boot loads the
   modules first and block 0 last.
6. **Block 0:** at most **16 lines of 64 columns**, **no accents**, only numbers and calls. A password never
   goes in block 0 or in a text file: Wi-Fi and MQTT store the password themselves (`WIFI-JOIN`, `MQTT-JOIN`).
7. **Memory created with `ALLOT` does not come zeroed.** Zero it with `ERASE` right afterwards:
   `CREATE ARM-POS 6 CELLS ALLOT  ARM-POS 6 CELLS ERASE`.
8. **Never hang the board:** a long loop calls `MS` (which already yields) or `PAUSE`. Wi-Fi, MQTT and the
   console keep being served.
9. **Text that arrives from outside** (MQTT, serial) and is executed with `EVALUATE` goes **inside `CATCH`**, so that a
   wrong command does not stop the loop:
   `['] EVALUATE CATCH IF 2DROP THEN` (with `a n` on the stack).
10. **Modular program:** short words (1 to 5 lines), each with one task. No
    giant word that does everything.
11. **When starting an actuator, take it to the position the program records.** If the program notes "servo at
    90°", the start word really sends the servo to 90°; otherwise, on the first command it jumps.
12. **Network: say where the connection comes from.** A module that uses MQTT or Wi-Fi connects with `WIFI-JOIN` /
    `MQTT-JOIN` (or `MQTT-LOAD`, with the broker stored), or declares in a comment that it counts on the network
    being up at boot. Before subscribing or publishing, wait for the connection: `BEGIN MQTT-STATUS 2 <> WHILE 100 MS REPEAT`
    (2 = connected; 1 is still "connecting").
13. **Emergency stop:** `PWM-STOP` releases the servo (a raised arm falls). If the request does not say
    whether the emergency holds or releases, ask.
14. **The command word acts immediately.** `90 0 0 ARM-MOVE` typed at the console moves the servo all the way.
    Parallel movement (several actuators at the same time, a "tick" loop) only if the request says so.
15. **Never clear the whole stack** (`BEGIN DEPTH WHILE DROP REPEAT` or similar): that erases the caller's
    data. After an error in `CATCH`, the stack already goes back to its previous size; discard only the
    items you put there yourself (in the case of `EVALUATE`, the `a n`: `IF 2DROP THEN`).
16. **Prefer the simplest thing that meets the request.** An architecture nobody asked for (state machine,
    queues, many global variables) only after asking.
17. 32-bit integers. **There is no floating point.** Use `*/` for scaling (`value 410 180 */`).

---

## 2. Format of a module and of block 0

```forth
MODULE ROVER
NEEDS PWM
\ uses: (none)
VARIABLE ROVER-PIN-L      \ block 0 writes the pin
: ROVER-INIT ( -- )
  1000 8 ROVER-PIN-L @ PWM-SETUP ;   \ ( )
END-MODULE
```

Block 0 (the board's ".INI"), 16 lines of 64 columns at most:

```forth
\ ROBOT - block 0
5 ROVER-PIN-L !
ROVER-INIT
```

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
`CATALOG` shows the catalog · `CATALOG-SERVER ( a n -- )` stores its address · `DOWNLOAD name` fetches `name.fs` from the catalog, loads and stores it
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
`ENVIRONMENT?` `QUIT` · `BYE` leaves `aia-forth.exe` on the PC; on the C3 it restarts the board and USB drops for a moment
The AIs' compact channel (AIA-BYTE), **do not use in a program**: `CODES` `SIGNATURE` `COMPACT-ON`
`COMPACT-OFF` `COMPACT-MAX`

---

## 4. ESP32-C3 SuperMini board words

C3 resources (`RESOURCES`): `GPIO ADC PWM WIFI NET MQTT BLE I2C RMT PEER`. Pins by GPIO number.
Invalid pin: -295; busy pin: -296; missing resource: -310.

| Word | Stack | Note |
|---|---|---|
| `GPIO-OUTPUT` `GPIO-INPUT` `GPIO-PULLUP` `GPIO-PULLDOWN` | `( pin -- )` | mode |
| `GPIO!` | `( value pin -- )` | 0 turns off, anything else turns on |
| `GPIO@` | `( pin -- flag )` | |
| `GPIO-VALID?` | `( pin -- flag )` | |
| `ADC@` | `( pin -- 0..4095 )` | GPIO 0 to 4 only; any other pin: -295 |
| `ADC-MV@` | `( pin -- mV )` | |
| `ADC-OFF` | `( -- )` | |
| `PWM-SETUP` | `( freq bits pin -- )` | turns on the PWM; bits from 1 to 14 |
| `PWM!` | `( value pin -- )` | 0 to 2^bits-1 |
| `PWM-STOP` | `( pin -- )` | turns off and **releases** the pin (the servo goes limp) |
| `I2C-OPEN` | `( hz -- )` | 100000 or 400000; it does not choose the pins (see **I2C** below) |
| `I2C-FOUND?` | `( addr -- flag )` | |
| `I2C-WRITE` `I2C-READ` | `( a n addr -- )` | |
| `I2C-REG!` | `( value reg addr -- )` | |
| `I2C-REG@` | `( reg addr -- value )` | |
| `RMT-TX-SETUP` | `( hz duty% pin -- )` | hz = 0: no carrier; duty% from 1 to 99 |
| `RMT-SEND` | `( a n -- )` | n cells ±µs; up to 512 cells, from 1 to 32767 µs |
| `RMT-RX-SETUP` | `( end-us pin -- )` | |
| `RMT-LISTEN` `RMT-TX-OFF` `RMT-RX-OFF` | `( -- )` | |
| `RMT-READ` | `( a cap -- n flag )` | |
| `WIFI-JOIN` | `( network n password n -- )` | connects and stores the network by itself |
| `WIFI-STATUS` | `( -- n )` | 0 off, 1 trying, 2 connected |
| `WIFI-IP` | `( a cap -- n )` | |
| `WIFI-RSSI` | `( -- dBm )` | |
| `.WIFI` | `( -- )` | shows the state |
| `MQTT-JOIN` | `( user@server n password n -- )` | e.g.: `S" user@broker.local" S" password" MQTT-JOIN`; without login: `S" broker.local" S" " MQTT-JOIN` |
| `MQTT-LOAD` | `( -- )` | connects with the stored broker |
| `MQTT-SUB` | `( topic n qos -- )` | qos 0, 1 or 2 |
| `MQTT-PUB` | `( topic n data n qos retain -- id )` | |
| `MQTT-READ` | `( topic cap data cap -- nt nd flag )` | flag 0: no message |
| `MQTT-STATUS` | `( -- n )` | 0 stopped, 1 connecting, 2 connected |
| `.MQTT` | `( -- )` | |
| `WIFI-CONFIG` | `( network n password n -- )` | configures without turning on or storing |
| `WIFI-ON` `WIFI-OFF` `WIFI-CLEAR` | `( -- )` | turns on, turns off, forgets in RAM |
| `WIFI-SAVE` `WIFI-FORGET` | `( -- )` | stores and erases the stored network |
| `WIFI-SCAN` | `( -- n )` | looks for networks; n found |
| `WIFI-NET` | `( i a cap -- n rssi type )` | the name of network i into a |
| `WIFI-SCAN-FREE` | `( -- )` | gives back the scan memory |
| `WIFI-SETUP` `WIFI-SETUP-OFF` | `( -- )` | opens and closes the board's own network, so the user connects the board to Wi-Fi from a phone; without the board password, -296 |
| `WIFI-REASON` `WIFI-DROPS` | `( -- n )` | reason of the failure; drops |
| `MQTT-CONFIG` | `( uri n id n -- )` | detailed setup (`MQTT-JOIN` already does everything) |
| `MQTT-AUTH` | `( user n password n -- )` | |
| `MQTT-CA` | `( a n -- )` | the broker's certificate |
| `MQTT-ON` `MQTT-OFF` `MQTT-CLEAR` | `( -- )` | turns on, turns off, forgets in RAM |
| `MQTT-SAVE` `MQTT-FORGET` | `( -- )` | stores and erases the stored broker |
| `MQTT-ERROR` | `( -- n )` | the last error |
| `MQTT-COUNTS` | `( -- queue lost )` | |
| `NET-PASSWORD` | `( a n -- )` | the board password, 8 to 32 letters: Forth console over the network (telnet) and the board's own network |
| `NET-PASSWORD?` | `( -- flag )` | does the board already have a board password? |
| `NET-ON` `NET-OFF` `NET-BYE` | `( -- )` | |
| `NET-STATUS` | `( -- n )` | |
| `BOOT-WIFI` `BOOT-MQTT` | `( flag -- )` | what turns on by itself at boot |
| `BOOT-CONFIG` | `( -- )` | shows what turns on at boot |
| `BOOT-BLE` | `( flag -- )` | turns Bluetooth on at the next boot, with Wi-Fi off |
| `BOOT-BLE-CONFIG` | `( flag -- )` | with no stored network, the board opens its setup over Bluetooth; off by default |
| `BLE-NAME` | `( a n -- )` | the name the board advertises |
| `BLE-ON` `BLE-OFF` `BLE-ADVERTISE` | `( -- )` | turns on, turns off, advertises again |
| `BLE-STATUS` | `( -- n )` | 2 = connected |
| `BLE-READ` | `( a cap -- n flag )` | flag 0: nothing has arrived |
| `BLE-WRITE` | `( a n -- )` | up to 20 bytes |
| `BLE-COUNTS` | `( -- queue lost )` | |
| `BLE-FREE` | `( -- )` | frees the RAM used by Bluetooth, which then needs a reset to come back |
| `HEAP-FREE` | `( -- n )` | |
| `RESET-REASON` | `( -- n )` | `.RESET-REASON` shows it as text |

**Pins (GPIO number):**

| GPIO | Use |
|---|---|
| 0, 1, 3, 4 | free, with ADC |
| 2 | free, with ADC; read at boot: do not pull it low at power-up |
| 5, 6, 7, 10, 20, 21 | free, no ADC |
| 8 | board LED, on with 0; I2C SDA; read at boot: do not pull it low at power-up |
| 9 | BOOT button (held 5 s, it opens the board's own network) and I2C SCL: do not use it for anything else |
| 11 to 19 | reserved for flash and USB: -295 |

C3 pins that disturb boot if connected to a motor or servo: **2, 8, 9**. Avoid them or warn the user. The pins work
at 3.3 V. Drive motors, relays and infrared LEDs through a transistor, never straight from the pin. Use only
`RMT-SEND` with an infrared LED: never leave it on with `1 n GPIO!`.

**I2C:** the firmware always uses GPIO 8 for SDA and GPIO 9 for SCL. No word changes these pins. GPIO 9 is also the
BOOT button. If the request uses I2C, keep both free, do not use the BOOT button in the program, and include the wiring
when you deliver it.

**Wi-Fi or Bluetooth, never both:** there is not enough RAM for the two. Bluetooth is off by default; do not use it
unless the user asks. `0 BOOT-WIFI -1 BOOT-BLE` and a reset turn Bluetooth on and Wi-Fi off; `0 BOOT-BLE -1 BOOT-WIFI`
and a reset undo it.

**Memory:** 48 KB for Forth, about 31 KB free without modules. For a large program, split it into modules that are
loaded only when needed (`OVERLAY`, `RUN`, `CHAIN`). About 2.1 MB of flash for files.

**`COMPILE-NATIVE`** generates RISC-V code on the board itself, up to 1024 words, with 512 KB of flash set aside for it.
`RECURSE` as the last action of a word gives -5 beyond about 60 levels: use `BEGIN`. A word with `DOES>` stays
interpreted. After a firmware update, the native code of each module has to be compiled again.

**Passwords** (`WIFI-JOIN`, `MQTT-JOIN`, `MQTT-AUTH`, `NET-PASSWORD`, `PEER-KEY`): never write a password
in a file and never make one up. Ask the user to type it in the board's terminal.

### 4.2 Boards that talk over the radio: modules `PEERS` and `PEERS-CALL`
One board runs words on another over the radio (ESP-NOW), without a router. They are Forth modules
(`modulos\peers.fs` and `modulos\peers-call.fs`): `PEERS` answers and goes on every board of the group;
`PEERS-CALL` calls and goes only on the board in command. On the C3, `PEERS` takes 3,020 bytes
and `PEERS-CALL` 4,016: with both, about 24 KB remain free.

| Word | Stack | Note |
|---|---|---|
| `PEER-KEY` | `( a n -- )` | the group password, the same on every board (ask the user) |
| `PEER-KEY?` | `( -- flag )` | 0: the password is missing |
| `PEER-NAME` | `( a n -- )` | this board's name, up to 16 letters: `S" sensor" PEER-NAME` |
| `PEERS-ON` | `( channel -- )` | turns on the radio and the answering; 0 = default channel |
| `PEERS-OFF` | `( -- )` | |
| `PEERS` | `( -- )` | lists the neighbors that answered |
| `REMOTE board word` | `( -- results )` | runs the word on the neighbor and brings the result (only `PEERS-CALL`) |
| `REMOTE-N board word` | `( x1..xn n -- results )` | the same, carrying n numbers (only `PEERS-CALL`) |
| `PEER-LOOKUP` | `( a n -- peer# )` | finds a neighbor by name (only `PEERS-CALL`) |
| `PEER-TIMEOUT` | `( -- a )` | variable: wait per try, in ms (1000; 3 tries) |

Neighbor that does not answer: -312; unknown name: -313; `END-OVERLAY` with `PEERS` on inside it: -314.
Underneath are the words of the `PEER` extension (`PEER-START ( channel -- )` `PEER-STOP` `PEER-SEND ( a n peer# type -- )`
`PEER-RECV ( a cap -- n peer# type )` `PEER-MAC ( peer# a -- )` `PEER-BOARD ( a cap -- n )` `PEER-FORGET ( peer# -- )`):
use the modules, not these.

### 4.3 Words that exist but give -310 on the C3
They belong to other boards: `MIC-*` (microphone of the
Nano RP2040 Connect), `RGB-*`, `RGB!`, `TOUCH@` and `TOUCH-OFF` (ESP-Mosaico). Do not use them on the C3.

You can check for a resource first: `S" PEER" HAS?` returns the flag.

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

A common AI mistake: calling `MQTT-READ`, `MQTT-SUB` or `MQTT-JOIN` with a different number of arguments.
Check section 4.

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

## 7. Complete template (tested in `aia-forth.exe`)

```forth
MODULE SERVO
NEEDS PWM
\ Hobby servo driver: 50 Hz, 12 bits (0..4095 = 20 ms)
50  CONSTANT SERVO-HZ
12  CONSTANT SERVO-BITS
102 CONSTANT SERVO-DUTY-0     \ 0.5 ms = 0 degrees
512 CONSTANT SERVO-DUTY-180   \ 2.5 ms = 180 degrees

: SERVO-INIT ( pin -- )
  >R SERVO-HZ SERVO-BITS R> PWM-SETUP ;   \ ( hz bits pin )

: ANGLE>DUTY ( angle -- duty )
  0 MAX 180 MIN                      \ ( angle' )
  SERVO-DUTY-180 SERVO-DUTY-0 - 180 */  \ ( offset )
  SERVO-DUTY-0 + ;                   \ ( duty )

: SERVO! ( angle pin -- )
  SWAP ANGLE>DUTY SWAP PWM! ;        \ ( duty pin ) -> ( )

: SERVO-STEP ( from to -- from' )
  OVER < IF 1- ELSE 1+ THEN ;        \ ( from' ) one degree toward to

\ Move from -> to, one degree every ms milliseconds
: SERVO-RAMP ( from to ms pin -- )
  >R >R                              \ ( from to )      R: ( pin ms )
  BEGIN 2DUP <> WHILE                \ ( from to )
    SWAP OVER SERVO-STEP             \ ( to from' )
    DUP R> R@ SWAP >R                \ ( to from' from' pin ) R: ( pin ms )
    SERVO!                           \ ( to from' )
    R@ MS                            \ ( to from' )
    SWAP                             \ ( from' to )
  REPEAT
  2DROP R> DROP R> DROP ;
END-MODULE
```

Test output (`88 92 5 6 SERVO-RAMP`): `PWM!` on pin 6 with 304, 307, 309, 311 (89° to 92°), and an
empty stack at the end (`.S` → `<0>`).

The template's numbers (50 Hz, 102, 512) belong to the servo, not to the assembly, so they can be constants.
Pins and angles of the assembly go in block 0.

---

## 8. How to test (mandatory before saying "done")

### 8.1 If you run programs on the user's computer
`aia-forth.exe` (in the package folder) is the same Forth as the board's, running on the PC. On the PC the
board words give -310, so first load the simulator below, which replaces each one with one that
**shows** what it would do. Save it as `simula-placa.fs`:

```forth
\ Simulated board words for testing on the PC (aia-forth.exe)
: NEEDS ( "name" -- )  PARSE-NAME 2DROP ;   \ every resource is simulated on the PC
: GPIO-OUTPUT ( pin -- )  ." [GPIO-OUTPUT " . ." ]" CR ;
: GPIO! ( value pin -- )  ." [GPIO! pin " . ." = " . ." ]" CR ;
: PWM-SETUP ( freq bits pin -- )  ." [PWM-SETUP pin " . ." bits " . ." hz " . ." ]" CR ;
: PWM! ( value pin -- )  ." [PWM! pin " . ." = " . ." ]" CR ;
: PWM-STOP ( pin -- )  ." [PWM-STOP " . ." ]" CR ;
: MS ( u -- )  DROP ;
```

For other board words (MQTT, ADC...), add simulations in the same style, with the same stack effect
as in section 4.

Run it, in the files' folder (the program reads commands from its input):

```
(echo INCLUDE simula-placa.fs & echo INCLUDE meu-modulo.fs & echo 6 SERVO-INIT & echo .S & echo BYE) | aia-forth.exe
```

**Also test the paths with data arriving,** not just the module load. The simulation of an
input word must deliver real data, for example an MQTT message:

```forth
: MQTT-READ ( tb tc db dc -- nt nd flag )
  DROP S" 1 ARM-REST" ROT SWAP MOVE  2DROP  8 10 TRUE ;  \ topic 8 bytes, data 10 bytes
```

**It passes when:** no line with `?` (unknown word or error), the simulated calls show the expected
values and the final `.S` shows `<0>`. Test each word you created, one by one, with
`.S` after each one.

### 8.2 If you do not run programs (chat in the browser)
Do the test on paper: for each word, write the stack after each line (as in the template) and check
each word used against sections 3 and 4. In the delivery, say clearly: **"not tested in aia-forth.exe;
checked on paper only"**. The AIA-FORTH editor will check it on receipt.

---

## 9. Delivery format

1. List of the AIA-FORTH words you used, each with its stack effect **copied from this file**.
2. The `.fs` files, each complete, with the file name before it.
3. Block 0, if any (16 × 64, no accents).
4. The test result (the output of `aia-forth.exe`) or the sentence from section 8.2.
5. Questions and conflicts with the rules, if any (section 0, item 5).

Do not deliver a program in another language saying it is Forth. A program for the PC (simulator, screen,
control) may exist, but it is separate and does not replace the Forth module.
