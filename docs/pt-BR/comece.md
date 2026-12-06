# Comece aqui

[English](../en/getting-started.md) · Português

## Do que você precisa

| Item | Versão mínima |
|---|---|
| Windows | 10, 64 bits |
| Python | 3.13 (com tkinter, que vem no instalador do python.org) |
| esptool | 5.2.0 |
| pyserial | 3.5 |
| Driver USB | CP210x para ESP32 com chip CP2102; o ESP32-C3 e a Nano RP2040 Connect não precisam |
| Placa | ESP32, ESP32-C3 SuperMini ou Arduino Nano RP2040 Connect, com cabo USB de dados |

Não é preciso Arduino nem compilador. Linux e Mac: previstos.

## O que vem no pacote

| Pasta / arquivo | Conteúdo |
|---|---|
| `firmware\esp32\`, `firmware\esp32c3\` | o firmware de cada placa, em imagem única |
| `editor\` | o editor e console do AIA-FORTH |
| `idiomas\` | as mensagens em inglês e português |
| `base\base.fs` | a base do AIA-FORTH, em Forth |
| `modulos\` | módulos e exemplos: tela virtual, jogos (NOVA, BREAKOUT, FOGUETE, CORRIDA) e demonstrações |
| `medicao\` | programas de medição (AIA-FORTH, C++ e MicroPython) e resultados |
| `aia-forth.exe` | o AIA-FORTH no PC, sem placa |
| `instalar.bat` | o instalador |
| `abrir_editor.bat` | abre o editor |

## Instalar

1. Instale os pacotes do Python:
   ```
   python -m pip install esptool pyserial
   ```
2. Descompacte o pacote.
3. Ligue a placa na USB.
4. Rode `instalar.bat` (em português: `instalar.bat --idioma pt`).
   O instalador reconhece se é ESP32, ESP32-C3 ou Arduino Nano RP2040 Connect, guarda uma cópia da flash da placa em `copias-flash\`, pergunta antes de apagar (responda `S`), grava o firmware, as mensagens e a área de arquivos, e compila a base em código de máquina. Termina com `Instalado`.
5. Rode `abrir_editor.bat` e escolha **Placa na COMx** na barra de baixo.
6. Digite:
   ```forth
   2 3 + .
   ```
   A placa responde `5  ok`.

Sem placa: no editor, escolha o alvo PC (`aia-forth.exe`).

### Opções do instalador

| Situação | Comando |
|---|---|
| Mais de uma placa ligada | `instalar.bat --porta COM9` |
| Placa nova, sem nada a guardar | `instalar.bat --sem-copia` |

## E agora?

- **Com a sua IA:** entregue a ela o arquivo para IA da sua placa e peça o módulo que você quer. Recomendado: uma IA com acesso ao seu computador, que testa antes de entregar. [Como fazer](guia-para-ia.md#como-pôr-a-sua-ia-para-programar).
- **Sozinho:** faça o [primeiro módulo](modulos.md#o-primeiro-módulo-piscar-o-led), um LED piscando, e depois siga o [Glossário](glossario.md).

## Ligar o Wi-Fi e o MQTT

Uma linha para cada, em qualquer placa:

```forth
S" minha-rede" S" minha-senha" WIFI-JOIN
S" usuario@broker.local" S" senha" MQTT-JOIN
```

A placa conecta, guarda sozinha e responde em texto, na língua instalada ("Wi-Fi conectado", "senha errada", "rede não encontrada"). Daí em diante, conecta sozinha ao ligar. A qualquer hora, `.WIFI` e `.MQTT` mostram o estado.

No `MQTT-JOIN`, o usuário vai no endereço (`usuario@servidor`). Broker sem login: `S" broker.local" S" " MQTT-JOIN`.

**No máximo dois `S"` digitados na mesma linha.** O padrão Forth 2012 dá ao `S"` digitado duas áreas; o terceiro escreve por cima do primeiro. E deixe um espaço depois do `S"`.

No ESP32-C3 sem rede gravada, a placa sobe no modo de configuração pelo Bluetooth: veja [Placas](placas.md).

## Atualizar o AIA-FORTH

Rode o `instalar.bat` de novo. **A instalação apaga tudo o que está na placa**; antes, ela copia a flash inteira para `copias-flash\`, inclusive as senhas de Wi-Fi. Guarde essa cópia em lugar seguro ou apague.

Depois de atualizar, rode `COMPILE-NATIVE` de novo nos seus módulos nativos: firmware novo é núcleo novo, e até lá eles rodam interpretados (a placa avisa).

<!-- Atualizar sem apagar os programas: entra aqui quando estiver no pacote. -->

## Se não funcionar

| Problema | O que fazer |
|---|---|
| A placa não responde ao instalador | segure BOOT, aperte e solte RESET, solte BOOT e rode de novo |
| A Nano RP2040 Connect não responde | ligue um fio entre REC e GND, aperte e solte RESET, tire o fio e rode de novo |
| A porta não aparece (ESP32) | instale o driver CP210x |
| Cabo não reconhecido | use um cabo USB de dados, não só de carga |

[A PREENCHER: link do Releases quando o repositório for publicado.]
