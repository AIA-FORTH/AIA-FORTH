# ESP32

[← Todas as placas](../placas.md) · [English](../../en/boards/esp32.md) · Português

A placa mais comum, com mais espaço livre para programas e jogos com tela no computador.

**Situação:** pronta para baixar, versão 1.1, em português e em inglês.

[Baixar](#baixar) · [Instalar](#instalar) · [Editor](#editor) · [Wi-Fi](#wi-fi) · [Pinos](#pinos) · [Recursos e limites](#recursos-e-limites) · [Exemplos](#exemplos)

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

| Arquivo | Para quê |
|---|---|
| [AIA-FORTH-1.1-Windows.zip](https://github.com/AIA-FORTH/AIA-FORTH/releases/download/v1.1/AIA-FORTH-1.1-Windows.zip) | instalador do Windows, com o editor e os módulos. Um arquivo só para todas as placas e para as duas línguas: ele pergunta a língua e a placa |
| [Página de instalação](https://aia-forth.github.io/AIA-FORTH/) | instala pelo Chrome ou pelo Edge, sem baixar nada |
| [Arquivo para a sua IA](../ia/aia-forth-para-ia-esp32.md) | ensina a sua IA a programar esta placa ([como usar](../guia-para-ia.md)) |

A soma sha256 do zip está na página de [Releases](https://github.com/AIA-FORTH/AIA-FORTH/releases).

## Instalar

### Pelo Windows

Descompacte o pacote, ligue a placa na USB e rode `instalar.bat`. Escolha a língua e, na lista de placas, **ESP32**. O passo a passo comum a todas as placas, com a cópia de segurança, está em [Comece aqui](../comece.md#pelo-windows).

O que é desta placa:

- **A instalação apaga a placa.** Antes, o instalador copia a flash inteira. Para manter módulos, blocos e redes, rode `atualizar.bat`.
- Se a porta não aparecer, instale o driver **CP210x** da Silicon Labs.
- O instalador pergunta se você quer o **Bluetooth**. Só Enter deixa desligado, com o Wi-Fi.
- Placa nova, sem nada a guardar: `instalar.bat --no-copy`.

### Pelo navegador

Abra a [página de instalação](https://aia-forth.github.io/AIA-FORTH/) no Chrome ou no Edge, clique em **Instalar na placa** e escolha a porta **CP2102** ou **CH340**. Depois, **Atualizar** mantém módulos, blocos e redes; **Instalar do zero** apaga tudo.

A página confere o que gravou e testa a placa, mas **não faz cópia antes** nem instala módulos. Passo a passo: [Comece aqui](../comece.md#pelo-navegador).

### Se a placa não responder

Segure **BOOT**, aperte e solte **EN** (o reset do DevKit), solte o BOOT e tente de novo.

## Editor

Escreva o programa no computador, mande para a placa e teste ali mesmo. Quando estiver certo, `INSTALL` guarda o programa na placa.

- **Editor do Windows:** vem no pacote (`abrir_editor.bat`). Fala com a placa pelo cabo ou, em **Placa pelo Wi-Fi...**, pela rede, com a senha da placa.
- **Editor do navegador:** na página de instalação, botão **Abrir o editor**. Usa o cabo.

[Conheça o editor](../editor.md).

## Wi-Fi

Dois jeitos, sem digitar Forth:

- **Pelo cabo:** rode o `wifi.bat`. A placa procura as redes; você escolhe pelo número e digita a senha.
- **Pelo celular, sem cabo e sem aplicativo:** a placa abre uma rede própria, **AIA-FORTH-XXXXXX**. Entre nela, escolha a sua rede na página que aparece e digite a senha. Se a página não abrir sozinha, digite **4.3.2.1** no navegador do celular.

Para abrir a rede própria na hora, segure o botão **BOOT** por 5 segundos com a placa ligada.

Passo a passo, senha da placa, MQTT e comandos em Forth: [Ligar a placa no Wi-Fi](../wifi.md).

## Pinos

| Pino | Uso |
|---|---|
| GPIO 4, 13, 14, 16 a 19, 23, 25 a 27 | livres |
| GPIO 21 e 22 | I2C: SDA no 21 e SCL no 22, fixos; sem I2C, livres |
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
| `COMPILE-NATIVE`: código de máquina Xtensa gerado na própria placa | sim; a base vem compilada na instalação (131 palavras) |
| Overlay: módulo guardado na flash, já em código de máquina, que entra só quando é usado | sim |
| `RUN` e `CHAIN` | sim |
| Catálogo de módulos pela rede (`CATALOG`, `DOWNLOAD`, `APPS`, `n APP`) | sim |
| Wi-Fi, com reconexão sozinha | sim |
| Rede própria da placa: ligar a placa no Wi-Fi pelo celular, sem cabo e sem aplicativo | sim |
| Bluetooth LE no programa | sim, desligado de fábrica; o instalador pergunta |
| Rádio entre placas (`PEERS` e `PEERS-CALL`, ESP-NOW) | sim |
| Editor do Windows pelo Wi-Fi, com senha | sim |
| Console Forth pela rede (TCP, porta 23, com senha) | sim |
| MQTT (cliente; fala com qualquer broker, como o do Home Assistant) | sim |
| Infravermelho e pulsos (RMT): transmitir e receber | sim |
| GPIO, ADC, PWM e I2C | sim |
| Tela virtual (`SCREEN`): jogos e desenhos numa janela do editor, sem tela de verdade | sim |
| Mensagens em português ou inglês, escolhidas na instalação | sim |

Foi no ESP32 que o desempenho foi medido: o código nativo ganha do MicroPython em todos os testes e empata ou ganha do C++ no laço e na soma. [Tabela completa](../desempenho.md).

**Limites e como lidar**

| Característica | Como lidar |
|---|---|
| Wi-Fi e Bluetooth não ficam ligados ao mesmo tempo | escolha um por vez: `0 BOOT-WIFI -1 BOOT-BLE` liga o Bluetooth no próximo boot; para voltar, `0 BOOT-BLE -1 BOOT-WIFI` |
| ADC só nos GPIO 32 a 39 (os outros canais do chip disputam com o Wi-Fi) | ligar sensores analógicos nesses pinos |
| A rede própria da placa usa uns 20 KB de RAM enquanto está aberta | ela só abre quando precisa e fecha sozinha; a memória volta ao fechar |
| Precisa do driver da USB-serial da placa (CP210x na placa testada) | instalar uma vez no PC |
| Console pela rede: um usuário por vez, sem criptografia | usar só na rede local |
| Atualização do firmware só pela USB | `atualizar.bat` ou a página de instalação |

Com 56 KB de Forth e 1,4 MB de arquivos, cabem programas grandes; o overlay continua disponível para dividir aplicações em partes.

**O que ainda falta**

| Assunto | Situação em 01/01/2027 |
|---|---|
| instalação em inglês | testada só no PC, com placa simulada. Em português, o instalador único instalou do zero uma placa de verdade em 01/01/2027 |
| Bluetooth escolhido no instalador | não testado na placa |
| I2C | não testado com um acessório ligado |
| placas com o chip USB CH340 | não testadas; a placa de testes usa o CP2102 |
| mensagens ao ligar a placa | o texto novo foi conferido só no PC |

## Exemplos

O jogo **NOVA** roda inteiro no ESP32, em cinco módulos (abertura, asteroides, pouso, nave-mãe e fim) que se revezam na memória com `CHAIN`: só uma parte fica carregada por vez. A imagem aparece numa janela do editor, sem tela de verdade; as setas do teclado chegam à placa como teclas. 278 das 280 palavras do jogo rodam em código de máquina, a 16 a 20 quadros por segundo. O catálogo traz também BREAKOUT, FOGUETE e CORRIDA, baixados pela rede com `DOWNLOAD`.

Também: [infravermelho](../exemplos.md#infravermelho), [piscar um LED](../modulos.md#o-primeiro-módulo-piscar-o-led) e [placas que conversam pelo rádio](../modulos.md#placas-que-conversam-peers-e-peers-call).
