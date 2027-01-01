# Glossary

English · [Português](../pt-BR/glossario.md)

Every AIA-FORTH word, with what it does and an example. **Every example was actually typed, and the result shown is what appeared.** `WORDS` shows the live list, on the board or on the PC.

## Two ways to use this glossary

- **With your AI (the fastest way).** Give the AI the AI file for your board ([AI guide](ai-guide.md#how-to-put-your-ai-to-work-programming)) and ask in plain language for what you want: "a module for the gas sensor on pin 34 that reports over MQTT when it goes over the limit". The AI writes, you test on the board, tell it what happened, and it fixes it. Use the glossary to understand what it wrote and to check it.
- **On your own.** If you already know Forth, go straight to what AIA-FORTH adds: sections 11 to 26, and the "Cautions for those coming from other Forths" table in the [AI guide](ai-guide.md#3-additional-aia-forth-commands-beyond-ans). If you are just starting, read sections 1 to 8, typing the examples one by one.

To test without a board: in the editor, choose the **PC** target (the package's `aia-forth.exe`). Hardware words give -310 on the PC; everything else works the same.

## Index

| Standard Forth | AIA-FORTH | Board |
|---|---|---|
| [1. Stack](#1-stack) | [11. Files, INCLUDE and modules](#11-files-include-and-modules) | [17. Board resources](#17-board-resources-needs-has-resources) |
| [2. Arithmetic and comparisons](#2-arithmetic-and-comparisons) | [12. Blocks](#12-blocks-the-boards-parameters) | [18. Time and system](#18-time-and-system) |
| [3. Memory](#3-memory) | [13. INSTALL and UNINSTALL](#13-install-and-uninstall-the-module-stays-in-flash) | [19. GPIO, ADC and PWM](#19-pins-gpio-adc-and-pwm) |
| [4. Control](#4-control-decisions-and-loops) | [14. OVERLAY](#14-overlay-load-use-and-give-the-memory-back) | [20. I2C](#20-i2c-sensors-clock-lcd) |
| [5. Errors](#5-errors) | [15. COMPILE-NATIVE](#15-compile-native-machine-code-on-the-board) | [21. RMT](#21-rmt-pulses-with-exact-timing) |
| [6. Creating words](#6-creating-words-and-the-compiler) | [16. Applications and catalog](#16-applications-chain-and-catalog) | [22. Microphone](#22-microphone-only-on-the-arduino-nano-rp2040-connect) |
| [7. Text, input and output](#7-text-input-and-output) | [25. C/C++ extensions](#25-cc-extensions) | [23. Wi-Fi and MQTT](#23-network-wi-fi-and-mqtt) |
| [8. Numbers and reading the text](#8-numbers-and-reading-the-text) | [26. AIA-BYTE](#26-aia-byte-compact-commands-for-the-ai) | [24. BLE and network console](#24-ble-and-network-console) |
| [9 and 10. More standard words](#9-more-standard-words) | [27. Internal words](#27-internal-words) · [28. Final rules](#28-factory-reset-and-the-return-stack) | [29. Screen and touch](#29-screen-and-touch) |

## How to read

- **Stack** `( before -- after )`: what the word takes and what it leaves. The top is the rightmost item. E.g.: `( a b -- b )` takes `a b` and leaves only `b`.
- `.S` shows the stack without removing anything: `<3> 10 20 30` means 3 items, the last one is the top.
- In Forth, **a space separates the words** (mandatory); upper and lower case count the same.
- **Error and stack:** when a line gives an error, the stack **goes back to the size it had before the line**. It is not cleared. The same holds for the return stack. Items below that cut may have been changed by the line that failed.
- **Layer 1** = C core. **Layer 2** = Forth base (`base\base.fs` in the package, open: you can read how each word was made).
- **Marks:** `■` = **layer 1** word (C core); `□` = **layer 2** word (Forth base); `◆` = **board** word (in each board's firmware or in an extension; same names on all boards; sections 18 to 25).
- The data stack holds 64 items and the return stack 64. When it is nearly full, even `.` can fail, because it uses the stack to build the digits.
- `S"` and `."` work inside and outside a definition.

## 1. Stack

| Word | What it does | Effect when used |
|---|---|---|
| ■ `DUP` `( a -- a a )` | duplicates the top (layer 1) | `5 DUP .S` → `<2> 5 5` |
| ■ `DROP` `( a -- )` | throws away the top | `1 2 DROP .S` → `<1> 1` |
| ■ `SWAP` `( a b -- b a )` | swaps the top two | `1 2 SWAP .S` → `<2> 2 1` |
| ■ `OVER` `( a b -- a b a )` | copies the second to the top | `1 2 OVER .S` → `<3> 1 2 1` |
| ■ `ROT` `( a b c -- b c a )` | brings the third to the top | `1 2 3 ROT .S` → `<3> 2 3 1` |
| □ `NIP` `( a b -- b )` | throws away the second | `1 2 NIP .S` → `<1> 2` |
| □ `TUCK` `( a b -- b a b )` | copies the top under the second | `1 2 TUCK .S` → `<3> 2 1 2` |
| □ `2DUP` `( a b -- a b a b )` | duplicates the top pair | `1 2 2DUP .S` → `<4> 1 2 1 2` |
| □ `2DROP` `( a b -- )` | throws away the top pair | `1 2 3 2DROP .S` → `<1> 1` |
| □ `?DUP` `( n -- n n \| 0 )` | duplicates only if not zero | `0 ?DUP .S` → `<1> 0`; `5 ?DUP .S` → `<2> 5 5` |
| ■ `DEPTH` `( -- n )` | how many items are on the stack | `7 8 DEPTH .S` → `<3> 7 8 2` |
| ■ `PICK` `( ... n -- ... x )` | copies the item at position n (0 = top) | `10 20 30 2 PICK .S` → `<4> 10 20 30 10` |
| ■ `>R` `( a -- )` | moves the top to the return stack (a helper stack) | `: T 5 >R 1 R@ + R> + ; T .` → `11` |
| ■ `R>` `( -- a )` | brings back what `>R` stored, removing it from there | (in the example above) |
| ■ `R@` `( -- a )` | copies the top of the helper stack, without removing it | (in the example above) |

`>R`, `R>` and `R@` also work typed at the terminal: **the return stack is not cleared** from one line to the next (like the HP's LASTX, the value stays until used). Example: `5 >R` on one line and `R> .` on the next → `5`. Inside a word, each `>R` needs its `R>` before the `;`, because the `;` uses that stack to return to the caller. In other Forths, `>R` outside a definition may not work.

## 2. Arithmetic and comparisons

Comparisons return **-1** (true: all bits set) or **0** (false).

| Word | What it does | Effect when used |
|---|---|---|
| ■ `+` `( a b -- sum )` | adds | `7 3 + .` → `10` |
| ■ `-` `( a b -- a-b )` | subtracts | `7 3 - .` → `4` |
| ■ `*` `( a b -- a*b )` | multiplies | `7 3 * .` → `21` |
| ■ `/MOD` `( a b -- remainder quotient )` | divides and gives remainder and quotient | `17 5 /MOD .S` → `<2> 2 3` |
| □ `/` `( a b -- quotient )` | integer division | `17 5 / .` → `3` |
| □ `MOD` `( a b -- remainder )` | remainder of the division | `17 5 MOD .` → `2` |
| □ `1+` `( n -- n+1 )` | adds 1 | `5 1+ .` → `6` |
| □ `1-` `( n -- n-1 )` | subtracts 1 | `5 1- .` → `4` |
| □ `NEGATE` `( n -- -n )` | changes the sign | `5 NEGATE .` → `-5` |
| □ `ABS` `( n -- \|n\| )` | absolute value | `-7 ABS .` → `7` |
| □ `MIN` `( a b -- smaller )` | the smaller of the two | `3 8 MIN .` → `3` |
| □ `MAX` `( a b -- larger )` | the larger of the two | `3 8 MAX .` → `8` |
| ■ `AND` `( a b -- a&b )` | bitwise AND | `12 10 AND .` → `8` |
| ■ `OR` `( a b -- a\|b )` | bitwise OR | `12 10 OR .` → `14` |
| ■ `XOR` `( a b -- a^b )` | bitwise exclusive OR | `12 10 XOR .` → `6` |
| ■ `INVERT` `( a -- ~a )` | inverts all bits | `0 INVERT .` → `-1` |
| ■ `LSHIFT` `( a n -- a<<n )` | shifts n bits to the left | `1 4 LSHIFT .` → `16` |
| ■ `RSHIFT` `( a n -- a>>n )` | shifts n bits to the right | `16 2 RSHIFT .` → `4` |
| ■ `0=` `( n -- flag )` | is it zero? | `0 0= .` → `-1`; `5 0= .` → `0` |
| ■ `0<` `( n -- flag )` | is it negative? | `-3 0< .` → `-1` |
| □ `0>` `( n -- flag )` | is it positive? | `4 0> .` → `-1` |
| ■ `=` `( a b -- flag )` | are they equal? | `4 4 = .` → `-1` |
| □ `<>` `( a b -- flag )` | are they different? | `3 4 <> .` → `-1` |
| ■ `<` `( a b -- flag )` | is a less than b? | `3 5 < .` → `-1` |
| ■ `<=` `( a b -- flag )` · `>=` | less than or equal; greater than or equal | `3 3 <= .` → `-1`; `2 3 >= .` → `0` |
| □ `>` `( a b -- flag )` | is a greater than b? | `5 3 > .` → `-1` |
| ■ `U<` `( a b -- flag )` | is a less than b, unsigned | `-1 1 U< .` → `0` (the unsigned -1 is huge) |
| ■ `U<=` `( a b -- flag )` · `U>=` | the same, unsigned | `-1 1 U>= .` → `-1` |
| □ `TRUE` `( -- -1 )` | the true value | `TRUE .` → `-1` |
| □ `FALSE` `( -- 0 )` | the false value | `FALSE .` → `0` |
| □ `CELLS` `( n -- n*4 )` | bytes in n cells (4 bytes each) | `3 CELLS .` → `12` |
| □ `CELL+` `( a -- a+4 )` | address of the next cell | `100 CELL+ .` → `104` |

32-bit arithmetic: if it goes past the limit, it "wraps around" (as in hardware), without hanging. `/MOD` by zero gives `division by zero (-10)`.

## 3. Memory

**Address and cell:** memory is a row of numbered positions; the number of each one is its **address**. A **cell** is a 4-byte piece that holds a number. Words like `@` and `!` always ask for the address on the stack, never the name. That is why, with `VARIABLE X`, the name `X` **returns the address** of the cell, not the value: `X .` shows some address number, and `X @ .` shows the stored value. `42 X !` means "store 42 in the cell at address X".

**Like the HP calculator** (`STO`, `RCL`): a `VARIABLE` is the register. `VARIABLE R0` creates it; `5 R0 !` stores (STO 0); `R0 @` brings the value (RCL 0). Adding to the register (STO+ 0): `R0 @ 5 + R0 !`. Or with the standard word `+!`: `5 R0 +!` (section 9). Difference: `R0 @` and `R0 !` take the value from the data stack, without removing it from the register.

| Word | What it does | Effect when used |
|---|---|---|
| ■ `@` `( address -- value )` | **reads the value** stored in the cell at that address | `VARIABLE X 42 X ! X @ .` → `42` |
| ■ `!` `( value address -- )` | **stores the value** in the cell at that address | (in the example above) |
| ■ `C@` `( address -- byte )` | reads the byte stored at that address | `65 X C! X C@ .` → `65` |
| ■ `C!` `( byte address -- )` | stores the byte at that address | (in the example above) |
| ■ `HERE` `( -- address )` | next free place in the dictionary | `HERE 4 ALLOT HERE SWAP - .` → `4` |
| ■ `ALLOT` `( n -- )` | reserves n bytes in the dictionary | (in the example above) |
| ■ `,` `( value -- )` | stores a cell at `HERE` and advances | `HERE 99 , @ .` → `99` |
| ■ `C,` `( byte -- )` | stores a byte at `HERE` and advances | `HERE 7 C, C@ .` → `7` |
| ■ `ALIGN` `( -- )` | advances `HERE` to a multiple of 4 | — |
| ■ `ALIGNED` `( a -- a' )` | rounds the address up to a multiple of 4 | `5 ALIGNED .` → `8` |
| □ `VARIABLE` `( "name" -- )` | creates a variable (starts at 0); the name returns the address | `VARIABLE CONT 0 CONT ! CONT @ 1+ CONT ! CONT @ .` → `1` |
| □ `CONSTANT` `( n "name" -- )` | creates a constant; the name returns the value | `100 CONSTANT CEM CEM .` → `100` |
| □ `VALUE` `( n "name" -- )` | creates a value changed with `TO` | `5 VALUE V2 V2 .` → `5` |
| □ `TO` `( n "name" -- )` | changes a `VALUE` | `8 TO V2 V2 .` → `8` |
| □ `>BODY` `( xt -- a )` | address of the data of a word made with `CREATE` | internal use of `TO` |

An address outside memory gives `invalid address (-9)`; it never damages what is next to it.

## 4. Control: decisions and loops

Only inside a definition (`: ... ;`).

| Word | What it does | Effect when used |
|---|---|---|
| □ `IF` `( flag -- )` | executes what comes up to `THEN`/`ELSE` only if not zero | `: SINAL 0< IF ." neg" ELSE ." pos" THEN ; -2 SINAL` → `neg` |
| □ `ELSE` | the "otherwise" branch of the `IF` | `2 SINAL` → `pos` |
| □ `THEN` | closes the `IF` | (in the example above) |
| □ `BEGIN` `UNTIL` `( flag -- )` | repeats until the flag is true | `: T 0 BEGIN 1+ DUP . DUP 3 = UNTIL DROP ; T` → `1 2 3` |
| □ `BEGIN` `WHILE` `REPEAT` | repeats while the `WHILE` flag is true | `: T 3 BEGIN DUP WHILE DUP . 1- REPEAT DROP ; T` → `3 2 1` |
| □ `BEGIN` `AGAIN` | repeats forever (you only leave with `EXIT`, `THROW`...) | `: T 0 BEGIN 1+ DUP . DUP 3 = IF DROP EXIT THEN AGAIN ; T` → `1 2 3` |
| □ `DO` `LOOP` `( limit start -- )` | repeats with a counter; the loop goes from start to limit-1 | `: T 5 0 DO I . LOOP ; T` → `0 1 2 3 4` |
| □ `+LOOP` `( step -- )` | like `LOOP`, but with a step | `: T 10 0 DO I . 3 +LOOP ; T` → `0 3 6 9` |
| □ `I` `( -- n )` | counter of the current loop | (in the examples above) |
| □ `J` `( -- n )` | counter of the outer loop, in nested loops | `: T 2 0 DO 3 0 DO J . I . LOOP LOOP ; T` → `0 0 0 1 0 2 1 0 1 1 1 2` |
| □ `LEAVE` | leaves the `DO` loop at once | `: T 10 0 DO I . I 2 = IF LEAVE THEN LOOP ; T` → `0 1 2` |
| ■ `UNLOOP` | discards the `DO` loop before an `EXIT` | `: T 10 0 DO I 3 = IF UNLOOP EXIT THEN I . LOOP ; T` → `0 1 2` |
| ■ `EXIT` | leaves the word that is running | `: T2 1 . EXIT 2 . ; T2` → `1` |
| ■ `EXECUTE` `( xt -- )` | executes the word whose address is on the stack | `3 ' DUP EXECUTE .S` → `<2> 3 3` |
| ■ `RECURSE` | the word calls itself | `: FAT DUP 1 > IF DUP 1- RECURSE * THEN ; 5 FAT .` → `120` |

## 5. Errors

| Word | What it does | Effect when used |
|---|---|---|
| ■ `CATCH` `( xt -- code )` | runs the word protected; returns 0 if it worked, or the error number | `: T8 10 0 / ; ' T8 CATCH .` → `-10` |
| ■ `THROW` `( code -- )` | if the code is not zero, raises that error | `: T9 5 THROW ; ' T9 CATCH .` → `5` |
| □ `ABORT` `( -- )` | raises error -1 | `ABORT` → `ABORT ? aborted (-1)` |

The full list of codes, with what to do about each, is in [Error codes](errors.md). On screen, messages come out in the language chosen at installation.

**-22 (incomplete structure):** the `:` notes how many items are on the stack, and the `;` checks. Common causes: `IF` without `THEN`, `DO` without `LOOP`, `BEGIN` without `UNTIL`/`REPEAT`; an `IMMEDIATE` word that left a value (use `LITERAL`, section 6); a number between `[ ]` without `LITERAL`. The definition that fails disappears entirely.

## 6. Creating words and the compiler

| Word | What it does | Effect when used |
|---|---|---|
| ■ `:` `( "name" -- )` | starts a new word | `: XLERB 2 3 + . ;` and then `XLERB` → `5` |
| ■ `;` | ends the word | (in the example above) |
| ■ `IMMEDIATE` | the last word created also runs during compilation | `: SAUDA ." hi " ; IMMEDIATE : T5 SAUDA ." later " ; T5` → `hi later` (the `hi` comes out when compiling). If it leaves a value on the stack, use `LITERAL` to store it in the word: `: PROVA7 7 ; IMMEDIATE : PROVA10 PROVA7 LITERAL ; PROVA10 .` → `7`. Without the `LITERAL` (`: PROVA8 PROVA7 ;`) → `; ? incomplete structure (-22)` |
| ■ `CREATE` `( "name" -- )` | creates a word that returns the address of its data | `CREATE V 3 , 4 , V @ . V CELL+ @ .` → `3 4` |
| ■ `DOES>` | says what the words created by this definition do | `: DOUBLE CREATE , DOES> @ 2 * ; 9 DOUBLE NINE NINE .` → `18` |
| ■ `'` `( "name" -- xt )` | gets the execution address of a word | `3 ' DUP EXECUTE .S` → `<2> 3 3` |
| ■ `FIND` `( c-addr -- c-addr 0 \| xt ±1 )` | looks up a name (with the length in the first byte) | `CREATE N 3 C, 68 C, 85 C, 80 C, N FIND NIP .` → `-1` (found `DUP`) |
| ■ `[` `]` | leaves and returns to compilation mode, to do a calculation during the definition | `: T6 [ 2 3 + ] LITERAL . ; T6` → `5` |
| ■ `LITERAL` `( n -- )` | stores a number inside the definition | (in the example above) |
| ■ `STATE` `( -- address )` | 0 = interpreting, nonzero = compiling | `STATE @ .` → `0` |
| ■ `POSTPONE` `( "name" -- )` | makes the new word compile `name` (used to create words like `IF`) | `: SOMA2 2 + ; : S2I POSTPONE SOMA2 ; IMMEDIATE : T7 1 S2I . ; T7` → `3` |
| ■ `LATEST` `( -- address )` | address of the header of the last word created | internal use of `WORDS` |
| ■ `SLITERAL` `( a n -- )` | stores a text inside the definition | internal use of `S"` |

## 7. Text, input and output

| Word | What it does | Effect when used |
|---|---|---|
| □ `.` `( n -- )` | shows the number and removes it from the stack | `7 3 + .` → `10` |
| □ `.S` `( -- )` | shows the whole stack, removing nothing | `10 20 30 .S` → `<3> 10 20 30` |
| ■ `EMIT` `( code -- )` | shows the character with the given code | `65 EMIT` → `A` |
| □ `CR` | goes to a new line | `65 EMIT CR 66 EMIT` → `A` and, on the line below, `B` |
| □ `SPACE` | shows a space | `65 EMIT SPACE 66 EMIT` → `A B` |
| □ `SPACES` `( n -- )` | shows n spaces | `65 EMIT 3 SPACES 66 EMIT` → `A   B` |
| □ `TYPE` `( a n -- )` | shows n characters from the address | `: T18 S" abc" TYPE ; T18` → `abc` |
| □ `S"` `( "text" -- a n )` | stores the text up to `"` and returns address and length; inside and outside a definition | (in the example above); directly: `S" outside" TYPE` → `outside` |
| □ `."` `( "text" -- )` | shows the text up to `"`; inside and outside a definition | `: OI ." hello" ; OI` → `hello`; directly: `." direct"` → `direct` |
| □ `.(` `( "text" -- )` | shows the text up to `)`, immediately | `.( hi)` → `hi` |
| □ `CHAR` `( "x" -- code )` | code of the next character | `CHAR A .` → `65` |
| □ `[CHAR]` | the same, inside a definition | `: T19 [CHAR] A EMIT ; T19` → `A` |
| ■ `KEY` `( -- code )` | gets the next character from the input; in the PC window, it only arrives after Enter | `KEY .` and, on the next line, `A` → `65` |
| □ `PAGE` | clears the whole screen, including what scrolled up, like Windows' `cls` | `PAGE` → clear screen, cursor in the corner (sends `ESC [2J ESC [H`) |
| ■ `KEY?` `( -- flag )` | is a key waiting? | — |
| ■ `MS-TICKS` `( -- ms )` | milliseconds since the board (or the PC) powered on | `MS-TICKS 0> .` → `-1` |
| ■ `BYE` | exits the program (PC) | `BYE` closes the window |

## 8. Numbers and reading the text

| Word | What it does | Effect when used |
|---|---|---|
| ■ `BASE` `( -- address )` | the number base (10 = decimal) | `2 BASE ! 101 DECIMAL .` → `5` |
| □ `DECIMAL` | turns on base 10 | (in the example above) |
| □ `HEX` | turns on base 16 | `HEX FF DECIMAL .` → `255` |
| ■ `PARSE` `( delimiter -- a n )` | reads the text up to the delimiter | `: T3 41 PARSE TYPE ; T3 house) 5 .` → `house5` |
| ■ `PARSE-NAME` `( -- a n )` | reads the next word | `PARSE-NAME abc TYPE` → `abc` |
| ■ `EVALUATE` `( a n -- )` | executes a text that is in memory | `: T4 S" 2 3 + ." EVALUATE ; T4` → `5` |
| ■ `SOURCE` `( -- a n )` | the line being read | `SOURCE TYPE` shows the line itself |
| ■ `>IN` `( -- address )` | how far the line has been read | advanced use |
| □ `(` | comment up to `)` | `( this is a comment )` → nothing |
| □ `\` | comment up to the end of the line | `\ this too` → nothing |
| □ `WORDS` | lists the dictionary words, from newest to oldest | `WORDS` → `T19 T18 ... EXIT EXECUTE` |

## 9. More standard words

| Word | What it does | Effect when used |
|---|---|---|
| □ `+!` `( n address -- )` | adds n to the stored value (like the HP's STO+) | `VARIABLE R0 5 R0 ! 3 R0 +! R0 @ .` → `8` |
| □ `2SWAP` `( a b c d -- c d a b )` | swaps the top two pairs | `1 2 3 4 2SWAP .S` → `<4> 3 4 1 2` |
| □ `2OVER` `( a b c d -- a b c d a b )` | copies the second pair to the top | `1 2 3 4 2OVER .S` → `<6> 1 2 3 4 1 2` |
| □ `2@` `2!` | reads and stores a pair of cells | `CREATE PAR 2 CELLS ALLOT 10 20 PAR 2! PAR 2@ .S` → `<2> 10 20` |
| □ `WITHIN` `( n low high -- flag )` | low ≤ n < high? | `5 1 10 WITHIN .` → `-1`; `10 1 10 WITHIN .` → `0` |
| □ `2*` `2/` | doubles; divides by 2 rounding down | `7 2* .` → `14`; `-7 2/ .` → `-4` |
| □ `0<>` | is it nonzero? | `5 0<> .` → `-1` |
| □ `*/` `( a b c -- a*b/c )` | multiplies and divides without overflowing in the middle (64 bits) | `1000000 1000000 1000 */ .` → `1000000000` |
| □ `*/MOD` | the same, with remainder and quotient | — |
| □ `S>D` `( n -- d )` | 1-cell number to 2 cells (64 bits) | used with `FM/MOD` and `SM/REM` |
| ■ `M*` <b style="color:#ff9f1c">UM*</b> | multiplies giving a 64-bit result (signed and unsigned) | `65536 65536 UM* . .` → `1 0` (high part first) |
| ■ `UM/MOD` | divides unsigned 64 bits by 32: remainder and quotient | base of `#` |
| ■ `SM/REM` | signed, symmetric division (like `/MOD`) | `-7 S>D 2 SM/REM . .` → `-3 -1` |
| □ `FM/MOD` | signed division, rounding down | `-7 S>D 2 FM/MOD . .` → `-4 1` |
| □ `U.` `( u -- )` | shows unsigned | `-1 U.` → `4294967295` |
| □ `<#` `#` `#S` `HOLD` `SIGN` `#>` | build a number as text, the standard way | `.` is now made with them: `-2147483648 .` → `-2147483648` |
| □ `?DO` | like `DO`, but does not enter if limit = start | `: T1 5 5 ?DO I . LOOP ." end" ; T1` → `end` |
| □ `FILL` `( a n c -- )` | fills n bytes with c | `CREATE BUF 8 ALLOT BUF 8 42 FILL BUF 8 TYPE` → `********` |
| □ `MOVE` `( source destination n -- )` | copies n bytes, correct even with overlap | `S" abcdef" BUF SWAP MOVE BUF BUF 2 + 4 MOVE BUF 6 TYPE` → `ababcd` |
| □ `CMOVE` `CMOVE>` | copy from start to end / from end to start | — |
| □ `COUNT` `CHARS` `CHAR+` | text with length in the 1st byte; size of characters | — |
| □ `S"` `."` (outside a definition) | now also work typed directly | `S" hello world" TYPE` → `hello world`; `." direct"` → `direct` |
| □ `ABORT"` `( flag "text" -- )` | if the flag is true, shows the text and aborts | `: T4 0= ABORT" got zero" ." passed" ; 0 T4` → `got zero` and `T4 ? aborted (-1)` |
| □ `ACCEPT` `( a n -- read )` | reads up to n characters from the keyboard, up to Enter | — |
| □ `[']` | the `'` inside a definition | `: T3 ['] DUP EXECUTE ; 4 T3 .S` → `<2> 4 4` |
| □ `SEE` | shows how the word was defined | `: SQUARE DUP * ; SEE SQUARE` → `: SQUARE DUP * ;`; `SEE DUP` → `core primitive (layer 1)` |
| □ `MARKER` | creates a marker; executing the name removes the marker and everything that came after | `MARKER LIMPA : X1 1 ; LIMPA X1` → `X1 ? unknown word (-13)` |
| □ `FORGET` | removes the word and all those created after it (ANS standard) | `FORGET SQUARE`; `FORGET DUP` → `core or base word: cannot be removed (-15)` |

`SEE` shows `IF`, `DO` and the others with the source names (section 10).

## 10. The complete standard set

With these, layer 2 has the entire CORE set of the ANS standard, CORE EXT (except the obsolescent ones), plus `?` and `DUMP` (TOOLS) and `/STRING BLANK COMPARE SEARCH` (STRING).

| Word | What it does | Effect when used |
|---|---|---|
| □ `BL` | the code of the space | `BL .` → `32` |
| □ `U>` | greater, unsigned | `-1 1 U> .` → `-1` (the unsigned -1 is the largest number) |
| □ `ROLL` `( xu ... x0 u -- ... xu )` | takes item u from the stack and puts it on top | `1 2 3 4 3 ROLL .S` → `<4> 2 3 4 1` |
| □ `2>R` `2R>` `2R@` | two items at once on the return stack | `: T-2R 10 20 2>R 2R@ 2R> ; T-2R .S` → `<4> 10 20 10 20` |
| □ `CASE` `OF` `ENDOF` `ENDCASE` | chooses by value; whatever does not fall in an `OF` goes to the end | `: DIA CASE 1 OF ." sunday" ENDOF 2 OF ." monday" ENDOF ." other: " DUP . ENDCASE ;` `1 DIA 9 DIA` → `sunday` `other: 9` |
| ■ `:NONAME` `( -- xt )` | nameless definition; leaves the xt | `:NONAME 3 * ; 7 SWAP EXECUTE .` → `21`; `RECURSE` works inside it |
| □ `COMPILE,` `( xt -- )` | compiles the word xt into the definition in progress | `: T-COMP [ ' DUP COMPILE, ] * ; 6 T-COMP .` → `36` |
| ■ `C"` | text with the length in the 1st byte (only inside a definition) | `: T-C" C" abc" ; T-C" COUNT TYPE` → `abc` |
| □ `DEFER` `IS` `ACTION-OF` `DEFER@` `DEFER!` | a word that executes another, swapped later | `DEFER FALA :NONAME ." hello" ; IS FALA FALA` → `hello`; without the `IS`: `FALA ? DEFER with no action (IS is missing) (-265)` |
| □ `BUFFER:` `( n "name" -- )` | reserves n named bytes | `10 BUFFER: AREA` |
| □ `ERASE` `BLANK` `( a n -- )` | fills with zeros; with spaces | `AREA 3 BLANK AREA C@ .` → `32` |
| □ `PAD` | the user's scratch area, 128 bytes | `PAD 3 65 FILL PAD 3 TYPE` → `AAA` |
| □ `.R` `U.R` `( n width -- )` | shows right-aligned | `-42 6 .R 42 6 U.R` → `   -42    42` |
| □ `HOLDS` | puts a whole text into the number being built (`<# #>`) | `0 0 <# 35 HOLD S" xy" HOLDS #> TYPE` → `xy#` |
| □ `?` `( address -- )` | shows the stored value | `VARIABLE V 77 V ! V ?` → `77` |
| □ `DUMP` `( a n -- )` | shows memory in hexadecimal, 16 bytes per line | `CREATE DD 65 C, 66 C, 0 C, 255 C, DD 4 DUMP` → `5A54: 41 42 00 FF  AB..` (the address changes) |
| □ `/STRING` `( a n k -- a+k n-k )` | skips k characters from the start | `S" abcdef" 2 /STRING TYPE` → `cdef` |
| □ `COMPARE` | 0 = equal; -1 = the first comes before; 1 = after | `S" abc" S" abd" COMPARE .` → `-1`; `S" ab" S" abc" COMPARE .` → `-1` |
| □ `SEARCH` | looks for a text inside another | `S" the rat gnawed" S" rat" SEARCH . TYPE` → `-1 rat gnawed` |
| □ `S\"` | like `S"`, with escapes: `\n` `\t` `\r` `\e` `\q` or `\"` `\\` `\xHH` `\a \b \f \v \l \m \z` | `S\" a\tb" TYPE` → `a	b` (with a tab) |
| □ `WORD` `( c -- c-addr )` | skips leading c and reads up to the next c (old way; the new one is `PARSE-NAME`) | `CHAR , WORD ,,um, COUNT TYPE` → `um` |
| □ `>NUMBER` `( ud a n -- ud' a' n' )` | joins digits (in `BASE`) into a 64-bit number, until another character is found | `0 0 S" 1234xy" >NUMBER TYPE . .` → `xy0 1234` |
| □ `ENVIRONMENT?` | asks about a limit of this Forth | `S" MAX-N" ENVIRONMENT? . .` → `-1 2147483647`; `S" FLOORED" ENVIRONMENT? . .` → `-1 0` (the division is symmetric); anything it does not know → `0` |
| ■ `SOURCE-ID` | where the text comes from: `0` keyboard, `-1` `EVALUATE`, otherwise the file | `SOURCE-ID .` → `0` |
| ■ `REFILL` | gets the next line of input (keyboard or file); in `EVALUATE` and `LOAD` it gives `0` | `REFILL` and, on the next line, `.` → `-1` |
| □ `SAVE-INPUT` `RESTORE-INPUT` | save and restore the position in the input; only within the same line or text (outside it, `RESTORE-INPUT` gives `-1` = could not, as the standard allows) | — |
| □ `QUIT` | empties the return stack and goes back to the keyboard, with no message; the data stack goes back to what it was before the line | `: T-QUIT 1 2 >R >R QUIT ." does not appear" ;` `T-QUIT` → nothing |

**Readable SEE:** `SEE` shows `IF ELSE THEN BEGIN UNTIL AGAIN WHILE REPEAT DO ?DO LOOP +LOOP LEAVE DOES>` and `."` as in the source. Real examples: `: S2 BEGIN DUP WHILE 1- REPEAT DROP ;` and `: S4 10 0 ?DO I 5 = IF LEAVE THEN 2 +LOOP ;` come back the same. Limits: `CASE` appears as what it compiles to (`1 OVER = IF DROP ... ELSE ... THEN THEN`); `BEGIN ... IF ... AGAIN THEN` appears as `BEGIN ... WHILE ... REPEAT`, because both forms compile the same.

**Left out on purpose** (obsolescent in Forth 2012): `TIB` `#TIB` `EXPECT` `SPAN` `QUERY` `CONVERT` `[COMPILE]`. In their place: `SOURCE`, `ACCEPT`, `REFILL`, `>NUMBER`, `POSTPONE`.

## 11. Files, INCLUDE and modules

File names are relative to the folder where the program is running. On the PC they are Windows files; on the board they are the ones in flash (LittleFS), with the same words. File words return a **code** (ior): `0` = worked; `-37` = file error; `-38` = file not found.

| Word | What it does | Effect when used |
|---|---|---|
| □ `INCLUDE` `( "file" -- )` | loads and interprets a whole file, line by line; valid until reset | `INCLUDE data/m3-inc.fs` → `m3-inc loaded`; then `5 DOUBLE .` → `10` |
| ■ `INCLUDED` `( a n -- )` | the same, with the name on the stack | `S" data/m3-inc.fs" INCLUDED` |
| (error in a file) | shows the file and the line, and stops the file (and those that included it); what came before the error stays | `INCLUDE data/m3-error.fs` → `data/m3-error.fs line 3: NO-SUCH-WORD ? unknown word (-13)` |
| ■ `R/O` <b style="color:#ff9f1c">W/O</b> <b style="color:#ff9f1c">R/W</b> <b style="color:#ff9f1c">BIN</b> | open mode: read only, write only, both; `BIN` = binary | — |
| ■ `CREATE-FILE` `( a n mode -- id ior )` | creates the file (erases the contents, if it exists) | `S" m3-tmp.txt" R/W CREATE-FILE . VALUE ARQ` → `0` |
| ■ `OPEN-FILE` `( a n mode -- id ior )` | opens a file that already exists | `S" nao-tem.txt" R/O OPEN-FILE . .` → `-38 0` |
| ■ `WRITE-LINE` `( a n id -- ior )` | writes the text and goes to a new line | `S" first line" ARQ WRITE-LINE .` → `0` |
| ■ `WRITE-FILE` `( a n id -- ior )` | writes the text, without a new line | — |
| ■ `READ-LINE` `( a n id -- read flag ior )` | reads a line; flag `0` = end of file | `CREATE LB 80 ALLOT LB 80 ARQ READ-LINE . . LB SWAP TYPE` → `0 -1 first line` |
| ■ `READ-FILE` `( a n id -- read ior )` | reads n bytes | `LB 5 ARQ2 READ-FILE . LB SWAP TYPE` → `0 first` |
| ■ `FILE-SIZE` `( id -- ud ior )` | size in bytes (a 2-cell number) | `ARQ FILE-SIZE . . .` → `0 0 23` (code, high part, low part) |
| ■ `FILE-POSITION` <b style="color:#ff9f1c">REPOSITION-FILE</b> | where reading/writing is; change the place | `0 0 ARQ REPOSITION-FILE .` → `0` (back to the start) |
| ■ `CLOSE-FILE` `( id -- ior )` | closes | `ARQ CLOSE-FILE .` → `0` |
| ■ `RENAME-FILE` `( a1 n1 a2 n2 -- ior )` | changes the name | `S" m3-tmp.txt" S" m3-tmp2.txt" RENAME-FILE .` → `0` |
| ■ `DELETE-FILE` `( a n -- ior )` | deletes the file | `S" m3-tmp2.txt" DELETE-FILE .` → `0`; again → `-38` |
| ■ `UNUSED` `( -- n )` | free bytes in the dictionary | `UNUSED 0> .` → `-1` |
| ■ `MODULE` `name` ... <b style="color:#ff9f1c">END-MODULE</b> | the words between the two become part of module `name` | file with `MODULE m3mod` / `: VERSION 1 ;` / `: USES-IT VERSION 10 * ;` / `END-MODULE`; `INCLUDE` it; `VERSION . USES-IT .` → `1 10` |
| ■ `RELOAD` `name` | loads the file `name.fs` again and swaps the module, without losing the others | with `: VERSION 2 ;` in the file: `RELOAD data/m3mod VERSION . USES-IT .` → `2 20` |
| (RELOAD with an error) | the new words leave and **the previous version stays in force** | `data/m3mod.fs line 3: ERROR-HERE ? unknown word (-13)`; `VERSION .` → `2` |
| ■ `MODULES` | lists the loaded, installed and stored modules (sections 13 and 16) | `MODULES` → `m3mod (2 words)` |

**Cautions (the same as the Forth standard's):**
- A word **from outside the module**, compiled before the `RELOAD`, keeps calling the old version: `: CALLS-IT VERSION ;` made with version 1 → after the `RELOAD`, `CALLS-IT .` → `1`. To pick up the new one, recompile the word (or put it in the module).
- The memory of the replaced words does not come back on each `RELOAD`; `UNUSED` shows how much is left. Restarting the program gives everything back.
- `S"` outside a definition has **two** temporary places, so two on the same line work: `S" a.txt" S" b.txt" RENAME-FILE`.
- `MODULE` inside `MODULE` gives an error (-258); `END-MODULE` alone gives an error (-260).

## 12. Blocks: the board's parameters

A block is the **board's .INI**: 1 KB (16 lines of 64 characters) stored in a file (`blocks.fb` in the current folder; `USE` changes it). Block n sits at position n×1024 of the file. **Block 0 is the system block**: see below. The block's RAM (1 KB) is only used from the first `BLOCK` on. It only writes to the file with `FLUSH`/`SAVE-BUFFERS`, or when another block takes the place of one marked with `UPDATE`.

| Word | What it does | Effect when used |
|---|---|---|
| □ `USE` `( "file" -- )` | starts using another block file (writes what was pending first) | `USE data/m3b.fb` |
| □ `BLOCK` `( n -- address )` | brings block n into RAM and returns where it is; if the block does not exist yet, the file grows with spaces | `6 BLOCK C@ .` → `32` (space); the file now has `7168` bytes (blocks 0 to 6) |
| □ `BUFFER` `( n -- address )` | like `BLOCK`, but does not read the file: it comes full of spaces, for writing a new block | — |
| □ `UPDATE` | marks the RAM block as changed | `... MOVE UPDATE` |
| □ `FLUSH` | writes the changed block and empties the RAM | `FLUSH` |
| □ `SAVE-BUFFERS` `EMPTY-BUFFERS` | only writes; only empties (without writing) | `EMPTY-BUFFERS 1 LOAD` reads from the file again |
| □ `LOAD` `( n -- )` | executes the block as Forth text, line by line (the `\` holds to the end of the 64-column line) | block 1 with `MACHINE: ROBOT-01` and `1810 TO SERVO-0`: `1 LOAD MACHINE COUNT TYPE SPACE SERVO-0 .` → `ROBOT-01 1810` |
| □ `THRU` `( first last -- )` | `LOAD` of several consecutive blocks | `3 4 THRU` → `block-3 block-4 block-3 back-to-4` (4 does `3 LOAD`) |
| □ `LIST` `( n -- )` | shows the block with each line's number | `1 LIST` → `block 1` and the lines ` 1 \ block 1: board parameters`, ` 2 MACHINE: ROBOT-01`... |
| □ `BLK` `SCR` | block that `LOAD` is executing (0 = none); last block of `LIST` | `BLK @ .` → `0` |
| □ `-TRAILING` `( a n -- a n' )` | removes the spaces at the end of a text | used by `LIST` |
| (error in a block) | shows the block and the line | `2 LOAD` → `block 2 line 2: NO-SUCH-WORD ? unknown word (-13)` |
| (block 0 and LOAD) | `LOAD` does not load block 0 (ANS standard); a negative number is also refused | `0 LOAD` → `LOAD ? invalid block number (-35)`; `-5 BLOCK` → `BLOCK ? invalid block number (-35)` |

**Block 0, the system block:**
- **Read and edit it like the others:** `0 LIST`, `0 BLOCK`, `UPDATE`, `FLUSH`.
- **Boot executes it by itself, last** (after the base; on the board, also after the installed modules), if the block file exists. It does not create a file. An error is shown and the prompt appears: `block 0 line 2: NO-SUCH-WORD ? unknown word (-13)`.
- **It only writes after being tested in RAM.** Before writing block 0 (on `FLUSH`, on `SAVE-BUFFERS` or when another block takes its place), the new text runs, already applying the values. With an error, the write is refused: `block 0 line 3: NO-SUCH-WORD-0 ? unknown word (-13)` and `? block 0 refused: the old one stays (-263)`. The file keeps the old one, and the RAM keeps the edited text, still marked, to fix it; `EMPTY-BUFFERS` gives up the edit.
- **It cannot be erased:** a fully blank block 0 is refused: `0 BLOCK 1024 BLANK UPDATE FLUSH` → `FLUSH ? block 0 blank: the old one stays (-264)`.
- Block 0 can call others: `3 LOAD` inside it works (the text runs from a copy).
- **This is where your modules' pins and calibrations live:** the module declares a `VARIABLE` (`LDR-PIN`) and block 0 writes the number (`26 LDR-PIN !`). This way the same module serves any board and any assembly. See [Modules](modules.md#pins-and-calibration-in-block-0).

**Example parameter block** (what the test writes to block 1 and `1 LOAD` applies):

```forth
\ block 1: board parameters
MACHINE: ROBOT-01
1810 TO SERVO-0      \ base servo calibration
4880 TO SERVO-90
7950 TO SERVO-180
```

`MACHINE:` and the `SERVO-...` `VALUE`s are words of the user's program (in the test, defined before the `LOAD`). A definition may take more than one line of the block (`: SUM3 ...` on one line, `+ + ;` on the other). `FORGET` and `MARKER` do not erase the blocks' RAM.

## 13. INSTALL and UNINSTALL: the module stays in flash

On the PC, the "flash" is the `flash` folder inside the folder where the program runs; on the board it is `/flash` in LittleFS. There live:
- `flash/boot.lst`: the installed modules, one name per line, in boot order;
- `flash/name.fs`: the module's text;
- `flash/name.cod`: the compact codes of its words and the signatures, for example `F0B2 ROBO_MOVE U8 S16 U8 --`.

| Word | What it does | Effect when used |
|---|---|---|
| ■ `INSTALL` `name` | writes to flash **the text of the module that is in RAM** (the tested version), the codes of its words, and puts the name in the boot list. Safe write: temporary file, verifies by reading back, only then swaps | `MODULE m4mod` / `: M4-DOUBLE 2 * ;` / ... / `END-MODULE`, then `INSTALL m4mod`; `MODULES` → `m4mod (2 words) installed` |
| (INSTALL without the module in RAM) | refuses: load and test first | `INSTALL m4mod` before the `MODULE` → `m4mod ? INSTALL: the module is not in RAM (load and test it first) (-266)` |
| (INSTALL after RELOAD) | writes the version that is in force; a `RELOAD` with an error changes nothing | version 2 loaded, version 3 with an error: flash gets 2 |
| ■ `UNINSTALL` `name` | takes the module out of the boot list and the dictionary; **the files stay** in flash | `UNINSTALL m4mod 5 M4-DOUBLE .` → `M4-DOUBLE ? unknown word (-13)`; `flash/m4mod.fs` is still there |
| (UNINSTALL of the core or the base) | refuses | `UNINSTALL base` → `base ? UNINSTALL: core and base cannot be removed (-267)`; a module that does not exist → `-268` |
| ■ `MODULES` | now also shows which are installed | `m4mod (2 words) installed`; installed but failed at boot: `m4erro (installed, not loaded)` |
| ■ `LIST-MODULE` `name` | shows the **module's source text**, from `MODULE` to `END-MODULE`, as it was sent, with the comments: the RAM one (the version under test) or, if it is not in RAM, the flash one (the installed one). It compiles nothing. Sibling of the blocks' `LIST` | `LIST-MODULE SPEED` → SPEED's text and ` ok`; a module that does not exist → `NOTHING ? unknown module (-268)` |
| ■ `DELETE` `name` | deletes **only** a loose word (typed outside a module); the others stay. If there was a previous one with the same name, it takes effect again. Whoever already called it keeps working (the memory comes back at reset). The AIA-FORTH way; `FORGET` also erases everything that came after | `: X 1 . ;` `: X 2 . ;` `DELETE X` `X` → `1`; `DELETE SPIN` (from SPEED) → `SPIN ? DELETE: module word (edit the module or remove it with UNINSTALL) (-290)`; `DELETE DUP` → `-15` |
| (the boot) | after the base, loads the modules in the list, in order; before each one, gives back its codes; last, block 0 | the module's word works right at power-on: `5 M4-DOUBLE .` → `10` |
| (error at boot) | shows the error and goes on with the next module; the prompt always appears | `flash/m4erro.fs line 2: NO-SUCH-WORD ? unknown word (-13)` |

**What goes to flash is the text from `MODULE` to `END-MODULE`**, line by line, as it was typed or loaded. Whatever comes after `END-MODULE`, on the same line, is left out. An `INCLUDE` inside the module stays as the `INCLUDE` line: the included file is not copied and must exist at boot. A module inside a block is only stored whole if it fits in one block.

At boot, a module with an error is shown and skipped; boot goes on with the next one and the prompt always appears.

## 14. OVERLAY: load, use and give the memory back

For a large routine of occasional use (for example, a diagnostic of all the sensors): the heavy module stays in flash, outside the boot list; `OVERLAY` loads it, the program uses it, saves the result, and `END-OVERLAY` gives the memory back. Examples checked on the PC and on the board.

| Word | What it does | Effect when used |
|---|---|---|
| (store the module in flash, outside boot) | `INSTALL name` writes; `UNINSTALL name` takes it out of boot and the dictionary, **the file stays** | `MODULE DIVE` / `: SENSORS 12345 PHOTO ! ;` / `END-MODULE` / `INSTALL DIVE` / `UNINSTALL DIVE` |
| ■ `OVERLAY` `name` | marks where the dictionary is and loads `flash/name.fs` (with the compact codes from `name.cod`). With an error in the file, nothing of it stays and the memory comes back | on the board: `OVERLAY DIVE` → `MODULES` shows `DIVE (2 words) in overlay`; the dictionary used 108 bytes |
| ■ `END-OVERLAY` | takes the dictionary back to the mark of the newest `OVERLAY`: the overlay's words **and those created after it** disappear; the memory comes back in full | on the board: `SENSORS END-OVERLAY` → free memory equal to what it was before (difference `0`); `PHOTO @ .` → `12345`; `SENSORS` → `unknown word (-13)` |
| (the "photo") | the result stays in a variable created **before** the `OVERLAY`, or in a block/file | `VARIABLE PHOTO` before; `SENSORS` writes to it |
| (inside a word) | `OVERLAY` reads the name on the spot; inside a definition, use `EVALUATE` | `: CHECK S" OVERLAY m4ov M4-MEASURE END-OVERLAY" EVALUATE ;` |
| (one inside another) | up to 4 at the same time; `END-OVERLAY` closes the newest | the 5th → `too many overlays (at most 4, one inside the other) (-280)` |
| (refusals) | `END-OVERLAY` without an overlay (-281); from inside the overlay itself, because it would erase the code that is running (-282); `OVERLAY` of a module that is already in RAM (-283); swapping or removing, during the overlay, a module loaded before it (-284); in the middle of a definition (-29) | `: M4-SAI END-OVERLAY ;` inside the overlay → `M4-SAI ? END-OVERLAY from inside the overlay itself (-282)` |

**When to use it:** for a large routine of occasional use (checking all the house's sensors, calibrating, a report). The price is the time to load the module from flash each time; the programmer chooses what stays resident and what becomes an overlay. **Caution:** `UNINSTALL` does not give back at once the memory of the module that was loaded; restarting the board does. `OVERLAY` and `RUN` give everything back.

## 15. COMPILE-NATIVE: machine code on the board

After testing, the module becomes machine code **on the board itself**, with no compiler on the PC. The result is always the same as the interpreted one; only the time changes. Measurements: [Performance](benchmarks.md). On the PC there is no machine code: `COMPILE-NATIVE` gives -285.

| Word | What it does | Effect when used (on the board) |
|---|---|---|
| ■ `COMPILE-NATIVE` `name` | the `:` words of module `name` become machine code; writes the text and the code to flash and puts the module in boot. Shows how many became native and which stayed interpreted, with the reason | `COMPILE-NATIVE NB` → `6 native, 0 interpreted; stored for boot` |
| (loose word) | a word outside a module stays native only until reset | `SPIN native until reset (for boot: COMPILE-NATIVE of the module)` |
| (what stays interpreted) | a word with `DOES>`; the rest becomes native: `IF ELSE THEN`, `BEGIN UNTIL`, `DO ?DO LOOP +LOOP LEAVE`, `I J`, `EXIT`, `RECURSE`, `S"`, `."`, numbers, `EXECUTE`, variables, constants, `VALUE`, `CATCH`/`THROW` | `T-CREATE stays interpreted: it has DOES>` |
| `COMPILE-NATIVE BASE` | compiles the whole base. The installer already does this; redo it after updating the firmware | shows how many words became native |
| (`SEE` of a native one) | warns and shows the body | `( native ) : SPIN 1000000 0 DO LOOP ;` |
| ■ `UNINSTALL-NATIVE` `name` | deletes only the stored native code; the module goes back to interpreted | — |

| Case | What happens |
|---|---|
| reset after `COMPILE-NATIVE` | the module comes back native |
| module edited and loaded into RAM again | the RAM version is in force, interpreted; the stored native code is kept for the next boot |
| `INSTALL` of a native module | writes the text and discards the native code: `NB: native code discarded: use COMPILE-NATIVE again` |
| new firmware | the module runs interpreted and boot warns: `use COMPILE-NATIVE NB` |
| text that does not match the native code | runs interpreted and warns |
| module in overlay | refused (-288) |

A native word calls another native one directly. Deep recursion gives -5 (return stack full) and does not hang the board. That includes `RECURSE` as the last word of a definition, which goes down to about 60 levels: to repeat more than that, use `BEGIN`.

## 16. Applications, CHAIN and catalog

Details and cases in [Modules](modules.md). Examples checked on the Arduino Nano RP2040 Connect.

| Word | What it does | Effect when used |
|---|---|---|
| ■ `RUN` `name` | `OVERLAY` + runs the module's `MAIN` word + `END-OVERLAY` | `MODULE REPORT` ... `: MAIN ... ;` `END-MODULE` `INSTALL REPORT` `UNINSTALL REPORT` `RUN REPORT` → shows the report; afterwards `' MAIN` → `-13` |
| □ `CHAIN` `name` | inside a `RUN`: the current module leaves and the next one enters in its place, running its `MAIN`; the stack passes along (game stages). Outside a `RUN`, it counts as `RUN` | `: MAIN 10 + CHAIN STAGE2 ;` |
| ■ `DELETE-MODULE` `name` | deletes the stored module (text and native) | `DELETE-MODULE REPORT` → `MODULES` no longer shows it |
| ■ `UNINSTALL-NATIVE` `name` | deletes only the stored native code; the module goes back to interpreted | — |
| ■ `CATALOG-SERVER` `( a n -- )` | stores the catalog address | `S" http://server:8080" CATALOG-SERVER` |
| ■ `CATALOG` | shows the server's list and what is already on the board | ESP32 and ESP32-C3 |
| ■ `DOWNLOAD` `name` | fetches `name.fs` from the catalog, loads, compiles and stores | ESP32 and ESP32-C3; on the Nano, **-304** |
| ■ `APPS` / <b style="color:#ff9f1c">APP</b> `( n -- )` | lists the applications; `n APP` runs item n | — |
| (MODULES) | also shows the stored ones and which are native | `GASCAL (stored, for OVERLAY)`; `IMU (9 words) installed native` |

## 17. Board resources: NEEDS, HAS?, RESOURCES

**A single AIA-FORTH:** every word exists on every board. What the board does not have gives **-310** when used; the program loads and the rest runs.

| Word | What it does | Effect when used (Nano RP2040 Connect) |
|---|---|---|
| ■ `RESOURCES` | shows this firmware's resources, with the C extensions at the end | `RESOURCES` → `GPIO ADC PWM WIFI MQTT I2C MIC RMT` |
| ■ `HAS?` `( a n -- flag )` | does the board have the resource? | `S" RMT" HAS? .` → `-1`; on the PC → `0` |
| ■ `NEEDS` `name` | at the start of a module or block: without the resource, it stops there with **-311** and nothing of the module stays | `NEEDS ADC` on the module's 2nd line |

Each board's resources: Nano `GPIO ADC PWM WIFI MQTT I2C MIC RMT`, plus `NET` with Wi-Fi module (NINA) 1.6.0 or newer; C3 `GPIO ADC PWM WIFI NET MQTT BLE I2C RMT PEER`; ESP32 `GPIO ADC PWM WIFI NET MQTT BLE I2C RMT PEER`; ESP-Mosaico `MOSAICO SCREEN GPIO ADC PWM` and the extensions `PEER RGB RMT TOUCH`; PC `PC`.

## 18. Time and system

| Word | What it does | Effect when used |
|---|---|---|
| ■ `MS` `( u -- )` | waits u milliseconds **while yielding** (Wi-Fi, MQTT and console keep going) | `250 MS` → 250 ms |
| ■ `PAUSE` | yields to the system once; use in a long loop | — |
| ■ `RESET-REASON` `( -- n )` | why the board restarted: 0 unknown, 1 power, 2 pin or USB, 3 program, 4 fatal error, 5 watchdog, 6 brownout, 7 deep sleep | — |
| ■ `.RESET-REASON` | the same, as text | Nano after flashing: `restart by the program (BYE, update)` |
| ◆ `HEAP-FREE` `( -- n )` | free bytes in the system heap (board) | — |
| ◆ `FACTORY-RESET` | back to the factory state; asks for confirmation (see the end of this file) | — |

## 19. Pins: GPIO, ADC and PWM

**◆ = board word** (in C, in each board's firmware; same names and stack effects on all). Pins by the **chip number** (GPIO). A pin busy with another use (PWM, ADC, an extension): **-296**; a pin that does not exist or cannot be used: **-295**.

**On the ESP-Mosaico:** only the side connector pins (left: 4 12 13 15 16 17 18 19 48 53 55; right: 5 10 11 38 46 47); with an attached board in use by another program, **-296**; PWM on up to 2 pins at the same time; ADC up to about 1 V. Details in [Boards](boards/esp-mosaico.md#pins).

| Word | What it does | Effect when used (Nano RP2040 Connect) |
|---|---|---|
| ◆ `GPIO-OUTPUT` `GPIO-INPUT` `GPIO-PULLUP` `GPIO-PULLDOWN` `( pin -- )` | pin mode | `25 GPIO-OUTPUT` |
| ◆ `GPIO!` `( value pin -- )` | turns on (nonzero) or off | `0 5 GPIO!` |
| ◆ `GPIO@` `( pin -- flag )` | reads: -1 high, 0 low | — |
| ◆ `GPIO-VALID?` `( pin -- flag )` | can the pin be used on this board? | — |
| ◆ `ADC@` `( pin -- 0..4095 )` | analog reading (Nano: GPIO 26 to 29 = A0 to A3) | `26 ADC@ .` → `152` (pin with an LDR) |
| ◆ `ADC-MV@` `( pin -- mV )` | the same, in millivolts | `26 ADC-MV@ .` → `189` |
| ◆ `ADC-OFF` | releases the ADC pins | — |
| ◆ `PWM-SETUP` `( freq bits pin -- )` | turns on PWM on the pin | `1000 8 25 PWM-SETUP` |
| ◆ `PWM!` `( value pin -- )` | 0 to 2^bits-1 | `128 25 PWM!` |
| ◆ `PWM-STOP` `( pin -- )` | turns off and releases the pin | — |

## 20. I2C (sensors, clock, LCD)

| Word | What it does | Effect when used |
|---|---|---|
| ◆ `I2C-OPEN` `( hz -- )` | turns on the board's I2C (100000 or 400000) | `400000 I2C-OPEN` |
| ◆ `I2C-FOUND?` `( addr -- flag )` | does anyone answer at that (7-bit) address? | Nano: `106 I2C-FOUND? .` → `-1` (the motion sensor) |
| ◆ `I2C-WRITE` `( a n addr -- )` | sends n bytes from memory | — |
| ◆ `I2C-READ` `( a n addr -- )` | reads n bytes into memory | — |
| ◆ `I2C-REG!` `( value reg addr -- )` | writes an 8-bit register | `64 16 106 I2C-REG!` |
| ◆ `I2C-REG@` `( reg addr -- value )` | reads an 8-bit register | `15 106 I2C-REG@ .` → `108` |

The pins are fixed on each board: ESP32, SDA 21 and SCL 22; ESP32-C3, SDA 8 and SCL 9 (9 is also the BOOT button); Nano RP2040 Connect, SDA 12 and SCL 13. Nobody answered: **-297**. Without `I2C-OPEN`: **-296**. Complete examples: `modulos/imu.fs` in the package and the LUX module in the [AI guide](ai-guide.md#52-i2c-sensor-bh1750-lux).

## 21. RMT: pulses with exact timing

The basis of infrared (the `IR` module) and ultrasound. It comes from the `RMT` extension, which is built into the firmware of the C3, the ESP32, the Nano and the ESP-Mosaico (there, only sending was tested). Without the extension (or on the PC): the words exist and give **-310**.

| Word | What it does | Effect when used (Nano RP2040 Connect) |
|---|---|---|
| ◆ `RMT-TX-SETUP` `( hz duty% pin -- )` | prepares sending; hz = 0 without a carrier (duty% from 1 to 99 anyway: `0 50 pin`); 38000 33 for IR. On the Nano, the carrier also reserves the other pin of the same PWM block | `38000 33 25 RMT-TX-SETUP` |
| ◆ `RMT-SEND` `( a n -- )` | sends n cells (up to 512): +µs high level, -µs low level (each from 1 to 32767 µs); waits until finished | Nano: 200 cells of ±5000 µs → `1000` ms measured; ESP32-C3: 20 of ±25000 µs → `500` ms, with and without a carrier; ESP32: NEC frame (`IR-NEC-SEND`) → `71` ms |
| ◆ `RMT-TX-OFF` | turns sending off and releases the pin | — |
| ◆ `RMT-RX-SETUP` `( end-us pin -- )` | prepares reception; the frame ends after end-us without a change | `100 26 RMT-RX-SETUP` |
| ◆ `RMT-LISTEN` | starts listening for a frame | — |
| ◆ `RMT-READ` `( a cap -- n flag )` | flag -1: a frame of n cells arrived; flag 0: not yet | no signal → `0 0` |
| ◆ `RMT-RX-OFF` | turns reception off | — |

Sending without `RMT-TX-SETUP` → **-296**; invalid pin or value (cell 0 or outside ±32767) → **-295**; n outside 1 to 512, or a frame larger than the space → **-298**.

The `IR` module (sending and learning remote control) is made in Forth on top of these words: see [Examples](examples.md#infrared).

### Colored LEDs and touch keys: RGB and TOUCH (ESP-Mosaico)

On the other boards, they give **-310**.

| Word | What it does | Effect when used (Mosaico interaction board) |
|---|---|---|
| ◆ `RGB-SETUP` `( n pin -- )` | prepares n colored LEDs (1 to 64), all off | `6 38 RGB-SETUP` |
| ◆ `RGB!` `( r g b i -- )` | color of LED i, 0 to 255 each; only appears at `RGB-SHOW` | `255 0 0 0 RGB!` |
| ◆ `RGB-SHOW` | sends the colors to the LEDs | LED 0 lights up in red |
| ◆ `RGB-OFF` | turns the LEDs off | — |
| ◆ `TOUCH@` `( pin -- flag )` | -1 while the finger is on the key; the first call prepares the key and gives 0 | `11 TOUCH@ .` |
| ◆ `TOUCH-OFF` | releases the keys | — |

## 22. Microphone (only on the Arduino Nano RP2040 Connect)

| Word | What it does | Effect when used |
|---|---|---|
| ◆ `MIC-START` / `MIC-STOP` | turns the board's microphone on and off | — |
| ◆ `MIC-LEVEL` `( ms -- average peak )` | listens for ms milliseconds: average and peak amplitude (0 to 32767) | silence: peak near 287 |
| ◆ `MIC-READ` `( a n -- read )` | copies up to n recent samples (16 bits each) | — |

On the other boards: **-310**.

## 23. Network: Wi-Fi and MQTT

| Word | What it does |
|---|---|
| ◆ `WIFI-JOIN` `( network n password n -- )` | configures, turns on and waits to connect (the easy way) |
| ◆ `.WIFI` | shows the network state |
| ◆ `WIFI-CONFIG` `( network n password n -- )` · `WIFI-ON` · `WIFI-OFF` · `WIFI-CLEAR` | configure, turn on, turn off, forget in RAM |
| ◆ `WIFI-SAVE` · `WIFI-FORGET` | store and delete the stored network |
| ◆ `WIFI-STATUS` `( -- n )` | 0 off, 1 trying, 2 connected |
| ◆ `WIFI-IP` `( a cap -- n )` · `WIFI-RSSI` `( -- dBm )` · `WIFI-REASON` `( -- n )` · `WIFI-DROPS` `( -- n )` | address, signal, failure reason, drops |
| ◆ `WIFI-SCAN` `( -- n )` · `WIFI-NET` `( i a cap -- n rssi type )` · `WIFI-SCAN-FREE` | look for networks and read each one |
| ◆ `WIFI-SETUP` · `WIFI-SETUP-OFF` | open and close the board's own network, to connect the board to Wi-Fi from a phone (the same as holding the BOOT button for 5 s; on the ESP32 and the ESP32-C3; without the board password, **-296**) |
| ◆ `MQTT-JOIN` `( user@server n password n -- )` | connects to the broker (the easy way): `S" aia@server" S" password" MQTT-JOIN` |
| ◆ `.MQTT` | shows the MQTT state |
| ◆ `MQTT-CONFIG` `( uri n id n -- )` · `MQTT-AUTH` · `MQTT-CA` · `MQTT-ON` · `MQTT-OFF` · `MQTT-CLEAR` | detailed configuration |
| ◆ `MQTT-SUB` `( topic n qos -- )` | subscribes to a topic |
| ◆ `MQTT-PUB` `( topic n data n qos retain -- id )` | publishes |
| ◆ `MQTT-READ` `( topic cap data cap -- nt nd flag )` | reads the next received message (flag 0: none) |
| ◆ `MQTT-STATUS` `( -- n )` · `MQTT-ERROR` · `MQTT-COUNTS` `( -- queue losses )` | state |
| ◆ `MQTT-SAVE` · `MQTT-LOAD` · `MQTT-FORGET` | store, load and delete the stored broker |
| ◆ `BOOT-WIFI` `( flag -- )` · `BOOT-MQTT` `( flag -- )` · `BOOT-BLE` `( flag -- )` · `BOOT-CONFIG` | what turns on by itself at boot |
| ◆ `BOOT-BLE-CONFIG` `( flag -- )` | whether a board with no saved network opens Bluetooth setup when it turns on. From the factory: no |

Without Wi-Fi enabled: **-300**; MQTT without Wi-Fi: **-302**.

### Boards that talk to each other: PEERS and PEERS-CALL

One board runs words on another over radio (ESP-NOW), with no router. Two Forth modules: `PEERS` answers (every board in the group), `PEERS-CALL` calls (the board that commands). **Before loading, check the memory: see the table in [Modules](modules.md#boards-that-talk-to-each-other-peers-and-peers-call).**

| Word | What it does |
|---|---|
| ◆ `PEER-KEY` `( a n -- )` | the group password (the same on all boards) |
| ◆ `PEER-NAME` `( a n -- )` | this board's name: `S" sensor" PEER-NAME` |
| ◆ `PEERS-ON` `( channel -- )` · `PEERS-OFF` | turn the radio and the answering on and off (0 = default channel) |
| ◆ `PEERS` | lists the neighbors that answered the announcement |
| ◆ `REMOTE` `( "board" "word" -- ... )` | runs the word on the neighbor and brings back the result (only `PEERS-CALL`) |
| ◆ `REMOTE-N` `( x1..xn n "board" "word" -- ... )` | the same, carrying n numbers from the stack (only `PEERS-CALL`) |
| ◆ `PEER-LOOKUP` `( a n -- peer# )` · `PEER-TIMEOUT` | find a neighbor by name; the time to wait for the answer |
| ■ `IDLE-HOOK` | variable with the word that runs when the board waits (prompt, `MS`, `PAUSE`); `PEERS-ON` uses it |

**The radio itself.** Both modules use the words below; you only need them to write your own protocol. First the password (`PEER-KEY`), then the radio.

| Word | What it does |
|---|---|
| ◆ `PEER-START` `( channel -- )` · `PEER-STOP` | turns the radio on and off (0 = the current channel) |
| ◆ `PEER-SEND` `( a n peer# type -- )` | sends up to 78 bytes; type 1 = announcement to all, 2 = request, 3 = answer |
| ◆ `PEER-RECV` `( a cap -- n peer# type )` | takes the next message that arrived; type 0 = none |
| ◆ `PEER-KEY?` `( -- flag )` | does the board already have the group password? |
| ◆ `PEER-MAC` `( peer# a -- )` | stores at `a` the 6 bytes of the neighbor's MAC (-1 = this board) |
| ◆ `PEER-BOARD` `( a cap -- n )` | the technical name of this board, such as `ESP32-C3` |
| ◆ `PEER-FORGET` `( peer# -- )` | forgets the neighbor; it comes back when it speaks again |

Real example (an ESP32 calling a C3 named `c3`, with `MEASURE` defined on it):

```forth
PEERS
-1 CENTRAL
  0 C3                ESP32-C3
REMOTE c3 MEASURE .
100  ok
```

A neighbor that does not answer: **-312**; unknown name: **-313**; `END-OVERLAY` with `PEERS` on inside it: **-314** (call `PEERS-OFF` first).

## 24. BLE and network console

| Word | What it does |
|---|---|
| ◆ `BLE-NAME` `( a n -- )` · `BLE-ON` · `BLE-OFF` · `BLE-ADVERTISE` · `BLE-STATUS` `( -- n )` | Bluetooth LE: name, turn on, turn off, advertise again, state (0, 1, 2 connected) |
| ◆ `BLE-READ` `( a cap -- n flag )` · `BLE-WRITE` `( a n -- )` | receive and send up to 20 bytes |
| ◆ `BLE-COUNTS` `( -- queue losses )` · `BLE-FREE` | state; give back the BLE RAM (only returns with a reset) |
| ◆ `NET-PASSWORD` `( a n -- )` · `NET-ON` · `NET-OFF` · `NET-BYE` · `NET-STATUS` `( -- n )` | Forth console over the network (telnet), with the board password, 8 to 32 characters (on the ESP32 and the ESP32-C3 it also protects the board's own network) |
| ◆ `NET-PASSWORD?` `( -- flag )` | does the board already have a board password? |

On the ESP32 and the C3, the program turns Bluetooth on with `-1 BOOT-BLE` and reset (Wi-Fi turns off: both do not fit in RAM together); it comes turned off, and the installer asks. On the Nano RP2040 Connect and on the PC, these words exist and give **-310** when used; `S" BLE" HAS?` gives 0. On the Nano, the `NET-*` words work with version 1.6.0 or newer of the Wi-Fi module's firmware (NINA); with an older one, they give **-310**.

## 25. C/C++ extensions

New words in C or C++ enter **at firmware build time**, as an extension (folder `extensoes/<NAME>/`, header `aia.h`); from the outside, they are ordinary Forth words and the extension's name becomes a resource (`NEEDS`, `HAS?`). How to write one: [C/C++ extensions](extensions.md) and the [AI guide](ai-guide.md), section 6. The template extension `DEMO` (only with `--extensao extensoes/DEMO`):

| Word | What it does | Effect when used (Nano RP2040 Connect) |
|---|---|---|
| ◆ `TWICE` `( n -- 2n )` | arithmetic example | `21 TWICE .` → `42` |
| ◆ `SUM-CELLS` `( a n -- sum )` | memory reading example | `CREATE V 1 , 2 , 3 , 40 ,` `V 4 SUM-CELLS .` → `46` |
| ◆ `DEMO-PIN` / `DEMO-FREE` `( pin -- )` | example of a pin claimed by the extension | `25 DEMO-PIN` and `25 GPIO-OUTPUT` → `-296` |

## 26. AIA-BYTE: compact commands for the AI

The AI can send commands in binary packets over the same channel as text: fewer bytes, response checked by CRC. The full format is in [AIA-BYTE](aia-byte.md).

| Word | What it does | Effect when used |
|---|---|---|
| ■ `CODES` | shows the table (`code name signature`, one per line) and the fingerprint, and starts accepting packets with it | `CODES` → `00 CODES S32 -- S32` ... `FINGERPRINT 985E95F9` |
| ■ `SIGNATURE` `name types -- types` | declares the input and output types of a word: `U8 S8 S16 S32 TXT`, `VAR` (variable quantity) | `SIGNATURE ROBO_MOVE U8 S16 U8 --` |
| ■ `COMPACT-ON` `COMPACT-OFF` | turns the compact channel on and off (on from the factory) | `COMPACT-OFF` |
| □ `COMPACT-MAX` | `VALUE`: largest contents of a packet, 64 from the factory (1 to 255); block 0 parameter | `100 TO COMPACT-MAX` in block 0 |

An installed module comes back at boot with the same codes.

## 27. Internal words

Words in parentheses, such as `(LIT)`, `(BRANCH)`, `(DO)` and `(S")`, are pieces the compiler puts inside definitions. They appear in `WORDS`, but are not typed: executed on their own they give -294.

## 28. FACTORY-RESET and the return stack

### FACTORY-RESET

`FACTORY-RESET` takes the board back to the factory state **without erasing AIA-FORTH**: it asks for `YES` (`SIM` in the Portuguese firmware) with a red warning, erases the installed modules, the boot list, the modules' native code and the blocks (block 0 goes back to the default), and restarts. The core, the base and the native base stay. Any answer other than `YES` cancels without erasing anything.

**Return stack (the manual's rule):** inside a word, what goes in with `>R` comes out with `R>` before the `;`, on every path. AIA-FORTH checks this at compile time (-291, -292, -293) and at run time: the board never jumps or executes garbage because of the R. Between lines, at the terminal, a value may be left on the R.

## 29. Screen and touch

On the ESP-Mosaico these words come with the firmware. On the other boards and on the PC, the `SCREEN` module from the catalog draws the same screen in the editor. It has 320 × 240 points and 16 colors, from 0 (black) to 15 (white); [the list of colors](mosaico.md#screen-and-touch).

| Word | What it does |
|---|---|
| ◆ `SCREEN-CLEAR` `( color -- )` | paints the whole screen |
| ◆ `SCREEN-RECT` `( x y width height color -- )` | filled rectangle |
| ◆ `SCREEN-TEXT` `( x y a n color -- )` | writes a text |
| ◆ `SCREEN-SHOW` `( -- )` | shows what was drawn; once per frame |
| ◆ `SCREEN-KEY` `( -- c )` | the key pressed, or 0. On the Mosaico, touch becomes a key: `a` left, `d` right, `w` top, `s` bottom, space in the center |
| ◆ `SCREEN-TOUCH` `( -- x y true \| false )` | where the finger is (Mosaico only) |
| ◆ `SCREEN-BEEP` `( hz ms -- )` | sound; the Mosaico accepts it but makes no sound yet |
| ◆ `SAVE-APP` `( a1 n1 a2 n2 -- )` | puts the program `a1 n1` on the Mosaico menu, with the icon `a2 n2`: `S" game.fs" S" game.icon" SAVE-APP`. Empty second name (`S" "`): uses `game.icon`, if there is one, or the logo. Without the program file: -38 |
