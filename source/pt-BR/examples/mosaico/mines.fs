\ MINES: campo minado 6 x 6 com 6 bombas, na tela e no toque do ESP-Mosaico (22/12/2026).
\ E o programa de referencia da demonstracao da IA da placa (docs/DEMO-IA-NO-MOSAICO.md).
\ Toque abre a casa. Bomba = BOOM; todas as casas livres = YOU WIN; outro toque = jogo novo.
\ As bombas sao sorteadas no primeiro toque: a primeira casa aberta nunca explode.
NEEDS SCREEN
CREATE BOMBS 36 ALLOT                   \ 1 = bomba
CREATE OPENED 36 ALLOT                  \ 1 = aberta
VARIABLE SEED   VARIABLE SAFE-LEFT      \ casas livres que faltam abrir
VARIABLE PHASE                          \ 0 espera o primeiro toque, 1 jogando, 2 acabou
VARIABLE HELD                           \ o dedo ja estava na tela
: RND  ( n -- 0..n-1 )
  SEED @ 1103515245 * 12345 + DUP SEED !  16 RSHIFT 32767 AND SWAP MOD ;
: CELL-XY  ( i -- x y )  6 /MOD 36 * 12 + SWAP 36 * 52 + SWAP ;
: CELL-PAINT  ( i color -- )  >R CELL-XY 1+ SWAP 1+ SWAP 34 34 R> SCREEN-RECT ;
: BOMB@  ( col row -- 0|1 )             \ fora da grade vale 0
  2DUP 0 6 WITHIN SWAP 0 6 WITHIN AND 0= IF 2DROP 0 EXIT THEN  6 * + BOMBS + C@ ;
: AROUND  ( i -- n )                    \ bombas nas 8 casas em volta (e nela mesma)
  6 /MOD 0  2 -1 DO  2 -1 DO  2 PICK I +  2 PICK J +  BOMB@ +  LOOP LOOP  NIP NIP ;
: BOMBS-PLACE  ( i -- )                 \ 6 bombas, nenhuma na casa i
  6 BEGIN DUP WHILE
    36 RND  DUP 3 PICK =  OVER BOMBS + C@ OR
    IF DROP ELSE BOMBS + 1 SWAP C! 1- THEN
  REPEAT 2DROP ;
: LEFT-SHOW  ( -- )
  0 24 50 12 0 SCREEN-RECT  4 24 SAFE-LEFT @ 0 <# #S #> 14 SCREEN-TEXT ;
: MESSAGE  ( addr n color -- )  >R 272 12 2SWAP R> SCREEN-TEXT  2 PHASE ! ;
: BOMBS-SHOW  ( -- )
  36 0 DO I BOMBS + C@ IF
    I 4 CELL-PAINT  I CELL-XY 13 + SWAP 15 + SWAP S" *" 15 SCREEN-TEXT
  THEN LOOP ;
: NUMBER-SHOW  ( i -- )
  DUP 15 CELL-PAINT  DUP AROUND ?DUP IF
    SWAP CELL-XY 13 + SWAP 15 + SWAP  ROT 0 <# #S #> 1 SCREEN-TEXT
  ELSE DROP THEN ;
: CELL-OPEN  ( i -- )
  DUP OPENED + C@ IF DROP EXIT THEN
  DUP BOMBS + C@ IF DROP BOMBS-SHOW S" BOOM" 12 MESSAGE EXIT THEN
  1 OVER OPENED + C!  NUMBER-SHOW  -1 SAFE-LEFT +!  LEFT-SHOW
  SAFE-LEFT @ 0= IF S" YOU WIN" 10 MESSAGE THEN ;
: NEW-GAME  ( -- )
  BOMBS 36 ERASE  OPENED 36 ERASE  30 SAFE-LEFT !  0 PHASE !
  0 SCREEN-CLEAR  52 12 216 216 8 SCREEN-RECT
  36 0 DO I 9 CELL-PAINT LOOP
  4 12 S" LEFT" 15 SCREEN-TEXT  LEFT-SHOW ;
: CELL-AT  ( x y -- i true | false )
  12 - SWAP 52 - 2DUP 0 216 WITHIN SWAP 0 216 WITHIN AND 0= IF 2DROP FALSE EXIT THEN
  36 / SWAP 36 / 6 * + TRUE ;
: TAP  ( -- x y true | false )          \ so um toque novo conta
  SCREEN-TOUCH IF HELD @ IF 2DROP FALSE ELSE TRUE HELD ! TRUE THEN
  ELSE 0 HELD ! FALSE THEN ;
: TAPPED  ( x y -- )
  PHASE @ 2 = IF 2DROP NEW-GAME EXIT THEN
  CELL-AT 0= IF EXIT THEN
  PHASE @ 0= IF MS-TICKS SEED !  DUP BOMBS-PLACE  1 PHASE ! THEN
  CELL-OPEN ;
: MAIN  ( -- )
  TRUE HELD !  NEW-GAME SCREEN-SHOW
  BEGIN  TAP IF TAPPED SCREEN-SHOW THEN  30 MS  AGAIN ;
MAIN
