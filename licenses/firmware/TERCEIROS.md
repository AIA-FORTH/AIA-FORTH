# Programas de outros autores no firmware da ESP32 e do ESP32-C3

Cada um continua com a licença do seu autor. Os termos do firmware do AIA-FORTH valem só para a parte feita pelo AIA-FORTH e não limitam os direitos que essas licenças dão a você. Os textos completos estão nesta pasta.

| Componente | Licença | Arquivos |
|---|---|---|
| Núcleo Arduino para ESP32 3.3.8, da Espressif (código-fonte: https://github.com/espressif/arduino-esp32/tree/3.3.8), com Wi-Fi, servidor web, rede e arquivos | LGPL 2.1 ou posterior; partes em Apache 2.0 e MIT | `LGPL-2.1.txt`, `Apache-2.0.txt`, `Arduino-copyrights.txt` |
| Biblioteca BLE do Arduino, de Neil Kolban e outros | Apache 2.0 | `Apache-2.0.txt`, `Arduino-BLE-NOTICE.txt` |
| ESP-IDF 5.5, da Espressif (código-fonte: https://github.com/espressif/esp-idf), com as bibliotecas do rádio e o cliente MQTT | Apache 2.0 | `Apache-2.0.txt`, `ESP-IDF-copyrights.txt` |
| Mbed TLS | Apache 2.0 | `Apache-2.0.txt` |
| Apache NimBLE (Bluetooth) | Apache 2.0 | `Apache-2.0.txt`, `NimBLE-NOTICE.txt` |
| tinycrypt, da Intel | BSD 3 cláusulas | `tinycrypt.txt` |
| FreeRTOS, cJSON, http_parser, esp_littlefs, partes da Tensilica (Xtensa) | MIT | `FreeRTOS.txt`, `espressif__cjson.txt`, `http_parser.txt`, `joltwallet__littlefs.txt`, `ESP-IDF-copyrights.txt` |
| lwIP, wpa_supplicant, littlefs (da Arm), TLSF, protobuf-c, newlib | BSD e outras permissivas | `lwIP.txt`, `wpa_supplicant.txt`, `littlefs.txt`, `ESP-IDF-copyrights.txt`, `protobuf-c.txt`, `newlib.txt` |
| libb64 | domínio público | `libb64.txt` |
| Bibliotecas de execução do GCC (libgcc, libstdc++) | GPL 3.0 com a GCC Runtime Library Exception, que permite este uso | `GCC-GPL-3.0.txt`, `GCC-runtime-exception.txt` |

## Trocar o Arduino por outra versão (LGPL 2.1)

Este firmware usa o núcleo Arduino para ESP32, coberto pela LGPL 2.1 ou posterior, sem mudanças, na versão 3.3.8. Você pode trocá-lo por outra versão, ou por uma que você mudou, e montar o firmware de novo. O que é preciso (o AIA-FORTH já compilado, o código-fonte do Arduino usado e as instruções) está no arquivo **AIA-FORTH-relink**, publicado no mesmo lugar deste pacote, com o mesmo número de versão. Você pode modificar o conjunto para o seu próprio uso e fazer engenharia reversa para depurar essas modificações.
