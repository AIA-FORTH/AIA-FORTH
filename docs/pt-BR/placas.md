# Placas

[English](../en/boards.md) · Português

| | ESP32 | ESP32-C3 SuperMini | Arduino Nano RP2040 Connect | ESP-Mosaico (ESP32-S31) | ESP32-S3 |
|---|:---:|:---:|:---:|:---:|:---:|
| **Situação** | suportada | suportada | suportada | em preparação | prevista |
| Arquitetura | Xtensa | RISC-V | ARM Cortex-M0+ | RISC-V | Xtensa |
| Forth completo: base, módulos, blocos, `INSTALL`, `RELOAD`, `UNINSTALL` | ✔ | ✔ | ✔ | | |
| `COMPILE-NATIVE`: código de máquina gerado na própria placa | ✔ | ✔ | ✔ | | |
| Overlay, `RUN` e `CHAIN` | ✔ | ✔ | ✔ | | |
| Catálogo de módulos pela rede | ✔ | ✔ | | | |
| Wi-Fi e MQTT | ✔ | ✔ | ✔ | | |
| Console Forth pela rede | ✔ | ✔ | | | |
| GPIO, ADC e PWM | ✔ | ✔ | ✔ | | |
| I2C | ✔ | ✔ | ✔ | | |
| Pulsos com tempo exato: infravermelho, ultrassom (extensão `RMT`) | ✔ | ✔ | ✔ | | |
<!-- RMT: envio testado na Nano e no ESP32-C3 (02/12); ESP32 só compilado; recepção de sinal real ainda não testada (code-2, 016). -->
| Bluetooth (BLE) | | ✔ | | | |
| Sensor de movimento e microfone na placa | | | ✔ | | |
| Aplicação real | jogos com tela virtual (NOVA) | ILLUMINARE (Home Assistant → MQTT → placa → infravermelho) | | | |

O mesmo pacote e o mesmo instalador servem para todas as placas suportadas: o `instalar.bat` reconhece a placa sozinho. Veja [Comece aqui](comece.md).

## Um AIA-FORTH para todas as placas

O AIA-FORTH tem um núcleo só, comum a todas as placas. O que é de uma placa (pinos, rádio, sensores) fica numa parte própria dela.

- **Uma correção vale para todas as placas.** O que é consertado uma vez chega ao ESP32, ao ESP32-C3, à Nano RP2040 Connect e ao Forth do PC.
- **O mesmo programa roda em qualquer placa.** Mesmas palavras, mesma base, mesmas mensagens.
- **Você não escolhe "versão da placa".** O instalador reconhece a placa e grava o firmware certo. A língua das mensagens é escolhida na instalação.

### Toda palavra existe em toda placa

Se a placa não tem o recurso, a palavra existe assim mesmo e só dá erro (-310) quando é usada. O programa carrega e o resto roda. Um programa feito para a Nano roda no ESP32-C3 e só para na linha que usa o microfone.

| Palavra | O que faz |
|---|---|
| `RESOURCES` | mostra os recursos desta placa |
| `S" MIC" HAS?` | deixa verdadeiro ou falso na pilha, para o programa decidir |
| `NEEDS MIC` | no começo de um módulo ou bloco: sem o recurso, para ali (-311) e nada do módulo fica carregado; para acessórios (como um sensor no I2C), confere também se ele responde |

Recursos de cada placa:

| Placa | `RESOURCES` |
|---|---|
| ESP32 | `GPIO ADC PWM WIFI NET MQTT I2C RMT` |
| ESP32-C3 SuperMini | `GPIO ADC PWM WIFI NET MQTT BLE I2C RMT` |
| Arduino Nano RP2040 Connect | `GPIO ADC PWM WIFI MQTT I2C MIC RMT` |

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

---

## Arduino Nano RP2040 Connect

### 1. Placa e chip

| | |
|---|---|
| Placa | Arduino Nano RP2040 Connect |
| Chip | Raspberry Pi RP2040, 133 MHz |
| Arquitetura | ARM Cortex-M0+, 32 bits, dois núcleos |
| RAM do chip | 264 KB |
| Flash | 16 MB |
| Memória do Forth (dicionário) | 80 KB |
| Conexão com o PC | USB do próprio chip (não precisa de driver) |
| Rádio | Wi-Fi 2,4 GHz pelo módulo u-blox NINA-W102 |
| Na placa | sensor de movimento LSM6DSOX (acelerômetro, giroscópio e temperatura) e microfone |

### 2. Recursos do AIA-FORTH na placa

| Recurso | Na Nano RP2040 Connect |
|---|---|
| Forth completo: base, blocos, módulos, `INSTALL`, `RELOAD`, `UNINSTALL` | sim |
| `COMPILE-NATIVE`: código de máquina ARM Thumb gerado na própria placa | sim; a base vem compilada na instalação (127 palavras) |
| Wi-Fi e MQTT | sim |
| GPIO, ADC e PWM | sim |
| I2C | sim |
| Sensor de movimento | sim, pelo módulo `IMU` do catálogo |
| Microfone | sim: `MIC-START`, `MIC-LEVEL`, `MIC-READ`, `MIC-STOP` |
| Pulsos com tempo exato (extensão `RMT`): infravermelho pelo módulo `IR` | sim |
| Mensagens em português ou inglês, escolhidas na instalação | sim |

### 3. Configurar o Wi-Fi

Pela USB, no editor:

```forth
S" minha-rede" S" minha-senha" WIFI-JOIN
```

A placa conecta, guarda a rede e responde em texto. Daí em diante, conecta sozinha ao ligar.

### 4. Pinos

O número usado nas palavras é o GPIO do RP2040, como nas outras placas.

| Placa | D0 | D1 | D2 | D3 | D4 | D5 | D6 | D7 | D8 | D9 | D10 | D11 | D12 | D13 (LED) | A0 | A1 | A2 | A3 | A4/SDA | A5/SCL |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| GPIO | 1 | 0 | 25 | 15 | 16 | 17 | 18 | 19 | 20 | 21 | 5 | 7 | 4 | 6 | 26 | 27 | 28 | 29 | 12 | 13 |

- ADC: A0 a A3 (GPIO 26 a 29), 12 bits, `ADC-MV@` de 0 a 3300 mV.
- PWM: dois pinos do mesmo bloco (GPIO 2n e 2n+1) dividem a frequência.
- Os pinos trabalham em 3,3 V.

### 5. Características da placa

| Característica | Como lidar |
|---|---|
| O filtro do microfone ocupa 48 KB fixos de RAM | por isso a memória do Forth é de 80 KB |
| MQTT publica com QoS 0 | assina com QoS 0 ou 1 |
| A rede é atendida enquanto o Forth espera tecla, no `PAUSE` e no `MS` | em laços longos, chame `PAUSE` |

### 6. Instalação: o que muda

O mesmo pacote e o mesmo `instalar.bat`: ele reconhece a placa sozinho.
- A Nano usa a USB do próprio chip: não precisa de driver.
- Se a placa não responder: ligue um fio entre os pinos **REC** e **GND**, aperte e solte o **RESET**, tire o fio e rode de novo.

### 7. Sensor de movimento e microfone

```forth
IMU-START IMU-SHOW         \ aceleração, giro e temperatura
MIC-START 500 MIC-LEVEL . .  MIC-STOP   \ pico e média do som
```
