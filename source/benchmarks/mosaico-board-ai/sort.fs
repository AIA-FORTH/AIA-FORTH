\ ai_sort.fs: pseudo-random fill + insertion sort, item at index 100
CREATE Q 200 CELLS ALLOT
VARIABLE KV
: FILLQ ( -- )
  1 200 0 DO
    1103 * 12345 + 65535 AND
    DUP I CELLS Q + !
  LOOP DROP ;
: SORT ( -- )
  200 1 DO
    I CELLS Q + @ KV !
    I
    BEGIN DUP 0 > IF DUP 1- CELLS Q + @ KV @ > ELSE FALSE THEN
    WHILE DUP 1- CELLS Q + @ OVER CELLS Q + ! 1-
    REPEAT
    CELLS Q + KV @ SWAP !
  LOOP ;
: SOLVE ( -- n )
  FILLQ SORT 100 CELLS Q + @ ;
