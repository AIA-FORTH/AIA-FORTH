\ touch-keys.fs - the two touch keys of the ESP-Mosaico interaction board (11 Dec 2026)
\ Interaction board in the RIGHT connector. No touch: LEDs dim red; finger on the lower key (11):
\ green; finger on the upper key (10): blue. Runs for 90 s. Tested on the board by the author on 11 Dec 2026.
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
