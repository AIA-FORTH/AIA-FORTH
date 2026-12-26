\ PINTAR: teste da tela e do toque no ESP-Mosaico (10/12/2026).
\ O dedo pinta; a fileira de baixo escolhe a cor; em cima aparece o codigo da tecla
\ que o toque gera (a = 97, d = 100, w = 119, s = 115, espaco = 32).
NEEDS SCREEN
VARIABLE COR-P  14 COR-P !
: CORES  ( -- )  16 0 DO  I 20 *  220 20 20 I SCREEN-RECT  LOOP ;
: TECLA-MOSTRA  ( c -- )
  0 0 320 14 1 SCREEN-RECT  4 2 S" TECLA" 15 SCREEN-TEXT
  >R 50 2 R> 0 <# #S #> 14 SCREEN-TEXT ;
: PINTAR  ( -- )
  0 SCREEN-CLEAR  CORES
  60 100 S" PASSE O DEDO NA TELA" 15 SCREEN-TEXT  SCREEN-SHOW
  BEGIN
    SCREEN-KEY ?DUP IF TECLA-MOSTRA THEN
    SCREEN-TOUCH IF
      DUP 220 < IF  2 - SWAP 2 - SWAP 5 5 COR-P @ SCREEN-RECT
      ELSE  DROP 20 / COR-P !  THEN
    THEN
    SCREEN-SHOW  20 MS
  AGAIN ;
PINTAR
