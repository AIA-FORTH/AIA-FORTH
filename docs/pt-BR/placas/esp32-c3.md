# ESP32-C3 SuperMini

[← Todas as placas](../placas.md) · [English](../../en/boards/esp32-c3.md) · Português

Pequena e barata, para projetos que ficam ligados sozinhos, como a automação da casa.

**Situação:** em testes. O AIA-FORTH já roda nesta placa, e o ILLUMINARE já a usa numa casa de verdade. O instalador e a rede própria da placa estão sendo testados.

[Baixar](#baixar) · [Instalar](#instalar) · [Wi-Fi](#wi-fi) · [Pinos](#pinos) · [Recursos e limites](#recursos-e-limites) · [Exemplos](#exemplos)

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

O pacote desta placa ainda não foi publicado. Quando estiver pronto, aparece aqui e na tabela [Escolha a sua placa](../placas.md), um para português e um para inglês.

## Instalar

Assim que o pacote sair:

Descompacte o pacote, ligue a placa na USB e rode `instalar.bat`. O passo a passo comum a todas as placas, com a cópia de segurança, está em [Comece aqui](../comece.md#instalar).

O que é desta placa:

- **A instalação apaga a placa.** Antes, o instalador copia a flash inteira.
- Não precisa de driver: a USB é a do próprio chip.
- O instalador pergunta se você quer o **Bluetooth**. Só Enter deixa desligado, com o Wi-Fi.
- Se a placa não responder: segure **BOOT**, aperte e solte **RESET**, solte o BOOT e rode de novo.

## Wi-Fi

Dois jeitos, sem digitar Forth:

- **Pelo cabo:** rode o `wifi.bat`. A placa procura as redes; você escolhe pelo número e digita a senha.
- **Pelo celular, sem cabo e sem aplicativo:** a placa abre uma rede própria, **AIA-FORTH-XXXXXX**. Entre nela, escolha a sua rede na página que aparece e digite a senha.

Para abrir a rede própria na hora, segure o botão **BOOT** por 5 segundos com a placa ligada.

Passo a passo, senha da placa, MQTT e comandos em Forth: [Ligar a placa no Wi-Fi](../wifi.md).

> [!NOTE]
> Em 27/12/2026, a rede própria foi gravada e medida numa placa C3 de testes. A página pelo celular ainda está em teste.

## Pinos

| Pino | Uso |
|---|---|
| GPIO 0, 1, 3, 4 | livres, com ADC |
| GPIO 2 | livre, com ADC; lido no boot: não force nível baixo ao ligar |
| GPIO 5, 6, 7, 10, 20, 21 | livres, sem ADC |
| GPIO 8 | LED da placa; lido no boot: não force nível baixo ao ligar |
| GPIO 9 | botão BOOT (segurado 5 s, abre a rede própria da placa): evite no programa |
| GPIO 11 a 19 | reservados (flash e USB); a placa recusa o uso (erro -295) |

`n GPIO-VALID? .` confere um pino. Um pino já em uso por PWM, ADC ou infravermelho recusa outro uso (erro -296).

**Cuidados de ligação**
- Os pinos trabalham em 3,3 V.
- Cargas de potência (LED infravermelho, motor, relé) vão por transistor, nunca direto no pino.
- Carga feita para pulsos (como um LED infravermelho) não deve ficar ligada direto: use `RMT-SEND`, não `1 n GPIO!`.

## Recursos e limites

| Recurso | No C3 |
|---|---|
| Forth completo: base, blocos, módulos, `INSTALL`, `RELOAD`, `UNINSTALL` | sim |
| `COMPILE-NATIVE`: código de máquina RISC-V gerado na própria placa | sim; a base vem compilada na instalação (127 palavras) |
| Overlay: módulo guardado na flash, já em código de máquina, que entra só quando é usado | sim |
| `RUN` e `CHAIN` | sim |
| Catálogo de módulos pela rede (`CATALOG`, `DOWNLOAD`, `APPS`, `n APP`) | sim |
| Wi-Fi, com reconexão sozinha | sim |
| Rede própria da placa: ligar a placa no Wi-Fi pelo celular, sem cabo e sem aplicativo | em testes |
| Console Forth pela rede (TCP, porta 23, com senha) | sim |
| MQTT (cliente; fala com qualquer broker, como o do Home Assistant) | sim |
| Infravermelho e pulsos (RMT): transmitir e receber | sim |
| GPIO, ADC, PWM | sim |
| Bluetooth LE (BLE) no programa | sim, desligado de fábrica; o instalador pergunta |
| Mensagens em português ou inglês, escolhidas na instalação | sim |

Medido numa placa de testes em 27/12/2026, na versão que vai no pacote: 31.260 bytes livres para as suas palavras, sem módulos, e 28.504 com o módulo `IR` em uso. Para programas maiores, cada parte fica na flash e entra na memória só quando roda.

MQTT sem TLS, em 22/12/2026: 50 mensagens de ida e volta, todas certas; reconexão sozinha 11,7 s depois da queda do broker e 27 s depois da queda do Wi-Fi. MQTT com TLS: não testado.

**Limites e como lidar**

| Característica | Como lidar |
|---|---|
| Wi-Fi e Bluetooth não ficam ligados ao mesmo tempo (a RAM do chip não comporta os dois) | escolha um por vez: `0 BOOT-WIFI -1 BOOT-BLE` liga o Bluetooth no próximo boot; para voltar, `wifi.bat` |
| Memória do Forth de 48 KB | módulos grandes ficam guardados e entram por overlay, `RUN` ou `CHAIN` |
| Antena pequena da SuperMini | o firmware já usa a potência de transmissão que funciona melhor nessa placa |
| Console pela rede: um usuário por vez, sem criptografia | usar só na rede local |
| Atualização do firmware só pela USB | `instalar.bat` |

Memória do sistema livre, medida em 27/12/2026: cerca de 132.000 bytes com o rádio parado, 71.300 com o Wi-Fi e 45.000 com a rede própria aberta.

## Exemplos

O ILLUMINARE é o primeiro aplicativo feito inteiro em AIA-FORTH. Uma placa C3 controla um painel de luzes de 2011 que só obedece a controle remoto infravermelho. O Home Assistant manda o comando pelo MQTT (`POWER`, `3 SCENE`), a placa executa as palavras Forth e envia o sinal infravermelho ao painel. Tem botão na placa e um LED que mostra o estado da rede, e funciona sozinha, ligada numa fonte USB, sem computador. Foi homologado em 08/11/2026 na protoboard e em 22/12/2026 na placa definitiva. Como foi feito: [ILLUMINARE](../illuminare.md).

Também: [infravermelho](../exemplos.md#infravermelho) e [piscar um LED](../modulos.md#o-primeiro-módulo-piscar-o-led).
