\ IMU: LSM6DSOX motion sensor (accelerometer and gyroscope) over I2C, address 6A (hex).
\ On the Nano RP2040 Connect it is already on the board; on the others, it works with this sensor wired to I2C.
\ Without the sensor, IMU-START gives -297 (nobody answered); the rest of the program continues.
\ Board without I2C in the firmware: NEEDS I2C stops the load with -311 (RESOURCES shows what the board has).
\   IMU-START               turns it on (104 readings per second; +-2 g; +-250 degrees/s)
\   IMU-ACCEL ( -- x y z )  acceleration in mg (1000 = 1 g; still and flat: z near 1000)
\   IMU-GYRO  ( -- x y z )  rotation in thousandths of a degree per second (still: near 0)
\   IMU-TEMP  ( -- c )      sensor temperature in hundredths of a degree (2650 = 26.50)
\   IMU-SHOW                shows everything once
MODULE IMU
NEEDS I2C                 \ no I2C in this firmware: stops here (-311) and nothing of the module loads
106 CONSTANT IMU-ADDR
: IMU@  ( reg -- byte )  IMU-ADDR I2C-REG@ ;
: IMU!  ( byte reg -- )  IMU-ADDR I2C-REG! ;
: IMU-16  ( reg -- n )  DUP IMU@ SWAP 1+ IMU@ 8 LSHIFT OR  DUP 32767 > IF 65536 - THEN ;
: IMU-START  ( -- )
  400000 I2C-OPEN
  15 IMU@ 108 <> IF -297 THROW THEN    \ WHO_AM_I (0F) of the LSM6DSOX = 6C
  68 18 IMU!                           \ CTRL3_C (12): block read and auto-increment address
  64 16 IMU!                           \ CTRL1_XL (10): accelerometer 104 Hz, +-2 g
  64 17 IMU! ;                         \ CTRL2_G (11): gyroscope 104 Hz, 250 degrees/s
: IMU-ACCEL  ( -- x y z )  40 IMU-16 61 1000 */  42 IMU-16 61 1000 */  44 IMU-16 61 1000 */ ;
: IMU-GYRO  ( -- x y z )  34 IMU-16 875 100 */  36 IMU-16 875 100 */  38 IMU-16 875 100 */ ;
: IMU-TEMP  ( -- c )  32 IMU-16 100 256 */ 2500 + ;
: IMU-SHOW  ( -- )
  ." acceleration mg: " IMU-ACCEL ROT . SWAP . . CR
  ." rotation mdps: " IMU-GYRO ROT . SWAP . . CR
  ." temperature: " IMU-TEMP . CR ;
END-MODULE
