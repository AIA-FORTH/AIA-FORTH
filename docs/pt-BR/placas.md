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

### 1. Placa e chip

| | |
|---|---|
| Placa | ESP32 DevKit comum (testado com ESP32-D0WD-V3) |
| Chip | Espressif ESP32 |
| Arquitetura | Xtensa LX6, 32 bits, dois núcleos, 240 MHz |
| RAM do chip | 520 KB |
| Flash | 4 MB |
| Memória do Forth (dicionário) | 56 KB |
| Divisão da flash | programa 2 MB · código de máquina 512 KB · arquivos (módulos, blocos) 1.408 KB |
| Conexão com o PC | USB-serial da placa (CP2102 na placa testada), a 1.500.000 baud |
| Rádio | Wi-Fi 2,4 GHz |

### 2. Recursos do AIA-FORTH na placa

| Recurso | No ESP32 |
|---|---|
| Forth completo: base, blocos, módulos, `INSTALL`, `RELOAD`, `UNINSTALL` | sim |
| `COMPILE-NATIVE`: código de máquina Xtensa gerado na própria placa | sim; a base vem compilada na instalação (127 palavras) |
| Overlay: módulo guardado na flash, já em código de máquina, que entra só quando é usado | sim |
| `RUN` e `CHAIN` | sim |
| Catálogo de módulos pela rede (`CATALOG`, `DOWNLOAD`, `APPS`, `n APP`) | sim |
| Wi-Fi, com reconexão sozinha | sim |
| Console Forth pela rede (TCP, porta 23, com senha) | sim |
| MQTT (cliente; fala com qualquer broker, como o do Home Assistant) | sim |
| Infravermelho e pulsos (RMT): transmitir e receber | sim |
| GPIO, ADC, PWM | sim |
| Tela virtual (`SCREEN`): jogos e desenhos numa janela do editor, sem tela de verdade | sim |
| Mensagens em português ou inglês, escolhidas na instalação | sim |

Foi no ESP32 que o desempenho foi medido: o código nativo ganha do MicroPython em todos os testes e empata ou ganha do C++ no laço e na soma.

### 3. Configurar o Wi-Fi

O ESP32 configura a rede pela USB, no editor:

```forth
S" nome-da-rede" S" senha-da-rede" WIFI-CONFIG WIFI-SAVE BYE
```

A placa reinicia e conecta. Daí em diante, conecta sozinha a cada boot e depois de uma falta de luz, e tenta de novo sozinha se a rede cair. `WIFI-STATUS .` mostra `2` quando está conectada.

### 4. Pinos

| Pino | Uso |
|---|---|
| GPIO 4, 13, 14, 16 a 19, 21 a 23, 25 a 27 | livres |
| GPIO 32 a 39 | com ADC |
| GPIO 34 a 39 | só entrada (sem saída e sem resistor interno) |
| GPIO 0, 2, 5, 12, 15 | lidos no boot: livres, mas não force nível ao ligar a placa (o GPIO 12 em nível alto no boot impede a placa de iniciar) |
| GPIO 0 | também é o botão BOOT |
| GPIO 1 e 3 | console USB-serial: a placa recusa o uso (erro -295) |
| GPIO 6 a 11 | flash: a placa recusa o uso (erro -295) |

`n GPIO-VALID? .` confere um pino. Um pino já em uso por PWM, ADC ou infravermelho recusa outro uso (erro -296).

**Cuidados de ligação**
- Os pinos trabalham em 3,3 V.
- Motor, servo, relé e LED de potência vão por transistor ou driver, com fonte própria. Um servo alimentado pela placa derruba a alimentação dela.
- Carga feita para pulsos (como um LED infravermelho) não deve ficar ligada direto: use `RMT-SEND`, não `1 n GPIO!`.

### 5. Características da placa

| Característica | Como lidar |
|---|---|
| ADC só nos GPIO 32 a 39 (os outros canais do chip disputam com o Wi-Fi) | ligar sensores analógicos nesses pinos |
| Bluetooth não é usado pelo AIA-FORTH no ESP32 | o Wi-Fi é configurado pela USB |
| Precisa do driver da USB-serial da placa (CP210x na placa testada) | instalar uma vez no PC |
| Console pela rede: um usuário por vez, sem criptografia | usar só na rede local |
| Atualização do firmware pela USB | `instalar.bat` |

Com 56 KB de Forth e 1,4 MB de arquivos, cabem programas grandes; o overlay continua disponível para dividir aplicações em partes.

### 6. Instalação

O mesmo pacote e o mesmo `instalar.bat` do C3: ele reconhece a placa sozinho. No ESP32:
- Instale antes o driver CP210x, se a porta não aparecer.
- Se a placa não responder: segure **BOOT**, aperte e solte **EN** (o reset do DevKit), solte o BOOT e rode de novo.
- Depois de instalar, configure o Wi-Fi pela USB (seção 3).

### 7. Aplicação real: jogos com tela virtual

O jogo **NOVA** roda inteiro no ESP32, em cinco módulos (abertura, asteroides, pouso, nave-mãe e fim) que se revezam na memória com `CHAIN`: só uma parte fica carregada por vez. A imagem aparece numa janela do editor, sem tela de verdade; as setas do teclado chegam à placa como teclas. 278 das 280 palavras do jogo rodam em código de máquina, a 16 a 20 quadros por segundo. O catálogo traz também BREAKOUT, FOGUETE e CORRIDA, baixados pela rede com `DOWNLOAD`.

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

