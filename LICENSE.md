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

The AIA-FORTH packages for the ESP-Mosaico also contain programs by other authors. Each one keeps its author's license. The AIA-FORTH firmware terms apply only to the part made by AIA-FORTH and do not limit the rights those licenses give you.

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
| cffi, reedsolo | MIT-0 (reedsolo: or Unlicense) |
| PyYAML, rich, rich-click, markdown-it-py, mdurl | MIT |

The full license texts come with each package, in the `licenses` folder.

ESP32, ESP-IDF and ESP-Mosaico are names of Espressif Systems. Python is a trademark of the Python Software Foundation. AIA-FORTH is an independent project, not affiliated with them.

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

Os pacotes do AIA-FORTH para o ESP-Mosaico trazem também programas de outros autores. Cada um continua com a licença do seu autor. Os termos do firmware do AIA-FORTH valem só para a parte feita pelo AIA-FORTH e não limitam os direitos que essas licenças dão a você.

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
| cffi, reedsolo | MIT-0 (reedsolo: ou Unlicense) |
| PyYAML, rich, rich-click, markdown-it-py, mdurl | MIT |

Os textos completos das licenças acompanham cada pacote, na pasta `licenses`.

ESP32, ESP-IDF e ESP-Mosaico são nomes da Espressif Systems. Python é marca da Python Software Foundation. O AIA-FORTH é um projeto independente, sem vínculo com elas.
