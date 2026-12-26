\ The virtual-screen BREAKOUT, unchanged, on the ESP-Mosaico (10 Dec 2026).
\ Touch: the left third moves left, the right third moves right, the center starts.
\ BREAKOUT: the beginnings of a bat-and-ball brick game, on the virtual screen.
\ Needs the SCREEN module installed. Keys in the screen window: a and d move, q quits.
NEEDS SCREEN
VARIABLE BX  VARIABLE BY  VARIABLE DX  VARIABLE DY
VARIABLE PX  VARIABLE SCORE  VARIABLE LIVES
CREATE BRICKS 40 ALLOT                 \ 4 rows x 10 columns: 1 = intact
: BRICK  ( i -- a )  BRICKS + ;
: BRICK-XY  ( i -- x y )  DUP 10 MOD 32 * 1+  SWAP 10 / 12 * 30 + ;
: BRICK-PAINT  ( i color -- )  >R BRICK-XY 30 10 R> SCREEN-RECT ;
: BRICKS-NEW  ( -- )  40 0 DO 1 I BRICK C!  I DUP 10 / 9 + BRICK-PAINT LOOP ;
: PADDLE  ( color -- )  >R PX @ 220 40 6 R> SCREEN-RECT ;
: BALL  ( color -- )  >R BX @ BY @ 6 6 R> SCREEN-RECT ;
: SCOREBOARD  ( -- )
  0 0 320 12 0 SCREEN-RECT
  4 2 S" SCORE" 15 SCREEN-TEXT  60 2 SCORE @ 0 <# #S #> 14 SCREEN-TEXT
  200 2 S" LIVES" 15 SCREEN-TEXT  250 2 LIVES @ 0 <# #S #> 14 SCREEN-TEXT ;
\ did the ball hit a brick? (looks from the center of the ball)
: HIT?  ( -- )
  BY @ 3 + 30 - DUP 0< OVER 47 > OR IF DROP EXIT THEN
  12 /  BX @ 3 + 32 / DUP 9 > IF 2DROP EXIT THEN
  SWAP 10 * +  DUP BRICK C@ 0= IF DROP EXIT THEN
  0 OVER BRICK C!  0 BRICK-PAINT  1200 25 SCREEN-BEEP
  DY @ NEGATE DY !  10 SCORE +!  SCOREBOARD ;
: PADDLE?  ( -- )
  BY @ 214 > BY @ 222 < AND DY @ 0> AND IF
    BX @ 3 + PX @ - DUP 0< 0= SWAP 40 < AND IF
      600 25 SCREEN-BEEP
      DY @ NEGATE DY !  BX @ PX @ 20 + - 5 / DX !  DX @ 0= IF 1 DX ! THEN
    THEN
  THEN ;
: ADVANCE  ( -- )
  BX @ DX @ + DUP 0 < OVER 314 > OR IF DX @ NEGATE DX ! THEN DROP
  BY @ DY @ + 14 < IF DY @ NEGATE DY ! THEN
  BX @ DX @ + BX !  BY @ DY @ + BY ! ;
: NEW-BALL  ( -- )  160 BX ! 150 BY ! 3 DX ! -4 DY ! ;
\ every key that arrived since the last frame (no queue: the paddle answers at once)
: KEYS  ( -- quit? )
  0 0                                   ( quit? step )
  BEGIN SCREEN-KEY ?DUP WHILE
    DUP [CHAR] a = IF ROT ROT 24 - ROT THEN
    DUP [CHAR] d = IF ROT ROT 24 + ROT THEN
    DUP [CHAR] q = IF ROT DROP TRUE ROT ROT THEN
    DROP
  REPEAT
  ?DUP IF 0 PADDLE PX @ + 0 MAX 280 MIN PX ! 7 PADDLE THEN ;
\ waits for SPACE (start) or q (quit); returns true to play
: WAIT-START  ( -- play? )
  BEGIN SCREEN-KEY
    DUP BL = IF DROP TRUE EXIT THEN
    [CHAR] q = IF FALSE EXIT THEN
    20 MS
  AGAIN ;
: PLAY  ( -- )
  0 SCREEN-CLEAR  0 SCORE ! 3 LIVES !  140 PX !
  BRICKS-NEW  SCOREBOARD  7 PADDLE  NEW-BALL
  BEGIN
    0 BALL  ADVANCE  HIT?  PADDLE?
    BY @ 236 > IF 150 300 SCREEN-BEEP -1 LIVES +! SCOREBOARD NEW-BALL THEN
    14 BALL  SCREEN-SHOW  25 MS
    KEYS  LIVES @ 0= OR  SCORE @ 400 = OR
  UNTIL ;
: MAIN  ( -- )
  0 SCREEN-CLEAR
  110 100 S" BREAKOUT" 14 SCREEN-TEXT
  60 130 S" SPACE starts   arrows move   q quits" 15 SCREEN-TEXT  SCREEN-SHOW
  BEGIN WAIT-START WHILE
    PLAY
    100 110 S" GAME OVER" 15 SCREEN-TEXT
    50 130 S" SPACE plays again   q quits" 15 SCREEN-TEXT  SCREEN-SHOW
  REPEAT ;
MAIN
