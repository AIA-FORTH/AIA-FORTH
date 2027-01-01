# ESP32-C3 SuperMini

[← Todas as placas](../placas.md) · [English](../../en/boards/esp32-c3.md) · Português

Pequena e barata, para projetos que ficam ligados sozinhos, como a automação da casa.

**Situação:** pronta para baixar, versão 1.1, em português e em inglês. O ILLUMINARE já a usa numa casa de verdade.

[Baixar](#baixar) · [Instalar](#instalar) · [Editor](#editor) · [Wi-Fi](#wi-fi) · [Pinos](#pinos) · [Recursos e limites](#recursos-e-limites) · [Exemplos](#exemplos)

| | |
|---|---|
| Placa | ESP32-C3 SuperMini (placa pequena, USB-C) |
| Chip | Espressif ESP32-C3 |
| Arquitetura | RISC-V, 32 bits, um núcleo |
| RAM do chip | 400 KB |
| Flash | 4 MB |
| Memória do Forth (dicionário) | 48 KB |
| Divisão da flash | programa 1,25 MB · código de máquina 512 KB · arquivos (módulos, blocos) cerca de 2,1 MB |
| Conexão com o PC | USB do próprio chip (não precisa de driver) |
| Rádio | Wi-Fi 2,4 GHz e Bluetooth LE |

## Baixar

| Arquivo | Para quê |
|---|---|
| [AIA-FORTH-1.1-Windows.zip](https://github.com/AIA-FORTH/AIA-FORTH/releases/download/v1.1/AIA-FORTH-1.1-Windows.zip) | instalador do Windows, com o editor e os módulos. Um arquivo só para todas as placas e para as duas línguas: ele pergunta a língua e a placa |
| [Página de instalação](https://aia-forth.github.io/AIA-FORTH/) | instala pelo Chrome ou pelo Edge, sem baixar nada |
| [Arquivo para a sua IA](../ia/aia-forth-para-ia-esp32-c3.md) | ensina a sua IA a programar esta placa ([como usar](../guia-para-ia.md)) |

A soma sha256 do zip está na página de [Releases](https://github.com/AIA-FORTH/AIA-FORTH/releases).

## Instalar

### Pelo Windows

Descompacte o pacote, ligue a placa na USB e rode `instalar.bat`. Escolha a língua e, na lista de placas, **ESP32-C3**. O passo a passo comum a todas as placas, com a cópia de segurança, está em [Comece aqui](../comece.md#pelo-windows).

O que é desta placa:

- **A instalação apaga a placa.** Antes, o instalador copia a flash inteira. Para manter módulos, blocos e redes, rode `atualizar.bat`.
- Não precisa de driver: a USB é a do próprio chip.
- O instalador pergunta se você quer o **Bluetooth**. Só Enter deixa desligado, com o Wi-Fi.

### Pelo navegador

Abra a [página de instalação](https://aia-forth.github.io/AIA-FORTH/) no Chrome ou no Edge, clique em **Instalar na placa** e escolha a porta **USB JTAG/serial debug unit**. Depois, **Atualizar** mantém módulos, blocos e redes; **Instalar do zero** apaga tudo.

A página confere o que gravou e testa a placa, mas **não faz cópia antes** nem instala módulos. Passo a passo: [Comece aqui](../comece.md#pelo-navegador).

### Se a placa não responder

Segure **BOOT**, aperte e solte **RESET**, solte o BOOT e tente de novo.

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
| GPIO 0, 1, 3, 4 | livres, com ADC |
| GPIO 2 | livre, com ADC; lido no boot: não force nível baixo ao ligar |
| GPIO 5, 6, 7, 10, 20, 21 | livres, sem ADC |
| GPIO 8 | LED da placa e SDA do I2C; lido no boot: não force nível baixo ao ligar |
| GPIO 9 | botão BOOT (segurado 5 s, abre a rede própria da placa) e SCL do I2C: fora do I2C, evite no programa |
| GPIO 11 a 19 | reservados (flash e USB); a placa recusa o uso (erro -295) |

Os pinos do I2C são fixos: SDA no GPIO 8 e SCL no GPIO 9.

`n GPIO-VALID? .` confere um pino. Um pino já em uso por PWM, ADC ou infravermelho recusa outro uso (erro -296).

**Cuidados de ligação**
- Os pinos trabalham em 3,3 V.
- Cargas de potência (LED infravermelho, motor, relé) vão por transistor, nunca direto no pino.
- Carga feita para pulsos (como um LED infravermelho) não deve ficar ligada direto: use `RMT-SEND`, não `1 n GPIO!`.

## Recursos e limites

| Recurso | No C3 |
|---|---|
| Forth completo: base, blocos, módulos, `INSTALL`, `RELOAD`, `UNINSTALL` | sim |
| `COMPILE-NATIVE`: código de máquina RISC-V gerado na própria placa | sim; a base vem compilada na instalação (84 palavras) |
| Overlay: módulo guardado na flash, já em código de máquina, que entra só quando é usado | sim |
| `RUN` e `CHAIN` | sim |
| Catálogo de módulos pela rede (`CATALOG`, `DOWNLOAD`, `APPS`, `n APP`) | sim |
| Wi-Fi, com reconexão sozinha | sim |
| Rede própria da placa: ligar a placa no Wi-Fi pelo celular, sem cabo e sem aplicativo | sim |
| Editor do Windows pelo Wi-Fi, com senha | sim |
| Console Forth pela rede (TCP, porta 23, com senha) | sim |
| MQTT (cliente; fala com qualquer broker, como o do Home Assistant) | sim |
| Infravermelho e pulsos (RMT): transmitir e receber | sim |
| GPIO, ADC, PWM e I2C | sim |
| Rádio entre placas (`PEERS` e `PEERS-CALL`, ESP-NOW) | sim: atende e chama |
| Bluetooth LE (BLE) no programa | sim, desligado de fábrica; o instalador pergunta |
| Mensagens em português ou inglês, escolhidas na instalação | sim |

Medido numa placa de testes em 31/12/2026, na versão 1.1: 31.160 bytes livres para as suas palavras, sem módulos. Com o módulo `IR` em uso, eram 28.504 em 27/12/2026. Para programas maiores, cada parte fica na flash e entra na memória só quando roda.

MQTT sem TLS, em 22/12/2026: 50 mensagens de ida e volta, todas certas; reconexão sozinha 11,7 s depois da queda do broker e 27 s depois da queda do Wi-Fi. MQTT com TLS: não testado.

**Limites e como lidar**

| Característica | Como lidar |
|---|---|
| Wi-Fi e Bluetooth não ficam ligados ao mesmo tempo (a RAM do chip não comporta os dois) | escolha um por vez: `0 BOOT-WIFI -1 BOOT-BLE` liga o Bluetooth no próximo boot; para voltar, `wifi.bat` |
| Memória do Forth de 48 KB | módulos grandes ficam guardados e entram por overlay, `RUN` ou `CHAIN` |
| Antena pequena da SuperMini | o firmware já usa a potência de transmissão que funciona melhor nessa placa |
| Console pela rede: um usuário por vez, sem criptografia | usar só na rede local |
| Atualização do firmware só pela USB | `atualizar.bat` ou a página de instalação |

Memória do sistema livre, medida em 27/12/2026: cerca de 132.000 bytes com o rádio parado, 71.300 com o Wi-Fi e 45.000 com a rede própria aberta.

**O que ainda falta**

| Assunto | Situação em 01/01/2027 |
|---|---|
| instalação em inglês | testada só no PC, com placa simulada. Em português, o instalador único instalou do zero uma placa de verdade em 01/01/2027 |
| Bluetooth escolhido no instalador | não testado na placa |
| I2C | não testado com um acessório ligado |
| MQTT com TLS | não testado |
| editor pelo Wi-Fi | testado na placa em 30/12/2026; os ajustes feitos depois foram testados nela só pelo cabo, em 01/01/2027 |
| página da rede própria | usada pelo celular em 31/12/2026; não foi conferido se ela abre sozinha |

## Exemplos

O ILLUMINARE é o primeiro aplicativo feito inteiro em AIA-FORTH. Uma placa C3 controla um painel de luzes de 2011 que só obedece a controle remoto infravermelho. O Home Assistant manda o comando pelo MQTT (`POWER`, `3 SCENE`), a placa executa as palavras Forth e envia o sinal infravermelho ao painel. Tem botão na placa e um LED que mostra o estado da rede, e funciona sozinha, ligada numa fonte USB, sem computador. Foi homologado em 08/11/2026 na protoboard e em 22/12/2026 na placa definitiva. Como foi feito: [ILLUMINARE](../illuminare.md).

Também: [infravermelho](../exemplos.md#infravermelho) e [piscar um LED](../modulos.md#o-primeiro-módulo-piscar-o-led).
