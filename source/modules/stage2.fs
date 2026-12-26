\ STAGE2: the second external test module (10 Nov 2026): another program, in the same
\ memory space that STAGE1 used.
MODULE STAGE2
CREATE S2-TAB 64 CELLS ALLOT
: S2-FILL  ( -- )  64 0 DO I I * S2-TAB I CELLS + ! LOOP ;
: S2-LARGEST  ( -- n )  0 64 0 DO S2-TAB I CELLS + @ MAX LOOP ;
: S2-REPEAT   ( n -- )  0 DO S2-FILL LOOP ;
: RUN-STAGE2  ( -- )
  ." STAGE2: table, largest=" S2-FILL S2-LARGEST . CR
  5000 S2-REPEAT ." done" ;
: MAIN  ( -- )  RUN-STAGE2 ;
END-MODULE
