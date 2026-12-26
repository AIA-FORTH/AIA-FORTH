\ NOVA-END - NOVA, module 5 of 5: the end of the mission, won or lost.
\ Counts the bonus, keeps the record, and goes back to the title with it.
\ SPACE plays again, Q quits.
\ Arrives with ( hi score lives demo ): lives > 0 means the mothership is down.
\ Leaves with CHAIN NOVA-BELT (play again) or CHAIN NOVA (the title), carrying the record.
MODULE NOVA-END
VARIABLE SEED  VARIABLE HI  VARIABLE SCORE  VARIABLE LIVES  VARIABLE DEMO
VARIABLE TICK  VARIABLE T0  VARIABLE RECORD
: RND ( n -- 0..n-1 )  SEED @ 1103515245 * 12345 + DUP SEED !  16 RSHIFT 32767 AND SWAP MOD ;
: RECT ( x y w h c -- )  SCREEN-RECT ;
: TEXT ( x y a u c -- )  SCREEN-TEXT ;
: .6 ( n -- a u )  0 <# # # # # # # #> ;
: KEY-LOWER ( -- c|0 )  SCREEN-KEY DUP [CHAR] A [CHAR] Z 1+ WITHIN IF 32 OR THEN ;
: FRAME ( -- )  SCREEN-SHOW  T0 @ 50 + MS-TICKS - 0 MAX MS  MS-TICKS T0 !  1 TICK +! ;
: ISQRT ( n -- root )  DUP 2 < IF EXIT THEN  >R R@ 2/
  BEGIN DUP R@ OVER / + 2/ 2DUP > WHILE NIP REPEAT DROP R> DROP ;
: CENTER ( u -- x )  59 * 20 / 160 SWAP - ;
: LINE ( y a u c -- )  >R  ROT >R  DUP CENTER  R> 2SWAP  R> TEXT ;   \ a centered line
: WON? ( -- flag )  LIVES @ 0> ;

\ ---- big letters: a 5 x 7 font, drawn as runs, with a shadow and a color ramp ----
CREATE LETTERS  CHAR A C, CHAR D C, CHAR E C, CHAR G C, CHAR L C, CHAR M C,
                CHAR N C, CHAR O C, CHAR R C, CHAR V C, CHAR W C,
CREATE GLYPHS
  14 C, 17 C, 17 C, 31 C, 17 C, 17 C, 17 C,      \ A
  30 C, 17 C, 17 C, 17 C, 17 C, 17 C, 30 C,      \ D
  31 C, 16 C, 16 C, 30 C, 16 C, 16 C, 31 C,      \ E
  14 C, 17 C, 16 C, 23 C, 17 C, 17 C, 15 C,      \ G
  16 C, 16 C, 16 C, 16 C, 16 C, 16 C, 31 C,      \ L
  17 C, 27 C, 21 C, 21 C, 17 C, 17 C, 17 C,      \ M
  17 C, 25 C, 21 C, 19 C, 17 C, 17 C, 17 C,      \ N
  14 C, 17 C, 17 C, 17 C, 17 C, 17 C, 14 C,      \ O
  30 C, 17 C, 17 C, 30 C, 20 C, 18 C, 17 C,      \ R
  17 C, 17 C, 17 C, 17 C, 17 C, 10 C,  4 C,      \ V
  17 C, 17 C, 17 C, 21 C, 21 C, 27 C, 17 C,      \ W
CREATE GOLD  15 C, 15 C, 14 C, 14 C, 14 C, 6 C, 6 C,
CREATE FIRE  15 C, 12 C, 12 C, 12 C, 4 C, 4 C, 4 C,
VARIABLE GX  VARIABLE GY  VARIABLE GCOL  VARIABLE RUN0
5 CONSTANT GS
: ROW-COLOR ( r -- c )  GCOL @ ?DUP IF NIP ELSE WON? IF GOLD ELSE FIRE THEN + C@ THEN ;
: BIT? ( bits col -- flag )  DUP 5 < IF 4 SWAP - RSHIFT 1 AND ELSE 2DROP 0 THEN ;
: GLYPH-ROW ( bits r -- )
  -1 RUN0 !
  6 0 DO
    OVER I BIT? IF
      RUN0 @ 0< IF I RUN0 ! THEN
    ELSE RUN0 @ 0< 0= IF
      GX @ RUN0 @ GS * +  GY @ 2 PICK GS * +  I RUN0 @ - GS *  GS  4 PICK ROW-COLOR RECT
      -1 RUN0 !
    THEN THEN
  LOOP 2DROP ;
: GLYPH ( c -- )                                 \ letter c at GX GY (a space draws nothing)
  11 0 DO  DUP LETTERS I + C@ = IF
    I 7 * GLYPHS +  7 0 DO DUP I + C@ I GLYPH-ROW LOOP DROP  LEAVE
  THEN LOOP DROP ;
: BIG ( a u dx dy color -- )                     \ one layer of the big words
  GCOL !  20 + GY !  27 + GX !
  0 ?DO  DUP I + C@ GLYPH  GS 6 * GX +!  LOOP DROP ;
: HEADLINE ( a u -- )  2DUP 3 3 8 BIG  0 0 0 BIG ;

\ ---- the planet seen from orbit: atmosphere, ocean, continents, clouds ----
160 CONSTANT CX0  330 CONSTANT CY0  150 CONSTANT R0
VARIABLE PY  VARIABLE X0  VARIABLE W
VARIABLE ECX  VARIABLE ECY  VARIABLE ERX  VARIABLE ERY
: CHORD ( cx cy rx ry -- half|-1 )               \ half width of an ellipse on row PY
  ERY ! ERX ! ECY ! ECX !
  PY @ ECY @ -  DUP ABS ERY @ < 0= IF DROP -1 EXIT THEN
  ERY @ DUP * SWAP DUP * - ISQRT  ERX @ * ERY @ / ;
: LAND ( cx cy rx ry c -- )                      \ the part of an ellipse on this row, inside the ocean
  >R CHORD  DUP 0< IF DROP R> DROP EXIT THEN
  ECX @ OVER - X0 @ 2 + MAX  SWAP ECX @ + X0 @ W @ + 2 - MIN
  OVER - DUP 0> IF PY @ SWAP 1 R> RECT ELSE 2DROP R> DROP THEN ;
: PLANET-ROW ( y -- )
  DUP PY !  CY0 - DUP * R0 DUP * SWAP -  DUP 0< IF DROP EXIT THEN  ISQRT
  DUP CX0 SWAP - X0 !  2* 1+ W !
  X0 @ PY @ W @ 1 11 RECT                        \ the atmosphere
  W @ 4 > IF X0 @ 2 + PY @ W @ 4 - 1 9 RECT THEN \ the ocean
  110 205 30 14 2 LAND  200 222 40 12 2 LAND  150 236 22 8 10 LAND  66 230 16 7 2 LAND
  140 196 18 2 15 LAND  232 213 22 2 15 LAND  96 226 14 1 15 LAND ;
: PLANET ( -- )  240 182 DO I PLANET-ROW LOOP ;
CREATE STAR-COLORS  8 C, 7 C, 15 C, 8 C, 9 C, 7 C, 11 C, 14 C,
: STARS ( n -- )  0 ?DO  320 RND 180 RND 1 1  8 RND STAR-COLORS + C@ RECT  LOOP ;

\ ---- the score ----
: SHOW-TOTAL ( -- )  150 82 70 12 0 RECT  160 84 SCORE @ .6 15 TEXT ;
: TALLY ( -- )  LIVES @ 1000 * 0 ?DO  50 SCORE +!  SHOW-TOTAL  FRAME  50 +LOOP ;
: BLINK ( -- )
  20 168 280 14 0 RECT  170 S" SPACE: PLAY AGAIN     Q: QUIT"  TICK @ 16 AND IF 8 ELSE 15 THEN LINE
  RECORD @ IF  60 112 200 14 0 RECT  114 S" NEW RECORD!"  TICK @ 16 AND IF 13 ELSE 14 THEN LINE  THEN ;
: RESULT ( -- )                                 \ the big words and the score
  0 SCREEN-CLEAR  120 STARS  PLANET
  WON? IF S" WELL DONE" ELSE S" GAME OVER" THEN HEADLINE
  WON? IF 66 S" MISSION COMPLETE: THE SYSTEM IS SAFE" 11 ELSE 66 S" THE MOTHERSHIP WINS THIS TIME" 12 THEN LINE
  112 84 S" SCORE" 7 TEXT  SHOW-TOTAL  FRAME ;
: BONUS ( -- )
  112 98 S" BONUS" 7 TEXT  160 98 LIVES @ 1000 * .6 14 TEXT  20 0 DO FRAME LOOP  TALLY ;
: CREDITS ( -- )
  SCORE @ HI @ > DUP RECORD !  IF SCORE @ HI ! 1500 300 SCREEN-BEEP THEN
  132 S" NOVA WAS WRITTEN IN AIA-FORTH" 7 LINE
  144 S" FIVE MODULES, LOADED ONE BY ONE WITH CHAIN" 7 LINE
  156 S" NATIVE CODE, COMPILED ON THE ESP32 ITSELF" 7 LINE ;
: ANSWER ( c -- )                                \ a key: play again, quit, or back to the title
  CASE
    0 OF ENDOF
    BL OF DEMO @ IF HI @ CHAIN NOVA THEN  HI @ 0 3 0 CHAIN NOVA-BELT ENDOF
    DEMO @ IF HI @ CHAIN NOVA THEN               \ any other key during the demo
  ENDCASE ;
: MAIN ( hi score lives demo -- )
  DEPTH 4 < IF 0 0 0 0 THEN  DEMO ! LIVES ! SCORE ! HI !  MS-TICKS SEED !  0 TICK !  MS-TICKS T0 !
  RESULT  WON? IF BONUS THEN  CREDITS  0 TICK !
  BEGIN
    TICK @ 15 AND 0= IF BLINK THEN  FRAME
    KEY-LOWER DUP [CHAR] q = IF DROP EXIT THEN  ANSWER
    TICK @ DEMO @ IF 160 ELSE 1200 THEN > IF HI @ CHAIN NOVA THEN
  AGAIN ;
END-MODULE
