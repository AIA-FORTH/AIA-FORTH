: \  10 PARSE 2DROP ; IMMEDIATE
: (  41 PARSE 2DROP ; IMMEDIATE
\ ==========================================================================
\ AIA-FORTH - layer 2: the base in Forth (open, always loaded).
\ Built only with the words of the core (layer 1, in C). Order matters:
\ each word uses only the ones already defined above it.
\ The two lines at the top come before this comment because they are what
\ creates comments: \ runs to the end of the line; ( runs to the closing one.
\ On 29 Oct the most heavily used words (stack: NIP TUCK 2DUP 2DROP
\ 2SWAP 2OVER ?DUP; arithmetic: 1+ 1- NEGATE ABS / MOD 2* 2/ CELLS CELL+ MIN MAX
\ */ */MOD FM/MOD S>D; comparison: > 0> <> 0<> U> WITHIN TRUE FALSE; loops:
\ I J 2>R 2R> 2R@; memory: +! 2@ 2! COUNT FILL ERASE BLANK CMOVE CMOVE> MOVE
\ >BODY ROLL; text: /STRING COMPARE SEARCH CR SPACE SPACES TYPE) moved
\ into the core, in C: written in Forth, I alone took about 4 us.
\ ==========================================================================

\ ---- control flow ----
\ They act only while compiling: they leave a core branch in place
\ ((BRANCH) or (0BRANCH)) and note on the stack where it must land.
: IF      POSTPONE (0BRANCH) HERE 0 , ; IMMEDIATE
: THEN    HERE SWAP ! ; IMMEDIATE
: ELSE    POSTPONE (BRANCH) HERE 0 ,  SWAP POSTPONE THEN ; IMMEDIATE
: BEGIN   HERE ; IMMEDIATE
: UNTIL   POSTPONE (0BRANCH) , ; IMMEDIATE
: AGAIN   POSTPONE (BRANCH) , ; IMMEDIATE
: WHILE   POSTPONE IF SWAP ; IMMEDIATE
: REPEAT  POSTPONE AGAIN POSTPONE THEN ; IMMEDIATE
\ DO keeps the exit, the limit and the index (on top) on the return stack.
: DO      POSTPONE (DO) HERE 0 , ; IMMEDIATE
: ?DO     POSTPONE (?DO) HERE 0 , ; IMMEDIATE   \ like DO, but does not enter if limit = start
: LOOP    POSTPONE (LOOP) DUP CELL+ , HERE SWAP ! ; IMMEDIATE
: +LOOP   POSTPONE (+LOOP) DUP CELL+ , HERE SWAP ! ; IMMEDIATE
: LEAVE   POSTPONE (LEAVE) ; IMMEDIATE
\ two items at once on the return stack (the inner R> and this word's return)

: ABORT  ( -- )  -1 THROW ;
: [']  ( "name" -- )  ' POSTPONE LITERAL ; IMMEDIATE
\ CASE x OF ... ENDOF ... ENDCASE: CASE marks the start with a 0 on the
\ (compile-time) stack; ENDCASE closes each ENDOF until it finds the 0.
: CASE     ( -- 0 )  0 ; IMMEDIATE
: OF       POSTPONE OVER POSTPONE = POSTPONE IF POSTPONE DROP ; IMMEDIATE
: ENDOF    POSTPONE ELSE ; IMMEDIATE
: ENDCASE  POSTPONE DROP BEGIN ?DUP WHILE POSTPONE THEN REPEAT ; IMMEDIATE
: COMPILE,  ( xt -- )  , ;
\ QUIT empties the return stack and goes back to the keyboard, with no message (the session handles -56)
: QUIT  ( -- )  -56 THROW ;

\ ---- data ----
\ A CREATE word has: code, room for DOES> and the body.
: VARIABLE  ( "name" -- )    CREATE 0 , ;
: CONSTANT  ( n "name" -- )  CREATE , DOES> @ ;
: VALUE     ( n "name" -- )  CREATE , DOES> @ ;
: TO  ( n "name" -- )  ' >BODY  STATE @ IF POSTPONE LITERAL POSTPONE ! ELSE ! THEN ; IMMEDIATE
32 CONSTANT BL
: BUFFER:  ( n "name" -- )  CREATE ALLOT ;
\ DEFER name: a word that runs another one, changed later with IS
: (DEFER-EMPTY)  ( -- )  -265 THROW ;
: DEFER   ( "name" -- )  CREATE ['] (DEFER-EMPTY) , DOES> @ EXECUTE ;
: DEFER@  ( xt1 -- xt2 )  >BODY @ ;
: DEFER!  ( xt2 xt1 -- )  >BODY ! ;
: IS  ( xt "name" -- )  STATE @ IF POSTPONE ['] POSTPONE DEFER! ELSE ' DEFER! THEN ; IMMEDIATE
: ACTION-OF  ( "name" -- xt )  STATE @ IF POSTPONE ['] POSTPONE DEFER@ ELSE ' DEFER@ THEN ; IMMEDIATE

\ ---- convenience comparisons (3 Dec 2026) ----
\ Outside ANS, but common (gforth and others): people coming from there type them without thinking.
: >=   ( a b -- flag )  < 0= ;
: <=   ( a b -- flag )  > 0= ;
: U>=  ( u1 u2 -- flag )  U< 0= ;
: U<=  ( u1 u2 -- flag )  SWAP U< 0= ;

\ ---- memory in bytes ----
\ MOVE copies correctly even when source and destination overlap
\ COMPARE: 0 if equal; -1 if the first comes before (lower byte, or shorter); 1 if after
\ SEARCH: looks for text 2 inside text 1; if found, returns from there to the end, and true

\ ---- output ----
: DECIMAL  ( -- )  10 BASE ! ;
: HEX      ( -- )  16 BASE ! ;
: (DIGIT)  ( 0..35 -- char )  DUP 9 > IF 7 + THEN 48 + ;
\ Number to text (ANS standard): <# starts, # takes one digit (from the end
\ to the beginning), #S takes them all, HOLD adds a character, SIGN adds the "-",
\ #> hands over the text. The number is double-cell (64 bits).
CREATE (PAD)  64 ALLOT
VARIABLE (HLD)
: <#    ( -- )  (PAD) 64 + (HLD) ! ;
: HOLD  ( c -- )  (HLD) @ 1- DUP (HLD) ! C! ;
: #     ( ud -- ud' )  0 BASE @ UM/MOD >R BASE @ UM/MOD SWAP (DIGIT) HOLD R> ;
: #S    ( ud -- 0 0 )  BEGIN # 2DUP OR 0= UNTIL ;
: #>    ( ud -- a n )  2DROP (HLD) @ (PAD) 64 + OVER - ;
: SIGN  ( n -- )  0< IF 45 HOLD THEN ;
: (.)   ( n -- )  DUP ABS 0 <# #S ROT SIGN #> TYPE ;
: .     ( n -- )  (.) SPACE ;
: U.    ( u -- )  0 <# #S #> TYPE SPACE ;
: .R    ( n width -- )  >R DUP ABS 0 <# #S ROT SIGN #> R> OVER - SPACES TYPE ;   \ right-aligned
: U.R   ( u width -- )  >R 0 <# #S #> R> OVER - SPACES TYPE ;
: HOLDS ( a n -- )  BEGIN DUP WHILE 1- 2DUP + C@ HOLD REPEAT 2DROP ;
CREATE PAD  128 ALLOT     \ the user's scratch area (<# uses another one)
: ?     ( address -- )  @ . ;
: .S   ( -- )  60 EMIT DEPTH (.) 62 EMIT SPACE
  DEPTH BEGIN DUP 0> WHILE DUP PICK . 1- REPEAT DROP ;
: CHAR    ( "x" -- char )  PARSE-NAME DROP C@ ;
: [CHAR]  ( "x" -- )  CHAR POSTPONE LITERAL ; IMMEDIATE
\ S" and ." work inside and outside a definition. Outside, the text of S" stays
\ in a temporary place (up to 255 characters). There are two places, used in
\ turn (Forth 2012), for two S" on the same line: S" a" S" b" RENAME-FILE
CREATE (S"BUF)  512 ALLOT
VARIABLE (S"TURN)
: (S"SLOT)  ( -- a )  (S"TURN) @ 1 XOR DUP (S"TURN) ! 256 * (S"BUF) + ;
: S"  ( "text" -- a n )  34 PARSE STATE @ IF POSTPONE SLITERAL
  ELSE 255 MIN DUP >R (S"SLOT) DUP >R SWAP MOVE R> R> THEN ; IMMEDIATE
: ."  ( "text" -- )  STATE @ IF POSTPONE S" POSTPONE TYPE ELSE 34 PARSE TYPE THEN ; IMMEDIATE
: ABORT"  ( flag "text" -- )  POSTPONE IF POSTPONE ." POSTPONE CR POSTPONE ABORT POSTPONE THEN ; IMMEDIATE
\ ACCEPT reads up to n characters from the keyboard, until Enter; returns how many it read
: ACCEPT  ( a n -- count )
  0 BEGIN 2DUP > WHILE
    KEY DUP 10 = OVER 13 = OR OVER 0< OR IF DROP NIP NIP EXIT THEN
    >R 2 PICK OVER + R> SWAP C! 1+
  REPEAT NIP NIP ;
: .(  ( "text" -- )  41 PARSE TYPE ; IMMEDIATE
\ S\" text": like S", with escapes: \n (new line) \t \r \e (ESC) \q or \" (quote)
\ \\ (backslash) \a \b \f \v \l \m (13 and 10) \z (zero) \xHH (byte in hexadecimal)
CREATE (ESC-BUF)  256 ALLOT
VARIABLE (ESC-N)
: (ESC+)    ( c -- )  (ESC-N) @ 255 < IF (ESC-BUF) (ESC-N) @ + C! 1 (ESC-N) +! ELSE DROP THEN ;
: (ESC-END?) ( -- flag )  >IN @ SOURCE NIP < 0= ;
: (ESC-READ) ( -- c )  (ESC-END?) IF 0 ELSE SOURCE DROP >IN @ + C@ 1 >IN +! THEN ;
: (HEX1)    ( c -- n )  DUP 58 < IF 48 - ELSE 32 OR 87 - THEN ;
: (ESC-ONE)  ( -- )  (ESC-READ)
  CASE
    97 OF 7 (ESC+) ENDOF   98 OF 8 (ESC+) ENDOF   101 OF 27 (ESC+) ENDOF
    102 OF 12 (ESC+) ENDOF  108 OF 10 (ESC+) ENDOF  109 OF 13 (ESC+) 10 (ESC+) ENDOF
    110 OF 10 (ESC+) ENDOF  113 OF 34 (ESC+) ENDOF  114 OF 13 (ESC+) ENDOF
    116 OF 9 (ESC+) ENDOF   118 OF 11 (ESC+) ENDOF  122 OF 0 (ESC+) ENDOF
    120 OF (ESC-READ) (HEX1) 16 * (ESC-READ) (HEX1) + (ESC+) ENDOF
    DUP (ESC+)
  ENDCASE ;
: (S\"READ)  ( -- a n )  0 (ESC-N) !
  BEGIN (ESC-END?) 0= WHILE
    (ESC-READ) DUP 34 = IF DROP (ESC-BUF) (ESC-N) @ EXIT THEN
    DUP 92 = IF DROP (ESC-ONE) ELSE (ESC+) THEN
  REPEAT (ESC-BUF) (ESC-N) @ ;
: S\"  ( "text" -- a n )  (S\"READ) STATE @ IF POSTPONE SLITERAL
  ELSE DUP >R (S"SLOT) DUP >R SWAP MOVE R> R> THEN ; IMMEDIATE
\ WORD c: skips the leading c's and reads up to the next c; returns the text with the
\ length in the first byte (ANS standard; PARSE-NAME is the newer way)
CREATE (WORD-BUF)  258 ALLOT
VARIABLE (WD)
: (DELIM?)  ( c -- flag )  (WD) @ 32 = IF 33 < ELSE (WD) @ = THEN ;
: WORD  ( c "<c>text<c>" -- c-addr )  (WD) !
  SOURCE >IN @ /STRING
  BEGIN DUP 0> WHILE OVER C@ (DELIM?) WHILE 1 /STRING REPEAT THEN
  OVER >R
  BEGIN DUP 0> WHILE OVER C@ (DELIM?) 0= WHILE 1 /STRING REPEAT THEN
  0> IF 1 ELSE 0 THEN OVER + SOURCE DROP - >IN !
  R@ - 255 MIN DUP (WORD-BUF) C! R> (WORD-BUF) 1+ ROT MOVE (WORD-BUF) ;
\ >NUMBER: adds digits (in BASE) to the number ud, until it finds one that is not a digit
: (DIGIT?)  ( c -- n flag )
  DUP 48 58 WITHIN IF 48 - ELSE DUP 65 91 WITHIN IF 55 - ELSE
  DUP 97 123 WITHIN IF 87 - ELSE DROP 99 THEN THEN THEN  DUP BASE @ U< ;
: (UD*+)  ( lo hi n d -- lo' hi' )  \ ud * n + d
  >R >R R@ * SWAP R> UM* ROT + SWAP R> TUCK + DUP ROT U< ROT SWAP - ;
: >NUMBER  ( ud a n -- ud' a' n' )
  BEGIN DUP 0> WHILE OVER C@ (DIGIT?) WHILE
    >R 2SWAP BASE @ R> (UD*+) 2SWAP 1 /STRING
  REPEAT DROP THEN ;
\ ENVIRONMENT? asks for a limit of this Forth; what it does not know gives false
: (ENV=)  ( a n a2 n2 -- a n flag )  2OVER COMPARE 0= ;
: ENVIRONMENT?  ( a n -- false | value true )
  S" /COUNTED-STRING" (ENV=) IF 2DROP 255 TRUE EXIT THEN
  S" /HOLD" (ENV=) IF 2DROP 64 TRUE EXIT THEN
  S" /PAD" (ENV=) IF 2DROP 128 TRUE EXIT THEN
  S" ADDRESS-UNIT-BITS" (ENV=) IF 2DROP 8 TRUE EXIT THEN
  S" FLOORED" (ENV=) IF 2DROP FALSE TRUE EXIT THEN
  S" MAX-CHAR" (ENV=) IF 2DROP 255 TRUE EXIT THEN
  S" MAX-N" (ENV=) IF 2DROP 2147483647 TRUE EXIT THEN
  S" MAX-U" (ENV=) IF 2DROP -1 TRUE EXIT THEN
  S" MAX-D" (ENV=) IF 2DROP -1 2147483647 TRUE EXIT THEN
  S" MAX-UD" (ENV=) IF 2DROP -1 -1 TRUE EXIT THEN
  S" RETURN-STACK-CELLS" (ENV=) IF 2DROP 64 TRUE EXIT THEN
  S" STACK-CELLS" (ENV=) IF 2DROP 64 TRUE EXIT THEN
  2DROP FALSE ;
\ SAVE-INPUT and RESTORE-INPUT: save and restore the position in the current input.
\ They only go back within the same line or text; outside it RESTORE-INPUT
\ returns true (= could not), as the standard allows.
: SAVE-INPUT  ( -- id a n in 4 )  SOURCE-ID SOURCE >IN @ 4 ;
: RESTORE-INPUT  ( id a n in 4 -- flag )
  DUP 4 <> IF 0 ?DO DROP LOOP TRUE EXIT THEN DROP
  >R SOURCE ROT = >R = R> AND SWAP SOURCE-ID = AND
  IF R> >IN ! FALSE ELSE R> DROP TRUE THEN ;
\ PAGE clears the screen with the standard terminal code: ESC [2J erases, ESC [H returns
\ the cursor to the corner. It lives here (Forth) because it depends on the terminal, not on the chip.
\ ESC [3J also erases what has scrolled up, like cls and clear (13.AS).
: PAGE  ( -- )  27 EMIT ." [2J" 27 EMIT ." [3J" 27 EMIT ." [H" ;
\ DUMP: memory in hexadecimal, 16 bytes per line, with the characters beside it
: (H.)  ( u digits -- )  >R 0 <# R> 0 ?DO # LOOP #> TYPE ;
: DUMP  ( a n -- )  BASE @ >R HEX  OVER + SWAP
  BEGIN 2DUP > WHILE
    CR DUP 4 (H.) ." : "
    16 0 DO 2DUP I + > IF DUP I + C@ 2 (H.) SPACE ELSE 3 SPACES THEN LOOP
    16 0 DO 2DUP I + > IF DUP I + C@ DUP 32 127 WITHIN 0= IF DROP 46 THEN EMIT THEN LOOP
    16 +
  REPEAT 2DROP CR R> BASE ! ;

\ ---- dictionary ----
\ Header: link (+0), module (+4), flags (+8), name length (+9), name (+10).
: WORDS  ( -- )  LATEST
  BEGIN ?DUP WHILE
    DUP 8 + C@ 2 AND 0= IF DUP 10 + OVER 9 + C@ TYPE SPACE THEN
    @
  REPEAT CR ;
\ INCLUDE file: loads and interprets a whole file (lasts until reset)
: INCLUDE  ( "file" -- )  PARSE-NAME INCLUDED ;
: (XT)    ( header -- xt )  DUP 9 + C@ SWAP 10 + + ALIGNED ;
: (NAME)  ( xt -- header | 0 )
  >R LATEST BEGIN DUP WHILE DUP (XT) R@ = IF R> DROP EXIT THEN @ REPEAT R> DROP ;
: (.NAME) ( xt -- )  DUP (NAME) ?DUP IF NIP DUP 10 + SWAP 9 + C@ TYPE SPACE ELSE . THEN ;

\ FORGET name: erases the word and all those created after it (ANS standard).
\ MARKER name: creates a marker; running the name erases the marker and what came after it.
\ The words of the core and of the base cannot be erased.
: FORGET  ( "name" -- )  ' (NAME) (FORGET) ;
: MARKER  ( "name" -- )  CREATE DOES> 2 CELLS - (NAME) (FORGET) ;

\ SEE name: shows how the word was defined, from what was compiled.
\ IF, ELSE, BEGIN... become branches; THEN and BEGIN leave nothing behind.
\ So a first pass notes each branch (where it is, where it goes, what it
\ is) and the second writes the source names in the right places.
: (WORD-END)   ( header -- end )   \ where the word ends: at the next header
  >R HERE LATEST BEGIN DUP WHILE DUP @ R@ = IF NIP DUP THEN @ REPEAT DROP R> DROP ;
CREATE (SB-FROM)    64 CELLS ALLOT   \ where the branch is
CREATE (SB-TO)  64 CELLS ALLOT   \ where it goes
CREATE (SB-KIND)  64 CELLS ALLOT   \ 1 IF  2 ELSE  3 UNTIL  4 AGAIN  5 REPEAT  6 WHILE
CREATE (SB-THEN)  64 CELLS ALLOT   \ true: a THEN closes this branch
VARIABLE (SB-N)
: (SB)   ( table i -- a )  CELLS + ;
: (SB@)  ( table i -- x )  CELLS + @ ;
: (SB+)  ( from to type -- )
  (SB-N) @ 64 < IF (SB-N) @ >R
    DUP 3 < (SB-THEN) R@ (SB) !  (SB-KIND) R@ (SB) !  (SB-TO) R@ (SB) !  (SB-FROM) R@ (SB) !
    R> 1+ (SB-N) !  ELSE DROP 2DROP THEN ;
\ the next cell, skipping what comes along (number, text, destination)
: (SEE-NEXT)  ( ip -- ip' )
  DUP @ >R CELL+
  R@ ['] (LIT) = IF CELL+ THEN
  R@ ['] (S") = IF DUP @ + CELL+ ALIGNED THEN
  R@ ['] (C") = IF DUP C@ + 1+ ALIGNED THEN
  R@ ['] (BRANCH) = R@ ['] (0BRANCH) = OR R@ ['] (DO) = OR R@ ['] (?DO) = OR
  R@ ['] (LOOP) = OR R> ['] (+LOOP) = OR IF CELL+ THEN ;
\ Also finds the real end: the EXIT that no branch jumps over. After it
\ there may be nameless code (:NONAME), which is not part of this word.
VARIABLE (SB-TARGET)     \ the furthest destination seen so far
: (SB-TARGET!)  ( target -- )  (SB-TARGET) @ MAX (SB-TARGET) ! ;
: (SEE-NOTE)  ( end start -- end' )  0 (SB-N) !  0 (SB-TARGET) !
  BEGIN 2DUP > WHILE
    DUP @ ['] EXIT = OVER (SB-TARGET) @ < 0= AND IF NIP CELL+ EXIT THEN
    DUP @ ['] (DO) = OVER @ ['] (?DO) = OR IF DUP CELL+ @ (SB-TARGET!) THEN
    DUP @ ['] (BRANCH) = OVER @ ['] (0BRANCH) = OR IF
      DUP DUP CELL+ @  DUP (SB-TARGET!)  OVER @ ['] (0BRANCH) = IF 1 ELSE 2 THEN
      >R 2DUP U< 0= IF R> 2 + ELSE R> THEN (SB+)
    THEN (SEE-NEXT)
  REPEAT DROP ;
\ IF that lands right after an ELSE: the ELSE closes it. IF that lands right
\ after a backward branch: it is a WHILE, and the branch is the REPEAT.
: (SEE-LINK)  ( -- )
  (SB-N) @ 0 ?DO (SB-KIND) I (SB@) 1 = IF
    (SB-N) @ 0 ?DO (SB-FROM) I (SB@) 2 CELLS + (SB-TO) J (SB@) = IF
      (SB-KIND) I (SB@) 2 = (SB-FROM) I (SB@) (SB-FROM) J (SB@) > AND IF FALSE (SB-THEN) J (SB) ! THEN
      (SB-KIND) I (SB@) 4 = (SB-TO) I (SB@) (SB-FROM) J (SB@) > 0= AND IF
        5 (SB-KIND) I (SB) !  6 (SB-KIND) J (SB) !  FALSE (SB-THEN) J (SB) ! THEN
    THEN LOOP
  THEN LOOP ;
\ BEGIN ... WHILE ... WHILE ... REPEAT ... THEN: the IF inside the loop that
\ lands after the REPEAT is also a WHILE (closed by a THEN)
: (SEE-WHILE2)  ( -- )
  (SB-N) @ 0 ?DO (SB-KIND) I (SB@) 5 = IF
    (SB-N) @ 0 ?DO (SB-KIND) I (SB@) 1 =
      (SB-FROM) I (SB@) (SB-TO) J (SB@) < 0= AND  (SB-FROM) I (SB@) (SB-FROM) J (SB@) < AND
      (SB-TO) I (SB@) (SB-FROM) J (SB@) > AND IF 6 (SB-KIND) I (SB) ! THEN
    LOOP
  THEN LOOP ;
: (SEE-MARKS)  ( ip -- ip )   \ the THENs and BEGINs that land here
  (SB-N) @ 0 ?DO (SB-THEN) I (SB@) IF (SB-TO) I (SB@) OVER = IF ." THEN " THEN THEN LOOP
  (SB-N) @ 0 ?DO (SB-KIND) I (SB@) DUP 2 > SWAP 6 < AND IF
    (SB-TO) I (SB@) OVER = IF ." BEGIN " THEN THEN LOOP ;
: (SEE-KIND)  ( ip -- type | 0 )
  0 SWAP (SB-N) @ 0 ?DO (SB-FROM) I (SB@) OVER = IF NIP (SB-KIND) I (SB@) SWAP THEN LOOP DROP ;
: (.KIND)  ( type -- )
  CASE 1 OF ." IF " ENDOF 2 OF ." ELSE " ENDOF 3 OF ." UNTIL " ENDOF
    4 OF ." AGAIN " ENDOF 5 OF ." REPEAT " ENDOF 6 OF ." WHILE " ENDOF ENDCASE ;
: (SEE-TEXT)  ( ip -- )  CELL+ DUP CELL+ SWAP @ TYPE 34 EMIT SPACE ;
: (SEE-ONE)  ( ip -- ip' )
  (SEE-MARKS)
  DUP (SEE-KIND) ?DUP IF (.KIND) (SEE-NEXT) EXIT THEN
  DUP @ >R
  R@ ['] (LIT) = IF DUP CELL+ @ . R> DROP (SEE-NEXT) EXIT THEN
  R@ ['] (S") = IF R> DROP DUP (SEE-NEXT) DUP @ ['] TYPE =     \ S" ... TYPE is ."
    IF CELL+ SWAP 46 ELSE SWAP 83 THEN EMIT 34 EMIT SPACE (SEE-TEXT) EXIT THEN
  R@ ['] (C") = IF 67 EMIT 34 EMIT SPACE DUP CELL+ COUNT TYPE 34 EMIT SPACE R> DROP (SEE-NEXT) EXIT THEN
  R@ ['] (DO) = IF ." DO " ELSE R@ ['] (?DO) = IF ." ?DO " ELSE
  R@ ['] (LOOP) = IF ." LOOP " ELSE R@ ['] (+LOOP) = IF ." +LOOP " ELSE
  R@ ['] (LEAVE) = IF ." LEAVE " ELSE R@ ['] (DOES>) = IF ." DOES> " ELSE
  R@ (.NAME) THEN THEN THEN THEN THEN THEN
  R> DROP (SEE-NEXT) ;
: SEE  ( "name" -- )   \ native (code field >= 65536): says so and shows the body, which stays in RAM
  ' DUP @ DUP 65535 > IF DROP [MSG see_native] (.MSG) 0 THEN
  ?DUP IF NIP 3 < IF [MSG see_created_with_create] (.MSG) ELSE [MSG see_core_primitive] (.MSG) THEN
    CR EXIT THEN
  DUP (NAME) (WORD-END) SWAP
  2DUP CELL+ (SEE-NOTE) ROT DROP SWAP (SEE-LINK) (SEE-WHILE2)
  58 EMIT SPACE DUP (.NAME) CELL+
  BEGIN 2DUP > WHILE
    2DUP CELL+ = OVER @ ['] EXIT = AND IF (SEE-MARKS) 59 EMIT DROP DUP ELSE (SEE-ONE) THEN
  REPEAT 2DROP CR ;

\ ---- blocks: the board's parameters (its .INI) ----
\ Block = 1 KB (16 lines of 64 characters) in a file; the default is
\ blocks.fb in the current folder (USE changes it). Block n sits at position n*1024.
\ Block 0 is the system block: boot runs it last, it is read and
\ edited like the others, but it is not loaded with LOAD (ANS standard), and it is
\ only written to the file after being tested (see (BLK0-SAVE)).
\ A single buffer, taken from the top of memory at the first BLOCK (if you do not use
\ blocks you do not spend the RAM). Outside the dictionary on purpose: FORGET, MARKER
\ and RELOAD do not erase it. It writes only on FLUSH/SAVE-BUFFERS, or when another
\ block takes the buffer and this one was marked with UPDATE.
CREATE (BLK-FILE)  256 ALLOT     \ file name (length in the 1st byte)
: (BLK-FILE!)  ( a n -- )  255 MIN DUP (BLK-FILE) C! (BLK-FILE) 1+ SWAP MOVE ;
S" blocks.fb" (BLK-FILE!)
VARIABLE (BLK-BUF)     \ buffer address (0 = not reserved yet)
VARIABLE (BLK-NUM)     \ block held in the buffer (-1 = none)
-1 (BLK-NUM) !
VARIABLE (BLK-DIRTY)    \ UPDATE marked it: write before replacing
VARIABLE (BLK-ID)      \ file open now
VARIABLE (BLK-LEVEL)   \ LOAD inside LOAD
VARIABLE BLK           \ block being loaded by LOAD (0 = none)
VARIABLE SCR           \ last block shown by LIST
\ 1 KB buffer + 8 lines of 64 (one per LOAD level) + 1 KB where the
\ text of block 0 runs (in the test before writing and at boot)
: (BLK-RESERVE)  ( -- )  (BLK-BUF) @ 0= IF 1024 8 64 * + 1024 + (RESERVE) (BLK-BUF) ! THEN ;
: (BLK0-COPY)  ( -- a )  (BLK-BUF) @ 1024 + 8 64 * + ;
: (BLK-N?)  ( n -- n )  DUP 0< IF -35 THROW THEN ;
: (BLK-OPEN)  ( -- )
  (BLK-FILE) COUNT R/W BIN OPEN-FILE IF DROP (BLK-FILE) COUNT R/W BIN CREATE-FILE THROW THEN
  (BLK-ID) ! ;
: (BLK-CLOSE)  ( -- )  (BLK-ID) @ CLOSE-FILE THROW ;
: (BLK-SEEK)  ( position -- )  0 (BLK-ID) @ REPOSITION-FILE THROW ;
\ the file grows with spaces until it has "end" bytes (the buffer already holds spaces)
: (BLK-GROW)  ( end -- )
  (BLK-ID) @ FILE-SIZE THROW DROP
  BEGIN 2DUP > WHILE
    DUP (BLK-SEEK)
    2DUP - 1024 MIN >R (BLK-BUF) @ R@ (BLK-ID) @ WRITE-FILE THROW R> +
  REPEAT 2DROP ;
: (BLK-READ)  ( n -- )
  (BLK-OPEN)  (BLK-BUF) @ 1024 32 FILL
  DUP 1+ 1024 * (BLK-GROW)
  DUP 1024 * (BLK-SEEK)
  (BLK-BUF) @ 1024 (BLK-ID) @ READ-FILE THROW DROP
  (BLK-NUM) !  0 (BLK-DIRTY) !  (BLK-CLOSE) ;
: (BLK-WRITE)  ( a n -- )  \ writes 1 KB, from a, to block n of the file
  (BLK-OPEN) 1024 * (BLK-SEEK) 1024 (BLK-ID) @ WRITE-FILE THROW (BLK-CLOSE) ;
: (BLK-SAVE-N)  ( -- )  (BLK-BUF) @ (BLK-NUM) @ (BLK-WRITE)  0 (BLK-DIRTY) ! ;
\ block 0 runs line by line from a copy (a LOAD inside it
\ may replace the buffer). BLK stays 0: it is not loaded by LOAD.
VARIABLE (BLK0-TESTING)
VARIABLE (BLK0-LINE)
VARIABLE (BLK0-ADDR)    \ where the text is (off the stack: the text may leave values on it)
: (BLK0-RUN)  ( a -- )  (BLK0-ADDR) !
  16 0 DO I 1+ (BLK0-LINE) ! (BLK0-ADDR) @ I 64 * + 64 EVALUATE LOOP ;
: (BLK0-ERROR)  ( code -- )  [MSG block_0_line] (.MSG) (BLK0-LINE) @ (.) ." : " (REPORT) ;
: (BLK0-BLANK?)  ( a -- flag )
  TRUE SWAP 1024 0 DO DUP I + C@ 32 > IF NIP FALSE SWAP LEAVE THEN LOOP DROP ;
\ Writes block 0 only after testing the new text in RAM (applying the
\ values). With an error, or blank (that would erase the system settings),
\ it refuses: the file keeps the old one, and the buffer the edited text, still
\ marked, to be fixed (EMPTY-BUFFERS gives up the edit).
: (BLK0-SAVE)  ( -- )
  (BLK0-TESTING) @ IF 0 (BLK-DIRTY) ! EXIT THEN     \ testing: the text is in the copy
  (BLK-BUF) @ (BLK0-BLANK?) IF -264 THROW THEN
  (BLK-BUF) @ (BLK0-COPY) 1024 MOVE
  TRUE (BLK0-TESTING) !  (BLK0-COPY) ['] (BLK0-RUN) CATCH  FALSE (BLK0-TESTING) !
  ?DUP IF NIP (BLK0-ERROR)
    (BLK-DIRTY) @ (BLK-NUM) @ 0> AND IF (BLK-SAVE-N) THEN
    (BLK0-COPY) (BLK-BUF) @ 1024 MOVE  0 (BLK-NUM) !  -1 (BLK-DIRTY) !  -263 THROW
  THEN
  (BLK0-COPY) 0 (BLK-WRITE)  (BLK-NUM) @ 0= IF 0 (BLK-DIRTY) ! THEN ;
: (BLK-SAVE)  ( -- )
  (BLK-DIRTY) @ (BLK-NUM) @ 0< 0= AND IF
    (BLK-NUM) @ IF (BLK-SAVE-N) ELSE (BLK0-SAVE) THEN
  THEN ;
: BLOCK  ( n -- a )  \ brings block n into RAM and returns where it is
  (BLK-N?) (BLK-RESERVE)
  DUP (BLK-NUM) @ = IF DROP (BLK-BUF) @ EXIT THEN
  (BLK-SAVE) (BLK-READ) (BLK-BUF) @ ;
: BUFFER  ( n -- a )  \ like BLOCK, but does not read the file (comes filled with spaces)
  (BLK-N?) (BLK-RESERVE)
  DUP (BLK-NUM) @ = IF DROP (BLK-BUF) @ EXIT THEN
  (BLK-SAVE) (BLK-OPEN) (BLK-BUF) @ 1024 32 FILL DUP 1+ 1024 * (BLK-GROW) (BLK-CLOSE)
  (BLK-NUM) !  0 (BLK-DIRTY) !  (BLK-BUF) @ ;
: UPDATE         ( -- )  (BLK-NUM) @ 0< 0= IF -1 (BLK-DIRTY) ! THEN ;
: SAVE-BUFFERS   ( -- )  (BLK-SAVE) ;
: EMPTY-BUFFERS  ( -- )  -1 (BLK-NUM) !  0 (BLK-DIRTY) ! ;
: FLUSH          ( -- )  SAVE-BUFFERS EMPTY-BUFFERS ;
: USE  ( "file" -- )  FLUSH PARSE-NAME (BLK-FILE!) ;
\ LOAD interprets the block as Forth text, line by line (each one has 64
\ characters: \ runs to the end of it). Each line is copied first, because
\ a LOAD inside the block may replace the buffer.
VARIABLE (BLK-LINE)
: (LOAD-LINES)  ( -- )
  16 0 DO
    I 1+ (BLK-LINE) !
    BLK @ BLOCK I 64 * +
    (BLK-BUF) @ 1024 + (BLK-LEVEL) @ 1- 64 * + DUP >R 64 MOVE
    R> 64 EVALUATE
  LOOP ;
\ 0 LOAD is refused (ANS standard): block 0 runs only at boot
: LOAD  ( n -- )
  DUP 1 < IF -35 THROW THEN  (BLK-LEVEL) @ 8 < 0= IF -262 THROW THEN
  BLK @ >R  BLK !  1 (BLK-LEVEL) +!
  ['] (LOAD-LINES) CATCH
  DUP IF DUP -259 <> OVER -56 <> AND IF [MSG block] (.MSG) BLK @ (.) [MSG line] (.MSG) (BLK-LINE) @ (.) ." : " THEN THEN
  -1 (BLK-LEVEL) +!  R> BLK !  THROW ;
: THRU  ( first last -- )  1+ SWAP ?DO I LOAD LOOP ;
: -TRAILING  ( a n -- a n' )  BEGIN DUP 0> WHILE 2DUP + 1- C@ 32 = WHILE 1- REPEAT THEN ;
: LIST  ( n -- )  DUP SCR !  [MSG block] (.MSG) DUP (.)  BLOCK
  16 0 DO CR I 1+ DUP 10 < IF SPACE THEN (.) SPACE DUP I 64 * + 64 -TRAILING TYPE LOOP DROP CR ;

\ ---- chained modules (22 Nov 2026) ----
\ RUN name: loads the stored module, runs its MAIN and gives the memory back (a call:
\ the caller continues). CHAIN name: inside a RUN, the current module leaves memory and
\ the next one takes its place (a swap, like the stages of a game). They work at the prompt and
\ inside a definition: : CLEARED  ( score -- score )  CHAIN STAGE2 ;
\ The data stack passes from one module to the next.
: RUN    ( "name" -- )  PARSE-NAME STATE @ IF POSTPONE SLITERAL POSTPONE (RUN) ELSE (RUN) THEN ; IMMEDIATE
: CHAIN  ( "name" -- )  PARSE-NAME STATE @ IF POSTPONE SLITERAL POSTPONE (CHAIN) ELSE (CHAIN) THEN ; IMMEDIATE

\ ---- compact commands (the AI on the same channel; the receiver is in the core) ----
\ COMPACT-MAX: largest packet content, in bytes (1 to 255). A block 0
\ parameter: 128 TO COMPACT-MAX. A larger packet is dropped with no reply.
64 VALUE COMPACT-MAX

\ (BOOT): boot calls it last; it runs block 0 of the block file,
\ if it exists. It creates no file. An error is shown and the prompt appears.
: (BOOT)  ( -- )
  (BLK-FILE) COUNT R/O BIN OPEN-FILE IF DROP EXIT THEN
  DUP FILE-SIZE THROW DROP SWAP CLOSE-FILE THROW  1024 < IF EXIT THEN
  0 BLOCK (BLK0-COPY) 1024 MOVE
  (BLK0-COPY) ['] (BLK0-RUN) CATCH ?DUP IF NIP (BLK0-ERROR) -259 THROW THEN ;

\ ---- 13.BE (9 Dec 2026): what the board does while it waits (prompt, MS, PAUSE). 0 = nothing. ----
\ Holds an xt; the PEERS module puts here the service for its neighbours. Last word of the base:
\ it does not change the AIA-BYTE code of any earlier word.
VARIABLE IDLE-HOOK  0 IDLE-HOOK !
