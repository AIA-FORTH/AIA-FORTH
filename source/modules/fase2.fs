\ FASE2: segundo modulo externo de prova (10/11/2026): outro programa, no mesmo
\ espaco de memoria que a FASE1 ocupou.
MODULE FASE2
CREATE F2-TAB 64 CELLS ALLOT
: F2-ENCHE  ( -- )  64 0 DO I I * F2-TAB I CELLS + ! LOOP ;
: F2-MAIOR  ( -- n )  0 64 0 DO F2-TAB I CELLS + @ MAX LOOP ;
: F2-GIRA   ( n -- )  0 DO F2-ENCHE LOOP ;
: RUN-FASE2  ( -- )
  ." FASE2: tabela, maior=" F2-ENCHE F2-MAIOR . CR
  5000 F2-GIRA ." pronto" ;
: MAIN  ( -- )  RUN-FASE2 ;
END-MODULE
