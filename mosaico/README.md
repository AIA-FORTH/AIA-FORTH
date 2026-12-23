# AIA-FORTH for the ESP-Mosaico: installation package

AIA-FORTH goes **inside the Espressif firmware** of the ESP-Mosaico (ESP32-S31), next to Lua and the board's AI.
The editor and the Forth programs come with it, for **Windows**. The version is in the file `versao.txt`.

The file and folder names of the package are in Portuguese (`instalar.bat` = install, `atualizar.bat` = update,
`restaurar.bat` = restore). Everything the programs say comes in the language you choose.

## What you need

- Windows 10 or newer, 64 bits.
- A USB-C **data** cable (some cables only charge). The Mosaico needs no driver.
- About 1 GB free on the computer (the safety copy and the programs).
- The Mosaico **on the same Wi-Fi network as the computer** (on the screen, *Settings > Network*): the installer uses it to
  copy your Apps and conversations. On a new Mosaico, with nothing of yours, you can install without the network.
- The Mosaico with the Espressif factory firmware, **version 0.6.0** (the installer checks; with another version,
  it writes nothing).

The rest comes in the package, is free, and `instalar.bat` installs it by itself, with no internet:
- the official **Python 3.13** (python.org, signed by the Python Software Foundation), only if the PC does not have
  it; it installs for your user only, with no administrator password;
- the **esptool** and **pyserial** Python packages;
- the **AIA-FORTH editor**, in Python and in the browser.

## What the installer changes on the Mosaico (and what it does not)

The Mosaico's flash is split into parts. The installer writes **only two**:
- the **program** (`main_app`): the Espressif firmware with AIA-FORTH inside;
- the **screens** (`ui_apps`): the screen drawings, from the same build as the program (they must go together).

Wi-Fi, the AI key and your settings stay as they are.

**Apps, programs, AI conversations and photos** live on another chip (the NAND). The installer does not write to it, but
the Espressif firmware sometimes **erases that memory by itself when it starts**. This can happen on any restart, even
if you install nothing. So the installer copies those files to the computer first, checks afterwards and, if they
are gone, puts them back. A file with a space or an accent in its name is not copied (the installer shows which).

## Install

1. Turn the Mosaico on (POWER button) and plug the USB cable into the PC. Close heavy programs on the computer.
2. Right-click the `.zip`, choose **Extract All** and open the extracted folder (do not run from inside the zip).
3. Run `instalar.bat`. If Windows says it protected your PC, **More info > Run anyway**: the file came from the
   internet and has no digital signature. Choose the language (it holds for the installer, the editor and AIA-FORTH on the Mosaico).
4. The installer:
   - checks the PC and installs what is missing (Python, esptool, pyserial);
   - installs AIA-FORTH on the PC (`Documents\AIA-FORTH`) and creates the shortcuts;
   - with no Mosaico plugged in, it ends here;
   - **copies your files** (Apps, programs, conversations, photos) over Wi-Fi and checks each one;
   - puts the Mosaico in **download mode** (the screen goes dark: this is normal) and shows the port and the MAC;
   - **copies the whole flash** (16 MB) to `Documents\AIA-FORTH\copias-flash\esp32s31-<mac>-<date>\`, reading it
     twice and checking that both readings are equal (sha256). Each reading takes about 7 minutes;
   - checks that the flash layout and the firmware version are the expected ones (if not, it stops without writing);
   - **asks before writing**: type `YES`;
   - writes the program and the screens and **checks every byte written**;
   - restarts the Mosaico and tests `forth 2 3 + .` on the USB console;
   - checks that your files are still there and puts them back if they are gone;
   - adds three example programs to the AIA-FORTH icon menu, replacing none of yours.
5. At the end you see `Installed and tested`. It all takes about 20 minutes, most of it in the copy.

If something fails after writing has started, the installer offers to put the Mosaico back as it was, from the
copy.

**The copy holds the Wi-Fi password, the AI key and your conversations:** keep it somewhere safe.

### If the USB gets stuck

Sometimes the Mosaico's USB gets stuck in the middle of a reading ("Write timeout"). Nothing was written: press
**POWER** (or unplug and plug the cable), wait for the screen to turn on and run it again.

### If an App or conversation is missing

With the Mosaico on the USB cable and on Wi-Fi, in the folder `Documents\AIA-FORTH`:

```powershell
.\devolver.bat "copias-flash\esp32s31-<mac>-<date>"
```

### If the Mosaico does not start

With the Mosaico **off**, hold the **BOOT** button (left of the USB) and tap **POWER**. The screen stays black: this
is download mode. Then run `restaurar.bat` with the copy (below). This comes from the official manual and always
works: the Mosaico has no lock that prevents going back.

## After installing

- **On the screen:** the **AIA-FORTH** icon is on the main page, next to Interaction. Tapping it shows the `.fs`
  programs; the **+ ICON** button puts a program on the main screen as an app.
- **On the USB console:** `forth 2 3 + .` answers `5  ok`.
- **The Mosaico's AI programs in Forth:** on the board's page in the browser (the address shows in
  *Settings > AI Model*), open **Web Chat**, tap **New conversation** and ask for the program. Requests ready to copy: the folder `ia\`.
- **Machine code:** `COMPILE-NATIVE NAME` compiles a word or a module for the Mosaico's processor.
- **AIA-FORTH and Lua, the same work:** `comparar.bat` times both on the Mosaico itself, in about 1 minute.

## Connect the Mosaico to your Wi-Fi network

This belongs to the Mosaico itself, not to AIA-FORTH: the installer **does not ask for, write or carry** any password.

1. On the Mosaico's screen, open **Settings > Network**, choose your network and type the password on the screen.
2. The Mosaico keeps the network inside it, in a part of the flash the installer never writes.
3. **Settings > AI Model** shows the address of the board's page (and a QR code). Open it in the browser of the PC
   or the phone, on the same network. If the router gives another address after a restart, check there again.

The flash copy made by the installer has the Wi-Fi password and the AI key: keep it somewhere safe and do not send
it to anyone. If you use the radio between boards (`PEERS`), the group password (`PEER-KEY`) is also typed on each
board's console, never written in a file.

## How you work

1. **Write** the program in the editor (shortcut **AIA-FORTH (editor)**).
2. **Test it on the PC, without a board:** on the editor's bottom bar, choose the PC (`aia-forth.exe`). It is the
   same AIA-FORTH, running on Windows.
3. **Send it to the Mosaico** when it works: the `.fs` file goes to the Mosaico's `aia` folder, through the board's
   page in the browser. It shows up in the AIA-FORTH icon menu.

## Put the Mosaico back as it was

Each copy has its own folder, with the file `COMO-VOLTAR.txt` (how to go back). To go back, in the folder
`Documents\AIA-FORTH`:

```powershell
.\restaurar.bat "copias-flash\esp32s31-<mac>-<date>"
```

`restaurar.bat` checks the copy's sha256, warns if the Mosaico plugged in is not the one in the copy (by the MAC),
asks (type `YES`), puts **the program and the screens** back to what is in the copy and checks. Wi-Fi, the AI key,
apps and conversations stay as they are now. The first copy (before AIA-FORTH) takes the Mosaico back to factory.

## Update to a new version

Unzip the new package and run its `atualizar.bat`. It does the same work as the install (double copy, checks,
writes the program and the screens, tests) and keeps the AIA-FORTH language that was already on the Mosaico.

```powershell
.\atualizar.bat
```

## Check what you downloaded

The file `SHA256SUMS` has the sha256 of every file in the package. In PowerShell, inside the package folder:

```powershell
Get-FileHash firmware\mosaico\main_app-en.bin
```

The number must match the line `firmware/mosaico/main_app-en.bin` in `SHA256SUMS`.

## What is here

| Folder or file | Contents |
|---|---|
| `LEIA-ME.md`, `README.md` | this text, in Portuguese and in English |
| `instalar.bat`, `atualizar.bat`, `restaurar.bat` | install, update and go back to a copy (they all use `instalar.py`) |
| `devolver.bat` | put the Apps, programs and conversations of a copy back on the Mosaico |
| `comparar.bat`, `comparar\` | time the same work in AIA-FORTH and in Lua on the Mosaico |
| `ia\` | requests ready for the Mosaico's AI, in Portuguese and in English |
| `versao.txt` | the version of this package (MAJOR.MINOR.PATCH) |
| `SHA256SUMS` | the sha256 of every file in the package |
| `firmware\mosaico` | the program (one per language, with the language inside), the screens and `firmware.json` (versions and flash layout) |
| `editor\` | the AIA-FORTH editor and console, in Python; `editor\web\` is the same editor in the browser |
| `idiomas\` | the messages in each language |
| `base\base.fs` | the AIA-FORTH base, in Forth (open source) |
| `modulos\` | Forth modules: games, demos and tools (`catalog.txt` describes each one) |
| `aia-forth.exe` | AIA-FORTH on the PC, without a board |
| `ferramentas\` | the official Python 3.13 installer and the esptool and pyserial packages (they stay in the package only) |
