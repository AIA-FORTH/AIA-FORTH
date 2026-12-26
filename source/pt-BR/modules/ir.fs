\ IR: infravermelho em Forth, sobre a extensao RMT (02/12/2026). Vale em toda placa com RMT
\ (C3, ESP32, Nano RP2040 Connect): as palavras RMT-* sao as mesmas em todas.
\ Precisa de um LED infravermelho (com transistor) num pino e, para aprender, um receptor
\ (TSOP/VS1838) noutro. Os pinos vem do bloco 0 do projeto, nunca daqui.
\ Placa sem RMT no firmware: o NEEDS RMT para a carga com -311.
\
\ O quadro fica em IR-BUF: celulas com microssegundos, +alto (LED piscando) e -baixo (apagado).
\   IR-TX  ( hz duty% pino -- )      prepara o envio (38000 33 para NEC, 36000 33 para RC5)
\   IR-SEND ( -- )                   manda o quadro de IR-BUF uma vez
\   IR-REPEAT ( n periodo-ms -- )    manda n vezes, um a cada periodo-ms (cede a vez enquanto espera)
\   IR-NEC-FRAME ( endereco comando -- )  monta um quadro NEC (TV, ar-condicionado, som...)
\   IR-NEC-SEND  ( endereco comando -- )  monta e manda
\   IR-RC5-FRAME ( endereco comando -- )  monta um quadro RC5 (Philips); IR-RC5-TOGGLE depois de cada tecla
\   IR-LEARN ( fim-us pino ms -- n )  espera um quadro de um controle por ate ms; n = celulas (0 = nada)
\   IR-NEC-DECODE ( -- endereco comando -1 | 0 )   le o quadro de IR-BUF como NEC
\   IR-SHOW ( -- )                   mostra o quadro de IR-BUF
MODULE IR
NEEDS RMT
128 CONSTANT IR-MAX
VARIABLE IR-SIZE
CREATE IR-BUF IR-MAX CELLS ALLOT
: IR-CLEAR  ( -- )  0 IR-SIZE ! ;
: IR-LAST  ( -- a )  IR-BUF IR-SIZE @ 1- CELLS + ;
: IR+  ( us -- )                       \ acrescenta um nivel; mesmo nivel do anterior: soma
  IR-SIZE @ IF DUP IR-LAST @ XOR 0< 0= IF IR-LAST +! EXIT THEN THEN
  IR-SIZE @ IR-MAX < 0= IF -298 THROW THEN
  IR-BUF IR-SIZE @ CELLS + !  1 IR-SIZE +! ;
: IR-TX  ( hz duty pino -- )  RMT-TX-SETUP ;
: IR-SEND  ( -- )  IR-BUF IR-SIZE @ RMT-SEND ;
: IR-REPEAT  ( n periodo-ms -- )
  SWAP 0 ?DO  MS-TICKS IR-SEND  BEGIN MS-TICKS OVER - 2 PICK < WHILE PAUSE REPEAT DROP  LOOP DROP ;

\ NEC: 9 ms aceso, 4,5 ms apagado, 32 bits (endereco, ~endereco, comando, ~comando),
\ cada bit 560 us aceso e 560 (0) ou 1690 (1) apagado, o menos significativo primeiro.
: NEC-BIT  ( f -- )  560 IR+  IF -1690 ELSE -560 THEN IR+ ;
: NEC-BYTE  ( b -- )  8 0 DO DUP I RSHIFT 1 AND NEC-BIT LOOP DROP ;
: IR-NEC-FRAME  ( endereco comando -- )
  IR-CLEAR  9000 IR+ -4500 IR+
  SWAP 255 AND DUP NEC-BYTE 255 XOR NEC-BYTE
  255 AND DUP NEC-BYTE 255 XOR NEC-BYTE
  560 IR+ ;
: IR-NEC-SEND  ( endereco comando -- )  IR-NEC-FRAME IR-SEND ;

\ RC5: 14 bits em Manchester, meio bit de 889 us; 1 = apagado e aceso, 0 = aceso e apagado.
VARIABLE RC5-TOGGLE
: RC5-HALF  ( f -- )  IF 889 ELSE -889 THEN  IR-SIZE @ 0= OVER 0< AND IF DROP EXIT THEN  IR+ ;
: RC5-BIT  ( f -- )  IF 0 RC5-HALF -1 RC5-HALF ELSE -1 RC5-HALF 0 RC5-HALF THEN ;
: IR-RC5-FRAME  ( endereco comando -- )
  63 AND SWAP 31 AND 6 LSHIFT OR  RC5-TOGGLE @ 1 AND 11 LSHIFT OR  3 12 LSHIFT OR
  IR-CLEAR  14 0 DO DUP 13 I - RSHIFT 1 AND RC5-BIT LOOP DROP ;
: IR-RC5-TOGGLE  ( -- )  RC5-TOGGLE @ 1 XOR RC5-TOGGLE ! ;

\ Aprender: o receptor entrega o sinal invertido (aceso = negativo); o decodificador usa o valor absoluto.
: IR-LEARN  ( fim-us pino ms -- n )
  >R RMT-RX-SETUP RMT-LISTEN  IR-CLEAR  MS-TICKS
  BEGIN DUP MS-TICKS SWAP - R@ <  IR-SIZE @ 0= AND WHILE
    IR-BUF IR-MAX RMT-READ IF IR-SIZE ! ELSE DROP THEN  PAUSE
  REPEAT DROP R> DROP  RMT-RX-OFF  IR-SIZE @ ;
: IR@  ( i -- us )  CELLS IR-BUF + @ ABS ;
: NEAR?  ( us alvo -- f )  TUCK - ABS SWAP 4 / < ;          \ ate 25% de diferenca
: IR-NEC-DECODE  ( -- endereco comando -1 | 0 )
  IR-SIZE @ 67 < IF 0 EXIT THEN
  0 IR@ 9000 NEAR?  1 IR@ 4500 NEAR? AND 0= IF 0 EXIT THEN
  0  32 0 DO  I 2* 3 + IR@ 1000 > 1 AND I LSHIFT OR  LOOP
  DUP 16 RSHIFT 255 AND  OVER 24 RSHIFT 255 AND  XOR 255 <> IF DROP 0 EXIT THEN
  DUP 16 RSHIFT 255 AND >R
  DUP 255 AND SWAP 8 RSHIFT 255 AND
  2DUP XOR 255 = IF DROP ELSE 8 LSHIFT OR THEN  R> -1 ;
: IR-SHOW  ( -- )  IR-SIZE @ 0 ?DO IR-BUF I CELLS + @ . LOOP CR ;
END-MODULE
