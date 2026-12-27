# The ESP-Mosaico's AI programming in AIA-FORTH

English · [Português](../pt-BR/mosaico-ia-da-placa.md)

The ESP-Mosaico has its own AI, from Espressif. With AIA-FORTH installed, it writes, tests on the board itself, fixes and saves Forth
programs. This page shows how to ask so that the program comes out **right** and **fast**. Everything here was done on a real board.

**The programs, as source code:** [source folder](../../source/README.md).

## The instructions it follows

The AIA-FORTH firmware already gives the board's AI the instructions, the guide and the glossary: nothing to install or paste. The text it
receives is published here: [instructions for the board's AI](ai/aia-forth-skill-mosaico.md).

You only have to tell it to use them: start the request with `Use the aia_forth skill.`

## How to ask

1. Open the board's page in the browser (the address is in *Settings > AI Model*), **Web Chat**, **New conversation**.
2. Write the request in English: that is how it worked. The answer can be in another language.
3. Use a new conversation for each program.

| Say in the request | Why |
|---|---|
| `Use the aia_forth skill. Do not use other agents. Do not read guide.md or the glossary.` | uses less of the free weekly quota |
| the maximum number of lines (15 to 30) | a large program in a single request usually fails |
| `First line: NEEDS SCREEN. Last line: MAIN.` | the first makes sure the screen words are there; the last starts the program when it opens |
| sizes, positions and colors as numbers | it does not have to make them up |
| `IF, BEGIN and UNTIL work only inside a : definition.` | it has made this mistake |
| `Leave the data stack empty after every frame.` | one forgotten number per frame crashes the program after a while |
| the right result, if it is a calculation (`1028 is right`) | it checks and fixes by itself |
| the word `RECURSE`, if it is recursive | it does not use it on its own |
| `COMPILE-NATIVE name for each word` | **this is what gives the speed**; see below |

## To make the program fast

AIA-FORTH turns the program into machine code on the board itself, with the word `COMPILE-NATIVE`. Two steps give the speed:

1. **Compile every word.**
2. **Write the innermost loop without calling other words.**

The gain, measured on the board with firmware v22 on December 26 and 27, 2026. The Lua and AIA-FORTH programs were written by the board's AI,
with no correction from us. For each task the AI wrote the AIA-FORTH program three times, from the same request. Calculation only, no screen;
each time is the median of at least 12 runs:

| Program | Lua | AIA-FORTH, the middle one of the three | The three programs | Against Lua |
|---|---:|---:|---:|---:|
| 8 queens, 92 solutions | 228 ms | **18.5 ms** | 17.3 · 18.5 · 20.6 | **12 times faster** |
| sorting 200 numbers | 26.2 ms | **7.39 ms** | 1.93 · 7.39 · 7.39 | **3.5 times** |
| Collatz up to 2999 | 763 ms | **26.0 ms** | 24.9 · 26.0 · 26.0 | **29 times** |
| primes up to 8192 | 31.2 ms | **1.78 ms** | 1.55 · 1.78 · 2.28 | **17 times** |

- All the AIA-FORTH times use `COMPILE-NATIVE`. **Without it, Lua wins in sorting and in primes.**
- **The AI does not always write the same thing.** In sorting, two of the three programs kept the position in a variable and read it several
  times in each step; the fastest one kept it on the stack.
- The first program of queens, sorting and Collatz was requested on December 26, on v21, with the instructions placed on the board for the test,
  and measured again on v22. The other nine were requested on v22 on December 27.
- On December 27 we made 13 requests: 9 ended with the right result, 3 were cut off by the network or by the AI server, and the last one ran out
  of the free daily quota. One of the primes programs used the name `SIEVE` instead of the `SOLVE` we asked for.
- Each request ended in 20 seconds to 4 minutes.
- For comparison, with the old instructions (until v21), one program of each: 77.0, 19.8, 28.3 and 2.19 ms.

### What is expensive

Machine instructions spent at each use, counted in the emulator, in code already compiled:

| In the loop | Cost |
|---|---:|
| `+ - * / MOD`, `DUP SWAP ROT`, `I`, reading or writing a variable, `IF`, `ABS MIN MAX` | 4 to 9 |
| array item, in place: `I CELLS Q + @` | about 20 |
| **calling any word made with `:`, even an empty one** | **about 120** |
| `EXECUTE` | 190 |
| `*/` | 240 |
| a word made with `DOES>` | 280 |
| `CATCH` | 300 |
| a word made with `DEFER` | 430 |

**The rules, from the one that weighs most to the one that weighs least:**

1. **In the innermost loop, do not call your own words.** Do the calculation in place: `I CELLS Q + @`, not `I Q@`. This alone made the
   sorting 9 times lighter in the emulator.
2. **Compile every word.** One forgotten word, called by the inner loop, throws away what was gained.
3. **Recursion with `RECURSE`.**
4. **Do not use the name of a word that already exists** (`ABS`, `FILL`, `ERASE`, `KEY`). Yours is slower and hides the original while it is in
   memory. Since v22, the words of an App leave the memory when it ends.
5. **Leave the loop as soon as the answer is known:** `UNLOOP EXIT` or `LEAVE`.
6. **To clear an array, use `ERASE` or `FILL`,** not a loop.

Variable or stack makes almost no difference: use whichever keeps the word simpler.

### How to use this today

The new instructions come inside firmware v22: with it, just ask. With v21 or older, update, or add to the request:

```
Make it fast: in the innermost loop do not call small helper words, write the array access in place (I CELLS Q + @). Use RECURSE for recursion. Do not redefine existing words. When the result is right, run COMPILE-NATIVE name for every word, none left out, and test again.
```

The sentence above, on its own, has not been tested.

In a game the gain shows less: the time goes into drawing and into each frame's wait (`30 MS`), not into the calculation.

### A fast request, exactly as it was made

```
Use the aia_forth skill. Do not read its docs. No App. Save with write_file /nand/aia/ai_queens.fs, at most 25 lines, in AIA-FORTH: count the solutions of 8 queens, no drawing. Method: recursive, row by row, try columns 0 to 7; an array keeps the column of each row; test each earlier row for same column or diagonal. SOLVE ( -- n ) starts from zero, returns the count. Run it: 92 is right. Fix your errors. Then COMPILE-NATIVE name for each word, test again. Answer in one sentence.
```

What the board's AI wrote with the new instructions, unchanged (18.5 ms on v22, against 228 ms for its Lua):

```forth
\ 8 queens: count the solutions, recursive row by row
CREATE Q 8 CELLS ALLOT
VARIABLE CNT
VARIABLE RW
: SAFE? ( c row -- f )
  RW !
  RW @ 0 ?DO
    DUP I CELLS Q + @ = IF DROP FALSE UNLOOP EXIT THEN
    DUP I CELLS Q + @ - ABS RW @ I - = IF DROP FALSE UNLOOP EXIT THEN
  LOOP DROP TRUE ;
: SOLVE-ROW ( row -- )
  DUP 8 = IF DROP 1 CNT +! EXIT THEN
  8 0 ?DO
    I OVER SAFE? IF I OVER CELLS Q + ! DUP 1+ RECURSE THEN
  LOOP DROP ;
: SOLVE ( -- n )
  0 CNT !
  0 SOLVE-ROW
  CNT @ ;
```

A program of ours, written with care, takes 18.4 ms: see [the same calculation in both languages](mosaico.md#performance-the-same-calculation-in-aia-forth-and-in-lua).

## A whole game: Pong

The request, exactly as it was pasted into the Web Chat:

```
Do the work yourself in this conversation; do not use other agents. Activate the aia_forth skill. Do not read guide.md or the glossary. Keep it short.
Write a short one-player ping-pong in AIA-FORTH, at most 30 lines, and save it as a new App: app_id "pong", display_name "Pong". Screen 320 x 240, black.
- First line: NEEDS SCREEN. Last line: MAIN.
- A gray wall, 8 wide, on the right edge (x = 312).
- A yellow paddle, 14 x 80, at x = 24. Finger on the screen: the paddle goes at once to the height of the finger (y = finger y minus 40, kept from 0 to 160). No finger: it stays where it is.
- A white ball, 16 x 16, starts at x = 160, y = 100 and moves 4 per frame in x and 2 per frame in y. It bounces off the top, the bottom and the wall. The speed never changes.
- When the ball moves left and reaches x = 38: if it touches the paddle, it goes back to the right and HITS goes up by 1; if not, fill the screen with red, SCREEN-SHOW, 1000 MS, and the game ends.
- Show HITS as small green squares at the top, one for each hit.
- At 5 hits, celebrate: fill the screen with green, yellow, blue and green again, 250 MS each, then draw 5 white squares in the middle, SCREEN-SHOW, 2000 MS, and the game ends.
- Each frame: paint the old ball and paddle black, move, paint everything again, SCREEN-SHOW, 30 MS.
- Leave the data stack empty after every frame. IF, BEGIN and UNTIL work only inside a : definition.
Steps: 1) aia_forth_eval with everything but the last line MAIN; fix any error. 2) Draw a logo with a yellow paddle, a white ball and a gray wall, 3 to 8 rectangles, and save it with write_file as /nand/aia/pong.icon. 3) aia_forth_app_save with the complete program and "icon": "/nand/aia/pong.icon".
Answer in Portuguese, in two sentences: what you tested and whether the logo became the icon.
```

The board's AI loaded the instructions, wrote it, ran four tests, drew the icon and saved the app, with no error along the way. The program,
unchanged:

```forth
NEEDS SCREEN
VARIABLE BX VARIABLE BY VARIABLE VX VARIABLE VY VARIABLE PY VARIABLE HITS VARIABLE GAME
: WALL 312 0 8 240 8 SCREEN-RECT ;
: PADDLE 24 PY @ 14 80 14 SCREEN-RECT ;
: BALL BX @ BY @ 16 16 15 SCREEN-RECT ;
: ERASE BX @ BY @ 16 16 0 SCREEN-RECT 24 PY @ 14 80 0 SCREEN-RECT ;
: MARKS 0 BEGIN DUP HITS @ < WHILE DUP 12 * 4 + 4 8 8 2 SCREEN-RECT 1+ REPEAT DROP ;
: GRAB SCREEN-TOUCH IF 40 - 0 MAX 160 MIN PY ! DROP THEN ;
: TOUCH? BY @ 16 + PY @ > BY @ PY @ 80 + < AND ;
: MOVE BX @ VX @ + BX ! BY @ VY @ + BY ! ;
: BOUNCE BY @ 0 < IF 0 BY ! 2 VY ! THEN BY @ 224 > IF 224 BY ! -2 VY ! THEN BX @ 296 > IF 296 BX ! -4 VX ! THEN ;
: LOSE 4 SCREEN-CLEAR SCREEN-SHOW 1000 MS 0 GAME ! ;
: WIN 2 SCREEN-CLEAR SCREEN-SHOW 250 MS 14 SCREEN-CLEAR SCREEN-SHOW 250 MS 1 SCREEN-CLEAR SCREEN-SHOW 250 MS 2 SCREEN-CLEAR SCREEN-SHOW 250 MS 0 BEGIN DUP 5 < WHILE DUP 24 * 104 + 112 16 16 15 SCREEN-RECT 1+ REPEAT DROP SCREEN-SHOW 2000 MS 0 GAME ! ;
: HIT 38 BX ! 4 VX ! HITS @ 1+ HITS ! HITS @ 5 >= IF WIN THEN ;
: CHECK VX @ 0 < BX @ 38 <= AND IF TOUCH? IF HIT ELSE LOSE THEN THEN ;
: FRAME ERASE MARKS GRAB MOVE BOUNCE CHECK GAME @ IF MARKS WALL PADDLE BALL SCREEN-SHOW 30 MS THEN ;
: MAIN 0 SCREEN-CLEAR WALL 160 BX ! 100 BY ! 4 VX ! 2 VY ! 0 HITS ! 80 PY ! 1 GAME ! BEGIN GAME @ WHILE FRAME REPEAT ;
MAIN
```

This game does **not** use `COMPILE-NATIVE`: it runs interpreted, which is enough for 30 ms per frame.

More ready requests: Catch, on the [Mosaico page](mosaico.md#the-boards-ai-programs-in-forth), and the `ia` folder of the installation package.

## Limits

- The AI uses Espressif's free server, with a weekly limit. An empty answer may be the limit: try later.
- Large game: ask for it in parts, or use the AI on your computer with the [AI file for the Mosaico](ai/aia-forth-for-ai-mosaico.md).
- It can make mistakes. Open the program and use it for a minute before trusting it.
