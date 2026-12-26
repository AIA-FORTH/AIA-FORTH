\ SCREEN: a 320 x 240 virtual screen (11 Nov 2026). The board sends drawing orders
\ over the serial port and the AIA-FORTH editor draws them in a window (View > Screen). Colors 0 to 15.
\ Keys from the screen window arrive over the serial port: a (left), d (right), space, q.
\ Pure Forth: nothing in the firmware. Install once: INSTALL SCREEN.
\ 23 Nov 2026: the orders go in short binary, AIA-BYTE style (a rectangle:
\ 7 bytes instead of ~34, and without turning 5 numbers into text). A byte from 1 to 5 names the
\ order; the data goes in bytes with bit 7 set (7 bits each): a lost byte does not
\ misalign the rest. Before, they were text marks (ESC ] 777 ; aia:tela;... BEL); the
\ editor understands both.
MODULE SCREEN
\ n -- n/128 : sends the low 7 bits, with bit 7 set
: (B7)   ( n -- n' )  DUP 127 AND 128 OR EMIT 7 RSHIFT ;
\ x y color -- : position and color in 3 bytes (x | y<<9 | color<<17)
: (XYC)  ( x y color -- )
  15 AND 17 LSHIFT >R  0 MAX 255 AND 9 LSHIFT SWAP 0 MAX 511 AND OR R> OR  (B7) (B7) (B7) DROP ;
VARIABLE (SX)  VARIABLE (SY)  VARIABLE (SW)  VARIABLE (SH)
\ color -- : paints the whole screen
: SCREEN-CLEAR  ( color -- )  2 EMIT 15 AND 128 OR EMIT ;
\ x y w h color -- : filled rectangle; what falls outside the screen is clipped
: SCREEN-RECT  ( x y w h color -- )
  >R  (SH) ! (SW) ! (SY) ! (SX) !
  (SX) @ 0< IF (SX) @ (SW) +! 0 (SX) ! THEN
  (SY) @ 0< IF (SY) @ (SH) +! 0 (SY) ! THEN
  (SW) @ 320 (SX) @ - MIN (SW) !
  (SH) @ 240 (SY) @ - MIN (SH) !
  (SW) @ 0> (SH) @ 0> AND 0= IF R> DROP EXIT THEN
  1 EMIT  (SX) @ (SY) @ R> (XYC)  (SW) @ (SH) @ 9 LSHIFT OR (B7) (B7) (B7) DROP ;
\ x y a n color -- : text (up to 127 letters)
: SCREEN-TEXT  ( x y a n color -- )
  >R 2SWAP R> 4 EMIT (XYC)
  127 MIN DUP 128 OR EMIT  0 ?DO DUP I + C@ 128 OR EMIT LOOP DROP ;
\ -- : shows what was drawn
: SCREEN-SHOW  ( -- )  3 EMIT ;
\ frequency ms -- : a beep on the PC speaker (the editor plays it, without stopping the game)
: SCREEN-BEEP  ( hz ms -- )  5 EMIT SWAP (B7) (B7) (B7) DROP (B7) (B7) DROP ;
\ -- key|0 : the key from the screen window, if any (does not wait)
: SCREEN-KEY  ( -- c )  KEY? IF KEY ELSE 0 THEN ;
END-MODULE
