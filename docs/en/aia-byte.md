# AIA-BYTE: the AI protocol

English · [Português](../pt-BR/aia-byte.md)

AIA-BYTE is the compact binary protocol with which an AI, or any program, commands a board running AIA-FORTH using Forth words. It suits any equipment: robotics, production control, automation.

**The format is open.** This page describes everything needed to build and read a packet: frame, types, byte order, CRC, responses, errors and the `CODES` table. Any AI can learn it and talk to the board. The implementation lives in the C core.

## The idea in one example

The order is Forth's: parameters first, word after.

```forth
1 30 20 MOVE
```

As text, it takes 13 bytes. As an AIA-BYTE packet, 7 bytes.

## Golden rule

**Whoever wants to speak compact reads the table first.** The word codes are assigned by the board and are valid only for that board. The Forth source has only names, so it is always portable.

## Text or compact

- **Text:** ordinary Forth words, the same ones you would type. It works for everything, including creating and changing words.
- **Compact (AIA-BYTE):** short, checked packets. It **only executes** words that already exist on the board. Creating or changing words is always done in text (file plus `RELOAD`).

Sending compact or text is each project's decision.

## On the board

- The receiver lives in the core and costs about 1 to 2 KB of flash plus 64 bytes of RAM.
- It works before the modules and even when a module has an error.
- It comes on from the factory. Turn it off and on with `COMPACT-OFF` and `COMPACT-ON`, in the session or in block 0.
- On the PC there is a Python library, also used by the console and by the MCP server.

## Frame

```
[start][size] ... commands ... [CRC-16]
```

That is 4 fixed bytes.

| Field | Contents |
|---|---|
| start | bit 7 set; the other 7 bits are the packet number, from 0 to 127 |
| size | packet size; the maximum comes from block 0 (64 bytes from the factory) |
| CRC-16 | CRC-16/CCITT of the whole packet |

- The board only executes after checking the CRC.
- A single packet can carry several commands, executed in order.

## Data types

| Type | Meaning |
|---|---|
| `U8`, `S8`, `S16`, `S32` | two's complement numbers, least significant byte first (little-endian) |
| `TXT` | text: 1 size byte followed by the letters |
| `VAR` | variable number of parameters |

## Signature (optional)

```forth
SIGNATURE name types -- types
```

- With a signature, numbers go without the type byte.
- Without a signature, each number carries 1 type byte before it.
- The core and base words already come with a signature from the factory.

## Word codes

- Every word has a code, including those created by the user.
- The board assigns the code, at the moment the word is defined. The AI never creates a code, and nothing needs to be recompiled.

| Range | Size | Use |
|---|---|---|
| `0x00` to `0xEF` | 1 byte | fixed from the factory, for the core and the base |
| `0xF0` to `0xFF` + 1 byte | 2 bytes | 4,096 positions for the rest of the base, the modules and the user's words |

- The board hands out the next free code, with no range reserved per module. There is no collision between modules from different authors.
- On `RELOAD`, the word keeps its code. On `INSTALL`, the code goes to flash together with the module. On `UNINSTALL`, the code becomes free again.
- Cost: about 4 bytes of RAM per word.

## The `CODES` table

- For each word: code, name, signature and the "does not execute in compact" mark.
- The table has a fingerprint (CRC-32), checked at connection.
- Before the first `CODES`, or after the table changes, the board refuses compact packets.
- Words that read text after them (such as `:` and `VARIABLE`) and those that are only valid inside a definition (such as `IF`) are marked and refused in a packet.

## Board response

It uses the same frame and the same packet number.

| Situation | Contents |
|---|---|
| Ok, nothing to return | `[start][00][CRC]`, one per packet |
| Ok, with values | `[00][values][text]` |
| Error | `[01][index][error code][values][text]` |

- With several commands, the board stops at the first error.
- A repeated packet is not executed again: the board resends the last response.
- A corrupted packet gets no response; the client resends after a while.

## Outdated table

The board answers with an error of index 255 and executes nothing. The client then:

1. runs `CODES` and receives the new table;
2. rebuilds the packet from the names;
3. resends.

If the word is not in the table, it is not installed: the client installs the module in text or warns the user. **It never resends the old code.** The client keeps one table per board and never mixes tables.

## Integrity

Several layers added together: CRC-16, size, packet number, table fingerprint, signature check and the "reads text" mark.

Planned tests: corrupted, truncated, lost and repeated packet, false start, old table, marked word and wrong signature.

## Good practices

- Put the commands of one task in the same packet.
- Better still: define high-level words in a module and send only those.
- The goal is to reduce traffic by more than 70%.

## Error codes

The error response carries the same code as AIA-FORTH (S16). Down to -56, they follow the Forth standard; from -256 on, they are AIA-FORTH's own.

AIA-BYTE's own errors:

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

Index 255 in the error response: it applies to the whole packet; nothing was executed.

Full list of AIA-FORTH codes: [Error codes](errors.md)
