# Arduino Nano RP2040 Connect

[← Todas as placas](../placas.md) · [English](../../en/boards/nano-rp2040.md) · Português

Já traz sensor de movimento e microfone na própria placa.

**Situação:** pronta para baixar, versão 1.1, em português e em inglês.

[Baixar](#baixar) · [Instalar](#instalar) · [Editor](#editor) · [Wi-Fi](#wi-fi) · [Pinos](#pinos) · [Recursos e limites](#recursos-e-limites) · [Exemplos](#exemplos)

| | |
|---|---|
| Placa | Arduino Nano RP2040 Connect |
| Chip | Raspberry Pi RP2040, 133 MHz |
| Arquitetura | ARM Cortex-M0+, 32 bits, dois núcleos |
| RAM do chip | 264 KB |
| Flash | 16 MB |
| Memória do Forth (dicionário) | 80 KB; cerca de 54 KB livres, sem módulos |
| Conexão com o PC | USB do próprio chip |
| Rádio | Wi-Fi 2,4 GHz pelo módulo u-blox NINA-W102 |
| Na placa | sensor de movimento LSM6DSOX (acelerômetro, giroscópio e temperatura) e microfone |

## Baixar

| Arquivo | Para quê |
|---|---|
| [AIA-FORTH-1.1-Windows.zip](https://github.com/AIA-FORTH/AIA-FORTH/releases/download/v1.1/AIA-FORTH-1.1-Windows.zip) | instalador do Windows, com o editor e os módulos. Um arquivo só para todas as placas e para as duas línguas: ele pergunta a língua e a placa |
| [Arquivo para a sua IA](../ia/aia-forth-para-ia-nano.md) | ensina a sua IA a programar esta placa ([como usar](../guia-para-ia.md)) |

A soma sha256 do zip está na página de [Releases](https://github.com/AIA-FORTH/AIA-FORTH/releases).

## Instalar

A Nano é instalada pelo Windows. O instalador acha a placa e a prepara sozinho, sem pedir que você procure disco nem arraste arquivo. Na [página de instalação](https://aia-forth.github.io/AIA-FORTH/) do navegador, há para ela só um botão, que baixa este mesmo instalador.

1. Descompacte o pacote e ligue a placa na USB.
2. Rode `instalar.bat` e escolha a língua e a placa, **Nano RP2040 Connect**. Ele acha a placa e a põe sozinho no modo de gravação. O Windows pode abrir a janela de um disco chamado `RPI-RP2`: deixe como está.
3. Espere a cópia de segurança. São duas leituras de 16 MB, cerca de 75 segundos cada uma.
4. Escolha os módulos e digite `SIM` para gravar.

No fim, o instalador testa a placa e oferece ligá-la ao seu Wi-Fi. O que vale para todas as placas está em [Comece aqui](../comece.md#instalar).

**A instalação apaga a placa.** Para trocar só a versão e manter módulos, blocos e redes gravadas, rode `atualizar.bat`.

### Driver para a cópia

A cópia e a conferência precisam do driver WinUSB na interface "RP2 Boot". Se o Windows não tiver esse driver, o instalador avisa e só continua se você confirmar. Nesse caso ele grava pelo disco `RPI-RP2`, sem cópia e sem conferir byte a byte. O driver pode ser instalado com o programa [Zadig](https://zadig.akeo.ie/).

**Vai passar a placa para outra pessoa?** Sem o driver, a instalação não limpa a memória inteira: restos dos arquivos antigos, inclusive a senha do Wi-Fi, podem continuar gravados. Com o driver, o instalador limpa toda a área de arquivos.

### Se a placa não aparecer

A Nano não tem botão BOOT. Ligue um fio entre os pinos **REC** e **GND**, aperte e solte o **RESET**, tire o fio e tente de novo. Uma gravação interrompida não estraga a placa: o modo de gravação fica dentro do chip.

## Editor

O editor é o mesmo das outras placas. Ligue a Nano na USB e escolha a porta dela: ela aparece como **Nano RP2040 Connect** ou **Dispositivo Serial USB**.

Escreva o programa, mande para a placa e teste ali mesmo. Quando estiver certo, `INSTALL` guarda o programa na placa. [Conheça o editor](../editor.md).

- **Pelo Wi-Fi, sem cabo:** crie a senha da placa com o `wifi.bat` (opção 2) e, no editor do Windows, escolha **Placa pelo Wi-Fi...**. O editor do navegador usa o cabo.
- O editor pelo Wi-Fi precisa do programa do módulo de Wi-Fi (NINA) na versão **1.6.0 ou mais nova**. Para saber, digite `RESOURCES`: se `NET` aparecer, a sua placa aceita. Sem ele, todo o resto funciona pelo cabo.
- `BYE` reinicia a placa e a USB cai por um instante. No editor de janela, conecte de novo.

## Wi-Fi

Pela USB, no editor:

```forth
S" minha-rede" S" minha-senha" WIFI-JOIN
```

A placa conecta, guarda a rede e responde em texto. Daí em diante, conecta sozinha ao ligar. O `wifi.bat` do pacote faz o mesmo, com perguntas. Passo a passo: [Ligar a placa no Wi-Fi](../wifi.md).

A placa guarda o último endereço que recebeu e pede o mesmo ao roteador quando reinicia, para o editor não perder o caminho. Se o roteador recusar, ela pega outro. `WIFI-FORGET` esquece a rede e o endereço.

## Pinos

O número usado nas palavras é o GPIO do RP2040, como nas outras placas.

| Placa | D0 | D1 | D2 | D3 | D4 | D5 | D6 | D7 | D8 | D9 | D10 | D11 | D12 | D13 (LED) | A0 | A1 | A2 | A3 | A4/SDA | A5/SCL |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| GPIO | 1 | 0 | 25 | 15 | 16 | 17 | 18 | 19 | 20 | 21 | 5 | 7 | 4 | 6 | 26 | 27 | 28 | 29 | 12 | 13 |

- ADC: A0 a A3 (GPIO 26 a 29), 12 bits, `ADC-MV@` de 0 a 3300 mV.
- I2C: SDA no GPIO 12 (A4) e SCL no GPIO 13 (A5), fixos.
- PWM: dois pinos do mesmo bloco (GPIO 2n e 2n+1) dividem a frequência.
- Os pinos trabalham em 3,3 V.

## Recursos e limites

| Recurso | Na Nano RP2040 Connect |
|---|---|
| Forth completo: base, blocos, módulos, `INSTALL`, `RELOAD`, `UNINSTALL` | sim |
| `COMPILE-NATIVE`: código de máquina ARM Thumb gerado na própria placa | sim; a base vem compilada na instalação (131 palavras) |
| Wi-Fi e MQTT | sim |
| Editor pelo Wi-Fi, com senha | sim, com o módulo NINA 1.6.0 ou mais novo |
| GPIO, ADC e PWM | sim |
| I2C | sim |
| Sensor de movimento | sim, pelo módulo `IMU`, que o instalador oferece |
| Microfone | sim: `MIC-START`, `MIC-LEVEL`, `MIC-READ`, `MIC-STOP` |
| Pulsos com tempo exato (extensão `RMT`): infravermelho pelo módulo `IR` | sim |
| Mensagens em português ou inglês, escolhidas na instalação | sim |

**Limites e como lidar**

| Característica | Como lidar |
|---|---|
| O filtro do microfone ocupa 48 KB fixos de RAM | por isso a memória do Forth é de 80 KB |
| Não tem Bluetooth, rádio entre placas (`PEER`) nem rede própria (`WIFI-SETUP`) | as palavras existem e dão erro -310 só quando usadas; `HAS?` diz antes se o recurso existe |
| O editor pelo Wi-Fi (`NET-...`) depende da versão do módulo NINA | confira com `RESOURCES`; sem `NET`, use o cabo |
| Um PC que some da rede sem fechar o editor prende a conexão por até 45 segundos | depois disso, a placa atende o próximo que chegar |
| Não baixa módulos pela rede: `DOWNLOAD` e o catálogo dão erro -304 | escolha os módulos no instalador ou mande pelo editor |
| MQTT só sem TLS: `MQTT-CA` dá erro -300 | usar só na rede local |
| MQTT publica com QoS 0 | assina com QoS 0 ou 1 |
| A rede é atendida enquanto o Forth espera tecla, no `PAUSE` e no `MS` | em laços longos, chame `PAUSE` |

Medido numa placa de testes em 31/12/2026, na versão 1.1: 53.936 bytes livres para as suas palavras, com o módulo `IMU` instalado. Em 40 reinícios, a placa voltou sempre com o mesmo endereço na rede.

Em 01/01/2027, o instalador único instalou do zero uma placa de verdade, e os dois editores foram testados nela pelo cabo.

**O que ainda falta**

| Assunto | Situação em 01/01/2027 |
|---|---|
| editor pelo Wi-Fi | testado só em simulação: o módulo NINA da placa de testes é o 1.5.0 |
| infravermelho | sem teste na versão 1.1 |
| instalação sem o driver WinUSB | não testada na placa |

## Exemplos

Sensor de movimento e microfone:

```forth
IMU-START 500 MS IMU-SHOW  \ aceleração, giro e temperatura
MIC-START 500 MIC-LEVEL . .  MIC-STOP   \ pico e média do som
```

As palavras do sensor: [módulo `IMU`](../exemplos.md#sensor-de-movimento). Também: [infravermelho](../exemplos.md#infravermelho).
