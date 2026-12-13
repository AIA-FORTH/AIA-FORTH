# Error codes

English · [Português](../pt-BR/erros.md)

When something goes wrong, the board shows the message in the language chosen at installation, with the code in parentheses. Example:

```forth
1 0 /
/ ? division by zero (-10)
```

The code is the same on all boards and in all languages. Down to -56, they follow the Forth standard; from -256 on, they are AIA-FORTH's own. In [AIA-BYTE](aia-byte.md), the error response carries the same code.

After an error, the stack is emptied and the definition being made is discarded. The board keeps running: fix the line and send it again. In a program, `CATCH` catches the error by its code, so the program can decide what to do.

## Stack and memory

| Code | Meaning | What to do |
|---|---|---|
| -1 | aborted | nothing: it was asked for (`ABORT`) |
| -3 | stack full | a loop leaves values on the stack at every turn: check with `.S` and take off what is left over (`DROP`) |
| -4 | stack empty | values are missing before the word: check in the help how many it takes and in what order |
| -5 | return stack full | endless recursion: check the stop condition |
| -6 | return stack empty | `R>` or `EXIT` out of place: check the `>R`/`R>` pairs |
| -8 | dictionary full | `FORGET` or `UNINSTALL` what you don't use, or split the program with `OVERLAY`; `UNUSED .` shows what is left |
| -9 | invalid address | the address is outside the Forth memory: check the calculation and that the right variable was used |
| -10 | division by zero | check the divisor before dividing (`?DUP IF ... THEN`) |
| -11 | result too large | use smaller numbers or split the calculation |
| -291 | `R>` or `R@` without a `>R` before it | add the matching `>R`, in the same definition |
| -292 | value left on the return stack | take it off with `R>` before the `;` or the `EXIT` |
| -293 | return stack misaligned | check the paths of `IF`/`ELSE`, `DO`/`LOOP`, `LEAVE` or `UNLOOP`: all of them must leave the return stack the same |

## Words and definitions

| Code | Meaning | What to do |
|---|---|---|
| -13 | unknown word | check the spelling (`WORDS` lists the words); if it belongs to a module, load the module first |
| -14 | only works inside a definition | use it between `:` and `;` |
| -15 | core or base word: cannot be deleted | nothing to do: it is part of AIA-FORTH |
| -16 | missing name | write the name right after the word (`: NAME`, `VARIABLE NAME`) |
| -18 | line too long | break it into shorter lines |
| -19 | name too long | use a shorter name |
| -22 | incomplete structure | the end of an `IF`, `DO`, `BEGIN` or `:` is missing (`THEN`, `LOOP`, `UNTIL`/`REPEAT`, `;`) |
| -29 | definition inside a definition | close the previous one with `;` before the next `:` |
| -31 | the word was not created with `CREATE` | `DOES>` and `>BODY` only work on words made with `CREATE` |
| -56 | `QUIT` | nothing: it was asked for |
| -265 | `DEFER` without an action | set the action with `IS` before using it |
| -290 | `DELETE`: module word | edit the module or remove it with `UNINSTALL` |
| -294 | internal word (such as `(LIT)`) | it does not run on its own: use the normal word |

## Files and blocks

| Code | Meaning | What to do |
|---|---|---|
| -35 | invalid block number | check the block number |
| -37 | file error | try again; if it repeats, delete files you don't use (`DELETE-FILE`), because the file area may be full |
| -38 | file not found | check the name and the folder (names are relative to the current folder) |
| -256 | `INCLUDE` nested too deep | one file includes another in a circle or too deep: simplify |
| -262 | `LOAD` nested too deep | one block loads another in a circle or too deep: simplify |
| -263 | block 0 refused: the old one stays | the new block has an error: fix it and save again |
| -264 | block 0 blank: the old one stays | save a block with content |
| -269 | flash write failed: the old one stays | try again; if it repeats, delete files you don't use |
| -306 | file too large | split it into smaller files |

## Modules, overlay and machine code

| Code | Meaning | What to do |
|---|---|---|
| -258 | `MODULE` inside `MODULE` | close the previous one with `END-MODULE` |
| -259 | error in the file (already shown) | fix the error shown before and load again |
| -260 | `END-MODULE` without `MODULE` | put the `MODULE` at the beginning |
| -261 | too many modules | remove the ones you don't use with `UNINSTALL` |
| -266 | `INSTALL`: the module is not in RAM | load and test the module before installing |
| -267 | `UNINSTALL`: core and base do not come out | nothing to do |
| -268 | unknown module | check the name; `MODULES` lists the modules |
| -280 | too many overlays | at most 4, one inside the other: close one with `END-OVERLAY` |
| -281 | `END-OVERLAY` without `OVERLAY` | only after an `OVERLAY` |
| -282 | `END-OVERLAY` from inside the overlay itself | call `END-OVERLAY` from outside the module |
| -283 | `OVERLAY`: the module is already in RAM | use it directly, or remove it first |
| -284 | module loaded before the overlay | switch overlays after the `END-OVERLAY` |
| -285 | `COMPILE-NATIVE`: only on the board | run it on the board (the PC does not generate machine code) |
| -286 | machine code space full | `COMPILE-NATIVE` only what needs speed |
| -287 | machine code partition not found | flash the firmware again (`instalar.bat`) |
| -288 | `COMPILE-NATIVE`: module in an overlay | install the module for boot, without overlay |
| -308 | the module has no `MAIN` word | create `MAIN` in the module |
| -309 | the `CHAIN` was caught (`CATCH`) before reaching `RUN` | don't put `CATCH` around the `CHAIN` |

## Module catalog over the network

| Code | Meaning | What to do |
|---|---|---|
| -303 | catalog server not set | use `CATALOG-SERVER` |
| -304 | could not reach the catalog server | check Wi-Fi (`.WIFI`) and the server address |
| -305 | does not exist on the catalog server | check the name in `CATALOG` |
| -307 | the downloaded file does not define this module | the file on the server is wrong: tell whoever maintains the catalog |

## Hardware and network

| Code | Meaning | What to do |
|---|---|---|
| -295 | invalid parameter or pin for this resource | check the pin number (`n GPIO-VALID? .`) and the values given |
| -296 | resource busy, off or not yet configured | configure it first (for example `WIFI-JOIN`, `MQTT-CONFIG`; `WIFI-SETUP` needs the board password: `NET-PASSWORD` or `wifi.bat`) or free the pin that is already in use |
| -297 | hardware or network driver failure | check the wiring, the data given (certificate, address) and try again |
| -298 | insufficient buffer or message too large | use a larger buffer or a smaller message |
| -299 | not enough free RAM to turn on the resource | turn off what you don't use (Bluetooth, another radio) and try again |
| -300 | resource unchecked on this board | check it with `BOOT-CONFIG` (see `BOOT-WIFI`, `BOOT-BLE`, `BOOT-MQTT`) |
| -301 | Bluetooth and Wi-Fi do not fit together in RAM (ESP32 and ESP32-C3) | pick one: `0 BOOT-BLE` to use Wi-Fi, or `0 BOOT-WIFI` to use Bluetooth |
| -302 | MQTT needs Wi-Fi checked | `1 BOOT-WIFI` |
| -310 | this board does not have this resource (sensor, microphone...) | the program runs, only this word does not; in the program, test first with `HAS?` |
| -311 | this module needs a resource this board does not have | use another board; `RESOURCES` shows this board's resources; nothing of the module was loaded |
| -312 | the neighbor did not answer in time | check that the other board is on and nearby; `PEER-TIMEOUT` raises the wait |
| -313 | unknown neighbor | check the name; `PEERS` lists the boards found |
| -314 | `END-OVERLAY` refused: `IDLE-HOOK` points inside the overlay | call `PEERS-OFF` first |

## AIA-BYTE

| Code | Meaning | What to do |
|---|---|---|
| -270 | compact packet during a definition | send the packet outside `:` … `;` |
| -271 | the code table changed | call `CODES` and use the new table |
| -272 | the word does not go in a packet (reads text or only compiles) | send that word as text |
| -273 | unknown compact code | call `CODES`: the program's table is old |
| -274 | the packet does not match the signatures | check the types and the number of values |
| -275 | the value does not fit the signature's type | use a larger type or a smaller value |
| -276 | invalid signature | check the signature |
| -278 | response too large | ask for less at a time |
| -289 | no memory for the packet's vectors | send smaller packets |
