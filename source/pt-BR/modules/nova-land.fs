\ NOVA-LAND - NOVA, module 3 of 5.  Stage 2: landing on Nova Prime.
\ Bring the lander down on one of the two pads, slowly and straight.
\ UP (or W, or SPACE) fires the main engine, LEFT and RIGHT the side jets, Q quits.
\ The fuel and the falling speed are on the panel: green is safe.
\ Arrives with ( hi score lives demo ).  Leaves with CHAIN NOVA-CORE (or NOVA-END).
MODULE NOVA-LAND

\ ---- the kit every stage carries (each stage is a standalone overlay) ----
VARIABLE SEED  VARIABLE HI  VARIABLE SCORE  VARIABLE LIVES  VARIABLE DEMO
VARIABLE TICK  VARIABLE T0  VARIABLE QUIT?
: RND ( n -- 0..n-1 )  SEED @ 1103515245 * 12345 + DUP SEED !  16 RSHIFT 32767 AND SWAP MOD ;
: RECT ( x y w h c -- )  SCREEN-RECT ;
: TEXT ( x y a u c -- )  SCREEN-TEXT ;
: .6 ( n -- a u )  0 <# # # # # # # #> ;
: KEY-LOWER ( -- c|0 )  SCREEN-KEY DUP [CHAR] A [CHAR] Z 1+ WITHIN IF 32 OR THEN ;
: ARRIVE ( hi score lives demo -- )
  DEPTH 4 < IF 0 0 3 0 THEN  DEMO ! LIVES ! SCORE ! HI !  0 QUIT? !  MS-TICKS SEED !  0 TICK ! ;
: STATE ( -- hi score lives demo )  HI @ SCORE @ LIVES @ DEMO @ ;
: FRAME ( -- )  SCREEN-SHOW  T0 @ 50 + MS-TICKS - 0 MAX MS  MS-TICKS T0 !  1 TICK +! ;
: WAIT ( frames -- )  0 ?DO FRAME LOOP ;
236 CONSTANT FIELD
: FRECT ( x y w h c -- )
  >R >R  2 PICK + FIELD MIN  2 PICK - DUP 0> IF  R> R> RECT  ELSE 2DROP DROP R> R> 2DROP THEN ;

\ ---- the side panel ----
: ISQRT ( n -- root )  DUP 2 < IF EXIT THEN  >R R@ 2/
  BEGIN DUP R@ OVER / + 2/ 2DUP > WHILE NIP REPEAT DROP R> DROP ;
: PANEL-TEXT ( y a u c -- )  >R >R >R 244 SWAP R> R> R> TEXT ;
: PANEL-CLEAR ( y -- )  242 SWAP 76 12 1 RECT ;
VARIABLE GW  VARIABLE GX0  VARIABLE GROW
: GLOBE ( -- )                                   \ an ocean planet with a continent, lit from the left
  27 -27 DO
    729 I I * - ISQRT  DUP 0> IF
      DUP 278 SWAP - GX0 !  2* 1+ GW !  212 I + GROW !
      GX0 @ GROW @ GW @ 1 9 RECT                                          \ ocean, lit
      I 7 + 15 U< IF  GX0 @ GW @ 3 / +  GROW @  GW @ 3 / I 2 AND +  1 10 RECT THEN   \ the continent
      I -20 - 6 U< IF  GX0 @ GW @ 5 / +  GROW @  GW @ 4 /  1 15 RECT THEN           \ a cloud
      GX0 @ GW @ 2* 3 / +  GROW @  GW @ 3 / 1+  1 0 RECT                  \ the night side
    ELSE DROP THEN
  LOOP ;
: PANEL ( a u -- )
  236 0 2 240 9 RECT  238 0 82 240 1 RECT
  4 S" N O V A" 15 PANEL-TEXT  20 S" STAGE 2" 11 PANEL-TEXT  32 ROT ROT 14 PANEL-TEXT
  54 S" SCORE" 7 PANEL-TEXT  84 S" HI" 7 PANEL-TEXT  96 HI @ .6 7 PANEL-TEXT
  114 S" LIVES" 7 PANEL-TEXT  140 S" FUEL" 7 PANEL-TEXT  162 S" SPEED" 7 PANEL-TEXT  GLOBE ;
: SHOW-SCORE ( -- )  66 PANEL-CLEAR  66 SCORE @ .6 15 PANEL-TEXT ;
: SHOW-LIVES ( -- )  126 PANEL-CLEAR  LIVES @ 5 MIN 0 ?DO  244 I 12 * +  DUP 131 9 4 9 RECT  4 + 127 1 9 15 RECT  LOOP ;
: ADD ( points -- )  SCORE +!  SHOW-SCORE ;
: CENTER ( u -- x )  59 * 20 / FIELD 2/ SWAP - ;
: BANNER ( a1 u1 a2 u2 -- )
  2SWAP DUP CENTER 70 2SWAP 14 TEXT  DUP CENTER 86 2SWAP 15 TEXT ;

\ ---- the ground: 59 columns of 4 pixels, two flat pads ----
59 CONSTANT #COLS
CREATE GROUND #COLS ALLOT                        \ the top row of each column
VARIABLE PAD1  VARIABLE PAD2                     \ first column of each pad (5 columns wide)
: TOP ( col -- y )  GROUND + C@ ;
: PAD? ( col -- flag )  DUP PAD1 @ - 5 U<  SWAP PAD2 @ - 5 U<  OR ;
: COLUMN ( col -- )                              \ crest, soil, then two layers of rock
  DUP 4 * OVER TOP  ROT >R
  R@ PAD? IF  2DUP 4 2 15 RECT  2DUP 2 + 4 3 8 RECT  5 +
          ELSE  2DUP 4 2 10 RECT  2DUP 2 + 4 4 2 RECT  6 +  THEN
  R@ 7 * 5 MOD  R@ 3 / 3 MOD +  14 +  OVER +  226 MIN  OVER MAX  >R   \ where the deep rock starts
  2DUP 4 R@ 2 PICK - 1 MAX 6 RECT                                    \ brown rock
  DROP R> 4 OVER 240 SWAP - 4 RECT  R> DROP ;                       \ dark rock below
: MAKE-GROUND ( -- )
  205  #COLS 0 DO  13 RND 6 - +  150 MAX 226 MIN  DUP I GROUND + C!  LOOP DROP
  20 RND 3 + PAD1 !  20 RND 33 + PAD2 !
  PAD1 @ TOP 5 0 DO DUP PAD1 @ I + GROUND + C! LOOP DROP
  PAD2 @ TOP 5 0 DO DUP PAD2 @ I + GROUND + C! LOOP DROP ;
: GROUND-ALL ( -- )  #COLS 0 DO I COLUMN LOOP ;
: BEACONS ( pad c -- )  >R  DUP 4 * OVER TOP 3 - 1 3 R@ RECT  DUP 4 * 19 + SWAP TOP 3 - 1 3 R> RECT ;
: LIGHTS ( -- )                                  \ the pad beacons blink
  TICK @ 7 AND IF EXIT THEN
  TICK @ 8 AND IF 12 ELSE 4 THEN  PAD1 @ OVER BEACONS  PAD2 @ SWAP BEACONS ;

\ ---- stars, and the box that erases a sprite without hurting stars or ground ----
48 CONSTANT #STARS
CREATE STAR-X #STARS ALLOT  CREATE STAR-Y #STARS ALLOT  CREATE STAR-C #STARS ALLOT
CREATE STAR-COLORS  8 C, 7 C, 15 C, 8 C, 9 C, 7 C, 11 C, 14 C,
: STAR ( i -- )  DUP STAR-X + C@  OVER STAR-Y + C@  1 1  ROT STAR-C + C@ RECT ;
: MAKE-STARS ( -- )
  #STARS 0 DO  FIELD RND  DUP 4 / TOP 4 - RND  OVER I STAR-X + C!  I STAR-Y + C!  DROP
               8 RND STAR-COLORS + C@ I STAR-C + C!  I STAR  LOOP ;
VARIABLE BX  VARIABLE BY  VARIABLE BW  VARIABLE BH
: IN-BOX? ( x y -- flag )  BY @ - BH @ U<  SWAP BX @ - BW @ U<  AND ;
: CLEAR-BOX ( x y w h -- )
  BH ! BW ! BY ! BX !  BX @ BY @ BW @ BH @ 0 FRECT
  #STARS 0 DO  I STAR-X + C@  I STAR-Y + C@  IN-BOX? IF I STAR THEN  LOOP
  BX @ BW @ + 1- 4 / #COLS 1- MIN 1+  BX @ 0 MAX 4 /  ?DO                 \ the ground under the box
    I TOP BY @ BH @ + < IF I COLUMN THEN  LOOP ;

\ ---- explosions ----
4 CONSTANT #BLASTS
CREATE EX #BLASTS CELLS ALLOT  CREATE EY #BLASTS CELLS ALLOT  CREATE ET #BLASTS ALLOT
: BLAST ( x y -- )
  #BLASTS 0 DO I ET + C@ 0= IF  I CELLS EY + !  I CELLS EX + !  1 I ET + C!  UNLOOP EXIT THEN LOOP 2DROP ;
VARIABLE CX  VARIABLE CY
: DOT ( dx dy w h c -- )  >R >R >R  CY @ + SWAP CX @ + SWAP  R> R> R> FRECT ;
: FLASH1 ( -- )  -4 0 9 1 15 DOT  0 -4 1 9 15 DOT  -1 -1 3 3 14 DOT ;
: FLASH2 ( -- )  -8 0 17 1 12 DOT  0 -8 1 17 12 DOT  -3 -3 7 7 14 DOT  -1 -1 3 3 15 DOT ;
: DEBRIS ( -- )  -7 -5 2 2 6 DOT  5 -6 2 2 14 DOT  -5 5 2 2 12 DOT  6 4 2 2 6 DOT ;
: CLEAN ( -- )  CX @ 9 - CY @ 9 - 19 19 CLEAR-BOX ;
: BLAST-STEP ( i -- )
  DUP CELLS EX + @ CX !  DUP CELLS EY + @ CY !  ET + DUP C@
  CASE
    1 OF FLASH1 ENDOF  3 OF FLASH2 ENDOF  6 OF CLEAN DEBRIS ENDOF  11 OF CLEAN ENDOF
  ENDCASE
  DUP C@ 1+ DUP 12 = IF DROP 0 THEN SWAP C! ;
: BLASTS ( -- )  #BLASTS 0 DO I ET + C@ IF I BLAST-STEP THEN LOOP ;

\ ---- the lander: position and speed in 1/16 pixel ----
VARIABLE LX  VARIABLE LY  VARIABLE VX  VARIABLE VY
VARIABLE IX  VARIABLE IY  VARIABLE OX  VARIABLE OY  VARIABLE UP-T  VARIABLE SIDE  VARIABLE SIDE-T
VARIABLE FUEL  VARIABLE FUEL-W  VARIABLE ALIVE  VARIABLE HURT  VARIABLE DONE
: LPART ( dx dy w h c -- )  >R >R >R  IY @ + SWAP IX @ + SWAP  R> R> R> FRECT ;
: LANDER ( -- )
  OX @ OY @ 12 14 CLEAR-BOX
  3 1 6 5 7 LPART  4 0 4 1 15 LPART  5 2 2 2 11 LPART  2 6 8 2 6 LPART  3 6 6 1 14 LPART
  1 8 1 2 7 LPART  10 8 1 2 7 LPART  0 10 2 1 7 LPART  10 10 2 1 7 LPART
  IX @ OX !  IY @ OY ! ;
: JETS ( -- )
  UP-T @ FUEL @ 0> AND IF  5 11 2 TICK @ 1 AND 2 +  TICK @ 2 AND IF 14 ELSE 12 THEN LPART  THEN
  SIDE-T @ FUEL @ 0> AND IF  SIDE @ 0< IF 11 ELSE 0 THEN 4 1 2 TICK @ 1 AND IF 15 ELSE 11 THEN LPART THEN ;
: NO-LANDER ( -- )  OX @ OY @ 12 14 CLEAR-BOX ;

\ ---- the instruments ----
: SHOW-FUEL ( -- )                               \ the bar only changes where it shrank
  FUEL @ 0 MAX 70 * 400 /  DUP FUEL-W @ <> IF
    244 OVER + 154  FUEL-W @ 3 PICK -  DUP 0< IF NEGATE THEN 1 MAX  6
    FUEL-W @ 4 PICK > IF 8 ELSE 10 THEN  RECT
  THEN FUEL-W ! ;
: SPEED-COLOR ( -- c )  VY @ 28 > IF 12 ELSE VX @ ABS 12 > IF 14 ELSE 10 THEN THEN ;
: SHOW-SPEED ( -- )
  TICK @ 3 AND IF EXIT THEN
  244 176 70 5 8 RECT  244 176  VY @ 0 MAX 70 * 64 / 1 MAX 70 MIN  5 SPEED-COLOR RECT ;

\ ---- flying ----
: STEER ( c -- )
  CASE
    [CHAR] w OF 4 UP-T ! ENDOF   BL OF 4 UP-T ! ENDOF
    [CHAR] a OF -1 SIDE ! 4 SIDE-T ! ENDOF
    [CHAR] d OF  1 SIDE ! 4 SIDE-T ! ENDOF
  ENDCASE ;
: UNDER ( -- y )                                 \ the highest ground below the lander
  240  IX @ 11 + 4 / #COLS 1- MIN 1+  IX @ 0 MAX 4 /  ?DO I TOP MIN LOOP ;
: ON? ( pad -- flag )  IX @ 4 / OVER < 0=  SWAP 4 +  IX @ 11 + 4 / < 0=  AND ;
: ON-PAD? ( -- flag )  PAD1 @ ON?  PAD2 @ ON?  OR ;   \ both feet on the same pad
VARIABLE TGT                                     \ the autopilot's pad, in 1/16 pixel
: CHOOSE ( -- )  PAD1 @ 4 * 4 +  PAD2 @ 4 * 4 +  OVER IX @ - ABS OVER IX @ - ABS < IF DROP ELSE NIP THEN 16 * TGT ! ;
: AUTOPILOT ( -- )                              \ one frame of engine at a time
  TGT @ LX @ -  DUP 32 / 24 MIN -24 MAX  VX @ -              \ ( error  vx-wanted - vx )
  DUP 3 > IF 1 SIDE ! 1 SIDE-T ! THEN  -3 < IF -1 SIDE ! 1 SIDE-T ! THEN
  UNDER IY @ 11 + -                                           \ height above the ground
  OVER ABS 320 > IF  60 < IF -4 ELSE 12 THEN  ELSE  2/ 6 + 40 MIN  THEN  NIP
  VY @ < IF 1 UP-T ! THEN ;
: PILOT ( -- )
  BEGIN KEY-LOWER ?DUP WHILE
    DUP [CHAR] q = IF DROP -1 QUIT? ! EXIT THEN
    DEMO @ IF DROP HI @ CHAIN NOVA THEN
    STEER
  REPEAT
  DEMO @ ALIVE @ AND IF AUTOPILOT THEN ;
: PHYSICS ( -- )
  1 VY +!                                        \ gravity
  FUEL @ 0> IF
    UP-T @ IF -3 VY +! -1 FUEL +! -1 UP-T +! THEN
    SIDE-T @ IF SIDE @ 2* VX +! -1 FUEL +! -1 SIDE-T +! THEN
  ELSE 0 UP-T ! 0 SIDE-T ! THEN
  VX @ LX +!  VY @ LY +!
  LX @ 0 MAX 224 16 * MIN LX !  LY @ -48 MAX LY !
  LX @ 16 / IX !  LY @ 16 / IY ! ;
: CRASH ( -- )
  NO-LANDER  0 ALIVE !  IX @ 6 + IY @ 6 + 2DUP BLAST  2DUP 7 - SWAP 6 - SWAP BLAST  7 - SWAP 6 + SWAP BLAST
  120 300 SCREEN-BEEP  -1 LIVES +!  SHOW-LIVES  50 HURT ! ;
: TOUCH ( -- )                                   \ the lander reached the ground
  IY @ 11 + UNDER < IF EXIT THEN
  ON-PAD? VY @ 28 > 0= AND VX @ ABS 12 > 0= AND IF
    UNDER 11 - IY !  0 UP-T !  LANDER  -1 DONE !  1500 200 SCREEN-BEEP
  ELSE CRASH THEN ;
: START ( -- )
  1728 LX !  -32 LY !  20 RND 10 - VX !  6 VY !  400 FUEL !  70 FUEL-W !  -1 ALIVE !
  244 154 70 6 10 RECT  LX @ 16 / DUP IX ! OX !  LY @ 16 / DUP IY ! OY !  LANDER  CHOOSE ;
: RECOVER ( -- )
  HURT @ 0= IF EXIT THEN  -1 HURT +!
  HURT @ 20 = IF  LIVES @ 0= IF STATE CHAIN NOVA-END THEN  START THEN ;
: INTRO ( -- )
  0 SCREEN-CLEAR  S" LANDING" PANEL  SHOW-SCORE  SHOW-LIVES
  MAKE-GROUND  GROUND-ALL  MAKE-STARS
  S" STAGE 2" S" LAND ON NOVA PRIME" BANNER  FRAME  40 WAIT  0 68 FIELD 32 CLEAR-BOX
  START  MS-TICKS T0 ! ;
: FLY ( -- )  PHYSICS  IX @ OX @ <> IY @ OY @ <> OR IF LANDER THEN  JETS  TOUCH ;
: PLAY ( -- )
  BEGIN
    PILOT  QUIT? @ IF EXIT THEN
    ALIVE @ IF FLY THEN  BLASTS  LIGHTS  SHOW-FUEL  SHOW-SPEED  RECOVER
    FRAME
  DONE @ UNTIL ;
: OUTRO ( -- )
  S" TOUCHDOWN" S" FUEL BONUS" BANNER  20 WAIT
  1000 ADD  FUEL @ 0 ?DO 20 ADD FRAME  16 +LOOP  60 WAIT ;
: STAGE ( -- )  INTRO PLAY  QUIT? @ IF EXIT THEN  OUTRO ;
: MAIN ( hi score lives demo -- )
  ARRIVE  #BLASTS 0 DO 0 I ET + C! LOOP  0 HURT !  0 DONE !  0 UP-T !  0 SIDE-T !
  STAGE  QUIT? @ IF EXIT THEN
  STATE CHAIN NOVA-CORE ;
END-MODULE
