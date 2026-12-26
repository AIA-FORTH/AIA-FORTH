\ PEERS: distributed processing in Forth (13.BE, 9 Dec 2026), on top of the PEER extension.
\ This module is the part that SERVES: the board announces its name and runs the words the others ask for.
\ Every board in the group loads this one. A board that also CALLS the others (REMOTE) then loads the module
\ PEERS-CALL. So the small board (C3, 32 KB of Forth memory) stays next to the device and only
\ serves; the board with more memory calls and decides.
\ The group password goes in once per board: S" password" PEER-KEY. Without the extension: NEEDS PEER stops with -311.
\
\   PEER-NAME ( a n -- )     the name of this board (up to 16 letters); without it: P- and the end of the MAC
\   PEERS-ON ( channel -- )  turns the radio on (0 = current channel), announces and starts serving in IDLE-HOOK
\   PEERS-OFF ( -- )         stops serving and turns the radio off
\ The requested word runs protected (CATCH); its error goes back to the caller with the same code.
\ A request that arrives while another one runs returns -296. A word that takes more from the stack than it got: -4.
MODULE PEERS
NEEDS PEER

\ bytes on the wire: little-endian, 32 bits
: PEER-L!  ( x a -- )  4 0 DO 2DUP C! SWAP 8 RSHIFT SWAP 1+ LOOP 2DROP ;
: PEER-L@  ( a -- x )  0 SWAP 4 + 4 0 DO 1- DUP C@ ROT 8 LSHIFT OR SWAP LOOP DROP ;

CREATE PEER-ME 17 ALLOT  0 PEER-ME C!
CREATE PEER-RX  78 ALLOT                \ what arrived
CREATE PEER-OUT 78 ALLOT                \ announcement and reply
CREATE PEER-WORD 33 ALLOT
VARIABLE PEER-RX#  VARIABLE PEER-FROM  VARIABLE PEER-KIND  VARIABLE PEER-LAST-ANN
VARIABLE PEER-BUSY  VARIABLE PEER-CID  VARIABLE PEER-N  VARIABLE PEER-XT  VARIABLE PEER-D0
VARIABLE PEER-ALSO  0 PEER-ALSO !      \ xt that PEERS-CALL puts here (0 = only serves)

\ announcement: [wants a reply?] [counted name] [counted board]
: (PEER-ANNOUNCE)  ( ask? -- )
  PEER-OUT C!
  PEER-ME PEER-OUT 1+ PEER-ME C@ 1+ MOVE
  PEER-OUT 2 + PEER-ME C@ +
  DUP 1+ 16 PEER-BOARD  2DUP SWAP C! NIP
  PEER-ME C@ + 3 +
  PEER-OUT SWAP 0 1 PEER-SEND
  MS-TICKS PEER-LAST-ANN ! ;

\ request: [id] [n] [n numbers] [word name]; reply: [id] [code] [n] [n numbers]
: (PEER-FIND)  ( -- 0 | -13 )
  PEER-RX 4 + C@ PEER-N !
  PEER-N @ 16 > IF -13 EXIT THEN
  PEER-RX# @ 5 - PEER-N @ 4 * -
  DUP 1 32 WITHIN 0= IF DROP -13 EXIT THEN
  DUP PEER-WORD C!  PEER-RX 5 + PEER-N @ 4 * + PEER-WORD 1+ ROT MOVE
  PEER-WORD FIND 0= IF DROP -13 EXIT THEN  PEER-XT ! 0 ;
: (PEER-CLEAN)  ( -- )  BEGIN DEPTH PEER-D0 @ > WHILE DROP REPEAT  0 PEER-N ! ;
: (PEER-EXEC)  ( -- code )
  DEPTH PEER-D0 !
  PEER-N @ 0 ?DO PEER-RX 5 + I 4 * + PEER-L@ LOOP
  PEER-XT @ CATCH
  ?DUP IF PEER-XT ! (PEER-CLEAN) PEER-XT @ EXIT THEN
  DEPTH PEER-D0 @ - PEER-N !
  PEER-N @ 0< IF 0 PEER-N ! -4 EXIT THEN
  PEER-N @ 16 > IF (PEER-CLEAN) -298 EXIT THEN
  PEER-N @ 0 ?DO PEER-OUT 9 + PEER-N @ 1- I - 4 * + PEER-L! LOOP 0 ;
: (PEER-ANSWER)  ( code p# -- )
  >R  PEER-CID @ PEER-OUT PEER-L!  PEER-OUT 4 + PEER-L!  PEER-N @ PEER-OUT 8 + C!
  PEER-OUT PEER-N @ 4 * 9 + R> 3 PEER-SEND ;
: (PEER-ON-CALL)  ( -- )
  PEER-RX PEER-L@ PEER-CID !
  PEER-BUSY @ IF 0 PEER-N ! -296 PEER-FROM @ (PEER-ANSWER) EXIT THEN
  PEER-FROM @ PEER-CID @ 2>R  -1 PEER-BUSY !
  0 PEER-N !  (PEER-FIND) ?DUP 0= IF (PEER-EXEC) THEN
  0 PEER-BUSY !  2R> PEER-CID ! (PEER-ANSWER) ;

: (PEER-STEP)  ( -- f )
  PEER-RX 78 PEER-RECV
  DUP 0= IF 2DROP DROP 0 EXIT THEN
  PEER-KIND ! PEER-FROM ! PEER-RX# !
  PEER-ALSO @ ?DUP IF EXECUTE THEN
  PEER-KIND @ 1 = IF PEER-RX C@ IF 0 (PEER-ANNOUNCE) THEN THEN
  PEER-KIND @ 2 = IF (PEER-ON-CALL) THEN  -1 ;
\ the service: stays in IDLE-HOOK (prompt, MS, PAUSE); announces again every 10 s
: PEER-SERVE  ( -- )
  8 0 DO (PEER-STEP) 0= IF LEAVE THEN LOOP
  MS-TICKS PEER-LAST-ANN @ - 10000 > IF 0 (PEER-ANNOUNCE) THEN ;

: PEER-NAME  ( a n -- )
  16 MIN DUP PEER-ME C! PEER-ME 1+ SWAP MOVE
  IDLE-HOOK @ ['] PEER-SERVE = IF 0 (PEER-ANNOUNCE) THEN ;
: (PEER-DEFAULT-NAME)  ( -- )
  -1 PAD PEER-MAC  BASE @ >R HEX
  PAD 4 + C@ 8 LSHIFT PAD 5 + C@ OR 0 <# # # # # [CHAR] - HOLD [CHAR] P HOLD #>
  R> BASE !  PEER-NAME ;
: PEERS-ON  ( channel -- )
  PEER-START  PEER-ME C@ 0= IF (PEER-DEFAULT-NAME) THEN
  0 PEER-BUSY !  ['] PEER-SERVE IDLE-HOOK !  1 (PEER-ANNOUNCE) ;
: PEERS-OFF  ( -- )  0 IDLE-HOOK !  PEER-STOP ;
END-MODULE
