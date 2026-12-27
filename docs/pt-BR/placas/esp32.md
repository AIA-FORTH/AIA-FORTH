# ESP32

[← Todas as placas](../placas.md) · [English](../../en/boards/esp32.md) · Português

A placa mais comum, com mais espaço livre para programas e jogos com tela no computador.

**Situação:** em testes. O AIA-FORTH já roda nesta placa; falta publicar o pacote.

[Baixar](#baixar) · [Instalar](#instalar) · [Wi-Fi](#wi-fi) · [Pinos](#pinos) · [Recursos e limites](#recursos-e-limites) · [Exemplos](#exemplos)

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
| Rádio | Wi-Fi 2,4 GHz e Bluetooth LE |

## Baixar

O pacote desta placa ainda não foi publicado. Quando estiver pronto, aparece aqui e na tabela [Escolha a sua placa](../placas.md), um para português e um para inglês.

## Instalar

Assim que o pacote sair:

Descompacte o pacote, ligue a placa na USB e rode `instalar.bat`. O passo a passo comum a todas as placas, com a cópia de segurança, está em [Comece aqui](../comece.md#instalar).

O que é desta placa:

- **A instalação apaga a placa.** Antes, o instalador copia a flash inteira.
- Se a porta não aparecer, instale o driver **CP210x** da Silicon Labs.
- Se a placa não responder: segure **BOOT**, aperte e solte **EN** (o reset do DevKit), solte o BOOT e rode de novo.
- Placa nova, sem nada a guardar: `instalar.bat --no-copy`.

## Wi-Fi

Dois jeitos, sem digitar Forth:

- **Pelo cabo:** rode o `wifi.bat`. A placa procura as redes; você escolhe pelo número e digita a senha.
- **Pelo celular, sem cabo e sem aplicativo:** a placa abre uma rede própria, **AIA-FORTH-XXXXXX**. Entre nela, escolha a sua rede na página que aparece e digite a senha.

Para abrir a rede própria na hora, segure o botão **BOOT** por 5 segundos com a placa ligada.

Passo a passo, senha da placa, MQTT e comandos em Forth: [Ligar a placa no Wi-Fi](../wifi.md).

## Pinos

| Pino | Uso |
|---|---|
| GPIO 4, 13, 14, 16 a 19, 21 a 23, 25 a 27 | livres |
| GPIO 32 a 39 | com ADC |
| GPIO 34 a 39 | só entrada (sem saída e sem resistor interno) |
| GPIO 0, 2, 5, 12, 15 | lidos no boot: livres, mas não force nível ao ligar a placa (o GPIO 12 em nível alto no boot impede a placa de iniciar) |
| GPIO 0 | também é o botão BOOT (segurado 5 s, abre a rede própria da placa): evite no programa |
| GPIO 1 e 3 | console USB-serial: a placa recusa o uso (erro -295) |
| GPIO 6 a 11 | flash: a placa recusa o uso (erro -295) |

`n GPIO-VALID? .` confere um pino. Um pino já em uso por PWM, ADC ou infravermelho recusa outro uso (erro -296).

**Cuidados de ligação**
- Os pinos trabalham em 3,3 V.
- Motor, servo, relé e LED de potência vão por transistor ou driver, com fonte própria. Um servo alimentado pela placa derruba a alimentação dela.
- Carga feita para pulsos (como um LED infravermelho) não deve ficar ligada direto: use `RMT-SEND`, não `1 n GPIO!`.

## Recursos e limites

| Recurso | No ESP32 |
|---|---|
| Forth completo: base, blocos, módulos, `INSTALL`, `RELOAD`, `UNINSTALL` | sim |
| `COMPILE-NATIVE`: código de máquina Xtensa gerado na própria placa | sim; a base vem compilada na instalação (127 palavras) |
| Overlay: módulo guardado na flash, já em código de máquina, que entra só quando é usado | sim |
| `RUN` e `CHAIN` | sim |
| Catálogo de módulos pela rede (`CATALOG`, `DOWNLOAD`, `APPS`, `n APP`) | sim |
| Wi-Fi, com reconexão sozinha | sim |
| Rede própria da placa: ligar a placa no Wi-Fi pelo celular, sem cabo e sem aplicativo | sim |
| Bluetooth LE no programa | sim, desligado de fábrica (`-1 BOOT-BLE`) |
| Console Forth pela rede (TCP, porta 23, com senha) | sim |
| MQTT (cliente; fala com qualquer broker, como o do Home Assistant) | sim |
| Infravermelho e pulsos (RMT): transmitir e receber | sim |
| GPIO, ADC, PWM | sim |
| Tela virtual (`SCREEN`): jogos e desenhos numa janela do editor, sem tela de verdade | sim |
| Mensagens em português ou inglês, escolhidas na instalação | sim |

Foi no ESP32 que o desempenho foi medido: o código nativo ganha do MicroPython em todos os testes e empata ou ganha do C++ no laço e na soma. [Tabela completa](../desempenho.md).

**Limites e como lidar**

| Característica | Como lidar |
|---|---|
| ADC só nos GPIO 32 a 39 (os outros canais do chip disputam com o Wi-Fi) | ligar sensores analógicos nesses pinos |
| A rede própria da placa usa uns 20 KB de RAM enquanto está aberta | ela só abre quando precisa e fecha sozinha; a memória volta ao fechar |
| Precisa do driver da USB-serial da placa (CP210x na placa testada) | instalar uma vez no PC |
| Console pela rede: um usuário por vez, sem criptografia | usar só na rede local |
| Atualização do firmware pela USB | `instalar.bat` |

Com 56 KB de Forth e 1,4 MB de arquivos, cabem programas grandes; o overlay continua disponível para dividir aplicações em partes.

## Exemplos

O jogo **NOVA** roda inteiro no ESP32, em cinco módulos (abertura, asteroides, pouso, nave-mãe e fim) que se revezam na memória com `CHAIN`: só uma parte fica carregada por vez. A imagem aparece numa janela do editor, sem tela de verdade; as setas do teclado chegam à placa como teclas. 278 das 280 palavras do jogo rodam em código de máquina, a 16 a 20 quadros por segundo. O catálogo traz também BREAKOUT, FOGUETE e CORRIDA, baixados pela rede com `DOWNLOAD`.

Também: [infravermelho](../exemplos.md#infravermelho), [piscar um LED](../modulos.md#o-primeiro-módulo-piscar-o-led) e [placas que conversam pelo rádio](../modulos.md#placas-que-conversam-peers-e-peers-call).
