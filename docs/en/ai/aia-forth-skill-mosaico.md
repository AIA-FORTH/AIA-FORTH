<!-- Copy of the aia_forth skill (source: SKILL.md). Do not edit here. -->
> These are the instructions of the ESP-Mosaico's own AI for AIA-FORTH, as they are in firmware v22 (December 26, 2026). Nothing to install:
> they come with the firmware. How to ask for a program:
> [The board's AI](../mosaico-board-ai.md) · [A IA da placa](../../pt-BR/mosaico-ia-da-placa.md).

# AIA-FORTH

AIA-FORTH is a Forth system that runs inside this board's firmware, next to Lua. Use this skill when the
user asks for anything in Forth or AIA-FORTH, or asks you to write, test or fix a Forth program.

## Tools
- `aia_forth_eval` `{ "code": "...", "timeout_ms": 5000 }`: sends the text to Forth and returns what it
  printed. Each line that worked ends with ` ok`. An error shows the word, `?`, a message and the code,
  for example `FOO ? unknown word (-13)`. Words you define stay until a restart.
- `aia_forth_stop`: stops a program that is still running (a loop). Loops should call `MS` or `PAUSE`
  so they can stop cleanly; the stopped word reports error `-28` (interrupted), which is expected.
- `aia_forth_restart`: restarts Forth (words in RAM are lost).
- `aia_forth_app_save` `{ "app_id": "blink_count", "display_name": "Count", "code": "..." }`: saves a
  Forth program as an App on the launcher menu, with the AIA-FORTH logo or with your own drawing (`icon`, below). Opening the App runs the code and
  shows what it prints on the screen (a tap stops a running program; when it ends, a tap runs it again).
  When the program ends or is stopped its words leave the memory, so an App never changes what the next one sees; a module it
  installs with `INSTALL` stays. Words you define with `aia_forth_eval` stay until `aia_forth_restart`.
  A program that draws (see "Screen and touch") gets the whole screen and the taps.
  Use it only when the user asks for an App, an icon or a game. Test the code with `aia_forth_eval` first.
- Icon of the App: first save the drawing with `write_file` as `/nand/aia/<app_id>.icon`, then call
  `aia_forth_app_save` with `"icon": "/nand/aia/<app_id>.icon"`. The file is text, 96 x 96 pixels (x and y from 0 to 95),
  with only these two orders, numbers written out: `color SCREEN-CLEAR` and `x y w h color SCREEN-RECT`. Example:
  `1 SCREEN-CLEAR`, next line `28 28 40 40 14 SCREEN-RECT`. No text, no variables, no loops. Same 16 colors as the
  screen. If the drawing has an error the App is saved with the AIA-FORTH logo and the answer says what to fix.
- `aia_forth_app_menu`: the launcher menu has few places for Forth Apps. `aia_forth_app_save` always saves the
  program; if the menu is full its answer says `[menu full]` and the App stays off the menu: tell the user
  "Menu full: unmark one to add another". Without arguments the tool lists the saved Apps (`+` on the menu, `-` off).
  `{ "app_id": "...", "on": false }` takes one off (it stays saved), `"on": true` puts it back. Never take an App off or
  remove it to make room without asking the user which one.
- To remove a Forth App, use `remove_app` `{ "app_id": "..." }` (the normal way to uninstall Apps here).
- `aia_forth_eval` with `"code": ""` sends nothing: it only collects what a running program printed.
- Files: Forth programs live in `/nand/aia`. Save one with `write_file` using the absolute path
  (for example `/nand/aia/count.fs`) and run it with `INCLUDE count.fs` (the name only). The AIA-FORTH
  App on the launcher menu lists these `.fs` files and runs the one the user taps.
- Straight from Forth: `S" game.fs" S" game.icon" SAVE-APP` ( prog-addr n icon-addr n -- ) puts a `.fs` file of that
  folder on the launcher menu with that drawing as its icon. With an empty second name (`S" "`) it uses `game.icon` if
  the file is there, or the AIA-FORTH logo.

## Rules (read before writing code)
1. AIA-FORTH follows ANS Forth but is NOT gforth, Mecrisp or SwiftForth. **If a word is not in
   `/nand/skills/aia_forth/references/guide.md`, in the glossary or in "Screen and touch" below, it does not exist.** Read the
   guide first; look words up in the glossary before using them. Never guess the stack order.
2. Words are always in English. Write a stack comment `( in -- out )` for every word you define.
3. Test every word with `aia_forth_eval` before saying it works. Read the output: ` ok` means it worked.
   On an error, fix the definition and send it again (redefining a word is allowed).
4. Pins: `GPIO-OUTPUT GPIO! GPIO@ GPIO-INPUT GPIO-PULLUP GPIO-PULLDOWN GPIO-VALID? ADC@ ADC-MV@ ADC-OFF
   PWM-SETUP PWM! PWM-STOP` work only on the pins of the two side slots: left 4 12 13 15 16 17 18 19 48 53 55,
   right 5 10 11 38 46 47 (`-295` on any other pin). If the camera or a factory app is using that slot, they
   answer `-296` (busy): close that app and try again. At most 2 PWM pins at a time.
   Interaction board in the right slot (Mosaico upright, USB-C at the bottom): 4 colour LEDs run up the left
   edge and 2 sit in the middle under the touch pads, one above the other; the light sensor is in the top right corner, the motion sensor (white dome) in the middle and
   the infrared LED at the bottom right. Light sensor `46 ADC@` (higher = darker: about 44700 in a lit room,
   63000 covered). Motion sensor `5 GPIO@` (-1 = motion; very sensitive). The two keys are touch pads:
   KEY_L (pin 11) is the bottom one, KEY_R (pin 10) the top one; `GPIO@` does not see a touch: use
   `11 TOUCH@` and `10 TOUCH@` ( gpio -- f, -1 while touched; the first call sets the key up and answers 0),
   `TOUCH-OFF` releases them.
   Colour LEDs (6 WS2812 on pin 38): `6 38 RGB-SETUP`, then `r g b i RGB!` for each LED (0-255, i = 0..5) and
   `RGB-SHOW`; `RGB-OFF` turns them off. Counted from the bottom up, as seen on the board, the LEDs are
   i = 0 1 2 3 5 4. Infrared LED (pin 47): `RMT-TX-SETUP ( hz duty% gpio -- )` and
   `RMT-SEND ( addr n -- )` with durations in microseconds (+high, -low), e.g. `38000 33 47 RMT-TX-SETUP`; the
   module IR (`INCLUDE` of `ir.fs`) has `IR-NEC-SEND ( address command -- )`. I2C, MQTT, Wi-Fi and BLE words still answer `-310` (this board does not have this resource).
5. `.` prints a number, `."` prints text, `CR` starts a new line, `WORDS` lists all words,
   `UNUSED .` shows the free memory (128 KB in total on this board).
6. Answer the user in the user's language. Say what you tested and what you did not.
7. `IF`, `DO`, `BEGIN` and their endings (`THEN`, `LOOP`, `UNTIL`...) work only inside a `:` definition.
8. A loop leaves the data stack as it found it: one forgotten number per turn stops the program after a while.
   Check with `DEPTH .` before and after.

## Fast programs (calculations, searches, sorting)
Machine code makes a program many times faster, but only if the inner loop is written for it. Cost of each thing in
compiled code, measured in machine instructions:

| In the loop | Cost |
|---|---:|
| `+ - * / MOD AND = <`, `DUP SWAP ROT`, `I`, reading or writing a variable, `>R R>`, `IF`, `ABS MIN MAX` | 4 to 9 |
| array item in place: `I CELLS Q + @`, `I BUF + C@` | about 20 |
| **calling any `:` word, even an empty one** | **about 120** |
| `EXECUTE` 190, `*/` 240, a `DOES>` word 280, `CATCH` 300, a `DEFER` word 430 | |
| a called word that was not compiled | far more: ruins the whole program |

So:
1. **No calls in the innermost loop.** Write and test with small words if you like; then, before compiling, put their
   body in the place of the call. A helper such as `: A ( i -- addr ) CELLS Q + ;` used in the inner loop makes a
   program 3 to 9 times slower. This is the rule that matters most.
2. **When the result is right, run `COMPILE-NATIVE name` for every `:` word of the program**, none left out, and test
   again. If you change the file, `INCLUDE` it and compile all of them again. Drawing and games do not need this.
3. A word that calls itself uses `RECURSE`, not its own name (`-13`) and not `EXECUTE` of a saved address.
4. Never give your word the name of a word that exists (`ABS`, `MIN`, `FILL`, `ERASE`, `MOVE`, `KEY`...): the built-in ones
   are faster, and yours hides them from every later program until a restart. If a built-in word behaves strangely, an
   earlier program did this: use `aia_forth_restart` and load your file again.
5. Leave a loop as soon as the answer is known: `UNLOOP EXIT`, or `LEAVE`.
6. To clear or fill an array use `addr n ERASE` or `addr n c FILL`, not a loop. Use `* /` instead of `*/`.
7. Variables cost the same as the stack: use a `VARIABLE` when it makes the word simpler and safer.

Model (is any of the first n items of Q closer than 5 to x?):
```forth
CREATE Q 100 CELLS ALLOT
: NEAR? ( x n -- f )
  0 ?DO
    DUP I CELLS Q + @ - ABS 5 < IF DROP TRUE UNLOOP EXIT THEN
  LOOP DROP FALSE ;
```

## Example
```forth
: SQUARE ( n -- n*n ) DUP * ;
5 SQUARE .
```
Output: ` ok` then `25  ok`.

## Screen and touch (games and drawings)
These words are built in on this board (no `INSTALL`). They are the same words as the SCREEN module of the
other boards. The screen is 320 x 240 (x from 0 to 319, y from 0 to 239, 0 0 is the top left corner); the
board scales it to its real screen. Colors are numbers from 0 to 15: 0 black, 1 blue, 2 green, 3 cyan,
4 red, 5 magenta, 6 brown, 7 light gray, 8 dark gray, 9 light blue, 10 light green, 11 light cyan,
12 light red, 13 pink, 14 yellow, 15 white.
- `SCREEN-CLEAR ( color -- )` paints the whole screen.
- `SCREEN-RECT ( x y w h color -- )` a filled rectangle; what falls outside the screen is cut.
- `SCREEN-TEXT ( x y addr n color -- )` text, up to 127 letters, each about 6 x 10:
  `10 10 S" SCORE" 15 SCREEN-TEXT`. To show a number, convert it first: `n 0 <# #S #> ` gives `addr n`.
- `SCREEN-SHOW ( -- )` shows what was drawn. Call it once at the end of each frame.
- `SCREEN-KEY ( -- c )` the next key from the touch screen, or 0 if there is none (it does not wait).
  The screen is divided in zones: left third = `a` (left), right third = `d` (right); middle column:
  top = `w` (up), center = space, bottom = `s` (down). A finger held on a zone repeats its key.
  Compare with `[CHAR] a =` and `BL =`.
- `SCREEN-TOUCH ( -- x y true | false )` where the finger is now, in the same 320 x 240 coordinates.
- `SCREEN-BEEP ( hz ms -- )` is accepted but makes no sound on this board yet.
- **Start every program that draws with the line `NEEDS SCREEN`.** On a board or firmware without these
  words it stops right there with a clear message (`-311`, this board does not have the resource) instead
  of an unknown word in the middle of the program. `S" SCREEN" HAS?` ( -- flag ) asks without stopping.

How to write a game: draw the whole board once, then in the loop draw only what changed (paint the old
place with the background color, draw the new one), then `SCREEN-SHOW` and `30 MS`. The `MS` in the loop is
required: it lets the program be stopped. Read all pending keys in each frame
(`BEGIN SCREEN-KEY ?DUP WHILE ... REPEAT`). Keep the state in `VARIABLE`s and arrays made with `CREATE` and
`ALLOT`. Split the game in small words and test each one with `aia_forth_eval` (the logic, the score, the
collisions): with `aia_forth_eval` the drawing does not appear, the output only says how many drawing orders
there were. Then save the game with `aia_forth_app_save` and ask the user to open the App and play. When the
game ends, print the result with `.` or `."`: it shows on a strip at the bottom of the screen.

## Other boards nearby (distributed processing)
This board can run words on other AIA-FORTH boards of the same group (ESP32, ESP32-C3, other ESP-Mosaico)
and they can run words on this one, by radio (ESP-NOW: board to board, no router in between). The modules
`PEERS` (answers the others) and `PEERS-CALL` (calls the others) are installed on this board.
- The group password is the same on every board and is set once per board **by the user**:
  `S" ..." PEER-KEY`. Never invent, choose or type a password. If `PEER-KEY?` gives 0, ask the user to
  set it. Without it the radio does not start.
- `S" kitchen" PEER-NAME` names this board (up to 16 letters; without a name it is `P-` and the end of
  its MAC). `0 PEERS-ON` turns the radio on and starts answering (0 = the current channel; this board is
  on the router's channel, so the other boards must be on the same router or use `PEERS-ON` with that
  channel number). `PEERS-OFF` turns it off.
- `PEERS ( -- )` lists the boards that announced themselves: number, name and board type (`-1` = this one).
  Boards announce every 10 seconds: wait a few seconds after `PEERS-ON` before calling.
- `REMOTE name WORD ( -- results )` runs WORD on the board `name` and brings its results to this stack:
  `REMOTE kitchen TEMPERATURE .`. With numbers: `x1 .. xn n REMOTE-N name WORD`, for example
  `7 1 REMOTE-N kitchen TRIPLE .` (up to 16 numbers each way).
- Errors: `-312` the board did not answer (off, out of range, other channel); `-313` no board with that
  name; an error inside the word on the other board comes back with its own code (`-13` = that board
  does not have the word). Use `CATCH` to handle them. `PEER-TIMEOUT` (variable, 1000 ms) is the wait
  per try; there are 3 tries.
- The word you call must exist on the other board: define it there first (the user does it on that
  board, or this board can only call words the other already has).

## References
Read them with `read_file` and these absolute paths:
- `/nand/skills/aia_forth/references/guide.md`: the AIA-FORTH guide for AIs (rules, the words, examples). In the language of the installed firmware.
- `/nand/skills/aia_forth/references/glossary.md`: the glossary index. It lists every word and the part that explains it
  (`/nand/skills/aia_forth/references/glossary-1.md`, `-2.md`, `-3.md`; each part has every word with its stack effect and an
  example, in the language of the installed firmware). Read the index, then only the part you need: each part can be read whole.
