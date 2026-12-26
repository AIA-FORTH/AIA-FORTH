\ NOVA-CORE - NOVA, module 4 of 5.  Stage 3: the mothership.
\ Destroy the four turrets; then the armor opens and the core can be hit.
\ Arrows (or A D) move, SPACE fires, Q quits.  The turrets aim at you.
\ Arrives with ( hi score lives demo ).  Leaves with CHAIN NOVA-END.
MODULE NOVA-CORE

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

\ ---- the side panel: a picture of the target ----
: PANEL-TEXT ( y a u c -- )  >R >R >R 244 SWAP R> R> R> TEXT ;
: PANEL-CLEAR ( y -- )  242 SWAP 76 12 1 RECT ;
: PANEL ( -- )
  236 0 2 240 9 RECT  238 0 82 240 1 RECT
  4 S" N O V A" 15 PANEL-TEXT  20 S" STAGE 3" 11 PANEL-TEXT  32 S" THE CORE" 14 PANEL-TEXT
  54 S" SCORE" 7 PANEL-TEXT  84 S" HI" 7 PANEL-TEXT  96 HI @ .6 7 PANEL-TEXT
  114 S" LIVES" 7 PANEL-TEXT  144 S" TARGET" 7 PANEL-TEXT ;
: SHOW-SCORE ( -- )  66 PANEL-CLEAR  66 SCORE @ .6 15 PANEL-TEXT ;
: SHOW-LIVES ( -- )  126 PANEL-CLEAR  LIVES @ 5 MIN 0 ?DO  244 I 12 * +  DUP 131 9 4 9 RECT  4 + 127 1 9 15 RECT  LOOP ;
: ADD ( points -- )  SCORE +!  SHOW-SCORE ;
: CENTER ( u -- x )  59 * 20 / FIELD 2/ SWAP - ;
: BANNER ( a1 u1 a2 u2 -- )
  2SWAP DUP CENTER 120 2SWAP 14 TEXT  DUP CENTER 136 2SWAP 15 TEXT ;

\ ---- stars ----
48 CONSTANT #STARS
CREATE STAR-X #STARS ALLOT  CREATE STAR-Y #STARS ALLOT  CREATE STAR-C #STARS ALLOT
CREATE STAR-COLORS  8 C, 7 C, 15 C, 8 C, 9 C, 7 C, 11 C, 14 C,
: STAR ( i -- )  DUP STAR-X + C@  OVER STAR-Y + C@  1 1  ROT STAR-C + C@ RECT ;
: MAKE-STARS ( -- )
  #STARS 0 DO  FIELD RND I STAR-X + C!  210 RND I STAR-Y + C!  8 RND STAR-COLORS + C@ I STAR-C + C!  I STAR  LOOP ;
VARIABLE BX  VARIABLE BY  VARIABLE BW  VARIABLE BH
: IN-BOX? ( x y -- flag )  BY @ - BH @ U<  SWAP BX @ - BW @ U<  AND ;
: CLEAR-BOX ( x y w h -- )
  BH ! BW ! BY ! BX !  BX @ BY @ BW @ BH @ 0 FRECT
  #STARS 0 DO  I STAR-X + C@  I STAR-Y + C@  IN-BOX? IF I STAR THEN  LOOP ;

\ ---- the mothership: drawn once, in mirrored pairs around the middle of the field ----
: C-1 ( a -- )  DUP C@ 1- SWAP C! ;
VARIABLE QX  VARIABLE QY  VARIABLE QW  VARIABLE QH  VARIABLE QC
: TWIN ( x y w h c -- )                          \ a rectangle and its mirror image
  QC ! QH ! QW ! QY ! QX !
  QX @ QY @ QW @ QH @ QC @ RECT  FIELD QX @ - QW @ -  QY @ QW @ QH @ QC @ RECT ;
4 CONSTANT #TURRETS
CREATE TURRET-X  36 , 76 , 148 , 188 ,
CREATE TURRET-HP #TURRETS ALLOT  CREATE TURRET-T #TURRETS ALLOT
VARIABLE OPEN  VARIABLE CORE-HP
: TURRET ( i -- )                                \ a turret, alive or wrecked
  DUP CELLS TURRET-X + @  SWAP TURRET-HP + C@ IF
    DUP 62 12 4 8 RECT  DUP 2 + 62 8 2 7 RECT  DUP 5 + 66 2 6 7 RECT  4 + 63 4 1 12 RECT
  ELSE  DUP 62 12 4 4 RECT  5 + 66 2 6 0 RECT  THEN ;
: ARMOR ( -- )                                   \ the two plates over the core; they slide away
  104 OPEN @ - 62 14 14 7 RECT  118 OPEN @ + 62 14 14 7 RECT
  OPEN @ IF 118 OPEN @ - 62 OPEN @ 2* 14 0 RECT THEN ;
CREATE CORE-COLORS  12 C, 14 C, 15 C, 14 C,
: CORE ( -- )  OPEN @ 14 < IF EXIT THEN  108 64 20 10 4 RECT  111 65 14 8  TICK @ 2/ 3 AND CORE-COLORS + C@ RECT ;
: BRIDGE ( -- )                                  \ the top: antenna, bridge, windows, deck
  98 16 40 12 7 RECT  117 4 2 12 7 RECT  116 2 4 2 12 RECT
  104 20 4 3 11 RECT  116 20 4 3 11 RECT  128 20 4 3 11 RECT
  48 28 140 12 7 RECT  56 30 124 2 15 RECT ;
: BODY ( -- )                                    \ wings, hull, red stripe, lights, keel
  8 46 24 8 8 TWIN  10 54 6 3 12 TWIN  22 42 10 4 7 TWIN
  28 40 180 20 8 RECT  28 50 180 2 4 RECT
  6 0 DO  40 I 12 * + 44 4 2 14 TWIN  LOOP
  58 60 120 4 8 RECT  64 64 108 6 1 RECT ;
: HULL ( -- )  BRIDGE BODY ;
: MOTHERSHIP ( -- )  HULL  #TURRETS 0 DO I TURRET LOOP  ARMOR  CORE ;
: PANEL-SHIP ( -- )                              \ a small copy of it on the panel
  250 160 60 8 8 RECT  262 154 36 6 7 RECT  276 148 8 6 7 RECT  254 168 52 3 4 RECT  276 171 8 4 12 RECT ;

\ ---- the ship (as in stage 1) ----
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

\ ---- explosions; on the hull they leave no black box: the hull is drawn again ----
4 CONSTANT #BLASTS
CREATE EX #BLASTS CELLS ALLOT  CREATE EY #BLASTS CELLS ALLOT  CREATE ET #BLASTS ALLOT
: BLAST ( x y -- )
  #BLASTS 0 DO I ET + C@ 0= IF  I CELLS EY + !  I CELLS EX + !  1 I ET + C!  UNLOOP EXIT THEN LOOP 2DROP ;
VARIABLE CX  VARIABLE CY  VARIABLE DYING
: DOT ( dx dy w h c -- )  >R >R >R  CY @ + SWAP CX @ + SWAP  R> R> R> FRECT ;
: CLEAN ( -- )  CX @ 9 - CY @ 9 - 19 19 CLEAR-BOX  CY @ 90 < DYING @ 0= AND IF MOTHERSHIP THEN ;
: FLASH1 ( -- )  -4 0 9 1 15 DOT  0 -4 1 9 15 DOT  -1 -1 3 3 14 DOT ;
: FLASH2 ( -- )  -8 0 17 1 12 DOT  0 -8 1 17 12 DOT  -3 -3 7 7 14 DOT  -1 -1 3 3 15 DOT ;
: DEBRIS ( -- )  -7 -5 2 2 6 DOT  5 -6 2 2 14 DOT  -5 5 2 2 12 DOT  6 4 2 2 6 DOT ;
: BLAST-STEP ( i -- )
  DUP CELLS EX + @ CX !  DUP CELLS EY + @ CY !  ET + DUP C@
  CASE
    1 OF FLASH1 ENDOF  3 OF FLASH2 ENDOF  6 OF CY @ 90 < 0= IF CLEAN THEN DEBRIS ENDOF  11 OF CLEAN ENDOF
  ENDCASE
  DUP C@ DUP 6 = SWAP 11 = OR  SHIP-ON @ AND  CY @ 192 > AND IF SHIP THEN
  DUP C@ 1+ DUP 12 = IF DROP 0 THEN SWAP C! ;
: BLASTS ( -- )  #BLASTS 0 DO I ET + C@ IF I BLAST-STEP THEN LOOP ;

\ ---- enemy fire, aimed at the ship; position in 1/16 pixel ----
3 CONSTANT #BOLTS
CREATE KX #BOLTS CELLS ALLOT  CREATE KY #BOLTS CELLS ALLOT  CREATE KV #BOLTS CELLS ALLOT  CREATE KD #BOLTS 2* CELLS ALLOT
: GET ( i a -- v )  SWAP CELLS + @ ;
: PUT ( v i a -- )  SWAP CELLS + ! ;
: KDX ( i -- a )  2* CELLS KD + ;                \ where bolt i was drawn (x, y)
: BOLT ( x y -- )                                \ a bolt from x y toward the ship
  #BOLTS 0 DO I KY GET 0= IF
    16 * I KY PUT  DUP 16 * I KX PUT
    SX @ 6 + SWAP - 40 * 150 / I KV PUT  -1 I KDX !  UNLOOP EXIT
  THEN LOOP 2DROP ;
: SHIP-HIT? ( x y -- flag )  SHIP-Y 2 + - 10 U<  SWAP SX @ - 13 U<  AND ;
VARIABLE HURT
: CRASH ( -- )
  NO-SHIP  0 SHIP-ON !  SX @ 6 + SHIP-Y 5 + 2DUP BLAST  2DUP 8 - SWAP 7 - SWAP BLAST  8 - SWAP 7 + SWAP BLAST
  120 300 SCREEN-BEEP  -1 LIVES +!  SHOW-LIVES  44 HURT ! ;
VARIABLE BI                                     \ the bolt being moved
: UNDRAW ( -- )  BI @ KDX @ 0< 0= IF BI @ KDX 2@ 2 2 CLEAR-BOX THEN ;
: HITS ( x y -- )                                \ the bolt at x y against the ship
  SHIP-ON @ HURT @ 0= AND IF 2DUP SHIP-HIT? IF
    2 2 CLEAR-BOX  0 BI @ KY PUT  CRASH  EXIT THEN THEN 2DROP ;
: BOLT-STEP ( i -- )
  BI !  UNDRAW
  BI @ KV GET BI @ KX GET + BI @ KX PUT  40 BI @ KY GET + BI @ KY PUT
  BI @ KX GET 16 /  BI @ KY GET 16 /
  OVER 234 U< OVER 232 < AND 0= IF 2DROP 0 BI @ KY PUT EXIT THEN
  2DUP BI @ KDX 2!  2DUP 2 2 TICK @ 1 AND IF 12 ELSE 14 THEN RECT  HITS ;
: BOLTS ( -- )  #BOLTS 0 DO I KY GET IF I BOLT-STEP THEN LOOP ;

\ ---- the player's shots ----
2 CONSTANT #SHOTS
CREATE BXS #SHOTS CELLS ALLOT  CREATE BYS #SHOTS CELLS ALLOT
VARIABLE FIRE-T
: FIRE ( -- )
  FIRE-T @ SHIP-ON @ 0= OR IF EXIT THEN
  #SHOTS 0 DO I BYS GET 0= IF
    SX @ 6 + I BXS PUT  SHIP-Y 4 - I BYS PUT  5 FIRE-T !  1400 12 SCREEN-BEEP  UNLOOP EXIT
  THEN LOOP ;
: TURRET-HIT? ( x y i -- flag )  >R  62 - 16 U<  SWAP R> CELLS TURRET-X + @ - 12 U<  AND ;
: STRIKE ( x y -- hit? )                         \ what a shot at x y hits
  #TURRETS 0 DO  I TURRET-HP + C@ IF  2DUP I TURRET-HIT? IF
    2DROP  I TURRET-HP + C-1  50 ADD  900 20 SCREEN-BEEP
    I TURRET-HP + C@ 0= IF  I CELLS TURRET-X + @ 6 + 66 BLAST  500 ADD  200 200 SCREEN-BEEP  THEN
    I TURRET  UNLOOP -1 EXIT
  THEN THEN LOOP
  OPEN @ 14 < 0= IF  2DUP 64 - 14 U<  SWAP 108 - 20 U< AND IF
    2DROP  -1 CORE-HP +!  100 ADD  600 20 SCREEN-BEEP  -1 EXIT THEN THEN
  OVER 58 - 120 U< OVER 78 < AND >R  SWAP 8 - 220 U< SWAP 60 < AND R> OR ;   \ the hull stops a shot
: SHOTS ( -- )
  FIRE-T @ IF -1 FIRE-T +! THEN
  #SHOTS 0 DO I BYS GET IF
    I BXS GET I BYS GET 1 5 CLEAR-BOX            \ the old place is always below the hull
    I BYS GET 8 - I BYS PUT
    I BYS GET 2 < IF 0 I BYS PUT ELSE
      I BXS GET I BYS GET STRIKE IF 0 I BYS PUT ELSE I BXS GET I BYS GET 1 5 14 RECT THEN
    THEN
  THEN LOOP ;

\ ---- the battle ----
: TURRETS-LEFT ( -- n )  0 #TURRETS 0 DO I TURRET-HP + C@ IF 1+ THEN LOOP ;
: ENEMY-FIRE ( -- )
  #TURRETS 0 DO  I TURRET-HP + C@ IF
    I TURRET-T + C-1  I TURRET-T + C@ 0= IF
      I CELLS TURRET-X + @ 6 + 74 BOLT  50 RND 40 + I TURRET-T + C!  300 15 SCREEN-BEEP
    THEN
  THEN LOOP
  TURRETS-LEFT 0= OPEN @ 14 < 0= AND TICK @ 31 AND 0= AND IF
    112 76 BOLT  124 76 BOLT  118 76 BOLT  THEN ;
: OPENING ( -- )                                 \ when the turrets are gone, the armor slides away
  TURRETS-LEFT IF EXIT THEN  OPEN @ 14 < IF 1 OPEN +! ARMOR THEN  CORE ;
\ the pilot
: MIDDLE ( -- x|-1 )                             \ the target: a turret, or the core
  -1  #TURRETS 0 DO I TURRET-HP + C@ IF DROP I CELLS TURRET-X + @ 6 + LEAVE THEN LOOP
  DUP 0< OPEN @ 14 < 0= AND IF DROP 118 THEN ;
: DANGER ( -- dir )
  0 #BOLTS 0 DO I KY GET IF I KY GET 16 / 140 > IF
    I KX GET 16 / SX @ 6 + -  DUP ABS 12 < IF NIP 0< IF 1 ELSE -1 THEN
      SX @ 24 < IF DROP 1 THEN  SX @ 196 > IF DROP -1 THEN  ELSE DROP THEN
  THEN THEN LOOP ;
: AUTOPILOT ( -- c )
  DANGER ?DUP IF 0< IF [CHAR] a ELSE [CHAR] d THEN EXIT THEN
  MIDDLE DUP 0< IF DROP 0 EXIT THEN  SX @ 6 + -
  DUP 4 > IF DROP [CHAR] d EXIT THEN  -4 < IF [CHAR] a EXIT THEN  BL ;
: STEER ( c -- )
  CASE  [CHAR] a OF -28 SVX +! ENDOF  [CHAR] d OF 28 SVX +! ENDOF  BL OF FIRE ENDOF  ENDCASE ;
: PILOT ( -- )
  BEGIN KEY-LOWER ?DUP WHILE
    DUP [CHAR] q = IF DROP -1 QUIT? ! EXIT THEN
    DEMO @ IF DROP HI @ CHAIN NOVA THEN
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
: NO-BOLTS ( -- )  #BOLTS 0 DO I KY GET IF I BI ! UNDRAW THEN 0 I KY PUT LOOP ;
: BOOM ( -- )  200 RND 18 +  60 RND 10 +  BLAST  100 RND 80 + 30 SCREEN-BEEP ;
: OPEN-SKY ( -- )  0 0 FIELD 90 0 RECT  #STARS 0 DO I STAR-Y + C@ 90 < IF I STAR THEN LOOP ;
: FINALE ( -- )                                  \ the core is hit for the last time
  NO-BOLTS  -1 DYING !
  40 0 DO  I 3 MOD 0= IF BOOM THEN  BLASTS FRAME  LOOP
  OPEN-SKY  2000 ADD  S" THE CORE IS DOWN" S" BONUS 2000" BANNER  60 WAIT ;
: INTRO ( -- )
  0 SCREEN-CLEAR  PANEL  PANEL-SHIP  SHOW-SCORE  SHOW-LIVES  MAKE-STARS  MOTHERSHIP
  S" STAGE 3" S" DESTROY THE MOTHERSHIP" BANNER  FRAME  40 WAIT  0 118 FIELD 32 CLEAR-BOX
  -1 SHIP-ON !  108 SX !  1728 SXF !  0 SVX !  SHIP  MS-TICKS T0 ! ;
: PLAY ( -- )
  BEGIN
    PILOT  QUIT? @ IF EXIT THEN
    MOVE-SHIP  SHOTS  BOLTS  ENEMY-FIRE  OPENING  BLASTS  RECOVER
    FRAME
  CORE-HP @ 1 < UNTIL ;
: SETUP ( -- )
  #TURRETS 0 DO 3 I TURRET-HP + C!  40 RND 20 + I TURRET-T + C! LOOP
  #BLASTS 0 DO 0 I ET + C! LOOP  #SHOTS 0 DO 0 I BYS PUT LOOP  #BOLTS 0 DO 0 I KY PUT LOOP
  0 OPEN !  10 CORE-HP !  0 HURT !  0 FIRE-T !  0 DYING ! ;
: MAIN ( hi score lives demo -- )
  ARRIVE SETUP  INTRO PLAY  QUIT? @ IF EXIT THEN  FINALE
  STATE CHAIN NOVA-END ;
END-MODULE
