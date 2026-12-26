\ LEDS on the Mosaico: the same six words as on the ESP32; here each one asks the ESP32 to run its own,
\ by radio (13.BE), 10 Dec 2026. On the board it lives in /aia/modulos/leds.fs; install once:
\ INCLUDE modulos/leds.fs and INSTALL LEDS. Needs the modules PEERS and PEERS-CALL (already installed)
\ and the same group password on both boards.
MODULE LEDS
NEEDS PEER
\ turns the radio on the first time after a start; the ESP32 answers the announcement at once
: (LEDS-RADIO)  ( -- )
  IDLE-HOOK @ ['] PEER-SERVE = IF EXIT THEN
  S" mosaico" PEER-NAME  0 PEERS-ON  300 MS ;
: RED-ON      (LEDS-RADIO) REMOTE esp32 RED-ON ;
: RED-OFF     (LEDS-RADIO) REMOTE esp32 RED-OFF ;
: YELLOW-ON   (LEDS-RADIO) REMOTE esp32 YELLOW-ON ;
: YELLOW-OFF  (LEDS-RADIO) REMOTE esp32 YELLOW-OFF ;
: GREEN-ON    (LEDS-RADIO) REMOTE esp32 GREEN-ON ;
: GREEN-OFF   (LEDS-RADIO) REMOTE esp32 GREEN-OFF ;
END-MODULE
