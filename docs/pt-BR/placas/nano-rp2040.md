# Arduino Nano RP2040 Connect

[← Todas as placas](../placas.md) · [English](../../en/boards/nano-rp2040.md) · Português

Já traz sensor de movimento e microfone na própria placa.

**Situação:** em testes. O AIA-FORTH já roda nesta placa; o instalador dela ainda não está pronto.

[Baixar](#baixar) · [Instalar](#instalar) · [Wi-Fi](#wi-fi) · [Pinos](#pinos) · [Recursos e limites](#recursos-e-limites) · [Exemplos](#exemplos)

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

## Baixar

O pacote desta placa ainda não foi publicado. Quando estiver pronto, aparece aqui e na tabela [Escolha a sua placa](../placas.md), um para português e um para inglês.

## Instalar

Assim que o pacote sair:

Descompacte o pacote, ligue a placa na USB e rode `instalar.bat`. O passo a passo comum a todas as placas, com a cópia de segurança, está em [Comece aqui](../comece.md#instalar).

O que é desta placa:

- Não precisa de driver: a USB é a do próprio chip.
- Se a placa não responder: ligue um fio entre os pinos **REC** e **GND**, aperte e solte o **RESET**, tire o fio e rode de novo.

## Wi-Fi

Pela USB, no editor:

```forth
S" minha-rede" S" minha-senha" WIFI-JOIN
```

A placa conecta, guarda a rede e responde em texto. Daí em diante, conecta sozinha ao ligar.

## Pinos

O número usado nas palavras é o GPIO do RP2040, como nas outras placas.

| Placa | D0 | D1 | D2 | D3 | D4 | D5 | D6 | D7 | D8 | D9 | D10 | D11 | D12 | D13 (LED) | A0 | A1 | A2 | A3 | A4/SDA | A5/SCL |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| GPIO | 1 | 0 | 25 | 15 | 16 | 17 | 18 | 19 | 20 | 21 | 5 | 7 | 4 | 6 | 26 | 27 | 28 | 29 | 12 | 13 |

- ADC: A0 a A3 (GPIO 26 a 29), 12 bits, `ADC-MV@` de 0 a 3300 mV.
- PWM: dois pinos do mesmo bloco (GPIO 2n e 2n+1) dividem a frequência.
- Os pinos trabalham em 3,3 V.

## Recursos e limites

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

**Limites e como lidar**

| Característica | Como lidar |
|---|---|
| O filtro do microfone ocupa 48 KB fixos de RAM | por isso a memória do Forth é de 80 KB |
| MQTT publica com QoS 0 | assina com QoS 0 ou 1 |
| A rede é atendida enquanto o Forth espera tecla, no `PAUSE` e no `MS` | em laços longos, chame `PAUSE` |

## Exemplos

Sensor de movimento e microfone:

```forth
IMU-START IMU-SHOW         \ aceleração, giro e temperatura
MIC-START 500 MIC-LEVEL . .  MIC-STOP   \ pico e média do som
```

As palavras do sensor: [módulo `IMU`](../exemplos.md#sensor-de-movimento). Também: [infravermelho](../exemplos.md#infravermelho).
