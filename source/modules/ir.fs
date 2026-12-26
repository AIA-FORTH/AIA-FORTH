\ IR: infrared in Forth, on top of the RMT extension (2 Dec 2026). Works on every board with RMT
\ (C3, ESP32, Nano RP2040 Connect): the RMT-* words are the same on all of them.
\ Needs an infrared LED (with a transistor) on one pin and, to learn, a receiver
\ (TSOP/VS1838) on another. The pins come from block 0 of the project, never from here.
\ Board without RMT in the firmware: NEEDS RMT stops the load with -311.
\
\ The frame lives in IR-BUF: cells with microseconds, +high (LED pulsing) and -low (off).
\   IR-TX  ( hz duty% pin -- )       prepares sending (38000 33 for NEC, 36000 33 for RC5)
\   IR-SEND ( -- )                   sends the IR-BUF frame once
\   IR-REPEAT ( n period-ms -- )     sends it n times, one every period-ms (yields while waiting)
\   IR-NEC-FRAME ( address command -- )  builds a NEC frame (TV, air conditioner, audio...)
\   IR-NEC-SEND  ( address command -- )  builds and sends
\   IR-RC5-FRAME ( address command -- )  builds an RC5 frame (Philips); IR-RC5-TOGGLE after each key
\   IR-LEARN ( end-us pin ms -- n )  waits up to ms for a frame from a remote; n = cells (0 = nothing)
\   IR-NEC-DECODE ( -- address command -1 | 0 )   reads the IR-BUF frame as NEC
\   IR-SHOW ( -- )                   shows the IR-BUF frame
MODULE IR
NEEDS RMT
128 CONSTANT IR-MAX
VARIABLE IR-SIZE
CREATE IR-BUF IR-MAX CELLS ALLOT
: IR-CLEAR  ( -- )  0 IR-SIZE ! ;
: IR-LAST  ( -- a )  IR-BUF IR-SIZE @ 1- CELLS + ;
: IR+  ( us -- )                       \ adds a level; same level as the previous one: sums
  IR-SIZE @ IF DUP IR-LAST @ XOR 0< 0= IF IR-LAST +! EXIT THEN THEN
  IR-SIZE @ IR-MAX < 0= IF -298 THROW THEN
  IR-BUF IR-SIZE @ CELLS + !  1 IR-SIZE +! ;
: IR-TX  ( hz duty pin -- )  RMT-TX-SETUP ;
: IR-SEND  ( -- )  IR-BUF IR-SIZE @ RMT-SEND ;
: IR-REPEAT  ( n period-ms -- )
  SWAP 0 ?DO  MS-TICKS IR-SEND  BEGIN MS-TICKS OVER - 2 PICK < WHILE PAUSE REPEAT DROP  LOOP DROP ;

\ NEC: 9 ms on, 4.5 ms off, 32 bits (address, ~address, command, ~command),
\ each bit 560 us on and 560 (0) or 1690 (1) off, least significant first.
: NEC-BIT  ( f -- )  560 IR+  IF -1690 ELSE -560 THEN IR+ ;
: NEC-BYTE  ( b -- )  8 0 DO DUP I RSHIFT 1 AND NEC-BIT LOOP DROP ;
: IR-NEC-FRAME  ( address command -- )
  IR-CLEAR  9000 IR+ -4500 IR+
  SWAP 255 AND DUP NEC-BYTE 255 XOR NEC-BYTE
  255 AND DUP NEC-BYTE 255 XOR NEC-BYTE
  560 IR+ ;
: IR-NEC-SEND  ( address command -- )  IR-NEC-FRAME IR-SEND ;

\ RC5: 14 bits in Manchester, half bit of 889 us; 1 = off then on, 0 = on then off.
VARIABLE RC5-TOGGLE
: RC5-HALF  ( f -- )  IF 889 ELSE -889 THEN  IR-SIZE @ 0= OVER 0< AND IF DROP EXIT THEN  IR+ ;
: RC5-BIT  ( f -- )  IF 0 RC5-HALF -1 RC5-HALF ELSE -1 RC5-HALF 0 RC5-HALF THEN ;
: IR-RC5-FRAME  ( address command -- )
  63 AND SWAP 31 AND 6 LSHIFT OR  RC5-TOGGLE @ 1 AND 11 LSHIFT OR  3 12 LSHIFT OR
  IR-CLEAR  14 0 DO DUP 13 I - RSHIFT 1 AND RC5-BIT LOOP DROP ;
: IR-RC5-TOGGLE  ( -- )  RC5-TOGGLE @ 1 XOR RC5-TOGGLE ! ;

\ Learning: the receiver delivers the signal inverted (on = negative); the decoder uses the absolute value.
: IR-LEARN  ( end-us pin ms -- n )
  >R RMT-RX-SETUP RMT-LISTEN  IR-CLEAR  MS-TICKS
  BEGIN DUP MS-TICKS SWAP - R@ <  IR-SIZE @ 0= AND WHILE
    IR-BUF IR-MAX RMT-READ IF IR-SIZE ! ELSE DROP THEN  PAUSE
  REPEAT DROP R> DROP  RMT-RX-OFF  IR-SIZE @ ;
: IR@  ( i -- us )  CELLS IR-BUF + @ ABS ;
: NEAR?  ( us target -- f )  TUCK - ABS SWAP 4 / < ;          \ up to 25% difference
: IR-NEC-DECODE  ( -- address command -1 | 0 )
  IR-SIZE @ 67 < IF 0 EXIT THEN
  0 IR@ 9000 NEAR?  1 IR@ 4500 NEAR? AND 0= IF 0 EXIT THEN
  0  32 0 DO  I 2* 3 + IR@ 1000 > 1 AND I LSHIFT OR  LOOP
  DUP 16 RSHIFT 255 AND  OVER 24 RSHIFT 255 AND  XOR 255 <> IF DROP 0 EXIT THEN
  DUP 16 RSHIFT 255 AND >R
  DUP 255 AND SWAP 8 RSHIFT 255 AND
  2DUP XOR 255 = IF DROP ELSE 8 LSHIFT OR THEN  R> -1 ;
: IR-SHOW  ( -- )  IR-SIZE @ 0 ?DO IR-BUF I CELLS + @ . LOOP CR ;
END-MODULE
