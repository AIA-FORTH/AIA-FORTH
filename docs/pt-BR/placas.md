# Placas

[English](../en/boards.md) · Português

| | ESP32 | ESP32-C3 SuperMini | ESP-Mosaico (ESP32-S31) | ESP32-S3 |
|---|:---:|:---:|:---:|:---:|
| **Situação** | suportada | suportada | em preparação | prevista |
| Arquitetura | Xtensa | RISC-V | RISC-V | Xtensa |
| Forth completo: base, módulos, blocos, `INSTALL`, `RELOAD`, `UNINSTALL` | ✔ | ✔ | | |
| `COMPILE-NATIVE`: código de máquina gerado na própria placa | ✔ | ✔ | | |
| Overlay, `RUN` e `CHAIN` | ✔ | ✔ | | |
| Catálogo de módulos pela rede | ✔ | ✔ | | |
| Wi-Fi, console pela rede e MQTT | ✔ | ✔ | | |
| Infravermelho, GPIO, ADC e PWM | ✔ | ✔ | | |
| Bluetooth (BLE) | | ✔ | | |
| Aplicação real | jogos com tela virtual (NOVA) | ILLUMINARE (Home Assistant → MQTT → placa → infravermelho) | | |

O mesmo pacote e o mesmo instalador servem para todas as placas suportadas: o `instalar.bat` reconhece a placa sozinho. Veja [Comece aqui](comece.md).

---

## ESP32

[A PREENCHER: especificação do ESP32 no mesmo formato da seção do ESP32-C3.]

---

## ESP32-C3 SuperMini

### 1. Placa e chip

| | |
|---|---|
| Placa | ESP32-C3 SuperMini (placa pequena, USB-C) |
| Chip | Espressif ESP32-C3 |
| Arquitetura | RISC-V, 32 bits, um núcleo |
| RAM do chip | 400 KB |
| Flash | 4 MB |
| Memória do Forth (dicionário) | 32 KB |
| Divisão da flash | programa 1,25 MB · código de máquina 512 KB · arquivos (módulos, blocos) cerca de 2,1 MB |
| Conexão com o PC | USB do próprio chip (não precisa de driver) |
| Rádio | Wi-Fi 2,4 GHz e Bluetooth LE |

### 2. Recursos do AIA-FORTH na placa

| Recurso | No C3 |
|---|---|
| Forth completo: base, blocos, módulos, `INSTALL`, `RELOAD`, `UNINSTALL` | sim |
| `COMPILE-NATIVE`: código de máquina RISC-V gerado na própria placa | sim; a base vem compilada na instalação (127 palavras) |
| Overlay: módulo guardado na flash, já em código de máquina, que entra só quando é usado | sim |
| `RUN` e `CHAIN` | sim |
| Catálogo de módulos pela rede (`CATALOG`, `DOWNLOAD`, `APPS`, `n APP`) | sim |
| Wi-Fi, com reconexão sozinha | sim |
| Console Forth pela rede (TCP, porta 23, com senha) | sim |
| MQTT (cliente; fala com qualquer broker, como o do Home Assistant) | sim |
| Infravermelho e pulsos (RMT): transmitir e receber | sim |
| GPIO, ADC, PWM | sim |
| Bluetooth LE: configurar o Wi-Fi pelo celular e uso no programa | sim |
| Mensagens em português ou inglês, escolhidas na instalação | sim |

Com 32 KB de Forth, o overlay é o caminho natural para programas grandes: cada parte fica guardada na flash e entra na memória só quando roda.

### 3. Configurar o Wi-Fi pelo celular (Bluetooth)

Serve para informar a rede sem cabo e sem PC.

1. Ligue a placa. Sem rede gravada, ela entra sozinha no modo de configuração.
   Com rede gravada (por exemplo, depois de trocar a senha do roteador): segure o botão **BOOT** por 5 segundos com a placa ligada. Ela fica 5 minutos nesse modo.
2. No celular, instale um terminal Bluetooth LE com o serviço "Nordic UART" (por exemplo, nRF Connect ou Serial Bluetooth Terminal).
3. Conecte em **AIA-FORTH-C3** e ative as notificações.
4. Digite:
   ```forth
   S" nome-da-rede" S" senha-da-rede" WIFI-CONFIG WIFI-SAVE BYE
   ```
5. A placa reinicia e conecta no Wi-Fi. Daí em diante, conecta sozinha a cada boot e depois de uma falta de luz.

A mesma linha funciona pela USB, no editor. Quem não quiser esse modo: `0 BOOT-BLE-CONFIG`.

Durante o modo de configuração não há PIN: use-o em casa, sem estranhos por perto.

### 4. Pinos

| Pino | Uso |
|---|---|
| GPIO 0, 1, 3, 4 | livres, com ADC |
| GPIO 2 | livre, com ADC; lido no boot: não force nível baixo ao ligar |
| GPIO 5, 6, 7, 10, 20, 21 | livres, sem ADC |
| GPIO 8 | LED da placa; lido no boot: não force nível baixo ao ligar |
| GPIO 9 | botão BOOT (também entra no modo de configuração pelo Bluetooth) |
| GPIO 11 a 19 | reservados (flash e USB); a placa recusa o uso (erro -295) |

`n GPIO-VALID? .` confere um pino. Um pino já em uso por PWM, ADC ou infravermelho recusa outro uso (erro -296).

**Cuidados de ligação**
- Os pinos trabalham em 3,3 V.
- Cargas de potência (LED infravermelho, motor, relé) vão por transistor, nunca direto no pino.
- Carga feita para pulsos (como um LED infravermelho) não deve ficar ligada direto: use `RMT-SEND`, não `1 n GPIO!`.
- Com o modo de configuração pelo Bluetooth ligado, não use o GPIO 9 no programa.

### 5. Características da placa

| Característica | Como lidar |
|---|---|
| Wi-Fi e Bluetooth não ficam ligados ao mesmo tempo (a RAM do chip não comporta os dois) | a placa escolhe um por vez: `BOOT-WIFI` ou `BOOT-BLE`; o Bluetooth de configuração sai da memória sozinho depois de configurar |
| Memória do Forth de 32 KB | módulos grandes ficam guardados e entram por overlay, `RUN` ou `CHAIN` |
| Antena pequena da SuperMini | o firmware já usa a potência de transmissão que funciona melhor nessa placa |
| Console pela rede: um usuário por vez, sem criptografia | usar só na rede local |
| Atualização do firmware só pela USB | `instalar.bat` |

RAM livre medida na placa: 152 KB sem nada ligado; 95 KB com Wi-Fi; cerca de 74 KB com Wi-Fi e MQTT; 75 KB com Bluetooth.

### 6. Instalação: o que muda em relação ao ESP32

O mesmo pacote e o mesmo `instalar.bat`: ele reconhece a placa sozinho. As diferenças:
- O C3 usa a USB do próprio chip: não precisa de driver.
- Se a placa não responder: segure **BOOT**, aperte e solte **RESET**, solte o BOOT e rode de novo.
- Depois de instalar, sem rede gravada, a placa sobe no modo de configuração pelo Bluetooth (seção 3). O Wi-Fi também pode ser configurado pela USB, no editor.

### 7. Aplicação real: ILLUMINARE

O ILLUMINARE é o primeiro aplicativo feito inteiro em AIA-FORTH. Uma placa C3 controla um painel de luzes de 2011 que só obedece a controle remoto infravermelho. O Home Assistant manda o comando pelo MQTT (`POWER`, `3 SCENE`), a placa executa as palavras Forth e envia o sinal infravermelho ao painel. Tem botão na placa e um LED que mostra o estado da rede, e funciona sozinha, ligada numa fonte USB, sem computador. Está em uso desde 08/11/2026.

