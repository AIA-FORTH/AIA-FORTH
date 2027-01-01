# The AIA-FORTH editor

English · [Português](../pt-BR/editor.md)

One program to write, test, fix and store. You test on the PC, with no board. Then you send it to the board, test again and store it. **The firmware is never rebuilt or reflashed, at any step.**

| Step | What you do | Where the program is |
|---|---|---|
| 1. Test on the PC | choose **PC (aia-forth.exe)** and click **Save** | in the memory of AIA-FORTH on the PC, no board |
| 2. Test on the board | choose the **board** and click **Save** | in the board's memory (RAM); the editor reads it back and checks it |
| 3. Store | click **INSTALL** | the text goes to flash; the module comes back when the board powers up |
| 4. Speed up | click **COMPILE-NATIVE** | the text and the machine code, built by the board itself, go to flash |

![Editor window: the program on the left, the stack and the modules on the right, the terminal below](../../assets/editor/editor-test-en.png)

> The images on this page are from the real editor, connected to AIA-FORTH on the PC. With a board, the window is the same; the bottom bar shows **Board on COM** and the port number.

## The two editors

The package installs two shortcuts. The browser editor also opens from the [installation page](https://aia-forth.github.io/AIA-FORTH/), with the **Open the editor** button. The screens and commands are almost the same.

| | AIA-FORTH (editor) | AIA-FORTH (browser) |
|---|---|---|
| What it is | a Windows window | a page that opens in Chrome or Edge |
| Test on the PC, no board | yes | no: it needs a board |
| Board over the USB cable | yes | yes |
| Board over Wi-Fi | yes, on the ESP32, the ESP32-C3 and the Nano RP2040 Connect with NINA module 1.6.0 or newer | no |
| ESP-Mosaico | yes | not yet: use the window editor |
| Tested on a real board | ESP32, ESP32-C3, Nano RP2040 and ESP-Mosaico, over the cable, on January 1, 2027, with the version 1.1 adjustments | ESP32, ESP32-C3 and Nano RP2040, over the cable, on January 1, 2027, with a test program in place of the window where you choose the port |

**When in doubt, use the window editor.** The steps below are for it.

## 1. Write and test on the PC, with no board

1. Open the shortcut **AIA-FORTH (editor)**. It opens already connected to the PC: the bottom bar shows `PC (aia-forth.exe)`.
2. Click **New module** and name it `TEMP`. Write, between `MODULE` and `END-MODULE`:

   ```forth
   MODULE TEMP

   : C>F  ( c -- f )  9 * 5 / 32 + ;

   END-MODULE
   ```

3. Click **Save** (Ctrl+S). The editor stores the file on the computer, sends the module and checks it: `Read back and checked: identical`.
4. In the terminal, below, type `25 C>F .` and press Enter. The answer is `77  ok`.

The **stack** is shown on the right and changes with every command. To see how a word was made, put the cursor on it and press **F1**.

Whatever is outside `MODULE ... END-MODULE` is scratch: Save does not send it. To run a single line, put the cursor on it and press **Ctrl+Enter**.

AIA-FORTH on the PC has no pins, Wi-Fi or sensors. Words for those features give **-310** there: test them on the board.

## 2. If there is an error

The line with the error turns red, and the terminal says why. **The previous version remains valid**: in the image, `C>F` still answers `77` after the error.

![Line 4 marked in red and the unknown word message in the terminal](../../assets/editor/editor-error-en.png)

Fix it and click **Save** again. If a program does not stop, click **Stop**.

## 3. Send it to the board

1. Plug the board into USB.
2. Click the **bottom bar** and choose **Board on COM...**.
3. Click **Save**, with the same file open.

The module goes to the board's **memory (RAM)**. The editor asks for the text back and compares it. Nothing is written to flash: if the board loses power now, the module is gone from it, but the file is still on the computer.

Test as before: `25 C>F .` is now computed by the board.

## 4. Work directly on the board

The program can also come from the board, with no file on the computer:

1. Double-click the module in the **MODULES** list, on the right. Or use **File > Open module from board...** and pick it from the list, which also shows modules that are stored but not loaded.
2. Change what you want and click **Save**: the module goes back to the board's memory, checked.
3. Happy with it? Click **INSTALL**.

In the terminal, every line you type runs on the board right away. To keep a copy on the computer, use **File > Save as...**.

With two boards, click **+ Terminal**: each board stays in its own tab.

## 5. Store it in flash

| Button | What it stores | When to use it |
|---|---|---|
| **INSTALL** | the module's text | when the module is ready: it comes back by itself at power-up |
| **COMPILE-NATIVE** | the text and the machine code | when you need speed |

![The TEMP module installed](../../assets/editor/editor-install-en.png)

- The editor does not install text you changed and did not save. First **Save**, then **INSTALL**.
- **INSTALL** stores only the text and discards any earlier machine code. If the module has stored machine code, the editor warns you and asks first. To get it back, use **COMPILE-NATIVE** again.
- **COMPILE-NATIVE works only on the board.** On the PC it gives **-285**, because the machine code is built by the board itself.
- On the PC, `INSTALL` works too, but it stores only on the computer.
- To take a module out of the startup: `UNINSTALL TEMP`.

Pins and settings go in **block 0**, not in the module: **File > Open block from board...**. The editor lists the blocks that contain text. Blocks hold the board's settings, and block 0 is the main one. See [Modules](modules.md#pins-and-calibration-in-block-0).

**Be careful when you change block 0.** It runs by itself every time the board starts. It does not erase AIA-FORTH, but a wrong command in it can make the board misbehave or freeze at every start. For this reason:

- Before saving, the editor warns you about the risk and offers to keep a copy of the board's current block 0 on the computer. Accept it. **Cancel** saves nothing.
- The board runs the new text once before saving it. If there is an error, the board refuses the text and the old block stays. This test does not catch everything: a word that exists only in memory passes the test, but is missing when the board starts.
- Each time the editor saves block 0, it adds a dated line to the file `block0.log` on the board. To read it: **File > Open a file from the board's flash...**. The file keeps the last 10 entries. Changes made with commands in the terminal are not listed.
- To go back, open the copy, copy the text, open block 0, paste and save.
- If the ESP32 or the ESP32-C3 freezes at startup, press the BOOT button right after a reset, within 1 second. The board starts without the modules and without block 0, so you can fix it.

## The panels on the right

| Panel | What it shows | How to use it |
|---|---|---|
| **STACK** | the numbers on the stack; the top is line 1 | it updates by itself after every command |
| **MODULES** | the modules loaded in memory | double-click a module to open it; **⟳** asks the board again which ones are loaded |
| **VARIABLES** | the name and value of the variables you chose | type the name and click **Watch**, or press Enter; to remove one, click its name in the list, then **Remove** |
| **SEE** | how a word was made | type the name and click **SEE**, or press Enter; clicking the definition puts the name back in the field |

- The **?** next to each title explains the panel.
- If the name belongs to a module, **Watch** and **SEE** tell you so. **Watch** also tells you when the word exists but is not a variable.
- Drag the dividers to change the sizes. The editor remembers how you left them. To undo this: **View > Restore original layout**.

## Open a file from the computer

**File > Open file from PC...** starts by showing only `.fs` files; to see others, change the file type in the same window. A file that is not text, such as an image, is refused with a warning, and nothing is sent to the board.

## The editor in the browser

1. Open the shortcut **AIA-FORTH (browser)**, in Chrome or Edge.
2. Click the bottom bar and then **Add a board (USB cable)...**. Choose the board's port and click **Connect**.
3. Write and use **Save**, **Run** and **INSTALL** as in the other editor.

![The editor in the browser, with the menu to choose the board](../../assets/editor/editor-browser-en.png)

- One port, one program: disconnect the board in the other editor first.
- Opening the port from the browser restarts the ESP32 once, at the start. Switching tabs does not restart it.
- This is where you connect the board to Wi-Fi with the list of networks on the screen: **Board > Connect the board to Wi-Fi...**.

## Shortcuts

| Key | What it does |
|---|---|
| Ctrl+Enter | runs the line, the definition at the cursor or the marked text |
| Ctrl+S | saves and sends the module |
| F1 | shows how the word at the cursor was made (`SEE`) |

## And without a cable?

The window editor also talks to the board over Wi-Fi. The browser editor uses only the USB cable.

| Board | Editor over Wi-Fi |
|---|---|
| ESP32 and ESP32-C3 | yes, tested on both |
| Nano RP2040 Connect | with version 1.6.0 or newer of the Wi-Fi module's firmware (NINA): type `RESOURCES` and see whether `NET` is listed. Tested only in simulation |
| ESP-Mosaico | no |

First, the board must be on your network and have a board password (`wifi.bat`, over the cable).

1. With the cable connected, type `.WIFI` in the editor's terminal. The board's address appears in parentheses, for example `192.168.0.50`.
2. Click the board's name in the bottom bar and choose **Board over Wi-Fi...**.
3. Type the address and the **board password** (not the router's) and click **Connect**.

The conversation over Wi-Fi is not encrypted: use it only on your own network. More details in [Using the board through its IP address](wifi.md#using-the-board-through-its-ip-address).
