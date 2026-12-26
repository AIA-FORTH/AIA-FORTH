\ 8 queens: count the solutions, recursive row by row
CREATE Q 8 CELLS ALLOT
VARIABLE CNT
VARIABLE RW
: SAFE? ( c row -- f )
  RW !
  RW @ 0 ?DO
    DUP I CELLS Q + @ = IF DROP FALSE UNLOOP EXIT THEN
    DUP I CELLS Q + @ - ABS RW @ I - = IF DROP FALSE UNLOOP EXIT THEN
  LOOP DROP TRUE ;
: SOLVE-ROW ( row -- )
  DUP 8 = IF DROP 1 CNT +! EXIT THEN
  8 0 ?DO
    I OVER SAFE? IF I OVER CELLS Q + ! DUP 1+ RECURSE THEN
  LOOP DROP ;
: SOLVE ( -- n )
  0 CNT !
  0 SOLVE-ROW
  CNT @ ;
