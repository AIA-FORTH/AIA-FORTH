\ BALL: a little ball that bounces on the virtual screen (needs the SCREEN module installed).
MODULE BALL
VARIABLE BX  VARIABLE BY  VARIABLE DX  VARIABLE DY
: BALL-PAINT  ( color -- )  >R BX @ BY @ 8 8 R> SCREEN-RECT ;
: BALL-MOVE  ( -- )
  BX @ DX @ + DUP 0 < OVER 312 > OR IF DX @ NEGATE DX ! THEN DROP
  BY @ DY @ + DUP 0 < OVER 232 > OR IF DY @ NEGATE DY ! THEN DROP
  BX @ DX @ + BX !  BY @ DY @ + BY ! ;
: MAIN  ( -- )
  20 BX ! 30 BY ! 4 DX ! 3 DY !
  0 SCREEN-CLEAR  10 10 S" AIA-FORTH: ball (q quits)" 15 SCREEN-TEXT
  300 0 DO
    0 BALL-PAINT  BALL-MOVE  14 BALL-PAINT  SCREEN-SHOW  20 MS
    SCREEN-KEY [CHAR] q = IF LEAVE THEN
  LOOP ;
END-MODULE
