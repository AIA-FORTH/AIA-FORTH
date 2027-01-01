# Connecting the board to Wi-Fi

[← All boards](boards.md) · English · [Português](../pt-BR/wifi.md)

| Board | Over the cable, with `wifi.bat` | From the phone |
|---|---|---|
| [ESP32](boards/esp32.md) | yes | yes |
| [ESP32-C3](boards/esp32-c3.md) | yes | yes |
| [Nano RP2040 Connect](boards/nano-rp2040.md) | yes | no: it does not open a network of its own |
| [ESP-Mosaico](boards/esp-mosaico.md) | no | no |

- On the **ESP-Mosaico**, Wi-Fi is set on its own screen: *Settings > Network*.
- On any of the other three, you can also use a line of Forth, [further down](#in-forth).

The board only sees **2.4 GHz** networks. Once connected, it reconnects by itself at every start and when the network comes back.

## There are two different passwords

| Password | What it is |
|---|---|
| **home Wi-Fi** | the one of your router |
| **board** | you make it up, 8 to 32 letters, no spaces; it protects the board's own network, and the console and the editor over the network |

The passwords go straight to the board and stay only there. They are not kept in any file on the computer.

## Over the cable, with `wifi.bat`

1. Plug the board into USB and run `wifi.bat`. At the end of the installation, the installer also offers this.
2. Pick your network by number.
3. Type the home Wi-Fi password. The board answers that it connected or gives the reason it failed.
4. Create the board password.

## From the phone, with no cable and no app

You need the board password, created once with `wifi.bat`. Without it, the board's own network does not open.

1. The board opens the network **AIA-FORTH-XXXXXX** when it has no stored network or when the network is gone for 3 minutes. To open it right away, hold the **BOOT** button for 5 seconds with the board powered, or type `WIFI-SETUP`.
2. On the phone, join that network with the board password.
3. The board's page opens by itself. If it does not, type **4.3.2.1** in the phone's browser.
4. Pick your network, type its password and tap **Connect**.

The board tests before switching: if it does not connect, it keeps the network it had. It does not restart, and the program keeps running. Once connected, its own network closes by itself in 30 seconds. It also closes if a program turns on the radio between boards (`PEERS`).

## From the browser editor

In the menu **Board > Connect the board to Wi-Fi...**, pick the network from the list and type the password in the hidden field.

## In Forth

```forth
S" my-network" S" my-password" WIFI-JOIN
S" user@broker.local" S" password" MQTT-JOIN
```

The board connects, stores the settings by itself and answers in the installed language. `.WIFI` and `.MQTT` show
the state. In `MQTT-JOIN`, the user goes in the address (`user@server`); broker without login:
`S" broker.local" S" " MQTT-JOIN`. **At most two typed `S"` on the same line** (the Forth 2012 standard gives the
typed `S"` two areas; the third writes over the first).

`WIFI-STATUS .` shows `2` when connected. `WIFI-FORGET` makes the board forget the network. Never write the password in a `.fs` file or in a module.

## Using the board through its IP address

With the board on Wi-Fi, you can talk to it without a cable. On the ESP32, the ESP32-C3 and the Nano, the address stays the same after a restart: the board asks the router for the last one it was given (checked over 40 restarts of each). The ESP-Mosaico, on v22, may come back with a different one.

The window editor already works over the network: see [And without a cable?](editor.md#and-without-a-cable). The browser editor uses only the USB cable. What exists today:

| Board | What opens at the IP address | What you can do | What has been tested |
|---|---|---|---|
| ESP32-C3 | Forth console, port 23, with the board password | type Forth and see the answer, as over the cable | in November 2026, on the board: password, commands, return after the network drops |
| ESP32 | the same console | the same | in December 2026, on the board, with the window editor |
| ESP-Mosaico | the board's own page, in the browser | send `.fs` files to the `/aia` folder and talk to the [board's AI](mosaico-board-ai.md) | on the board |
| Nano RP2040 Connect | the same console, only with version 1.6.0 or newer of the Wi-Fi module's firmware (NINA) | the same | only in simulation: the test board's module is version 1.5.0 |

**To enter the console of the ESP32, the C3 and the Nano:**

1. Create the board password with `wifi.bat`, over the cable. Without it, the console does not open.
2. See the address, over the cable: type `.WIFI`.
3. In the **PuTTY** program, choose the **Raw** connection, the board's address and port **23**. Type the board password.

One person at a time. The password and the commands travel **without encryption**: use it only on your home network. The same goes for the Mosaico's page, which asks for no password.
