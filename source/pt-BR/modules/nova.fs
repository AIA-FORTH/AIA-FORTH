\ NOVA - an AIA-FORTH demo game.  Module 1 of 5: the title screen.
\
\ The game is a chain of modules.  Only one of them is in memory at a time:
\   NOVA -> NOVA-BELT -> NOVA-LAND -> NOVA-CORE -> NOVA-END -> NOVA ...
\ Each one ends with CHAIN, which unloads it and loads the next.  The game
\ state travels on the data stack:  ( hi score lives demo )
\
\ Needs the SCREEN module (virtual screen: 320 x 240, 16 colors).
\ Start with:  RUN NOVA
\ Keys: SPACE start   P demo (the game plays itself)   Q quit
\ Every image is computed by the board, rectangle by rectangle.
MODULE NOVA
VARIABLE SEED  VARIABLE HI  VARIABLE IDLE  VARIABLE TICK  VARIABLE T0

: RND ( n -- 0..n-1 )  SEED @ 1103515245 * 12345 + DUP SEED !  16 RSHIFT 32767 AND SWAP MOD ;
: ISQRT ( n -- root )  DUP 2 < IF EXIT THEN  >R R@ 2/
  BEGIN DUP R@ OVER / + 2/ 2DUP > WHILE NIP REPEAT DROP R> DROP ;
: RECT ( x y w h c -- )  SCREEN-RECT ;
: KEY-LOWER ( -- c|0 )  SCREEN-KEY DUP [CHAR] A [CHAR] Z 1+ WITHIN IF 32 OR THEN ;
: .6 ( n -- a u )  0 <# # # # # # # #> ;

\ ---- the planet: a gas giant with two rings, shaded row by row ----
236 CONSTANT PX  124 CONSTANT PY  56 CONSTANT PR
VARIABLE DY  VARIABLE HW  VARIABLE XT
VARIABLE RA  VARIABLE RB  VARIABLE IA  VARIABLE IB  VARIABLE RC
CREATE BANDS  14 C, 6 C, 14 C, 12 C, 14 C, 14 C, 6 C, 4 C, 6 C, 14 C, 6 C, 4 C,
CREATE DARKER  0 C, 0 C, 0 C, 0 C, 0 C, 0 C, 4 C, 8 C, 0 C, 1 C, 2 C, 3 C, 4 C, 5 C, 6 C, 7 C,
: DARK ( c -- c' )  DARKER + C@ ;
: BAND ( -- c )  DY @ PR + 12 * PR 2* 1+ /  BANDS + C@ ;
\ half width, at row dy, of an ellipse with half axes a and b (-1 outside it)
: HALF ( a b dy -- w )  DUP * OVER DUP * SWAP - DUP 0< IF DROP 2DROP -1 EXIT THEN  ISQRT ROT * SWAP / ;
\ one horizontal run, from x1 up to x2 (not included), on row PY+DY
: SPAN ( x1 x2 c -- )  >R OVER - DUP 0> IF PY DY @ + SWAP 1 R> RECT ELSE 2DROP R> DROP THEN ;
: LEFT ( -- x )  PX HW @ - ;
: RIGHT ( -- x )  PX HW @ + 1+ ;
: PLANET-ROW ( dy -- )
  DY !  PR PR DY @ HALF HW !  HW @ 0< IF EXIT THEN
  PX HW @ 3 * 10 / +  DY @ 3 / -  LEFT MAX  RIGHT MIN  XT !    \ the shadow starts here
  LEFT  XT @  BAND SPAN                                        \ day side
  XT @  XT @ HW @ 4 / +  RIGHT MIN  BAND DARK SPAN             \ dusk
  XT @ HW @ 4 / +  RIGHT MIN  DUP HW @ 5 / +  RIGHT MIN  BAND DARK DARK SPAN
  XT @ HW @ 4 / + HW @ 5 / +  RIGHT MIN  RIGHT  0 SPAN ;       \ night hides the ring behind
\ ring between the ellipses (RA,RB) outside and (IA,IB) inside, at row dy
: RING-ROW ( dy -- )
  DY !  RA @ RB @ DY @ HALF  DUP 0< IF DROP EXIT THEN
  IA @ IB @ DY @ HALF  DUP 0< IF DROP  DUP PX SWAP - SWAP PX + 1+ RC @ SPAN EXIT THEN
  OVER PX SWAP -  OVER PX SWAP -  RC @ SPAN
  PX + 1+  SWAP PX + 1+  RC @ SPAN ;
: RING ( a1 b1 a2 b2 c first last -- )  >R >R  RC ! IB ! IA ! RB ! RA !  R> R> 1+ SWAP ?DO I RING-ROW LOOP ;
: OUTER ( first last -- )  >R >R 110 26 94 22 7 R> R> RING ;
: INNER ( first last -- )  >R >R 90 21 74 17 6 R> R> RING ;
: PLANET ( -- )
  -26 -1 OUTER  -21 -1 INNER                     \ the far side of the rings
  PR 1+ PR NEGATE ?DO I PLANET-ROW LOOP
  0 26 OUTER  0 21 INNER ;                       \ the near side, in front of the planet

\ ---- the sky ----
CREATE STAR-COLORS  8 C, 7 C, 15 C, 11 C, 8 C, 7 C, 9 C, 8 C,
: ON-PLANET? ( x y -- flag )  PY - DUP * SWAP PX - DUP * +  PR 3 + DUP * < ;
: STARS ( n -- )
  0 ?DO  320 RND 240 RND  2DUP ON-PLANET? IF 2DROP ELSE 1 1 8 RND STAR-COLORS + C@ RECT THEN  LOOP ;
: BIG-STAR ( x y -- )  OVER 2 - OVER 5 1 9 RECT  2DUP 2 - 1 5 9 RECT  1 1 15 RECT ;
CREATE TWINKLE  32 CELLS ALLOT
: TW-X ( i -- a )  2* CELLS TWINKLE + ;
: TW-Y ( i -- a )  TW-X CELL+ ;
: TWINKLES ( -- )
  16 0 DO  I 8 < IF 300 RND 10 + 22 RND ELSE 90 RND 222 + 48 RND 188 + THEN  I TW-Y ! I TW-X !  LOOP ;
: TWINKLE-STEP ( -- )
  TICK @ 15 AND DUP TW-X @ SWAP TW-Y @ 1 1  TICK @ 16 AND IF 15 ELSE 8 THEN RECT ;

\ ---- the logo: a 5 x 7 font, drawn as runs, with depth and a color ramp ----
CREATE GLYPHS
  17 C, 25 C, 21 C, 19 C, 17 C, 17 C, 17 C,      \ N
  14 C, 17 C, 17 C, 17 C, 17 C, 17 C, 14 C,      \ O
  17 C, 17 C, 17 C, 17 C, 17 C, 10 C,  4 C,      \ V
  14 C, 17 C, 17 C, 31 C, 17 C, 17 C, 17 C,      \ A
CREATE RAMP  15 C, 15 C, 11 C, 11 C, 3 C, 9 C, 9 C,
VARIABLE GX  VARIABLE GY  VARIABLE GS  VARIABLE GCOL  VARIABLE RUN0
: ROW-COLOR ( r -- c )  GCOL @ ?DUP IF NIP ELSE RAMP + C@ THEN ;
: BIT? ( bits col -- flag )  DUP 5 < IF 4 SWAP - RSHIFT 1 AND ELSE 2DROP 0 THEN ;
: GLYPH-ROW ( bits r -- )
  -1 RUN0 !
  6 0 DO
    OVER I BIT? IF
      RUN0 @ 0< IF I RUN0 ! THEN
    ELSE RUN0 @ 0< 0= IF
      GX @ RUN0 @ GS @ * +  GY @ 2 PICK GS @ * +  I RUN0 @ - GS @ *  GS @  4 PICK ROW-COLOR RECT
      -1 RUN0 !
    THEN THEN
  LOOP 2DROP ;
: GLYPH ( g -- )  7 * GLYPHS +  7 0 DO DUP I + C@ I GLYPH-ROW LOOP DROP ;
: LOGO-LAYER ( dx dy color -- )
  GCOL !  26 + GY !  14 + GX !  4 0 DO I GLYPH  GS @ 6 * GX +! LOOP ;
: LOGO ( -- )  8 GS !  4 4 1 LOGO-LAYER  2 2 9 LOGO-LAYER  0 0 0 LOGO-LAYER ;

\ ---- the screen ----
: TEXT ( x y a u c -- )  SCREEN-TEXT ;
: BLINK ( -- )
  12 212 200 14 0 RECT
  14 214 S" SPACE START   P DEMO   Q QUIT"  TICK @ 16 AND IF 8 ELSE 15 THEN TEXT ;
: TITLE ( -- )
  0 SCREEN-CLEAR  MS-TICKS SEED !
  110 STARS  20 60 BIG-STAR  300 30 BIG-STAR  120 200 BIG-STAR
  PLANET  TWINKLES  LOGO
  16 92 S" A SPACE ADVENTURE" 11 TEXT
  16 150 S" FIVE MODULES, ONE CHAIN." 7 TEXT
  16 162 S" WRITTEN IN AIA-FORTH," 7 TEXT
  16 174 S" COMPILED ON THE ESP32." 7 TEXT
  16 194 S" HI-SCORE" 14 TEXT  80 194 HI @ .6 15 TEXT
  0 TICK !  BLINK  SCREEN-SHOW ;
: START ( demo -- )  >R  HI @ 0 3 R>  CHAIN NOVA-BELT ;      \ ( hi score lives demo )
: MAIN ( [hi] -- )
  DEPTH 0= IF 0 THEN  HI !
  TITLE  0 IDLE !
  BEGIN
    MS-TICKS T0 !
    TWINKLE-STEP  TICK @ 15 AND 0= IF BLINK THEN  SCREEN-SHOW
    1 TICK +!  1 IDLE +!
    KEY-LOWER CASE
      BL       OF 0 START ENDOF
      [CHAR] p OF 1 START ENDOF
      [CHAR] q OF EXIT ENDOF
    ENDCASE
    IDLE @ 200 > IF 1 START THEN                  \ 10 s without a key: the demo starts
    T0 @ 50 + MS-TICKS - 0 MAX MS
  AGAIN ;
END-MODULE
