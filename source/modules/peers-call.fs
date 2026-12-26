\ PEERS-CALL: the part that CALLS other boards (13.BE, 9 Dec 2026). Load it after the PEERS module.
\ Keeps the name and type of each neighbour that announces itself, and runs words on it.
\
\   PEERS ( -- )             list: number, name and board of each neighbour (-1 = this board)
\   REMOTE ( "board" "word" -- results )            runs the word on the other board
\   REMOTE-N ( x1..xn n "board" "word" -- results ) the same, taking n numbers (up to 16)
\   PEER-LOOKUP ( a n -- peer# )                    the number of the neighbour, by name
\   PEER-TIMEOUT ( -- a )    wait per attempt, in ms (1000); there are 3 attempts
\ Errors: -312 the neighbour did not answer; -313 no neighbour with that name; the error of the word on
\ the neighbour comes back with the same code (-13 = a word it does not have). Handle them with CATCH.
\ One REMOTE waiting at a time on each board (-296).
MODULE PEERS-CALL
NEEDS PEER

VARIABLE PEER-TIMEOUT  1000 PEER-TIMEOUT !
: PEER-UPPER  ( a n -- )
  0 ?DO DUP I + C@ DUP [CHAR] a [CHAR] z 1+ WITHIN IF 32 - OVER I + C! ELSE DROP THEN LOOP DROP ;
: (PEER-PUT)  ( a n dest -- )  >R 16 MIN DUP R@ C! R> 1+ SWAP MOVE ;

\ tables, by neighbour number (the same as in the extension)
CREATE PEER-NAMES  16 17 * ALLOT   PEER-NAMES 16 17 * ERASE
CREATE PEER-BOARDS 16 17 * ALLOT   PEER-BOARDS 16 17 * ERASE
CREATE PEER-MACS   16 6 * ALLOT    PEER-MACS 16 6 * ERASE
CREATE PEER-CALL 78 ALLOT              \ request
CREATE PEER-ANS  78 ALLOT              \ reply that arrived
CREATE PEER-KEYBUF 17 ALLOT
CREATE PEER-MACTMP 6 ALLOT             \ not PAD: the service runs in the middle of the program
VARIABLE PEER-WAIT-P  -1 PEER-WAIT-P !  VARIABLE PEER-WAIT-ID  VARIABLE PEER-GOT  VARIABLE PEER-RESEND
VARIABLE PEER-CID-NEXT  VARIABLE PEER-CALL#  VARIABLE PEER-NA  VARIABLE PEER-TO
VARIABLE PEER-WA  VARIABLE PEER-WN
: PEER-NAME@  ( p# -- a n )  17 * PEER-NAMES + COUNT ;
: PEER-BOARD@  ( p# -- a n )  17 * PEER-BOARDS + COUNT ;

\ what arrives and matters to the caller: names, replies and a new note
: (PEER-HEARD)  ( -- )
  PEER-RX 1+ COUNT PEER-FROM @ 17 * PEER-NAMES + (PEER-PUT)
  PEER-FROM @ PEER-NAME@ PEER-UPPER
  PEER-RX 1+ DUP C@ + 1+ COUNT PEER-FROM @ 17 * PEER-BOARDS + (PEER-PUT) ;
\ the extension may give the number of a forgotten neighbour to a new board: check the MAC
: (PEER-CHECK-MAC)  ( -- )
  PEER-FROM @ PEER-MACTMP PEER-MAC
  PEER-MACTMP 6 PEER-FROM @ 6 * PEER-MACS + 6 COMPARE IF
    PEER-MACTMP PEER-FROM @ 6 * PEER-MACS + 6 MOVE
    0 PEER-FROM @ 17 * PEER-NAMES + C!  0 PEER-FROM @ 17 * PEER-BOARDS + C!
    PEER-KIND @ 1 <> IF 1 (PEER-ANNOUNCE) THEN
  THEN ;
: (PEER-ON-REPLY)  ( -- )
  PEER-FROM @ PEER-WAIT-P @ = 0= IF EXIT THEN
  PEER-RX PEER-L@ PEER-WAIT-ID @ = 0= IF EXIT THEN
  PEER-RX PEER-ANS PEER-RX# @ MOVE  -1 PEER-GOT ! ;
: (PEER-HEAR)  ( -- )
  (PEER-CHECK-MAC)
  PEER-KIND @ 1 = IF (PEER-HEARD) THEN
  PEER-KIND @ 3 = IF (PEER-ON-REPLY) THEN
  PEER-KIND @ 5 = PEER-FROM @ PEER-WAIT-P @ = AND IF -1 PEER-RESEND ! THEN ;

: PEER-LOOKUP  ( a n -- p# )
  DUP 0= IF 2DROP -313 THROW THEN
  PEER-KEYBUF (PEER-PUT)  PEER-KEYBUF COUNT PEER-UPPER
  16 0 DO I PEER-NAME@ PEER-KEYBUF COUNT COMPARE 0= IF I UNLOOP EXIT THEN LOOP
  -313 THROW ;
: PEERS  ( -- )
  CR -1 3 .R SPACE PEER-ME COUNT PEER-KEYBUF (PEER-PUT) PEER-KEYBUF COUNT 2DUP PEER-UPPER TYPE
  16 0 DO I PEER-NAME@ NIP IF
    CR I 3 .R SPACE I PEER-NAME@ DUP >R TYPE 18 R> - SPACES I PEER-BOARD@ TYPE
  THEN LOOP CR ;

\ call: request, wait and up to 3 attempts
: (PEER-WAIT)  ( -- f )
  MS-TICKS
  BEGIN
    PEER-SERVE
    PEER-GOT @ IF DROP -1 EXIT THEN
    PEER-RESEND @ IF DROP 0 EXIT THEN
    MS-TICKS OVER - PEER-TIMEOUT @ <
  WHILE 1 MS REPEAT
  DROP 0 ;
: (PEER-TRY)  ( -- )
  3 0 DO
    0 PEER-RESEND !
    PEER-CALL PEER-CALL# @ PEER-TO @ 2 PEER-SEND
    (PEER-WAIT) IF LEAVE THEN
  LOOP ;
: (REMOTE)  ( x1..xn n pa pn wa wn -- results )
  PEER-WN ! PEER-WA !
  PEER-WAIT-P @ -1 <> IF -296 THROW THEN
  PEER-LOOKUP PEER-TO !
  DUP 0 17 WITHIN 0= IF -295 THROW THEN
  DUP 4 * 5 + PEER-WN @ + 78 > IF -298 THROW THEN
  DUP PEER-NA !  DUP PEER-CALL 4 + C!  4 * 5 + PEER-CALL# !
  PEER-WA @ PEER-CALL PEER-CALL# @ + PEER-WN @ MOVE  PEER-WN @ PEER-CALL# +!
  PEER-NA @ 0 ?DO PEER-CALL 5 + PEER-NA @ 1- I - 4 * + PEER-L! LOOP
  1 PEER-CID-NEXT +!  PEER-CID-NEXT @ DUP PEER-CALL PEER-L!  PEER-WAIT-ID !
  0 PEER-GOT !  PEER-TO @ PEER-WAIT-P !
  ['] (PEER-TRY) CATCH  -1 PEER-WAIT-P !  THROW
  PEER-GOT @ 0= IF -312 THROW THEN
  PEER-ANS 4 + PEER-L@ ?DUP IF THROW THEN
  PEER-ANS 8 + C@ 0 ?DO PEER-ANS 9 + I 4 * + PEER-L@ LOOP ;
: (PEER-REMOTE)  ( -- )
  PARSE-NAME PARSE-NAME
  STATE @ IF 2SWAP POSTPONE SLITERAL POSTPONE SLITERAL POSTPONE (REMOTE) ELSE (REMOTE) THEN ;
: REMOTE-N  ( x1..xn n "board" "word" -- results )  (PEER-REMOTE) ; IMMEDIATE
: REMOTE  ( "board" "word" -- results )
  STATE @ IF 0 POSTPONE LITERAL ELSE 0 THEN (PEER-REMOTE) ; IMMEDIATE

' (PEER-HEAR) PEER-ALSO !
END-MODULE
