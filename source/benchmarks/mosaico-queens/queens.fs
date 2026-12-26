\ Q8: eight queens, all 92 solutions. The same method as queens.lua.
CREATE Q8 8 CELLS ALLOT
VARIABLE SOL
: SAFE? ( r c -- f )
  OVER 0 ?DO
    I CELLS Q8 + @ OVER - ABS
    DUP 0= SWAP 3 PICK I - = OR IF 2DROP UNLOOP FALSE EXIT THEN
  LOOP 2DROP TRUE ;
: FOUND ( -- ) 1 SOL +! ;
: TRY ( r -- )
  DUP 8 = IF DROP FOUND EXIT THEN
  8 0 DO
    DUP I SAFE? IF I OVER CELLS Q8 + ! DUP 1+ RECURSE THEN
  LOOP DROP ;
: SOLVE ( -- ) 0 SOL ! 0 TRY ;
: Q8-BENCH ( n -- ) MS-TICKS SWAP 0 DO SOLVE LOOP MS-TICKS SWAP - . SOL @ . ;
