# Error codes

English · [Português](../pt-BR/erros.md)

When something goes wrong, the board shows the message in the language chosen at installation, with the code in parentheses. Example:

```forth
1 0 /
/ ? division by zero (-10)
```

The code is the same on all boards and in all languages. Down to -56, they follow the Forth standard; from -256 on, they are AIA-FORTH's own. In [AIA-BYTE](aia-byte.md), the error response carries the same code.

## Stack and memory

| Code | Meaning |
|---|---|
| -1 | aborted |
| -3 | stack full |
| -4 | stack empty |
| -5 | return stack full |
| -6 | return stack empty |
| -8 | dictionary full |
| -9 | invalid address |
| -10 | division by zero |
| -11 | result too large |
| -291 | `R>` or `R@` without a `>R` before it |
| -292 | value left on the return stack (take it off with `R>` before the `;` or the `EXIT`) |
| -293 | return stack misaligned (paths of `IF`/`ELSE`, `DO`/`LOOP`, `LEAVE` or `UNLOOP`) |

## Words and definitions

| Code | Meaning |
|---|---|
| -13 | unknown word |
| -14 | only works inside a definition |
| -15 | core or base word: cannot be deleted |
| -16 | name missing |
| -18 | line too long |
| -19 | name too long |
| -22 | incomplete structure |
| -29 | definition inside a definition |
| -31 | the word was not created with `CREATE` |
| -56 | `QUIT` |
| -265 | `DEFER` with no action (the `IS` is missing) |
| -290 | `DELETE`: module word (edit the module or remove it with `UNINSTALL`) |
| -294 | internal word (such as `(LIT)`): it does not run on its own |

## Files and blocks

| Code | Meaning |
|---|---|
| -35 | invalid block number |
| -37 | file error |
| -38 | file not found |
| -256 | `INCLUDE` inside too many `INCLUDE`s |
| -262 | `LOAD` inside too many `LOAD`s |
| -263 | block 0 refused: the old one stays |
| -264 | block 0 blank: the old one stays |
| -269 | flash write failed: the old one stays |
| -306 | file too large |

## Modules, overlay and machine code

| Code | Meaning |
|---|---|
| -258 | `MODULE` inside `MODULE` |
| -259 | error in the file (already shown) |
| -260 | `END-MODULE` without `MODULE` |
| -261 | too many modules |
| -266 | `INSTALL`: the module is not in RAM (load and test it first) |
| -267 | `UNINSTALL`: core and base cannot be removed |
| -268 | unknown module |
| -280 | too many overlays (at most 4, one inside the other) |
| -281 | `END-OVERLAY` without `OVERLAY` |
| -282 | `END-OVERLAY` from inside the overlay itself |
| -283 | `OVERLAY`: the module is already in RAM |
| -284 | module loaded before the overlay: swap it after the `END-OVERLAY` |
| -285 | `COMPILE-NATIVE`: only on the board (the PC does not generate machine code) |
| -286 | machine code space full |
| -287 | machine code partition not found (flash the firmware again) |
| -288 | `COMPILE-NATIVE`: overlay module (the machine code goes to boot) |
| -308 | the module has no `MAIN` word |
| -309 | the `CHAIN` was caught (`CATCH`) before reaching the `RUN` |

## Module catalog over the network

| Code | Meaning |
|---|---|
| -303 | catalog server not defined (use `CATALOG-SERVER`) |
| -304 | could not reach the catalog server |
| -305 | does not exist on the catalog server |
| -307 | the downloaded file does not define this module |

## Hardware and network

| Code | Meaning |
|---|---|
| -295 | invalid parameter or pin for this resource |
| -296 | resource busy, off or not yet configured |
| -297 | hardware or network driver failure |
| -298 | insufficient buffer or message too large |
| -299 | not enough free RAM to turn on the resource |
| -300 | resource unchecked on this board: see `BOOT-CONFIG` |
| -301 | Bluetooth and Wi-Fi do not fit together in RAM (ESP32-C3) |
| -302 | MQTT needs Wi-Fi checked: `1 BOOT-WIFI` |
| -310 | this board does not have this resource (sensor, microphone...); the program runs, only this word does not |
| -311 | this module needs a resource that this board does not have (see `RESOURCES`); nothing of the module stayed loaded |
| -312 | the neighbor did not answer in time (`PEER-TIMEOUT`, 3 attempts) |
| -313 | unknown neighbor: no board with that name (see `PEERS`) |
| -314 | `END-OVERLAY` refused: the `IDLE-HOOK` points into the overlay (call `PEERS-OFF` first) |

## AIA-BYTE

| Code | Meaning |
|---|---|
| -270 | compact packet during a definition |
| -271 | the code table changed: call `CODES` |
| -272 | the word does not go in a packet (reads text or only compiles) |
| -273 | unknown compact code |
| -274 | the packet does not match the signatures |
| -275 | the value does not fit the signature's type |
| -276 | invalid signature |
| -278 | response too large |
| -289 | no memory for the packet vectors |
