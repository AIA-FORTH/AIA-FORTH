# AIA-FORTH licenses

Each part of AIA-FORTH has its own license.

| Part | License |
|---|---|
| Firmware (compiled binary for each board) | terms below |
| Forth base, modules, examples and measurement programs | [MIT](LICENSE-MIT.txt) |
| Installer and editor | [MIT](LICENSE-MIT.txt) |
| Documentation | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/legalcode): copy, translate and adapt it, giving credit to AIA-FORTH |

## Firmware

Free for personal use, study and research. For commercial use, ask for permission: aiaforth.dev@gmail.com.
Permission does not mean payment: for microenterprises and small projects, it can be free of charge.

## What you write

The words, modules and applications you write in Forth are yours and do not have to be published.

## Third-party components

The AIA-FORTH packages also contain programs by other authors. Each one keeps its author's license. The AIA-FORTH firmware terms apply only to the part made by AIA-FORTH and do not limit the rights those licenses give you.

**In the firmware (ESP-Mosaico)**

The firmware is based on Espressif's `esp-mosaico-claw` 0.6.0, modified to include AIA-FORTH.

| Component | License |
|---|---|
| esp-mosaico-claw, ESP-Claw, ESP-IDF 6.2 and most of Espressif's components | Apache 2.0 |
| Espressif's audio, video and image components and ESP Board Manager | Espressif Modified MIT and ESPRESSIF MIT: for use with Espressif products only |
| LVGL, Lua, cJSON, FreeRTOS, TinyUSB, http_parser, quirc, parts of OpenMV | MIT |
| lwIP, wpa_supplicant, littlefs, AprilTag, TLSF, argtable3, linenoise, Bosch Sensortec sensors | BSD |
| Mbed TLS | Apache 2.0 |
| Dhara | its own permissive license |
| FreeType | FreeType License. Portions of this software are copyright The FreeType Project (www.freetype.org). All rights reserved. |
| picolibc | BSD and other permissive licenses |
| GCC runtime libraries (libgcc, libstdc++) | GPL 3.0 with the GCC Runtime Library Exception, which allows this use |
| Noto Sans and Montserrat fonts | SIL Open Font License 1.1 |
| DejaVu fonts | DejaVu/Bitstream Vera license |

**In the firmware (ESP32 and ESP32-C3)**

| Component | License |
|---|---|
| Espressif's Arduino core for the ESP32 3.3.8 (source code: https://github.com/espressif/arduino-esp32/tree/3.3.8), with Wi-Fi, web server, network and files | LGPL 2.1 or later; parts under Apache 2.0 and MIT |
| Arduino BLE library, by Neil Kolban and others | Apache 2.0 |
| Espressif's ESP-IDF 5.5 (source code: https://github.com/espressif/esp-idf), with the radio libraries and the MQTT client | Apache 2.0 |
| Mbed TLS, Apache NimBLE (Bluetooth) | Apache 2.0 |
| tinycrypt, by Intel | BSD 3-Clause |
| FreeRTOS, cJSON, http_parser, esp_littlefs, Tensilica parts (Xtensa) | MIT |
| lwIP, wpa_supplicant, littlefs, TLSF, protobuf-c, newlib | BSD and other permissive licenses |
| libb64 | public domain |
| GCC runtime libraries (libgcc, libstdc++) | GPL 3.0 with the GCC Runtime Library Exception, which allows this use |

The firmware uses the Arduino core 3.3.8 unmodified, under the LGPL. You can replace it with another version and build the firmware again: what you need (AIA-FORTH already compiled, the Arduino source code and the instructions) is in the **AIA-FORTH-relink** file, published in the same place as the package, with the same version number. You may modify the firmware for your own use and reverse engineer it to debug those modifications.

**In the firmware (Arduino Nano RP2040 Connect)**

| Component | License |
|---|---|
| Arduino core for the RP2040 (arduino-pico) 6.2.0, by Earle F. Philhower, III (source code: https://github.com/earlephilhower/arduino-pico/tree/6.2.0), and Arduino's ArduinoCore-API | LGPL 2.1 or later |
| Arduino's WiFiNINA 2.0.1 (source code: https://github.com/arduino-libraries/WiFiNINA), with 6 lines of `src/utility/wifi_drv.cpp` changed by AIA-FORTH | LGPL 2.1 or later |
| Arduino's Arduino_SpiNINA 0.0.2 (source code: https://github.com/arduino-libraries/Arduino_SpiNINA) | MPL 2.0 |
| PubSubClient 2.8, by Nicholas O'Leary; TinyUSB | MIT |
| Raspberry Pi Pico SDK | BSD 3-Clause |
| littlefs | BSD 3-Clause |
| OpenPDMFilter, by STMicroelectronics (microphone) | Apache 2.0 |
| lwIP, newlib | BSD and other permissive licenses |
| GCC runtime libraries (libgcc, libstdc++) | GPL 3.0 with the GCC Runtime Library Exception, which allows this use |

For the LGPL parts of the Nano firmware, the same applies: what you need to replace them and build the firmware again is in the `relink` folder of the Windows package.

**In the installer (Windows)**

| Component | License |
|---|---|
| Python 3.13 (official installer, unmodified) | PSF License 2 |
| Espressif's esptool 5.7.0 (unmodified; source code: https://github.com/espressif/esptool) | GPL 2.0 or later |
| Espressif's esp-flasher-stub 2.2.0 | Apache 2.0 or MIT |
| esp-pylib | Apache 2.0 |
| pyserial, click, colorama, intelhex, pycparser, websockets | BSD 3-Clause |
| Pygments | BSD 2-Clause |
| cryptography | Apache 2.0 or BSD 3-Clause |
| picotool 2.0.0, by Raspberry Pi (Nano RP2040 Connect; built by the pico-quick-toolchain project; source code: https://github.com/raspberrypi/picotool/tree/2.0.0) | BSD 3-Clause |
| libusb 1.0.27, inside picotool (source code: https://github.com/libusb/libusb/tree/v1.0.27) | LGPL 2.1 or later |
| libwinpthread, by the MinGW-w64 project, next to picotool | MIT and BSD |
| cffi, reedsolo | MIT-0 (reedsolo: or Unlicense) |
| PyYAML, rich, rich-click, markdown-it-py, mdurl | MIT |

To use picotool with another version of libusb, build it from the two source codes above and put your `picotool.exe` in the `ferramentas\picotool` folder of the package.

The full license texts come with each package, in the `licenses` folder.

ESP32, ESP-IDF and ESP-Mosaico are names of Espressif Systems. Arduino and Raspberry Pi are trademarks of their respective owners. Python is a trademark of the Python Software Foundation. AIA-FORTH is an independent project, not affiliated with them.

---

# Licenças do AIA-FORTH

Cada parte do AIA-FORTH tem a sua licença.

| Parte | Licença |
|---|---|
| Firmware (binário compilado para cada placa) | termos abaixo |
| Base em Forth, módulos, exemplos e programas de medição | [MIT](LICENSE-MIT.txt) |
| Instalador e editor | [MIT](LICENSE-MIT.txt) |
| Documentação | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/legalcode.pt): copie, traduza e adapte, citando o AIA-FORTH |

## Firmware

Grátis para uso pessoal, estudo e pesquisa. Para uso comercial, peça autorização: aiaforth.dev@gmail.com.
Autorização não significa pagamento: para microempresas e projetos pequenos, ela pode ser gratuita.

## O que você escreve

As palavras, os módulos e as aplicações que você escreve em Forth são seus e não precisam ser publicados.

## Componentes de terceiros

Os pacotes do AIA-FORTH trazem também programas de outros autores. Cada um continua com a licença do seu autor. Os termos do firmware do AIA-FORTH valem só para a parte feita pelo AIA-FORTH e não limitam os direitos que essas licenças dão a você.

**No firmware (ESP-Mosaico)**

O firmware parte do `esp-mosaico-claw` 0.6.0, da Espressif, modificado para incluir o AIA-FORTH.

| Componente | Licença |
|---|---|
| esp-mosaico-claw, ESP-Claw, ESP-IDF 6.2 e a maior parte dos componentes da Espressif | Apache 2.0 |
| Componentes de áudio, vídeo e imagem e ESP Board Manager, da Espressif | Espressif Modified MIT e ESPRESSIF MIT: uso só com produtos da Espressif |
| LVGL, Lua, cJSON, FreeRTOS, TinyUSB, http_parser, quirc, partes da OpenMV | MIT |
| lwIP, wpa_supplicant, littlefs, AprilTag, TLSF, argtable3, linenoise, sensores da Bosch Sensortec | BSD |
| Mbed TLS | Apache 2.0 |
| Dhara | licença própria, permissiva |
| FreeType | FreeType License. Partes deste programa têm copyright de The FreeType Project (www.freetype.org). Todos os direitos reservados. |
| picolibc | BSD e outras licenças permissivas |
| Bibliotecas de execução do GCC (libgcc, libstdc++) | GPL 3.0 com a GCC Runtime Library Exception, que permite este uso |
| Fontes Noto Sans e Montserrat | SIL Open Font License 1.1 |
| Fontes DejaVu | licença DejaVu/Bitstream Vera |

**No firmware (ESP32 e ESP32-C3)**

| Componente | Licença |
|---|---|
| Núcleo Arduino para a ESP32 3.3.8, da Espressif (código-fonte: https://github.com/espressif/arduino-esp32/tree/3.3.8), com Wi-Fi, servidor web, rede e arquivos | LGPL 2.1 ou posterior; partes em Apache 2.0 e MIT |
| Biblioteca BLE do Arduino, de Neil Kolban e outros | Apache 2.0 |
| ESP-IDF 5.5, da Espressif (código-fonte: https://github.com/espressif/esp-idf), com as bibliotecas de rádio e o cliente MQTT | Apache 2.0 |
| Mbed TLS, Apache NimBLE (Bluetooth) | Apache 2.0 |
| tinycrypt, da Intel | BSD 3 cláusulas |
| FreeRTOS, cJSON, http_parser, esp_littlefs, partes da Tensilica (Xtensa) | MIT |
| lwIP, wpa_supplicant, littlefs, TLSF, protobuf-c, newlib | BSD e outras licenças permissivas |
| libb64 | domínio público |
| Bibliotecas de execução do GCC (libgcc, libstdc++) | GPL 3.0 com a GCC Runtime Library Exception, que permite este uso |

O firmware usa o núcleo Arduino 3.3.8 sem alteração, sob a LGPL. Você pode trocá-lo por outra versão e montar o firmware de novo: o que é preciso (o AIA-FORTH já compilado, o código-fonte do Arduino e as instruções) está no arquivo **AIA-FORTH-relink**, publicado no mesmo lugar do pacote, com o mesmo número de versão. Você pode modificar o firmware para uso próprio e fazer engenharia reversa para depurar essas modificações.

**No firmware (Arduino Nano RP2040 Connect)**

| Componente | Licença |
|---|---|
| Núcleo Arduino para o RP2040 (arduino-pico) 6.2.0, de Earle F. Philhower, III (código-fonte: https://github.com/earlephilhower/arduino-pico/tree/6.2.0), e ArduinoCore-API, da Arduino | LGPL 2.1 ou posterior |
| WiFiNINA 2.0.1, da Arduino (código-fonte: https://github.com/arduino-libraries/WiFiNINA), com 6 linhas de `src/utility/wifi_drv.cpp` alteradas pelo AIA-FORTH | LGPL 2.1 ou posterior |
| Arduino_SpiNINA 0.0.2, da Arduino (código-fonte: https://github.com/arduino-libraries/Arduino_SpiNINA) | MPL 2.0 |
| PubSubClient 2.8, de Nicholas O'Leary; TinyUSB | MIT |
| Raspberry Pi Pico SDK | BSD 3 cláusulas |
| littlefs | BSD 3 cláusulas |
| OpenPDMFilter, da STMicroelectronics (microfone) | Apache 2.0 |
| lwIP, newlib | BSD e outras licenças permissivas |
| Bibliotecas de execução do GCC (libgcc, libstdc++) | GPL 3.0 com a GCC Runtime Library Exception, que permite este uso |

Para as partes em LGPL do firmware da Nano, vale o mesmo: o que é preciso para trocá-las e montar o firmware de novo está na pasta `relink` do pacote do Windows.

**No instalador (Windows)**

| Componente | Licença |
|---|---|
| Python 3.13 (instalador oficial, sem alteração) | PSF License 2 |
| esptool 5.7.0, da Espressif (sem alteração; código-fonte: https://github.com/espressif/esptool) | GPL 2.0 ou posterior |
| esp-flasher-stub 2.2.0, da Espressif | Apache 2.0 ou MIT |
| esp-pylib | Apache 2.0 |
| pyserial, click, colorama, intelhex, pycparser, websockets | BSD 3 cláusulas |
| Pygments | BSD 2 cláusulas |
| cryptography | Apache 2.0 ou BSD 3 cláusulas |
| picotool 2.0.0, da Raspberry Pi (Nano RP2040 Connect; compilado pelo projeto pico-quick-toolchain; código-fonte: https://github.com/raspberrypi/picotool/tree/2.0.0) | BSD 3 cláusulas |
| libusb 1.0.27, dentro do picotool (código-fonte: https://github.com/libusb/libusb/tree/v1.0.27) | LGPL 2.1 ou posterior |
| libwinpthread, do projeto MinGW-w64, ao lado do picotool | MIT e BSD |
| cffi, reedsolo | MIT-0 (reedsolo: ou Unlicense) |
| PyYAML, rich, rich-click, markdown-it-py, mdurl | MIT |

Para usar o picotool com outra versão da libusb, compile-o a partir dos dois códigos-fonte acima e ponha o seu `picotool.exe` na pasta `ferramentas\picotool` do pacote.

Os textos completos das licenças acompanham cada pacote, na pasta `licenses`.

ESP32, ESP-IDF e ESP-Mosaico são nomes da Espressif Systems. Arduino e Raspberry Pi são marcas dos seus donos. Python é marca da Python Software Foundation. O AIA-FORTH é um projeto independente, sem vínculo com elas.
