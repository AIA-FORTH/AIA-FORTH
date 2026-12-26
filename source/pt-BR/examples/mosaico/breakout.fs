\ BREAKOUT da tela virtual, sem mudar nada, no ESP-Mosaico (10/12/2026).
\ Toque: terco esquerdo move para a esquerda, terco direito para a direita, centro comeca.
\ BREAKOUT: o comeco de um jogo de rebater e quebrar tijolos, na tela virtual.
\ Precisa do modulo SCREEN instalado. Teclas na janela da tela: a e d movem, q sai.
NEEDS SCREEN
VARIABLE BX  VARIABLE BY  VARIABLE DX  VARIABLE DY
VARIABLE PX  VARIABLE PONTOS  VARIABLE VIDAS
CREATE TIJOLOS 40 ALLOT                 \ 4 linhas x 10 colunas: 1 = inteiro
: TIJOLO  ( i -- a )  TIJOLOS + ;
: TIJOLO-XY  ( i -- x y )  DUP 10 MOD 32 * 1+  SWAP 10 / 12 * 30 + ;
: TIJOLO-PINTA  ( i cor -- )  >R TIJOLO-XY 30 10 R> SCREEN-RECT ;
: TIJOLOS-NOVOS  ( -- )  40 0 DO 1 I TIJOLO C!  I DUP 10 / 9 + TIJOLO-PINTA LOOP ;
: RAQUETE  ( cor -- )  >R PX @ 220 40 6 R> SCREEN-RECT ;
: BOLA  ( cor -- )  >R BX @ BY @ 6 6 R> SCREEN-RECT ;
: PLACAR  ( -- )
  0 0 320 12 0 SCREEN-RECT
  4 2 S" PONTOS" 15 SCREEN-TEXT  60 2 PONTOS @ 0 <# #S #> 14 SCREEN-TEXT
  200 2 S" VIDAS" 15 SCREEN-TEXT  250 2 VIDAS @ 0 <# #S #> 14 SCREEN-TEXT ;
\ a bola bateu num tijolo? (procura pelo centro da bola)
: BATEU?  ( -- )
  BY @ 3 + 30 - DUP 0< OVER 47 > OR IF DROP EXIT THEN
  12 /  BX @ 3 + 32 / DUP 9 > IF 2DROP EXIT THEN
  SWAP 10 * +  DUP TIJOLO C@ 0= IF DROP EXIT THEN
  0 OVER TIJOLO C!  0 TIJOLO-PINTA  1200 25 SCREEN-BEEP
  DY @ NEGATE DY !  10 PONTOS +!  PLACAR ;
: RAQUETE?  ( -- )
  BY @ 214 > BY @ 222 < AND DY @ 0> AND IF
    BX @ 3 + PX @ - DUP 0< 0= SWAP 40 < AND IF
      600 25 SCREEN-BEEP
      DY @ NEGATE DY !  BX @ PX @ 20 + - 5 / DX !  DX @ 0= IF 1 DX ! THEN
    THEN
  THEN ;
: ANDA  ( -- )
  BX @ DX @ + DUP 0 < OVER 314 > OR IF DX @ NEGATE DX ! THEN DROP
  BY @ DY @ + 14 < IF DY @ NEGATE DY ! THEN
  BX @ DX @ + BX !  BY @ DY @ + BY ! ;
: NOVA-BOLA  ( -- )  160 BX ! 150 BY ! 3 DX ! -4 DY ! ;
\ todas as teclas que chegaram desde o quadro anterior (sem fila: a raquete responde na hora)
: TECLA  ( -- sai? )
  0 0                                   ( sai? passo )
  BEGIN SCREEN-KEY ?DUP WHILE
    DUP [CHAR] a = IF ROT ROT 24 - ROT THEN
    DUP [CHAR] d = IF ROT ROT 24 + ROT THEN
    DUP [CHAR] q = IF ROT DROP TRUE ROT ROT THEN
    DROP
  REPEAT
  ?DUP IF 0 RAQUETE PX @ + 0 MAX 280 MIN PX ! 7 RAQUETE THEN ;
\ espera ESPACO (comeca) ou q (sai); devolve verdadeiro para jogar
: ESPERA  ( -- joga? )
  BEGIN SCREEN-KEY
    DUP BL = IF DROP TRUE EXIT THEN
    [CHAR] q = IF FALSE EXIT THEN
    20 MS
  AGAIN ;
: PARTIDA  ( -- )
  0 SCREEN-CLEAR  0 PONTOS ! 3 VIDAS !  140 PX !
  TIJOLOS-NOVOS  PLACAR  7 RAQUETE  NOVA-BOLA
  BEGIN
    0 BOLA  ANDA  BATEU?  RAQUETE?
    BY @ 236 > IF 150 300 SCREEN-BEEP -1 VIDAS +! PLACAR NOVA-BOLA THEN
    14 BOLA  SCREEN-SHOW  25 MS
    TECLA  VIDAS @ 0= OR  PONTOS @ 400 = OR
  UNTIL ;
: MAIN  ( -- )
  0 SCREEN-CLEAR
  110 100 S" BREAKOUT" 14 SCREEN-TEXT
  60 130 S" ESPACO comeca   setas movem   q sai" 15 SCREEN-TEXT  SCREEN-SHOW
  BEGIN ESPERA WHILE
    PARTIDA
    100 110 S" FIM DE JOGO" 15 SCREEN-TEXT
    50 130 S" ESPACO joga de novo   q sai" 15 SCREEN-TEXT  SCREEN-SHOW
  REPEAT ;
MAIN
