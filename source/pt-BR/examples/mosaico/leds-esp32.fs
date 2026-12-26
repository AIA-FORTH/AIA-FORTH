\ LEDS na ESP32: tres LEDs que o Mosaico liga e desliga pelo radio (13.BE), 10/12/2026.
\ Montagem (USB para baixo, lado esquerdo): GPIO 25 vermelho, 26 amarelo, 27 verde; cada pino -> resistor
\ de 220 ohms -> perna longa do LED; a perna curta no GND.
\ Antes, uma vez: a senha do grupo (a mesma do Mosaico) e o modulo PEERS instalado (INSTALL PEERS).
\ Instalar: mandar este arquivo e depois INSTALL LEDS. A cada partida o modulo acende o radio sozinho.
\ O canal 1 e o canal do roteador hoje (o Mosaico usa o do roteador e mostra no log ao ligar o radio).
MODULE LEDS
NEEDS PEER
: RED-ON      1 25 GPIO! ;
: RED-OFF     0 25 GPIO! ;
: YELLOW-ON   1 26 GPIO! ;
: YELLOW-OFF  0 26 GPIO! ;
: GREEN-ON    1 27 GPIO! ;
: GREEN-OFF   0 27 GPIO! ;
25 GPIO-OUTPUT  26 GPIO-OUTPUT  27 GPIO-OUTPUT
RED-OFF YELLOW-OFF GREEN-OFF
S" esp32" PEER-NAME  1 PEERS-ON
END-MODULE
