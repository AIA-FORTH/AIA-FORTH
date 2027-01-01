# ESP-Mosaico: backup, installation and restore

English · [Português](../pt-BR/mosaico-roteiros.md)

Three short procedures, in the order you use them. What each part does inside is in [AIA-FORTH on the ESP-Mosaico](mosaico.md).

> [!NOTE]
> On December 26, 2026 the installation and the restore were tested on a real board, starting from the factory Mosaico.
> It was one board only: always make the backup first.

## Before you start

1. Plug the Mosaico in with a USB **data** cable and turn it on.
2. On its screen, in **Settings > Network**, join the same Wi-Fi network as the computer.
3. Download the [Windows installer](https://github.com/AIA-FORTH/AIA-FORTH/releases/download/v1.1/AIA-FORTH-1.1-Windows.zip), right-click it and choose **Extract All**.
4. Close heavy programs and do not let the computer sleep: the copy takes about 15 minutes.

The Mosaico keeps things in two places, and the backup needs both:

| Where | What it holds | How it is copied |
|---|---|---|
| Flash (16 MB) | the program, the screens, the Wi-Fi passwords and the AI key | over the USB cable |
| NAND | apps, programs, conversations, photos and music | over Wi-Fi |

> [!NOTE]
> After the installation, the Mosaico commands (`modules.bat`, `restore.bat`, `put-back.bat`) are on the computer in
> `Documents\AIA-FORTH\mosaico`, and the copies are in `Documents\AIA-FORTH\copias-flash`.
> **Did you install from an older, Mosaico-only package (v22)?** The commands are in `Documents\AIA-FORTH`; in them, remove the `..\` from the path of the copy.

## Procedure 1: backup

`install.bat` makes the full backup **before** asking whether it may write. For a backup only, stop at that question.

1. In the extracted folder, run `install.bat` and choose the language and **ESP-Mosaico**.
2. It copies your files from the NAND and checks each one. Read the notice: a file with a **space or an accent in its
   name** is not copied, and the list shows on the screen. Use names with plain letters, digits, `-` and `_` only.
3. It asks about modules and examples. For a backup only, press **Enter** at both questions.
4. The Mosaico's screen goes dark: this is normal. It reads the whole flash twice and checks that the readings are equal.
5. When `Type YES to go on` appears, just press **Enter**. Nothing is written and the Mosaico turns on again.

The backup is in `Documents\AIA-FORTH\copias-flash\esp32s31-<mac>-<date>`. Check that the folder has `flash.bin` (16 MB),
`flash.sha256` and the folder `arquivos`.

> [!WARNING]
> The backup holds the **Wi-Fi passwords**, the **AI key** and your **conversations**. Keep a second copy on another disk
> and do not send this folder to anyone.

## Procedure 2: installation

1. Run `install.bat` and choose the language and **ESP-Mosaico**.
2. Wait for the copy of your files.
3. **Choose the modules.** Type the numbers, separated by spaces, or just Enter for none:

   | Module | What it is for |
   |---|---|
   | `IR` | infrared: send and learn remote controls |
   | `PEERS` and `PEERS-CALL` | one board runs the words of another, by radio |
   | `LEDS` | turn the LEDs of an ESP32 on and off by radio |

   The installer shows how much each one takes and how much is left. Type `YES` to accept.
4. **Choose the examples** you want in the menu: `*` for all, just Enter for none. **Pong** also gets its own icon on the
   main screen.
5. Wait for the two readings of the flash, about 7 minutes each.
6. When it asks, type `YES`. From then on, do not unplug the cable.
7. At the end you see `Installed and tested`, and the chosen modules are written and checked.
8. On the Mosaico's screen, tap the **AIA-FORTH** icon and open a program.

To add modules another day, open the folder `Documents\AIA-FORTH\mosaico` and run:

```powershell
.\modules.bat
```

## Procedure 3: restore

**Put the program and the screens back as they were.** In the folder `Documents\AIA-FORTH\mosaico`, with the name of your backup folder:

```powershell
.\restore.bat "..\copias-flash\esp32s31-<mac>-<date>"
```

1. It checks that the copy is whole and that it belongs to this Mosaico.
2. It copies your files again, for safety.
3. It asks. Type `YES`.
4. It writes, checks and restarts. It takes about 4 minutes.

The Wi-Fi, the AI key, the apps and the conversations stay as they are now.

**Put your files back**, if any is missing:

```powershell
.\put-back.bat "..\copias-flash\esp32s31-<mac>-<date>"
```

**Go back to the factory state, with nothing of yours.** This erases the apps, the conversations, the Wi-Fi and the AI
key, and cannot be undone without the backup:

1. Do Procedure 1.
2. Put the factory program back with `restore.bat`, using the first copy, made before AIA-FORTH.
3. On the Mosaico's screen: **Settings > Security > Erase All Data** and, on the **Factory Reset** page, hold
   **Hold 3s to Erase** for 3 seconds.

## If something goes wrong

| What appears | What to do |
|---|---|
| `Write timeout` during the copy | nothing was written: press **POWER**, wait for the screen to turn on and run it again |
| The Mosaico's page is not found | check that it and the computer are on the same Wi-Fi network |
| Writing stopped halfway | run the same command again: it notices and uses the good copy |
| The Mosaico does not turn on | with it off, hold **BOOT** and tap **POWER**; then run `restore.bat` |
