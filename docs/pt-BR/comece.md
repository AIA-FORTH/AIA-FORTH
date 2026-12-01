# Comece aqui

[English](../en/getting-started.md) · Português

## Do que você precisa

| Item | Versão mínima |
|---|---|
| Windows | 10, 64 bits |
| Python | 3.13 (com tkinter, que vem no instalador do python.org) |
| esptool | 5.2.0 |
| pyserial | 3.5 |
| Driver USB | CP210x para ESP32 com chip CP2102; o ESP32-C3 não precisa |
| Placa | ESP32 ou ESP32-C3 SuperMini, com cabo USB de dados |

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
   O instalador reconhece se é ESP32 ou ESP32-C3, guarda uma cópia da flash da placa em `copias-flash\`, pergunta antes de apagar (responda `S`), grava o firmware, as mensagens e a área de arquivos, e compila a base em código de máquina. Termina com `Instalado`.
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

## Ligar o Wi-Fi

Pela USB (ou, no ESP32-C3, pelo Bluetooth):

```forth
S" minha-rede" S" minha-senha" WIFI-CONFIG WIFI-SAVE BYE
```

No ESP32-C3 sem rede gravada, a placa sobe no modo de configuração pelo Bluetooth.

## Se não funcionar

| Problema | O que fazer |
|---|---|
| A placa não responde ao instalador | segure BOOT, aperte e solte RESET, solte BOOT e rode de novo |
| A porta não aparece (ESP32) | instale o driver CP210x |
| Cabo não reconhecido | use um cabo USB de dados, não só de carga |

[A PREENCHER: link do Releases quando o repositório for publicado.]
