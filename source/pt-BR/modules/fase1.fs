\ FASE1: modulo externo de prova (10/11/2026). Vem de fora da placa, como texto;
\ a placa compila para nativo, guarda, e depois carrega e descarrega com OVERLAY.
MODULE FASE1
VARIABLE F1-TOTAL
: F1-SOMA   ( n -- soma )  0 SWAP 0 DO I + LOOP ;
: F1-BARRA  ( n -- )  0 ?DO [CHAR] # EMIT LOOP ;
: RUN-FASE1  ( -- )
  ." FASE1: contador" 5 0 DO SPACE I . LOOP CR
  20 F1-BARRA CR
  1000000 F1-SOMA DUP F1-TOTAL ! ." soma=" . ;
: MAIN  ( -- )  RUN-FASE1 ;
END-MODULE
