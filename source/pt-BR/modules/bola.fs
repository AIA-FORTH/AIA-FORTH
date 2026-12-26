\ BOLA: uma bolinha que quica na tela virtual (precisa do modulo SCREEN instalado).
MODULE BOLA
VARIABLE BX  VARIABLE BY  VARIABLE DX  VARIABLE DY
: BOLA-PINTA  ( cor -- )  >R BX @ BY @ 8 8 R> SCREEN-RECT ;
: BOLA-ANDA  ( -- )
  BX @ DX @ + DUP 0 < OVER 312 > OR IF DX @ NEGATE DX ! THEN DROP
  BY @ DY @ + DUP 0 < OVER 232 > OR IF DY @ NEGATE DY ! THEN DROP
  BX @ DX @ + BX !  BY @ DY @ + BY ! ;
: MAIN  ( -- )
  20 BX ! 30 BY ! 4 DX ! 3 DY !
  0 SCREEN-CLEAR  10 10 S" AIA-FORTH: bola (q sai)" 15 SCREEN-TEXT
  300 0 DO
    0 BOLA-PINTA  BOLA-ANDA  14 BOLA-PINTA  SCREEN-SHOW  20 MS
    SCREEN-KEY [CHAR] q = IF LEAVE THEN
  LOOP ;
END-MODULE
