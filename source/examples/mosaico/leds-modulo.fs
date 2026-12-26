\ LEDS no Mosaico: as mesmas seis palavras da ESP32; aqui cada uma pede a ESP32 para rodar a dela,
\ pelo radio (13.BE), 10/12/2026. Na placa fica em /aia/modulos/leds.fs; instalar uma vez:
\ INCLUDE modulos/leds.fs e INSTALL LEDS. Precisa dos modulos PEERS e PEERS-CALL (ja vem instalados)
\ e da mesma senha do grupo nas duas placas.
MODULE LEDS
NEEDS PEER
\ liga o radio na primeira vez depois da partida; a ESP32 responde ao anuncio na hora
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
