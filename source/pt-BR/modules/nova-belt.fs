\ NOVA-BELT - NOVA, module 2 of 5.  Stage 1: the asteroid belt.
\ Shoot the rocks: big ones split in two, medium ones split again.
\ Destroy 20 to reach the planet.  Arrows (or A D) move, SPACE fires, Q quits.
\ Arrives with ( hi score lives demo ).  Leaves with CHAIN NOVA-LAND (or NOVA-END).
\ Screen: the play field is x 0..235; the panel on the right is drawn once.
MODULE NOVA-BELT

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
236 CONSTANT FIELD                               \ width of the play field
: FRECT ( x y w h c -- )                         \ a rectangle kept inside the play field
  >R >R  2 PICK + FIELD MIN  2 PICK - DUP 0> IF  R> R> RECT  ELSE 2DROP DROP R> R> 2DROP THEN ;

\ ---- the side panel, with a small planet: the one of stage 2 ----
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
: PANEL ( a u -- )                               \ the stage name
  236 0 2 240 9 RECT  238 0 82 240 1 RECT
  4 S" N O V A" 15 PANEL-TEXT  20 S" STAGE 1" 11 PANEL-TEXT  32 ROT ROT 14 PANEL-TEXT
  54 S" SCORE" 7 PANEL-TEXT  84 S" HI" 7 PANEL-TEXT  96 HI @ .6 7 PANEL-TEXT
  114 S" LIVES" 7 PANEL-TEXT  144 S" LEFT" 7 PANEL-TEXT  GLOBE ;
: SHOW-SCORE ( -- )  66 PANEL-CLEAR  66 SCORE @ .6 15 PANEL-TEXT ;
: SHOW-LIVES ( -- )  126 PANEL-CLEAR  LIVES @ 5 MIN 0 ?DO  244 I 12 * +  DUP 131 9 4 9 RECT  4 + 127 1 9 15 RECT  LOOP ;
: ADD ( points -- )  SCORE +!  SHOW-SCORE ;
: CENTER ( u -- x )  59 * 20 / FIELD 2/ SWAP - ;
: BANNER ( a1 u1 a2 u2 -- )                      \ two centered lines in the middle of the field
  2SWAP DUP CENTER 100 2SWAP 14 TEXT  DUP CENTER 116 2SWAP 15 TEXT ;

\ ---- stars, kept in a table so that erasing a box can put them back ----
64 CONSTANT #STARS
CREATE STAR-X #STARS ALLOT  CREATE STAR-Y #STARS ALLOT  CREATE STAR-C #STARS ALLOT
CREATE STAR-COLORS  8 C, 7 C, 15 C, 8 C, 9 C, 7 C, 11 C, 14 C,
: STAR ( i -- )  DUP STAR-X + C@  OVER STAR-Y + C@  1 1  ROT STAR-C + C@ RECT ;
: MAKE-STARS ( -- )
  #STARS 0 DO  FIELD RND I STAR-X + C!  200 RND I STAR-Y + C!  8 RND STAR-COLORS + C@ I STAR-C + C!  I STAR  LOOP ;
VARIABLE BX  VARIABLE BY  VARIABLE BW  VARIABLE BH
: IN-BOX? ( x y -- flag )  BY @ - BH @ U<  SWAP BX @ - BW @ U<  AND ;
: CLEAR-BOX ( x y w h -- )                       \ black box, then the stars that were inside
  BH ! BW ! BY ! BX !  BX @ BY @ BW @ BH @ 0 FRECT
  #STARS 0 DO  I STAR-X + C@  I STAR-Y + C@  IN-BOX? IF I STAR THEN  LOOP ;

\ ---- the ship: its black frame, 3 pixels wider on each side, erases the last position ----
214 CONSTANT SHIP-Y
VARIABLE SX  VARIABLE SXF  VARIABLE SVX  VARIABLE SHIP-AT  VARIABLE SHIP-ON
: PART ( dx dy w h c -- )  >R >R >R  SHIP-Y + SWAP SX @ + SWAP  R> R> R> RECT ;
: SHIP ( -- )
  SX @ 3 - SHIP-Y 19 13 0 RECT
  0 6 13 2 9 PART  0 4 1 3 9 PART  12 4 1 3 9 PART
  5 2 3 8 7 PART  6 3 1 2 11 PART  6 0 1 2 15 PART  SX @ SHIP-AT ! ;
CREATE FLAMES  14 C, 12 C, 15 C, 12 C, 4 C, 14 C,
: FLAME ( -- )  SX @ 5 + SHIP-Y 10 + 3  TICK @ 1 AND 2 +  TICK @ 6 MOD FLAMES + C@ RECT ;
: NO-SHIP ( -- )  SHIP-AT @ 3 - SHIP-Y 19 13 CLEAR-BOX ;

\ ---- explosions: a flash, a bigger flash, debris, then the box is cleaned ----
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
  DUP C@ DUP 6 = SWAP 11 = OR  SHIP-ON @ AND  CY @ 192 > AND IF SHIP THEN   \ the ship was in the box
  DUP C@ 1+ DUP 12 = IF DROP 0 THEN SWAP C! ;
: BLASTS ( -- )  #BLASTS 0 DO I ET + C@ IF I BLAST-STEP THEN LOOP ;

\ ---- the rocks ----
8 CONSTANT #ROCKS
CREATE RX #ROCKS CELLS ALLOT   CREATE RY #ROCKS CELLS ALLOT    \ RY in 1/16 pixel
CREATE RV #ROCKS CELLS ALLOT   CREATE RD #ROCKS CELLS ALLOT    \ speed, row last drawn
CREATE RS #ROCKS ALLOT  CREATE RP #ROCKS ALLOT                 \ size (0 = free), palette
: GET ( i a -- v )  SWAP CELLS + @ ;
: PUT ( v i a -- )  SWAP CELLS + ! ;
: SIZE ( i -- s )  RS + C@ ;
CREATE WIDTHS  0 C, 7 C, 12 C, 18 C,
CREATE POINTS  0 , 100 , 50 , 20 ,
: WIDE ( i -- w )  SIZE WIDTHS + C@ ;
: ROW ( i -- y )  RY GET 16 / ;
CREATE PALETTES  6 C, 4 C, 14 C,  7 C, 8 C, 15 C,  9 C, 1 C, 11 C,  6 C, 8 C, 7 C,
VARIABLE ROCK
: PAL ( k -- c )  ROCK @ RP + C@ 3 * + PALETTES + C@ ;
: BIT ( dx dy w h k -- )  PAL >R >R >R  ROCK @ RD GET + SWAP ROCK @ RX GET + SWAP  R> R> R> RECT ;
: ROCK-SHAPE ( -- )
  ROCK @ SIZE CASE
    3 OF  3 0 12 18 0 BIT  0 3 18 12 0 BIT  1 1 16 16 0 BIT  9 9 7 7 1 BIT  4 4 4 3 2 BIT  ENDOF
    2 OF  2 0 8 12 0 BIT  0 2 12 8 0 BIT  6 6 4 4 1 BIT  3 3 2 2 2 BIT  ENDOF
    1 OF  1 0 5 7 0 BIT  0 1 7 5 0 BIT  4 4 2 2 1 BIT  ENDOF
  ENDCASE ;
: DRAW-ROCK ( i -- )                             \ erase the strip left behind, draw it lower
  DUP ROCK !  DUP RX GET  OVER RD GET  2 PICK WIDE  3 PICK ROW 4 PICK RD GET - 2 +  CLEAR-BOX
  DUP ROW SWAP RD PUT  ROCK-SHAPE ;
: ERASE-ROCK ( i -- )  DUP RX GET OVER RD GET ROT WIDE DUP 2 + CLEAR-BOX ;
: FREE-ROCK ( -- i|-1 )  #ROCKS 0 DO I SIZE 0= IF I UNLOOP EXIT THEN LOOP -1 ;
: NEW-ROCK ( x y16 v size palette -- )
  FREE-ROCK DUP 0< IF DROP 2DROP 2DROP DROP EXIT THEN
  >R  R@ RP + C!  R@ RS + C!  R@ RV PUT  DUP 16 / R@ RD PUT  R@ RY PUT  R> RX PUT ;
: ROCKS-ALIVE ( -- n )  0 #ROCKS 0 DO I SIZE IF 1+ THEN LOOP ;

\ ---- the stage ----
VARIABLE LEFT-TO-GO  VARIABLE SPAWN-T  VARIABLE TURN  VARIABLE HURT  VARIABLE FIRE-T
: SHOW-LEFT ( -- )  156 PANEL-CLEAR  156 LEFT-TO-GO @ 0 <# # # #> 15 PANEL-TEXT ;
: SPAWN ( -- )
  SPAWN-T @ IF -1 SPAWN-T +! EXIT THEN
  LEFT-TO-GO @ ROCKS-ALIVE - 0> 0= IF EXIT THEN
  ROCKS-ALIVE 3 < 0= IF EXIT THEN
  3 RND 0= IF 2 ELSE 3 THEN  >R
  FIELD 4 - R@ WIDTHS + C@ - RND 2 +  R@ WIDTHS + C@ NEGATE 16 *  10 RND 13 +  R>  4 RND  NEW-ROCK
  25 RND 12 + SPAWN-T ! ;
: SPLIT ( i -- )                                 \ a hit rock breaks in two smaller ones
  DUP ERASE-ROCK
  DUP SIZE 1-  DUP 0= IF 2DROP EXIT THEN  >R
  DUP RX GET 3 - 0 MAX  OVER RY GET  2 PICK RV GET 4 +  R@  4 PICK RP + C@  NEW-ROCK
  DUP RX GET R@ WIDTHS + C@ + 1+  FIELD R@ WIDTHS + C@ - 1- MIN  OVER RY GET  2 PICK RV GET 9 +  R>  4 PICK RP + C@  NEW-ROCK
  DROP ;
: KILL ( i -- )
  DUP RX GET OVER WIDE 2/ +  OVER ROW 2 PICK WIDE 2/ + BLAST
  DUP SIZE CELLS POINTS + @ ADD  700 RND 300 + 25 SCREEN-BEEP
  DUP SPLIT  0 SWAP RS + C!
  -1 LEFT-TO-GO +!  LEFT-TO-GO @ 0 MAX LEFT-TO-GO !  SHOW-LEFT ;

\ shots
2 CONSTANT #SHOTS
CREATE BXS #SHOTS CELLS ALLOT  CREATE BYS #SHOTS CELLS ALLOT     \ BYS 0 = no shot
: SHOT-X ( i -- x )  BXS GET ;
: SHOT-Y ( i -- y )  BYS GET ;
: FIRE ( -- )
  FIRE-T @ SHIP-ON @ 0= OR IF EXIT THEN
  #SHOTS 0 DO I SHOT-Y 0= IF
    SX @ 6 + I BXS PUT  SHIP-Y 4 - I BYS PUT  5 FIRE-T !  1400 12 SCREEN-BEEP  UNLOOP EXIT
  THEN LOOP ;
: HIT? ( x y i -- flag )                         \ is the point inside rock i?
  >R  R@ ROW - R@ WIDE U<  SWAP R@ RX GET - R> WIDE U<  AND ;
: SHOT-HITS ( x y -- flag )
  #ROCKS 0 DO I SIZE IF 2DUP I HIT? IF 2DROP I KILL UNLOOP -1 EXIT THEN THEN LOOP 2DROP 0 ;
: SHOTS ( -- )
  FIRE-T @ IF -1 FIRE-T +! THEN
  #SHOTS 0 DO I SHOT-Y IF
    I SHOT-X I SHOT-Y 1 5 CLEAR-BOX
    I SHOT-Y 8 - I BYS PUT
    I SHOT-Y 2 < IF 0 I BYS PUT ELSE
      I SHOT-X I SHOT-Y  2DUP 1 5 14 RECT
      2DUP SHOT-HITS IF 2DROP -1 ELSE 4 + SHOT-HITS THEN
      IF  I SHOT-X I SHOT-Y 1 5 CLEAR-BOX  0 I BYS PUT  THEN
    THEN
  THEN LOOP ;

\ the ship hit by a rock
: TOUCHES? ( i -- flag )
  DUP RX GET 2 + SX @ 13 + <  OVER RX GET 2 PICK WIDE + 2 - SX @ > AND
  OVER ROW 2 PICK WIDE + SHIP-Y 3 + > AND  SWAP ROW SHIP-Y 10 + < AND ;
: CRASH ( -- )
  NO-SHIP  0 SHIP-ON !  SX @ 6 + SHIP-Y 5 + 2DUP BLAST  2DUP 8 - SWAP 7 - SWAP BLAST  8 - SWAP 7 + SWAP BLAST
  120 300 SCREEN-BEEP  -1 LIVES +!  SHOW-LIVES  44 HURT ! ;
: ROCKS ( -- )                                   \ move all, draw at most two per frame
  #ROCKS 0 DO I SIZE IF
    I RV GET I RY GET + I RY PUT
    I ROW 228 > IF I ERASE-ROCK 0 I RS + C! ELSE
      SHIP-ON @ HURT @ 0= AND IF I TOUCHES? IF CRASH THEN THEN
    THEN
  THEN LOOP
  0 #ROCKS 0 DO
    TURN @ 1+ #ROCKS MOD DUP TURN !
    DUP SIZE IF DUP ROW OVER RD GET <> IF DRAW-ROCK 1+ ELSE DROP THEN ELSE DROP THEN
    DUP 2 = IF LEAVE THEN
  LOOP DROP ;

\ the pilot: the keys, or the autopilot in the demo
: MIDDLE ( i -- x )  DUP RX GET SWAP WIDE 2/ + ;
: DANGER ( -- dir )                              \ a rock coming down on the ship: run away
  0 #ROCKS 0 DO I SIZE IF I ROW 166 > IF
    I MIDDLE SX @ 6 + -  DUP ABS I WIDE 2/ 12 + < IF
      NIP 0< IF 1 ELSE -1 THEN
      SX @ 24 < IF DROP 1 THEN  SX @ 196 > IF DROP -1 THEN
    ELSE DROP THEN
  THEN THEN LOOP ;
: AIM ( -- x|-1 )                                \ the lowest rock that can still be shot
  -1 -1  #ROCKS 0 DO I SIZE IF I ROW 200 < IF I ROW OVER > IF 2DROP I MIDDLE I ROW THEN THEN THEN LOOP DROP ;
: AUTOPILOT ( -- c )
  DANGER ?DUP IF 0< IF [CHAR] a ELSE [CHAR] d THEN EXIT THEN
  AIM DUP 0< IF DROP 0 EXIT THEN  SX @ 6 + -
  DUP 4 > IF DROP [CHAR] d EXIT THEN  -4 < IF [CHAR] a EXIT THEN  BL ;
: STEER ( c -- )
  CASE
    [CHAR] a OF -28 SVX +! ENDOF
    [CHAR] d OF  28 SVX +! ENDOF
    BL       OF FIRE ENDOF
  ENDCASE ;
: PILOT ( -- )
  BEGIN KEY-LOWER ?DUP WHILE
    DUP [CHAR] q = IF DROP -1 QUIT? ! EXIT THEN
    DEMO @ IF DROP HI @ CHAIN NOVA THEN          \ a key during the demo: back to the title
    STEER
  REPEAT
  DEMO @ IF AUTOPILOT STEER THEN ;
: MOVE-SHIP ( -- )
  SVX @ 48 MIN -48 MAX  DUP SVX !  SXF +!  SXF @ 48 MAX 3456 MIN DUP SXF !  16 / SX !
  SVX @ 13 * 16 / SVX !
  SHIP-ON @ IF  HURT @ IF  HURT @ 4 AND IF NO-SHIP ELSE SHIP THEN
                ELSE SX @ SHIP-AT @ <> IF SHIP THEN THEN  FLAME THEN ;
: RECOVER ( -- )
  HURT @ 0= IF EXIT THEN  -1 HURT +!
  HURT @ 20 = IF  LIVES @ 0= IF  STATE CHAIN NOVA-END  THEN
                  -1 SHIP-ON !  108 SX !  1728 SXF !  0 SVX !  SHIP  THEN
  HURT @ 0= IF SHIP THEN ;
: CLEARED? ( -- flag )  LEFT-TO-GO @ 0= ROCKS-ALIVE 0= AND ;
: INTRO ( -- )
  0 SCREEN-CLEAR  S" THE BELT" PANEL  SHOW-SCORE  SHOW-LIVES  SHOW-LEFT  MAKE-STARS
  S" STAGE 1" S" THE ASTEROID BELT" BANNER  FRAME  40 WAIT  0 98 FIELD 32 CLEAR-BOX
  -1 SHIP-ON !  108 SX !  1728 SXF !  0 SVX !  SHIP  MS-TICKS T0 ! ;
: PLAY ( -- )
  BEGIN
    PILOT  QUIT? @ IF EXIT THEN
    MOVE-SHIP  SHOTS  ROCKS  BLASTS  SPAWN  RECOVER
    FRAME
  CLEARED? UNTIL ;
: OUTRO ( -- )  20 WAIT  S" SECTOR CLEAR" S" BONUS 1000" BANNER  1000 ADD  1200 150 SCREEN-BEEP  60 WAIT ;
: STAGE ( -- )  INTRO PLAY  QUIT? @ IF EXIT THEN  OUTRO ;
: MAIN ( hi score lives demo -- )
  ARRIVE
  #ROCKS 0 DO 0 I RS + C! LOOP  #BLASTS 0 DO 0 I ET + C! LOOP  #SHOTS 0 DO 0 I BYS PUT LOOP
  20 LEFT-TO-GO !  30 SPAWN-T !  0 TURN !  0 HURT !  0 FIRE-T !
  STAGE  QUIT? @ IF EXIT THEN
  STATE CHAIN NOVA-LAND ;
END-MODULE
