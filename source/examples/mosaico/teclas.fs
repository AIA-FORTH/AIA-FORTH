\ teclas.fs - as duas teclas de toque da placa de interacao do ESP-Mosaico (11/12/2026)
\ Placa de interacao no encaixe da DIREITA. Sem toque: LEDs vermelho fraco; dedo na tecla de baixo (11):
\ verde; dedo na tecla de cima (10): azul. Roda 90 s. Testado na placa pelo autor em 11/12/2026.
NEEDS RGB
NEEDS TOUCH

6 38 RGB-SETUP
: KEY-COLOR ( -- r g b )
  11 TOUCH@ IF 0 255 0 EXIT THEN
  10 TOUCH@ IF 0 0 255 EXIT THEN
  40 0 0 ;
: FILL ( r g b -- )
  6 0 DO 2 PICK 2 PICK 2 PICK I RGB! LOOP DROP DROP DROP RGB-SHOW ;
: KEYS-DEMO ( -- )
  MS-TICKS 90000 +
  BEGIN KEY-COLOR FILL 50 MS DUP MS-TICKS - 0< UNTIL
  DROP RGB-OFF TOUCH-OFF ;
KEYS-DEMO
