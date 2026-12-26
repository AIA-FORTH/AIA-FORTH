\ PRIMOS: ferramenta de medida. Conta os numeros primos ate 20000 e mostra o tempo.
MODULE PRIMOS
: PRIMO?  ( n -- flag )  DUP 2 < IF DROP FALSE EXIT THEN
  TRUE SWAP DUP 2 ?DO DUP I MOD 0= IF NIP FALSE SWAP LEAVE THEN LOOP DROP ;
: CONTA-PRIMOS  ( n -- quantos )  0 SWAP 0 DO I PRIMO? IF 1+ THEN LOOP ;
: MAIN  ( -- )
  ." PRIMOS: contando ate 20000..." CR
  MS-TICKS 20000 CONTA-PRIMOS MS-TICKS ROT -
  SWAP . ." primos em " . ." ms" ;
END-MODULE
