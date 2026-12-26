\ PRIMES: a measuring tool. Counts the prime numbers up to 20000 and shows the time.
MODULE PRIMES
: PRIME?  ( n -- flag )  DUP 2 < IF DROP FALSE EXIT THEN
  TRUE SWAP DUP 2 ?DO DUP I MOD 0= IF NIP FALSE SWAP LEAVE THEN LOOP DROP ;
: COUNT-PRIMES  ( n -- count )  0 SWAP 0 DO I PRIME? IF 1+ THEN LOOP ;
: MAIN  ( -- )
  ." PRIMES: counting up to 20000..." CR
  MS-TICKS 20000 COUNT-PRIMES MS-TICKS ROT -
  SWAP . ." primes in " . ." ms" ;
END-MODULE
