# Compatibility with the Forth standard

English · [Português](../pt-BR/compatibilidade.md)

AIA-FORTH follows the **Forth 2012** standard (the former ANS Forth) and preserves the experience of the book *Starting Forth*: what is in the book works as written. This page shows what comes ready, what lives in an optional module and what is different.

## General characteristics

| | |
|---|---|
| Cell | 32 bits |
| Upper and lower case | the same (`dup` is the same as `DUP`) |
| Negative numbers in division | symmetric division: `-7 2 /` gives `-3` |
| Notation | postfix: values first, the word after |
| Words | always in English, whatever language is chosen for the messages |

## Standard word sets

| Word set | In AIA-FORTH |
|---|---|
| Core and Core extensions | yes, including `?DO`, `CASE`, `:NONAME`, `DEFER`/`IS`, `VALUE`/`TO`, `BUFFER:`, `PARSE-NAME`, `HOLDS` |
| Block (1 KB blocks) | yes: `BLOCK`, `BUFFER`, `UPDATE`, `FLUSH`, `LOAD`, `THRU`, `LIST` |
| Exception | yes: `CATCH` and `THROW` |
| File | yes: `INCLUDED`, `INCLUDE`, `OPEN-FILE`, `READ-LINE`, `WRITE-FILE` and the rest, on the board's file area |
| String | yes: `COMPARE`, `SEARCH`, `/STRING`, `-TRAILING`, `SLITERAL` |
| Tools | yes: `.S`, `?`, `DUMP`, `SEE`, `WORDS` |
| Facility | yes: `KEY?`, `MS`, `PAGE` |
| Floating point | optional `float` module, with its own stack and the standard words (`F+`, `F*`, `F.`, `FVARIABLE`, `FSQRT`...) |
| Double number | partial: `S>D`, `M*`, `UM*`, `UM/MOD`, `SM/REM`, `FM/MOD` and the `<# # #S #>` conversion |
| Search order (`ALSO`, `ONLY`, `WORDLIST`) | no: AIA-FORTH organizes words into **modules** |
| Memory allocation (`ALLOCATE`, `FREE`) | no: the program's memory is the dictionary, and modules give memory back when they leave |

## What is different

| Subject | In AIA-FORTH |
|---|---|
| Permanent program | instead of saving a system image, each part is a **module**: `INSTALL` writes to flash the version tested in memory, and it comes back by itself at every boot |
| Fixing a word | load the module again (`RELOAD`): only it changes, and the other words stay as they were |
| Deleting | `FORGET` and `MARKER` exist; `DELETE` removes a single word without taking the ones that came after it |
| Error | the message shows the code (for example, `(-13)`) and the stacks go back to what they were before the line; nothing is zeroed. [List of codes](errors.md) |
| Return stack | a value left with `>R` passes from one line to the next in the console. It works here, but it is not portable to other Forths |
| Machine code | `COMPILE-NATIVE` compiles words, modules and the base on the board itself; the source remains standard Forth |
| Blocks | they live in the `blocks.fb` file of the board's file area |

## For those coming from ESP32forth

The optional `esp32forth-compat` module recreates the non-standard words, such as `FOR NEXT`, `r|`, `z"` and `remember`. Without it, use `DO LOOP` and `BEGIN`, `S"` and `."`, and `INSTALL` in place of `remember`.
