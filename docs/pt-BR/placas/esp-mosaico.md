# ESP-Mosaico (ESP32-S31)

[← Todas as placas](../placas.md) · [English](../../en/boards/esp-mosaico.md) · Português

Placa da Espressif com tela de toque. O AIA-FORTH roda dentro do firmware de fábrica, ao lado do Lua, e a IA da própria placa programa em Forth. Nada do firmware original sai.

**Situação:** pronta para baixar, versão v22, em português e em inglês.

[Baixar](#baixar) · [Instalar](#instalar) · [Wi-Fi](#wi-fi) · [Pinos](#pinos) · [Recursos e limites](#recursos-e-limites) · [Exemplos](#exemplos)

| | |
|---|---|
| Placa | ESP-Mosaico, da Espressif: placa modular com tela de toque e encaixes laterais |
| Chip | Espressif ESP32-S31, RISC-V |
| Memória do Forth (dicionário) | 128 KB |
| Onde ficam programas e módulos | memória NAND da placa, na pasta `/aia` |

## Baixar

| Pacote | Arquivo |
|---|---|
| Português | [AIA-FORTH-Mosaico-v22-pt.zip](https://github.com/AIA-FORTH/AIA-FORTH/releases/download/v22/AIA-FORTH-Mosaico-v22-pt.zip) |
| Inglês | [AIA-FORTH-Mosaico-v22-en.zip](https://github.com/AIA-FORTH/AIA-FORTH/releases/download/v22/AIA-FORTH-Mosaico-v22-en.zip) |

Você também pode começar pelo [instalador das quatro placas](https://github.com/AIA-FORTH/AIA-FORTH/releases/download/v1.1/AIA-FORTH-1.1-Windows.zip): escolha a língua e **ESP-Mosaico**, e ele abre o instalador próprio do Mosaico, na mesma língua.

O instalador, o editor, os programas e as mensagens saem na língua do pacote. Os menus do próprio Mosaico são da Espressif e ficam em inglês nos dois. A soma sha256 de cada zip está na página de [Releases](https://github.com/AIA-FORTH/AIA-FORTH/releases).

## Instalar

> [!IMPORTANT]
> **A instalação no ESP-Mosaico foi testada numa placa de verdade em 26/12/2026**, partindo da fábrica, com a volta ao que
> era antes. Foi uma placa só: **faça antes um backup do seu ESP-Mosaico**, a flash inteira (16 MB) e também os arquivos da
> memória NAND (aplicativos, programas, conversas e fotos). O instalador copia os dois. Passo a passo:
> [backup, instalação e restauração](../mosaico-roteiros.md). O backup contém as senhas de Wi-Fi: guarde em lugar seguro.

Leva uns 20 minutos, quase tudo na cópia de segurança. Não precisa de driver. O Mosaico tem de estar com o firmware de fábrica 0.6.0; o instalador confere.

O instalador confere a versão do firmware, copia a flash inteira duas vezes, compara as cópias e só então pergunta se pode gravar. Grava o programa e as telas; o Wi-Fi e a chave da IA ficam como estão.

- **Voltar ao que era antes:** `restaurar.bat`, a partir da cópia.
- **Tirar só o ícone e as instruções da IA:** `forth --uninstall`. Para trazer de volta: `forth --reinstall`.

**Os seus arquivos.** Aplicativos, programas, conversas e fotos ficam em outra memória, a NAND, fora da cópia da flash. O instalador copia esses arquivos pelo Wi-Fi antes de gravar, confere depois e devolve se faltar algum. Por isso, ligue o Mosaico na mesma rede do computador antes de começar.

Por que tanto cuidado: o firmware de fábrica formata a NAND quando não consegue abri-la, e isso acontece depois de uns 128 MB gravados, com ou sem o AIA-FORTH. Reproduzimos a causa no PC, com o mesmo código, e o firmware do AIA-FORTH a corrige desde a v20. Quem voltar a um firmware anterior perde a correção: copie os arquivos antes.

## Wi-Fi

É na tela dele: **Settings > Network**. Ligue o Mosaico na mesma rede do computador antes de instalar. O instalador não pede nem grava senha nenhuma.

## Pinos

As palavras de pino são as mesmas das outras placas: `GPIO-INPUT GPIO-PULLUP GPIO-PULLDOWN GPIO-OUTPUT GPIO! GPIO@ GPIO-VALID? ADC@ ADC-MV@ ADC-OFF PWM-SETUP PWM! PWM-STOP`.

Valem só os pinos dos dois conectores laterais (2 × 10 pinos, passo de 2,54 mm, o dos fios jumper):

| Encaixe | Pinos (GPIO) |
|---|---|
| Esquerda | 4, 12, 13, 15, 16, 17, 18, 19, 48, 53, 55 |
| Direita | 5, 10, 11, 38, 46, 47 |

Qualquer outro pino dá **-295**. Ficam de fora os que o Mosaico usa:

| Pinos | Uso no Mosaico |
|---|---|
| 14 e 39 | escolhem o endereço da placa encaixada |
| 0 e 1 | I2C das placas encaixadas |
| 33 e 34 | USB |
| 37, 40, 49, 52 e 54 | áudio, no encaixe da direita |
| 58 e 59 | serial |

## Recursos e limites

| Recurso | No Mosaico |
|---|---|
| Forth completo: base, módulos, `NEEDS`, `INSTALL`, `RELOAD`, `UNINSTALL` | sim |
| `COMPILE-NATIVE`: código de máquina RISC-V gerado na própria placa | sim; 72 KB para o código. `COMPILE-NATIVE BASE`: não testado |
| Overlay, `RUN` e `CHAIN` | `RUN`: sim; overlay e `CHAIN`: não conferidos nesta placa |
| GPIO, ADC e PWM | sim, nos pinos dos encaixes laterais |
| Rádio entre placas (`PEERS` e `PEERS-CALL`, ESP-NOW) | sim |
| Tela e toque (`SCREEN-*`: desenho em 320 × 240, toque e teclas) | sim |
| Aplicativos no menu da placa | sim |
| IA da própria placa escrevendo, testando e salvando programas em Forth | sim |
| LEDs coloridos (`RGB`), teclas de toque (`TOUCH`) e infravermelho (`RMT`, envio) | sim, com a placa de interação |
| I2C, Wi-Fi, MQTT e BLE pelo Forth | não: as palavras existem e dão -310 |

**Velocidade.** Pedimos à IA da placa os mesmos programas nas duas linguagens e medimos, sem corrigir nada:

| Programa escrito pela IA da placa | Lua | AIA-FORTH nativo | Diferença |
|---|---:|---:|---:|
| 8 rainhas, 92 soluções | 228 ms | **18,5 ms** | **12 vezes mais rápido** |
| ordenar 200 números | 26 ms | **7,4 ms** | **3,5 vezes** |
| Collatz até 2999 | 763 ms | **26 ms** | **29 vezes** |
| primos até 8192 | 31 ms | **1,8 ms** | **17 vezes** |

Só o cálculo, firmware v22, em 26 e 27/12/2026. No AIA-FORTH, três programas escritos pela IA para cada tarefa; a tabela mostra o do meio. O resultado muda com o que a IA escreve: na ordenação, de 1,9 a 7,4 ms. [Como foi medido, os programas e os limites](../mosaico-ia-da-placa.md#para-o-programa-ficar-rápido).

**Limites e como lidar**

| Característica | Como lidar |
|---|---|
| Placa encaixada: antes de mexer num pino, o AIA-FORTH pede o encaixe ao gerente de módulos do firmware (o mesmo que a câmera e o aplicativo de interação usam) | se outro programa estiver com o encaixe, a palavra dá **-296** e não mexe em nada; a câmera fica com o encaixe da esquerda desde a partida |
| Depois de 10 s sem comando, o AIA-FORTH devolve o encaixe | os pinos ficam como estavam (um LED aceso continua aceso) |
| Encaixe vazio, com fios jumper | o pino é usado direto |
| PWM | até 2 pinos ao mesmo tempo (o firmware usa os outros temporizadores) |
| ADC | uma faixa só, até cerca de 1 V |
| Placa de interação: as teclas são de toque | use `TOUCH@`; `GPIO@` não as enxerga |

**O que ainda falta**

| Assunto | Situação em 01/01/2027 |
|---|---|
| pacotes do instalador | os dois pacotes da v22 (inglês e português) foram instalados numa placa de verdade em 27/12/2026, por cima de um AIA-FORTH que já estava nela, com escolha de módulos. Em 01/01/2027, o pacote em português foi instalado na mesma placa pelo instalador das quatro placas, e o editor do Windows foi testado pelo cabo. A partida da fábrica foi testada na placa com a v21. Foi uma placa só |
| `devolver.bat` | testado só no PC, com placa simulada |
| overlay e `CHAIN` | não conferidos no Mosaico; `RUN` foi testado na placa em 26/12/2026 |
| editor do navegador, pelo cabo | ainda não funciona com o Mosaico; use o do Windows |
| endereço na rede | depois de reiniciar, o Mosaico pode receber outro endereço do roteador. O conserto entra na próxima versão |
| I2C, Wi-Fi, MQTT e BLE pelo Forth | as palavras existem e dão -310 |

## Exemplos

**Quatro jeitos de programar:** pelo console USB, pelo editor no PC, pela IA do seu computador ou pela [IA da própria placa](../mosaico-ia-da-placa.md).

**Aplicativos:** o aplicativo AIA-FORTH no menu lista os `.fs` e roda cada um com um toque. O botão **+ ÍCONE** põe um programa como aplicativo próprio no menu (tocar de novo tira). São 10 lugares para os seus programas, em duas telas do menu, e cada um pode ter o próprio desenho. [Como fazer](../mosaico.md#aplicativos-com-ícone).

**Placa de interação, no encaixe da direita:**

```forth
46 ADC@ .   46 ADC-MV@ .        \ luz: leitura e milivolts
5 GPIO@ .                       \ presença: -1 = movimento
11 TOUCH@ .  10 TOUCH@ .        \ teclas: -1 = dedo na tecla
6 38 RGB-SETUP  255 0 0 0 RGB!  RGB-SHOW   \ primeiro LED em vermelho
```

**O Mosaico comanda uma ESP32 pelo rádio.** Com `PEERS` nas duas placas e `PEERS-CALL` no Mosaico, cada botão na tela roda uma palavra na ESP32:

```forth
REMOTE esp32 RED-ON
REMOTE esp32 RED-OFF
```

Medido nos dois sentidos, Mosaico ↔ ESP32: 20 chamadas em 655 ms (Mosaico → ESP32) e em 727 ms (ESP32 → Mosaico). Veja [Placas que conversam](../modulos.md#placas-que-conversam-peers-e-peers-call).

Mais: [desempenho, aplicativos com ícone, tela e toque](../mosaico.md).
