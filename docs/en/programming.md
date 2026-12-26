# Programming in Forth

English · [Português](../pt-BR/programar.md)

A short path, from zero to a module stored on the board. Type the examples in the editor's terminal, in order: they work on the PC (`aia-forth.exe`, no board) and on any board. What appears on the screen comes after `\ →`.

To look up a word: [Glossary](glossary.md). To have the AI write for you: [AI guide](ai-guide.md).

## 1. The stack

Numbers go onto the stack. Words take what they need from it and leave the result.

```forth
2 3 + .              \ → 5
10 4 - .             \ → 6
17 5 /MOD . .        \ → 3 2
```

`/MOD` leaves the remainder and the quotient; `.` shows the one on top first.

| Word | Effect | What it is for |
|---|---|---|
| `DUP` | `( a -- a a )` | copies |
| `DROP` | `( a -- )` | throws away |
| `SWAP` | `( a b -- b a )` | swaps |
| `OVER` | `( a b -- a b a )` | copies the one below |

The comment `( before -- after )` says what the word takes and what it leaves. `.S` shows the stack without touching it.

## 2. Creating words

`:` begins, `;` ends. The new word works right away, and others can use it.

```forth
: SQUARE ( n -- n*n )  DUP * ;
: CUBE ( n -- n*n*n )  DUP SQUARE * ;
7 SQUARE .           \ → 49
3 CUBE .             \ → 27
```

Write small words and test each one before the next. Made a mistake? Define it again with the same name.

## 3. Storing values

```forth
VARIABLE COUNT
5 COUNT !            \ stores 5
3 COUNT +!           \ adds 3
COUNT @ .            \ → 8
100 CONSTANT LIMIT
LIMIT COUNT @ - .    \ → 92
CREATE TABLE 4 CELLS ALLOT
: CELL-ADDR ( i -- a )  CELLS TABLE + ;
42 2 CELL-ADDR !
2 CELL-ADDR @ .      \ → 42
```

`!` stores, `@` reads. `CREATE` with `ALLOT` reserves a table.

## 4. Deciding and repeating

`IF`, `DO` and `BEGIN` only work inside a definition. True is -1, false is 0.

```forth
: SIGN ( n -- )  DUP 0< IF ." negative" ELSE ." positive" THEN DROP ;
-4 SIGN              \ → negative
: SUM ( n -- total )  0 SWAP 1+ 1 ?DO I + LOOP ;
100 SUM .            \ → 5050
: COUNTDOWN ( n -- )  BEGIN DUP WHILE DUP . 1- REPEAT DROP ;
3 COUNTDOWN          \ → 3 2 1
: GCD ( a b -- c )  BEGIN ?DUP WHILE SWAP OVER MOD REPEAT ;
48 36 GCD .          \ → 12
: DAY ( n -- )  CASE 1 OF ." Monday" ENDOF 2 OF ." Tuesday" ENDOF ." other" ENDCASE ;
2 DAY                \ → Tuesday
: FACT ( n -- n! )  DUP 1 > IF DUP 1- RECURSE * ELSE DROP 1 THEN ;
5 FACT .             \ → 120
```

In a long loop, call `MS` or `PAUSE`: the network and the console keep being served.

## 5. Handling errors

An error shows the word and a code, and the board keeps working. `CATCH` picks up the code instead of stopping; `THROW` raises an error.

```forth
: LEVEL! ( n -- )  DUP 0 101 WITHIN 0= IF -24 THROW THEN COUNT ! ;
50 LEVEL! COUNT @ .  \ → 50
: TRY-LEVEL ( n -- )  ['] LEVEL! CATCH IF DROP ." refused" ELSE ." ok" THEN ;
200 TRY-LEVEL        \ → refused
COUNT @ .            \ → 50
```

All the codes: [Errors](errors.md).

## 6. The same program on any board

```forth
: SOUND? ( -- )  S" MIC" HAS? IF ." microphone" ELSE ." no microphone" THEN ;
SOUND?               \ → no microphone
```

`HAS?` asks whether the board has the resource; `NEEDS`, on the second line of a module, stops there if it does not. `RESOURCES` shows the list. See [Boards](boards.md#every-word-exists-on-every-board).

## 7. Putting it in a module

A module is a `.fs` file about a single subject. This one keeps the last 8 readings of a sensor and gives the mean:

```forth
MODULE AVERAGE
CREATE SAMPLES 8 CELLS ALLOT
VARIABLE NEXT-SAMPLE
: SAMPLE! ( n -- )  NEXT-SAMPLE @ 7 AND CELLS SAMPLES + !  1 NEXT-SAMPLE +! ;
: MEAN ( -- n )  0  8 0 DO  I CELLS SAMPLES + @ +  LOOP  8 / ;
: AVERAGE-START ( n -- )  0 NEXT-SAMPLE !  8 0 DO DUP SAMPLE! LOOP DROP ;
END-MODULE
100 AVERAGE-START
180 SAMPLE!
MEAN .               \ → 110
```

With a sensor on pin 34 of an ESP32, it would be `34 ADC@ SAMPLE!`.

## 8. Storing, speeding up and removing

| You want | Type |
|---|---|
| the module to come back when the board is turned on | `INSTALL AVERAGE` |
| the same, in machine code | `COMPILE-NATIVE AVERAGE` |
| to see what is on the board | `MODULES` |
| to see the text of a word | `SEE MEAN` |
| to take it out of the startup | `UNINSTALL AVERAGE` |
| to delete it from the board | `DELETE-MODULE AVERAGE` |

Compile to machine code only after testing. How much you gain: [Performance](benchmarks.md).

## 9. Big program, small board

| Word | When to use it |
|---|---|
| `OVERLAY name` ... `END-OVERLAY` | a routine used now and then: it comes in, works and gives the memory back |
| `RUN name` | an application: loads, runs `MAIN` and returns |
| `CHAIN name` | a program in parts: the next one takes the place of the current one |

Complete examples and measurements: [Modules](modules.md#overlay-memory-only-while-in-use).

## 10. The modules that come in the package

| Module | What it is |
|---|---|
| `SCREEN` | virtual screen in an editor window |
| `IMU` | LSM6DSOX motion sensor |
| `IR` | sending and learning remote control signals (NEC and RC5) |
| `PEERS`, `PEERS-CALL` | boards that run each other's words over radio |
| `NOVA` | spaceship game in five parts |
| `BREAKOUT`, `CORRIDA`, `FOGUETE`, `BOLA` | games and drawings on the virtual screen |
| `FASE1`, `FASE2`, `PRIMOS` | demonstrations of `CHAIN`, `RUN` and measuring |

## Next steps

- [Modules](modules.md): pins in block 0, catalog over the network, boards that talk to each other.
- [Mosaico](mosaico.md): screen, touch and the board's AI.
- [ILLUMINARE](illuminare.md): a real application, explained.
