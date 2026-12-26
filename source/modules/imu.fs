\ IMU: sensor de movimento LSM6DSOX (acelerometro e giroscopio) pelo I2C, endereco 6A (hexa).
\ Na Nano RP2040 Connect ele ja vem na placa; nas outras, vale com esse sensor ligado no I2C.
\ Sem o sensor, IMU-START da -297 (ninguem respondeu); o resto do programa continua.
\ Placa sem I2C no firmware: o NEEDS I2C para a carga com -311 (RESOURCES mostra o que a placa tem).
\   IMU-START               liga (104 leituras por segundo; +-2 g; +-250 graus/s)
\   IMU-ACCEL ( -- x y z )  aceleracao em mg (1000 = 1 g; parada e deitada: z perto de 1000)
\   IMU-GYRO  ( -- x y z )  giro em milesimos de grau por segundo (parada: perto de 0)
\   IMU-TEMP  ( -- c )      temperatura do sensor em centesimos de grau (2650 = 26,50)
\   IMU-SHOW                mostra tudo uma vez
MODULE IMU
NEEDS I2C                 \ sem I2C neste firmware: para aqui (-311) e nada do modulo carrega
106 CONSTANT IMU-ADDR
: IMU@  ( reg -- byte )  IMU-ADDR I2C-REG@ ;
: IMU!  ( byte reg -- )  IMU-ADDR I2C-REG! ;
: IMU-16  ( reg -- n )  DUP IMU@ SWAP 1+ IMU@ 8 LSHIFT OR  DUP 32767 > IF 65536 - THEN ;
: IMU-START  ( -- )
  400000 I2C-OPEN
  15 IMU@ 108 <> IF -297 THROW THEN    \ WHO_AM_I (0F) do LSM6DSOX = 6C
  68 18 IMU!                           \ CTRL3_C (12): leitura em bloco e endereco que avanca
  64 16 IMU!                           \ CTRL1_XL (10): acelerometro 104 Hz, +-2 g
  64 17 IMU! ;                         \ CTRL2_G (11): giroscopio 104 Hz, 250 graus/s
: IMU-ACCEL  ( -- x y z )  40 IMU-16 61 1000 */  42 IMU-16 61 1000 */  44 IMU-16 61 1000 */ ;
: IMU-GYRO  ( -- x y z )  34 IMU-16 875 100 */  36 IMU-16 875 100 */  38 IMU-16 875 100 */ ;
: IMU-TEMP  ( -- c )  32 IMU-16 100 256 */ 2500 + ;
: IMU-SHOW  ( -- )
  ." aceleracao mg: " IMU-ACCEL ROT . SWAP . . CR
  ." giro mdps: " IMU-GYRO ROT . SWAP . . CR
  ." temperatura: " IMU-TEMP . CR ;
END-MODULE
