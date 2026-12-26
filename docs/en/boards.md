# Boards

English · [Português](../pt-BR/placas.md)

| | ESP32 | ESP32-C3 SuperMini | Arduino Nano RP2040 Connect | ESP-Mosaico (ESP32-S31) | ESP32-S3 |
|---|:---:|:---:|:---:|:---:|:---:|
| **Status** | supported | supported | supported | supported | planned |
| Architecture | Xtensa | RISC-V | ARM Cortex-M0+ | RISC-V | Xtensa |
| Full Forth: base, modules, blocks, `INSTALL`, `RELOAD`, `UNINSTALL` | ✔ | ✔ | ✔ | ✔ | |
| `COMPILE-NATIVE`: machine code generated on the board itself | ✔ | ✔ | ✔ | ✔ | |
| Overlay, `RUN` and `CHAIN` | ✔ | ✔ | ✔ | only `RUN` checked | |
| Module catalog over the network | ✔ | ✔ | | | |
| Wi-Fi and MQTT | ✔ | ✔ | ✔ | | |
| Forth console over the network | ✔ | ✔ | | | |
| GPIO, ADC and PWM | ✔ | ✔ | ✔ | ✔ (on the side connectors) | |
| I2C | ✔ | ✔ | ✔ | | |
| Exact-timing pulses: infrared, ultrasound (`RMT` extension) | ✔ | ✔ | ✔ | ✔ (sending) | |
| Colored LEDs and touch keys (`RGB`, `TOUCH`) | | | | ✔ | |
<!-- RMT: sending tested on the three boards (12/02); reception of a real signal not yet tested (code-2, 016). -->
| Radio between boards (`PEERS`) | ✔ | ✔ | | ✔ | |
| Bluetooth (BLE) | ✔ | ✔ | | | |
| Motion sensor and microphone on the board | | | ✔ | | |
| Touch screen, apps with icons and the board's own AI that programs in Forth | | | | ✔ | |
| Real application | games with a virtual screen (NOVA) | ILLUMINARE (Home Assistant → MQTT → board → infrared) | | the Mosaico turns the LEDs of an ESP32 on and off with buttons on the screen (`PEERS`) | |

The version 1.0 installer covers the ESP32 and the ESP-Mosaico. The one for the ESP32-C3 and the Nano RP2040 Connect comes after 1.0. See [Getting started](getting-started.md).

## One AIA-FORTH for all boards

AIA-FORTH has a single core, common to all boards. What belongs to one board (pins, radio, sensors) lives in a part of its own.

- **One fix holds for all boards.** What is fixed once reaches the ESP32, the ESP32-C3, the Nano RP2040 Connect and the PC's Forth.
- **The same program runs on any board.** Same words, same base, same messages.
- **You don't choose a "board version".** The installer recognizes the board and writes the right firmware. The language of the messages is chosen at installation.

### Every word exists on every board

If the board does not have the resource, the word exists anyway and only gives an error (-310) when it is used. The program loads and the rest runs. A program made for the Nano runs on the ESP32-C3 and only stops at the line that uses the microphone.

| Word | What it does |
|---|---|
| `RESOURCES` | shows this board's resources |
| `S" MIC" HAS?` | leaves true or false on the stack, for the program to decide |
| `NEEDS MIC` | at the start of a module or block: without the resource, it stops there (-311) and nothing of the module stays loaded; for accessories (such as a sensor on the I2C), it also checks that it responds |

Each board's resources:

| Board | `RESOURCES` |
|---|---|
| ESP32 | `GPIO ADC PWM WIFI NET MQTT BLE I2C RMT` |
| ESP32-C3 SuperMini | `GPIO ADC PWM WIFI NET MQTT BLE I2C RMT` |
| Arduino Nano RP2040 Connect | `GPIO ADC PWM WIFI MQTT I2C MIC RMT` |
| ESP-Mosaico (ESP32-S31) | `MOSAICO SCREEN GPIO ADC PWM` and the extensions `PEER RGB RMT TOUCH` |

---

## ESP32

### 1. Board and chip

| | |
|---|---|
| Board | ordinary ESP32 DevKit (tested with ESP32-D0WD-V3) |
| Chip | Espressif ESP32 |
| Architecture | Xtensa LX6, 32-bit, two cores, 240 MHz |
| Chip RAM | 520 KB |
| Flash | 4 MB |
| Forth memory (dictionary) | 56 KB |
| Flash layout | program 2 MB · machine code 512 KB · files (modules, blocks) 1,408 KB |
| Connection to the PC | the board's USB-serial (CP2102 on the tested board), at 1,500,000 baud |
| Radio | Wi-Fi 2.4 GHz and Bluetooth LE |

### 2. AIA-FORTH features on the board

| Feature | On the ESP32 |
|---|---|
| Full Forth: base, blocks, modules, `INSTALL`, `RELOAD`, `UNINSTALL` | yes |
| `COMPILE-NATIVE`: Xtensa machine code generated on the board itself | yes; the base comes compiled at installation (127 words) |
| Overlay: a module stored in flash, already as machine code, that enters only when used | yes |
| `RUN` and `CHAIN` | yes |
| Module catalog over the network (`CATALOG`, `DOWNLOAD`, `APPS`, `n APP`) | yes |
| Wi-Fi, with automatic reconnection | yes |
| The board's own network: connect the board to Wi-Fi from a phone, with no cable and no app | yes |
| Bluetooth LE in the program | yes, off from the factory (`-1 BOOT-BLE`) |
| Forth console over the network (TCP, port 23, with password) | yes |
| MQTT (client; talks to any broker, such as Home Assistant's) | yes |
| Infrared and pulses (RMT): transmit and receive | yes |
| GPIO, ADC, PWM | yes |
| Virtual screen (`SCREEN`): games and drawings in an editor window, with no real display | yes |
| Messages in Portuguese or English, chosen at installation | yes |

Performance was measured on the ESP32: native code beats MicroPython in every test and ties or beats C++ on the loop and the sum.

### 3. Configuring Wi-Fi

The ESP32 joins Wi-Fi in four ways, without writing the password in any file:

- **`wifi.bat`** (also offered at the end of `instalar.bat`): shows the list of networks; you type the number and the password. Then it asks for the **board password** (8 to 32 letters), which protects the board's own network and the console over the network.
- **From the phone, with no cable and no app:** the board opens its own network, **AIA-FORTH-XXXXXX** (the last 6 letters change from board to board), protected by the board password. On the phone, in the normal Wi-Fi screen, join it: the board's page opens by itself (if it doesn't, `http://192.168.4.1`). Pick the network, type its password and tap **Connect**. The board tests before switching: if it does not connect, it keeps the network it had. It does not restart and the program keeps running; once connected, its own network closes by itself in 30 seconds.
  The board's own network opens by itself when the board has no stored network (and closes if a program turns on the radio between boards, `PEERS`) and when the stored network is gone for 3 minutes (for example, the router password changed). To open it right away: hold the **BOOT** button for 5 seconds, or `WIFI-SETUP`. Without the board password, it does not open.
- **Browser editor**, menu **Board > Connect the board to Wi-Fi...**: list of networks and a hidden password field.
- **In the editor terminal**, in Forth:

```forth
S" network-name" S" network-password" WIFI-JOIN
```

The board connects, stores the network and answers "Wi-Fi connected" or the reason it failed ("wrong password", "network not found"). It only sees 2.4 GHz networks. From then on, it connects by itself at every boot and after a power outage, and retries by itself if the network drops. `WIFI-STATUS .` shows `2` when connected.

### 4. Pins

| Pin | Use |
|---|---|
| GPIO 4, 13, 14, 16 to 19, 21 to 23, 25 to 27 | free |
| GPIO 32 to 39 | with ADC |
| GPIO 34 to 39 | input only (no output and no internal resistor) |
| GPIO 0, 2, 5, 12, 15 | read at boot: free, but do not force a level when powering the board (GPIO 12 high at boot prevents the board from starting) |
| GPIO 0 | is also the BOOT button (held 5 s, opens the board's own network): avoid it in the program |
| GPIO 1 and 3 | USB-serial console: the board refuses their use (error -295) |
| GPIO 6 to 11 | flash: the board refuses their use (error -295) |

`n GPIO-VALID? .` checks a pin. A pin already in use by PWM, ADC or infrared refuses another use (error -296).

**Wiring cautions**
- The pins work at 3.3 V.
- Motor, servo, relay and power LED go through a transistor or driver, with their own supply. A servo powered by the board brings its power down.
- A load made for pulses (such as an infrared LED) must not be wired directly: use `RMT-SEND`, not `1 n GPIO!`.

### 5. Board characteristics

| Characteristic | How to deal with it |
|---|---|
| ADC only on GPIO 32 to 39 (the chip's other channels compete with Wi-Fi) | connect analog sensors to those pins |
| The board's own network takes about 20 KB of RAM while it is open | it opens only when needed and closes by itself; the memory comes back when it closes |
| Needs the board's USB-serial driver (CP210x on the tested board) | install once on the PC |
| Network console: one user at a time, unencrypted | use only on the local network |
| Firmware update over USB | `instalar.bat` |

With 56 KB of Forth and 1.4 MB of files, large programs fit; overlay remains available to split applications into parts.

### 6. Installation

The same package and the same `instalar.bat` as the C3: it recognizes the board by itself. On the ESP32:
- Install the CP210x driver first, if the port does not appear.
- If the board does not respond: hold **BOOT**, press and release **EN** (the DevKit's reset), release BOOT and run again.
- After installing, with no stored network and with the board password, the board opens its own network to connect to Wi-Fi from a phone (section 3).

### 7. Real application: games with a virtual screen

The **NOVA** game runs entirely on the ESP32, in five modules (opening, asteroids, landing, mothership and ending) that take turns in memory with `CHAIN`: only one part is loaded at a time. The image appears in an editor window, with no real display; the keyboard arrows reach the board as keys. 278 of the game's 280 words run as machine code, at 16 to 20 frames per second. The catalog also brings BREAKOUT, FOGUETE and CORRIDA, downloaded over the network with `DOWNLOAD`.

---

## ESP32-C3 SuperMini

### 1. Board and chip

| | |
|---|---|
| Board | ESP32-C3 SuperMini (small board, USB-C) |
| Chip | Espressif ESP32-C3 |
| Architecture | RISC-V, 32-bit, one core |
| Chip RAM | 400 KB |
| Flash | 4 MB |
| Forth memory (dictionary) | 48 KB (32 KB in firmware before December 22, 2026) |
| Flash layout | program 1.25 MB · machine code 512 KB · files (modules, blocks) about 2.1 MB |
| Connection to the PC | the chip's own USB (needs no driver) |
| Radio | Wi-Fi 2.4 GHz and Bluetooth LE |

### 2. AIA-FORTH features on the board

| Feature | On the C3 |
|---|---|
| Full Forth: base, blocks, modules, `INSTALL`, `RELOAD`, `UNINSTALL` | yes |
| `COMPILE-NATIVE`: RISC-V machine code generated on the board itself | yes; the base comes compiled at installation (127 words) |
| Overlay: a module stored in flash, already as machine code, that enters only when used | yes |
| `RUN` and `CHAIN` | yes |
| Module catalog over the network (`CATALOG`, `DOWNLOAD`, `APPS`, `n APP`) | yes |
| Wi-Fi, with automatic reconnection | yes |
| Forth console over the network (TCP, port 23, with password) | yes |
| MQTT (client; talks to any broker, such as Home Assistant's) | yes |
| Infrared and pulses (RMT): transmit and receive | yes |
| GPIO, ADC, PWM | yes |
| Bluetooth LE: configure Wi-Fi from the phone and use in the program | yes |
| Messages in Portuguese or English, chosen at installation | yes |

Measured on the board on December 22, 2026, with 48 KB: 21,980 bytes free without modules (it was 6,488 with 32 KB). With the `IR` module loaded by overlay, 19,224 remain, and 60 loads and unloads in a row did not lose a single byte. Overlay is still the path for large programs: each part stays stored in flash and enters memory only when it runs.

Also on December 22, 2026, with MQTT without TLS: 50 round-trip messages, all correct (QoS 0 and 1); wrong password refused; reconnection on its own 11.7 s after the broker went down and 27 s after the Wi-Fi went down. MQTT with TLS: not tested.

### 3. Configuring Wi-Fi from the phone (Bluetooth)

It lets you enter the network without a cable and without a PC.

1. Power the board. With no stored network, it enters configuration mode by itself.
   With a stored network (for example, after changing the router's password): hold the **BOOT** button for 5 seconds with the board powered. It stays in this mode for 5 minutes.
2. On the phone, install a Bluetooth LE terminal with the "Nordic UART" service (for example, nRF Connect or Serial Bluetooth Terminal).
3. Connect to **AIA-FORTH-C3** and enable notifications.
4. Type:
   ```forth
   S" network-name" S" network-password" WIFI-CONFIG WIFI-SAVE BYE
   ```
5. The board restarts and connects to Wi-Fi. From then on, it connects by itself at every boot and after a power outage.

The same line works over USB, in the editor. If you don't want this mode: `0 BOOT-BLE-CONFIG`.

There is no PIN during configuration mode: use it at home, with no strangers nearby.

### 4. Pins

| Pin | Use |
|---|---|
| GPIO 0, 1, 3, 4 | free, with ADC |
| GPIO 2 | free, with ADC; read at boot: do not force a low level when powering on |
| GPIO 5, 6, 7, 10, 20, 21 | free, without ADC |
| GPIO 8 | board LED; read at boot: do not force a low level when powering on |
| GPIO 9 | BOOT button (also enters Bluetooth configuration mode) |
| GPIO 11 to 19 | reserved (flash and USB); the board refuses their use (error -295) |

`n GPIO-VALID? .` checks a pin. A pin already in use by PWM, ADC or infrared refuses another use (error -296).

**Wiring cautions**
- The pins work at 3.3 V.
- Power loads (infrared LED, motor, relay) go through a transistor, never directly on the pin.
- A load made for pulses (such as an infrared LED) must not be wired directly: use `RMT-SEND`, not `1 n GPIO!`.
- With Bluetooth configuration mode on, do not use GPIO 9 in the program.

### 5. Board characteristics

| Characteristic | How to deal with it |
|---|---|
| Wi-Fi and Bluetooth are not on at the same time (the chip's RAM cannot hold both) | the board picks one at a time: `BOOT-WIFI` or `BOOT-BLE`; the configuration Bluetooth leaves memory by itself after configuring |
| 48 KB of Forth memory | large modules stay stored and enter through overlay, `RUN` or `CHAIN` |
| Small antenna on the SuperMini | the firmware already uses the transmit power that works best on this board |
| Network console: one user at a time, unencrypted | use only on the local network |
| Firmware update only over USB | `instalar.bat` |

Free system RAM, measured on the board on December 22, 2026 with the 48 KB of Forth: about 131,900 bytes with the radio off; 71,300 with Wi-Fi; 53,036 with Wi-Fi and MQTT; 53,872 with Bluetooth.

### 6. Installation: what changes compared with the ESP32

The C3 is not in the version 1.0 installer yet. When it is:

The same package and the same `instalar.bat`: it recognizes the board by itself. The differences:
- The C3 uses the chip's own USB: it needs no driver.
- If the board does not respond: hold **BOOT**, press and release **RESET**, release BOOT and run again.
- After installing, with no stored network, the board comes up in Bluetooth configuration mode (section 3). Wi-Fi can also be configured over USB, in the editor.

### 7. Real application: ILLUMINARE

ILLUMINARE is the first application made entirely in AIA-FORTH. A C3 board controls a 2011 light panel that only obeys an infrared remote control. Home Assistant sends the command over MQTT (`POWER`, `3 SCENE`), the board runs the Forth words and sends the infrared signal to the panel. It has a button on the board and an LED that shows the network state, and it works on its own, plugged into a USB power supply, with no computer. It was approved on November 8, 2026 on the breadboard and on December 22, 2026 on the final board. How it was made: [ILLUMINARE](illuminare.md).

---

## Arduino Nano RP2040 Connect

### 1. Board and chip

| | |
|---|---|
| Board | Arduino Nano RP2040 Connect |
| Chip | Raspberry Pi RP2040, 133 MHz |
| Architecture | ARM Cortex-M0+, 32-bit, two cores |
| Chip RAM | 264 KB |
| Flash | 16 MB |
| Forth memory (dictionary) | 80 KB |
| Connection to the PC | the chip's own USB (needs no driver) |
| Radio | Wi-Fi 2.4 GHz through the u-blox NINA-W102 module |
| On the board | LSM6DSOX motion sensor (accelerometer, gyroscope and temperature) and microphone |

### 2. AIA-FORTH features on the board

| Feature | On the Nano RP2040 Connect |
|---|---|
| Full Forth: base, blocks, modules, `INSTALL`, `RELOAD`, `UNINSTALL` | yes |
| `COMPILE-NATIVE`: ARM Thumb machine code generated on the board itself | yes; the base comes compiled at installation (127 words) |
| Wi-Fi and MQTT | yes |
| GPIO, ADC and PWM | yes |
| I2C | yes |
| Motion sensor | yes, through the catalog's `IMU` module |
| Microphone | yes: `MIC-START`, `MIC-LEVEL`, `MIC-READ`, `MIC-STOP` |
| Exact-timing pulses (`RMT` extension): infrared through the `IR` module | yes |
| Messages in Portuguese or English, chosen at installation | yes |

### 3. Configuring Wi-Fi

Over USB, in the editor:

```forth
S" my-network" S" my-password" WIFI-JOIN
```

The board connects, stores the network and answers in text. From then on, it connects by itself at power-on.

### 4. Pins

The number used in the words is the RP2040 GPIO, as on the other boards.

| Board | D0 | D1 | D2 | D3 | D4 | D5 | D6 | D7 | D8 | D9 | D10 | D11 | D12 | D13 (LED) | A0 | A1 | A2 | A3 | A4/SDA | A5/SCL |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| GPIO | 1 | 0 | 25 | 15 | 16 | 17 | 18 | 19 | 20 | 21 | 5 | 7 | 4 | 6 | 26 | 27 | 28 | 29 | 12 | 13 |

- ADC: A0 to A3 (GPIO 26 to 29), 12 bits, `ADC-MV@` from 0 to 3300 mV.
- PWM: two pins of the same block (GPIO 2n and 2n+1) share the frequency.
- The pins work at 3.3 V.

### 5. Board characteristics

| Characteristic | How to deal with it |
|---|---|
| The microphone filter takes a fixed 48 KB of RAM | that is why the Forth memory is 80 KB |
| MQTT publishes with QoS 0 | it subscribes with QoS 0 or 1 |
| The network is served while Forth waits for a key, in `PAUSE` and in `MS` | in long loops, call `PAUSE` |

### 6. Installation: what changes

The Nano is not in the version 1.0 installer yet. When it is:

The same package and the same `instalar.bat`: it recognizes the board by itself.
- The Nano uses the chip's own USB: it needs no driver.
- If the board does not respond: connect a wire between the **REC** and **GND** pins, press and release **RESET**, remove the wire and run again.

### 7. Motion sensor and microphone

```forth
IMU-START IMU-SHOW         \ acceleration, rotation and temperature
MIC-START 500 MIC-LEVEL . .  MIC-STOP   \ peak and average of the sound
```

---

## ESP-Mosaico (ESP32-S31)

### 1. Board and chip

| | |
|---|---|
| Board | ESP-Mosaico, from Espressif: modular board with a touch screen and side connectors |
| Chip | Espressif ESP32-S31, RISC-V |
| Forth memory (dictionary) | 128 KB |
| Where programs and modules live | the board's NAND memory, in the `/aia` folder |

### 2. How AIA-FORTH runs on the Mosaico

AIA-FORTH runs inside the Mosaico's factory firmware, next to Lua, as one more capability of the board. Nothing of the original firmware is removed. The core is the same as on the other boards.

The full presentation, with performance, apps and the board's AI: [AIA-FORTH on the ESP-Mosaico](mosaico.md).

| Feature | On the Mosaico |
|---|---|
| Full Forth: base, modules, `NEEDS`, `INSTALL`, `RELOAD`, `UNINSTALL` | yes |
| `COMPILE-NATIVE`: RISC-V machine code generated on the board itself | yes; 72 KB for the code. `COMPILE-NATIVE BASE`: not tested |
| Overlay, `RUN` and `CHAIN` | `RUN`: yes; overlay and `CHAIN`: not checked on this board |
| GPIO, ADC and PWM | yes, on the side connector pins |
| Radio between boards (`PEERS` and `PEERS-CALL`, ESP-NOW) | yes |
| Screen and touch (`SCREEN-*`: drawing at 320 × 240, touch and keys) | yes |
| Apps in the board's menu | yes |
| The board's own AI writing, testing and saving Forth programs | yes |
| Colored LEDs (`RGB`), touch keys (`TOUCH`) and infrared (`RMT`, sending) | yes, with the interaction board |
| I2C, Wi-Fi, MQTT and BLE from Forth | no: the words exist and give -310 |

### 3. Programming

- Over the USB console.
- With the AIA-FORTH editor on the PC.
- With the board's own AI, which writes, tests and saves AIA-FORTH programs.

**Apps:** the AIA-FORTH app in the menu lists the `.fs` files and runs each one with a tap. The **+ ICON** button puts a program in the menu as an app of its own (tap again to remove). There are 10 places for your programs, on two screens of the menu, and each one can have its own drawing. [How to do it](mosaico.md#apps-with-icons).

### 4. Side connector pins

The pin words are the same as on the other boards: `GPIO-INPUT GPIO-PULLUP GPIO-PULLDOWN GPIO-OUTPUT GPIO! GPIO@ GPIO-VALID? ADC@ ADC-MV@ ADC-OFF PWM-SETUP PWM! PWM-STOP`.

Only the pins of the two side connectors are valid (2 × 10 pins, 2.54 mm pitch, the jumper-wire kind):

| Connector | Pins (GPIO) |
|---|---|
| Left | 4, 12, 13, 15, 16, 17, 18, 19, 48, 53, 55 |
| Right | 5, 10, 11, 38, 46, 47 |

Any other pin gives **-295**. The ones the Mosaico uses are left out:

| Pins | Use on the Mosaico |
|---|---|
| 14 and 39 | choose the address of the attached board |
| 0 and 1 | I2C of the attached boards |
| 33 and 34 | USB |
| 37, 40, 49, 52 and 54 | audio, on the right connector |
| 58 and 59 | serial |

### 5. Board characteristics

| Characteristic | How to deal with it |
|---|---|
| Attached board: before touching a pin, AIA-FORTH asks for the connector from the firmware's module manager (the same one the camera and the interaction app use) | if another program holds the connector, the word gives **-296** and touches nothing; the camera keeps the left connector from startup |
| After 10 s without a command, AIA-FORTH gives the connector back | the pins stay as they were (a lit LED stays lit) |
| Empty connector, with jumper wires | the pin is used directly |
| PWM | up to 2 pins at the same time (the firmware uses the other timers) |
| ADC | a single range, up to about 1 V |
| Interaction board: the keys are touch keys | use `TOUCH@`; `GPIO@` does not see them |

### 6. Example: interaction board on the right connector

```forth
46 ADC@ .   46 ADC-MV@ .        \ light: reading and millivolts
5 GPIO@ .                       \ presence: -1 = movement
11 TOUCH@ .  10 TOUCH@ .        \ keys: -1 = finger on the key
6 38 RGB-SETUP  255 0 0 0 RGB!  RGB-SHOW   \ first LED in red
```

### 7. Example: the Mosaico commands an ESP32 over radio

With `PEERS` on both boards and `PEERS-CALL` on the Mosaico, each button on the screen runs a word on the ESP32:

```forth
REMOTE esp32 RED-ON
REMOTE esp32 RED-OFF
```

Measured in both directions, Mosaico ↔ ESP32: 20 calls in 655 ms (Mosaico → ESP32) and in 727 ms (ESP32 → Mosaico). See [Boards that talk to each other](modules.md#boards-that-talk-to-each-other-peers-and-peers-call).
