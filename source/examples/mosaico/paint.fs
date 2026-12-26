\ PAINT: screen and touch test on the ESP-Mosaico (10 Dec 2026).
\ The finger paints; the bottom row picks the color; the top shows the code of the key
\ that the touch produces (a = 97, d = 100, w = 119, s = 115, space = 32).
NEEDS SCREEN
VARIABLE PEN  14 PEN !
: PALETTE  ( -- )  16 0 DO  I 20 *  220 20 20 I SCREEN-RECT  LOOP ;
: KEY-SHOW  ( c -- )
  0 0 320 14 1 SCREEN-RECT  4 2 S" KEY" 15 SCREEN-TEXT
  >R 50 2 R> 0 <# #S #> 14 SCREEN-TEXT ;
: PAINT  ( -- )
  0 SCREEN-CLEAR  PALETTE
  60 100 S" DRAW WITH YOUR FINGER" 15 SCREEN-TEXT  SCREEN-SHOW
  BEGIN
    SCREEN-KEY ?DUP IF KEY-SHOW THEN
    SCREEN-TOUCH IF
      DUP 220 < IF  2 - SWAP 2 - SWAP 5 5 PEN @ SCREEN-RECT
      ELSE  DROP 20 / PEN !  THEN
    THEN
    SCREEN-SHOW  20 MS
  AGAIN ;
PAINT
