\ STAGE1: an external test module (10 Nov 2026). It comes from outside the board, as text;
\ the board compiles it to native code, stores it, then loads and unloads it with OVERLAY.
MODULE STAGE1
VARIABLE S1-TOTAL
: S1-SUM   ( n -- sum )  0 SWAP 0 DO I + LOOP ;
: S1-BAR  ( n -- )  0 ?DO [CHAR] # EMIT LOOP ;
: RUN-STAGE1  ( -- )
  ." STAGE1: counter" 5 0 DO SPACE I . LOOP CR
  20 S1-BAR CR
  1000000 S1-SUM DUP S1-TOTAL ! ." sum=" . ;
: MAIN  ( -- )  RUN-STAGE1 ;
END-MODULE
