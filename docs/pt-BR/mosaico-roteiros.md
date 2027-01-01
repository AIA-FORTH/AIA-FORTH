# ESP-Mosaico: backup, instalação e restauração

[English](../en/mosaico-howto.md) · Português

Três roteiros curtos, na ordem em que se usam. O que cada parte faz por dentro está em [AIA-FORTH no ESP-Mosaico](mosaico.md).

> [!NOTE]
> Em 26/12/2026 a instalação e a restauração foram testadas numa placa de verdade, partindo do Mosaico de fábrica.
> Foi uma placa só: faça o backup antes, sempre.

## Antes de começar

1. Ponha o Mosaico no cabo USB (de dados) e ligue-o.
2. Na tela dele, em **Settings > Network**, entre na mesma rede Wi-Fi do computador.
3. Baixe o [instalador do Windows](https://github.com/AIA-FORTH/AIA-FORTH/releases/download/v1.1/AIA-FORTH-1.1-Windows.zip), clique nele com o botão direito e escolha **Extrair tudo**.
4. Feche os programas pesados e não deixe o computador dormir: a cópia leva uns 15 minutos.

O Mosaico guarda as coisas em dois lugares, e o backup precisa dos dois:

| Onde | O que tem | Como é copiado |
|---|---|---|
| Flash (16 MB) | o programa, as telas, as senhas de Wi-Fi e a chave da IA | pelo cabo USB |
| NAND | aplicativos, programas, conversas, fotos e músicas | pelo Wi-Fi |

> [!NOTE]
> Depois da instalação, os comandos do Mosaico (`modulos.bat`, `restaurar.bat`, `devolver.bat`) ficam no computador em
> `Documentos\AIA-FORTH\mosaico`, e as cópias, em `Documentos\AIA-FORTH\copias-flash`.
> **Instalou por um pacote antigo, só do Mosaico (v22)?** Os comandos ficam em `Documentos\AIA-FORTH`; neles, tire o `..\` do caminho da cópia.

## Roteiro 1: backup

O `instalar.bat` faz o backup completo **antes** de perguntar se pode gravar. Para fazer só o backup, pare nessa pergunta.

1. Na pasta extraída, rode `instalar.bat` e escolha a língua e **ESP-Mosaico**.
2. Ele copia os seus arquivos da NAND e confere cada um. Leia o aviso: arquivo com **espaço ou acento no nome** não é
   copiado, e a lista aparece na tela. Use nomes só com letras sem acento, números, `-` e `_`.
3. Ele pergunta os módulos e os exemplos. Para fazer só o backup, aperte **Enter** nas duas perguntas.
4. A tela do Mosaico apaga: é normal. Ele lê a flash inteira duas vezes e confere se as leituras são iguais.
5. Quando aparecer `Digite SIM para continuar`, aperte só **Enter**. Nada é gravado e o Mosaico liga de novo.

O backup fica em `Documentos\AIA-FORTH\copias-flash\esp32s31-<mac>-<data>`. Confira se a pasta tem o `flash.bin` (16 MB), o
`flash.sha256` e a pasta `arquivos`.

> [!WARNING]
> O backup tem as **senhas de Wi-Fi**, a **chave da IA** e as suas **conversas**. Guarde uma segunda cópia em outro disco
> e não mande essa pasta para ninguém.

## Roteiro 2: instalação

1. Rode `instalar.bat` e escolha a língua e **ESP-Mosaico**.
2. Espere a cópia dos seus arquivos.
3. **Escolha os módulos.** Digite os números, separados por espaço, ou só Enter para nenhum:

   | Módulo | Para que serve |
   |---|---|
   | `IR` | infravermelho: enviar e aprender controles remotos |
   | `PEERS` e `PEERS-CALL` | uma placa roda palavras de outra, pelo rádio |
   | `LEDS` | acender e apagar os LEDs de uma ESP32 pelo rádio |

   O instalador mostra quanto cada um ocupa e quanto sobra. Digite `SIM` para aceitar.
4. **Escolha os exemplos** que quer no menu: `*` para todos, só Enter para nenhum. O **Pong** ganha também um ícone na
   tela principal.
5. Espere as duas leituras da flash, de uns 7 minutos cada.
6. Quando ele perguntar, digite `SIM`. Daí em diante, não tire o cabo.
7. No fim aparece `Instalado e testado`, e os módulos escolhidos são gravados e conferidos.
8. Na tela do Mosaico, toque no ícone **AIA-FORTH** e abra um programa.

Para acrescentar módulos outro dia, abra a pasta `Documentos\AIA-FORTH\mosaico` e rode:

```powershell
.\modulos.bat
```

## Roteiro 3: restauração

**Voltar o programa e as telas ao que eram.** Na pasta `Documentos\AIA-FORTH\mosaico`, com o nome da pasta do seu backup:

```powershell
.\restaurar.bat "..\copias-flash\esp32s31-<mac>-<data>"
```

1. Ele confere se a cópia está inteira e se é deste Mosaico.
2. Copia de novo os seus arquivos, por segurança.
3. Pergunta. Digite `SIM`.
4. Grava, confere e reinicia. Leva uns 4 minutos.

O Wi-Fi, a chave da IA, os aplicativos e as conversas ficam como estão agora.

**Devolver os seus arquivos**, se faltar algum:

```powershell
.\devolver.bat "..\copias-flash\esp32s31-<mac>-<data>"
```

**Voltar ao estado de fábrica, sem nada seu.** Isto apaga os aplicativos, as conversas, o Wi-Fi e a chave da IA, e não dá
para desfazer sem o backup:

1. Faça o Roteiro 1.
2. Volte o programa de fábrica com o `restaurar.bat`, usando a primeira cópia, feita antes do AIA-FORTH.
3. Na tela do Mosaico: **Settings > Security > Erase All Data** e, na página **Factory Reset**, segure
   **Hold 3s to Erase** por 3 segundos.

## Se algo der errado

| O que aparece | O que fazer |
|---|---|
| `Write timeout` durante a cópia | nada foi gravado: aperte **POWER**, espere a tela acender e rode de novo |
| Não acha a página do Mosaico | confira se ele e o computador estão na mesma rede Wi-Fi |
| A gravação parou no meio | rode o mesmo comando de novo: ele percebe e usa a cópia boa |
| O Mosaico não liga | desligado, segure **BOOT** e dê um toque no **POWER**; depois rode o `restaurar.bat` |
