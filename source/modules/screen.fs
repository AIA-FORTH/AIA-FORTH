\ SCREEN: tela virtual de 320 x 240 (11/11/2026). A placa manda ordens de desenho
\ pela serial e o editor AIA-FORTH desenha numa janela (Exibir > Tela). Cores de 0 a 15.
\ Teclas da janela da tela chegam pela serial: a (esquerda), d (direita), espaco, q.
\ Em Forth puro: nada no firmware. Instalar uma vez: INSTALL SCREEN.
\ 23/11/2026: as ordens vao em binario curto, no estilo do AIA-BYTE (um retangulo:
\ 7 bytes no lugar de ~34, e sem converter 5 numeros em texto). Um byte de 1 a 5 diz a
\ ordem; os dados vao em bytes com o bit 7 ligado (7 bits cada): um byte perdido nao
\ desalinha o resto. Antes eram marcas de texto (ESC ] 777 ; aia:tela;... BEL); o
\ editor entende as duas.
MODULE SCREEN
\ n -- n/128 : manda os 7 bits de baixo, com o bit 7 ligado
: (B7)   ( n -- n' )  DUP 127 AND 128 OR EMIT 7 RSHIFT ;
\ x y cor -- : posicao e cor em 3 bytes (x | y<<9 | cor<<17)
: (XYC)  ( x y cor -- )
  15 AND 17 LSHIFT >R  0 MAX 255 AND 9 LSHIFT SWAP 0 MAX 511 AND OR R> OR  (B7) (B7) (B7) DROP ;
VARIABLE (SX)  VARIABLE (SY)  VARIABLE (SW)  VARIABLE (SH)
\ cor -- : pinta a tela inteira
: SCREEN-CLEAR  ( cor -- )  2 EMIT 15 AND 128 OR EMIT ;
\ x y w h cor -- : retangulo cheio; o que sai da tela e cortado
: SCREEN-RECT  ( x y w h cor -- )
  >R  (SH) ! (SW) ! (SY) ! (SX) !
  (SX) @ 0< IF (SX) @ (SW) +! 0 (SX) ! THEN
  (SY) @ 0< IF (SY) @ (SH) +! 0 (SY) ! THEN
  (SW) @ 320 (SX) @ - MIN (SW) !
  (SH) @ 240 (SY) @ - MIN (SH) !
  (SW) @ 0> (SH) @ 0> AND 0= IF R> DROP EXIT THEN
  1 EMIT  (SX) @ (SY) @ R> (XYC)  (SW) @ (SH) @ 9 LSHIFT OR (B7) (B7) (B7) DROP ;
\ x y a n cor -- : texto (ate 127 letras)
: SCREEN-TEXT  ( x y a n cor -- )
  >R 2SWAP R> 4 EMIT (XYC)
  127 MIN DUP 128 OR EMIT  0 ?DO DUP I + C@ 128 OR EMIT LOOP DROP ;
\ -- : mostra o que foi desenhado
: SCREEN-SHOW  ( -- )  3 EMIT ;
\ frequencia ms -- : um bip no alto-falante do PC (o editor toca, sem parar o jogo)
: SCREEN-BEEP  ( hz ms -- )  5 EMIT SWAP (B7) (B7) (B7) DROP (B7) (B7) DROP ;
\ -- tecla|0 : a tecla da janela da tela, se houver (nao espera)
: SCREEN-KEY  ( -- c )  KEY? IF KEY ELSE 0 THEN ;
END-MODULE
