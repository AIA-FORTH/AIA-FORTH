# Programs by other authors in the ESP32 and ESP32-C3 firmware

Each one keeps its author's license. The AIA-FORTH firmware terms apply only to the part made by AIA-FORTH and do not limit the rights those licenses give you. The full texts are in this folder.

| Component | License | Files |
|---|---|---|
| Espressif's Arduino core for the ESP32 3.3.8 (source code: https://github.com/espressif/arduino-esp32/tree/3.3.8), with Wi-Fi, web server, network and files | LGPL 2.1 or later; parts under Apache 2.0 and MIT | `LGPL-2.1.txt`, `Apache-2.0.txt`, `Arduino-copyrights.txt` |
| Arduino BLE library, by Neil Kolban and others | Apache 2.0 | `Apache-2.0.txt`, `Arduino-BLE-NOTICE.txt` |
| Espressif's ESP-IDF 5.5 (source code: https://github.com/espressif/esp-idf), with the radio libraries and the MQTT client | Apache 2.0 | `Apache-2.0.txt`, `ESP-IDF-copyrights.txt` |
| Mbed TLS | Apache 2.0 | `Apache-2.0.txt` |
| Apache NimBLE (Bluetooth) | Apache 2.0 | `Apache-2.0.txt`, `NimBLE-NOTICE.txt` |
| tinycrypt, by Intel | BSD 3-Clause | `tinycrypt.txt` |
| FreeRTOS, cJSON, http_parser, esp_littlefs, Tensilica (Xtensa) parts | MIT | `FreeRTOS.txt`, `espressif__cjson.txt`, `http_parser.txt`, `joltwallet__littlefs.txt`, `ESP-IDF-copyrights.txt` |
| lwIP, wpa_supplicant, littlefs (by Arm), TLSF, protobuf-c, newlib | BSD and other permissive licenses | `lwIP.txt`, `wpa_supplicant.txt`, `littlefs.txt`, `ESP-IDF-copyrights.txt`, `protobuf-c.txt`, `newlib.txt` |
| libb64 | public domain | `libb64.txt` |
| GCC runtime libraries (libgcc, libstdc++) | GPL 3.0 with the GCC Runtime Library Exception, which allows this use | `GCC-GPL-3.0.txt`, `GCC-runtime-exception.txt` |

## Replacing Arduino with another version (LGPL 2.1)

This firmware uses the Arduino core for the ESP32, covered by the LGPL 2.1 or later, unchanged, in version 3.3.8. You can replace it with another version, or with one you changed, and build the firmware again. What you need (AIA-FORTH already compiled, the source code of the Arduino used and the instructions) is in the file **AIA-FORTH-relink**, published in the same place as this package, with the same version number. You may modify the whole for your own use and reverse engineer it to debug those modifications.
