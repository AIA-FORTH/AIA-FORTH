\ LEDS on the ESP32: three LEDs that the Mosaico turns on and off by radio (13.BE), 10 Dec 2026.
\ Wiring (USB facing down, left side): GPIO 25 red, 26 yellow, 27 green; each pin -> 220 ohm
\ resistor -> long leg of the LED; short leg to GND.
\ Before, once: the group password (the same as the Mosaico) and the PEERS module installed (INSTALL PEERS).
\ To install: send this file and then INSTALL LEDS. At every start the module turns the radio on by itself.
\ Channel 1 is the channel of our router today (the Mosaico uses the router's and shows it in the log when it turns the radio on).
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
