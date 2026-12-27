# Comece aqui

[English](../en/getting-started.md) · Português

A versão 1.0 instala no **Windows** (10 ou mais novo, 64 bits). O pacote disponível agora é o do **ESP-Mosaico** (ESP32-S31), na página de
[Releases](https://github.com/AIA-FORTH/AIA-FORTH/releases). O da **ESP32** vem em seguida; o que esta página diz da ESP32 vale para ele. ESP32-C3,
Arduino Nano RP2040 Connect e Linux vêm depois.

**São dois pacotes do Mosaico, um por língua.** O nome termina em `pt` (português) ou `en` (inglês). O instalador, o editor, os programas e as
mensagens do AIA-FORTH na placa saem todos na língua do pacote. Os menus do próprio Mosaico são da Espressif e ficam em inglês nos dois.
Esta página usa os nomes de arquivo do pacote em português.

> [!IMPORTANT]
> **A instalação no ESP-Mosaico foi testada numa placa de verdade em 26/12/2026**, partindo da fábrica, com a volta ao que
> era antes. Foi uma placa só: **faça antes um backup do seu ESP-Mosaico**, a flash inteira (16 MB) e também os arquivos da
> memória NAND (aplicativos, programas, conversas e fotos). O instalador copia os dois. Passo a passo:
> [backup, instalação e restauração](mosaico-roteiros.md). O backup contém as senhas de Wi-Fi: guarde em lugar seguro.

## Do que você precisa

- Um cabo USB **de dados** (alguns cabos só carregam).
- Na ESP32 com o chip CP2102: o driver CP210x da Silicon Labs. O Mosaico não precisa de driver.
- No Mosaico: o firmware de fábrica da Espressif, versão 0.6.0 (o instalador confere).

Só isso. O pacote traz o resto e o `instalar.bat` instala sozinho, sem internet: o **Python 3.13** oficial (só se o
PC não tiver; sem senha de administrador), o **esptool** e o **pyserial**, e o **editor**, em Python e no navegador.
Não é preciso Arduino nem compilador.

## Instalar

1. Descompacte o pacote da sua placa.
2. Ligue a placa na USB (ou nenhuma, para instalar só no PC).
3. Rode `instalar.bat`.

O instalador:
- instala o AIA-FORTH no PC (`Documentos\AIA-FORTH`), com os atalhos **AIA-FORTH (editor)** e **AIA-FORTH (navegador)**;
- **copia a flash inteira** da placa, lendo duas vezes e conferindo pelo sha256 que as leituras são iguais
  (sem duas iguais, para sem apagar nada);
- **pergunta antes de gravar**: digite `SIM` (no pacote em inglês, `YES`);
- grava, **confere cada byte gravado** e testa `2 3 + .` na placa;
- se algo falhar depois de começar a gravar, oferece voltar a placa ao que era, pela cópia.

Termina com `Instalado e testado`. Na ESP32 leva poucos minutos; no Mosaico, uns 20 (quase tudo na cópia de 16 MB).

**Na ESP32, a instalação apaga a placa.** No Mosaico, não: o instalador grava só o programa e as telas, e o Wi-Fi,
a chave da IA, os aplicativos e as conversas ficam. A cópia da flash tem as senhas de Wi-Fi: guarde em lugar seguro.

### Opções do instalador

| Situação | Comando |
|---|---|
| Mais de uma placa ligada | `instalar.bat --port COM9` |
| ESP32 nova, sem nada a guardar | `instalar.bat --no-copy` |

### Escolher os módulos

No Mosaico, a escolha está no [Roteiro 2](mosaico-roteiros.md#roteiro-2-instalação). Na ESP32:

Antes de gravar, o `instalar.bat` mostra os módulos do pacote e quanto da memória cada um ocupa. Você escolhe; ele faz a conta e diz o que cabe:

- **no boot:** o módulo já está pronto quando a placa liga;
- **de fora:** fica guardado na flash e entra na memória só quando for usado (`OVERLAY`);
- **não cabe:** mostra quanto falta, e não grava.

O que um módulo precisa entra junto, e recurso que a placa não tem é avisado. Para escolher depois ou mudar, rode o `modulos.bat`. Para ver só a conta, sem placa: `modulos.bat --plan esp32`. Os seus módulos entram na lista se estiverem na pasta `meus-modulos`.

## Primeira palavra

Abra o atalho **AIA-FORTH (editor)**, escolha na barra de baixo o PC (`aia-forth.exe`) ou a **Placa na COMx**, e digite:

```forth
2 3 + .
```

A resposta é `5  ok`. No Mosaico, também pelo console USB: `forth 2 3 + .`, ou pelo ícone **AIA-FORTH** da tela.

## Como se trabalha

1. **Escreva** o programa no editor.
2. **Teste no PC, sem placa:** escolha o PC (`aia-forth.exe`) na barra de baixo. É o mesmo AIA-FORTH da placa.
3. **Mande para a placa** quando funcionar.

Os dois editores, o de janela e o do navegador, **leem de volta o que mandaram e conferem**: aparece `Lido de volta e conferido: igual`. Se você apertar Parar no meio do envio, o módulo pela metade é descartado e vale a versão anterior.

## E agora?

- **Com a sua IA:** entregue a ela o arquivo para IA (no pacote, pasta `ia`: o da ESP32 ou o do ESP-Mosaico) e peça o módulo
  que você quer. Recomendado: uma IA com acesso ao seu computador, que testa no PC antes de entregar.
  [Como fazer](guia-para-ia.md#como-pôr-a-sua-ia-para-programar). No Mosaico, a IA da própria placa também já sabe AIA-FORTH.
- **Sozinho:** faça o [primeiro módulo](modulos.md#o-primeiro-módulo-piscar-o-led), um LED piscando, e depois siga o
  [Glossário](glossario.md).
- **Aprender passo a passo:** [Programar em Forth](programar.md), com exemplos para digitar no PC ou na placa.

## Ligar o Wi-Fi

**ESP32, sem digitar Forth:** no fim da instalação o instalador pergunta se quer ligar a placa no Wi-Fi; depois, o
`wifi.bat` faz o mesmo. A placa procura as redes, você escolhe pelo número e digita a senha, que vai pelo cabo
direto para a placa e fica só nela. Em seguida vem a **senha da placa** (8 a 32 letras), que protege a rede própria
da placa e o console pela rede.

**ESP32 pelo celular, sem cabo:** a placa abre a rede própria **AIA-FORTH-XXXXXX**, protegida pela senha da placa,
quando não tem rede gravada ou a rede some por 3 minutos (ou com o botão BOOT segurado 5 segundos, ou `WIFI-SETUP`).
No celular, entre nela e abra `http://192.168.4.1`. Detalhes em [Placas](placas.md).

**Em Forth:**

```forth
S" minha-rede" S" minha-senha" WIFI-JOIN
S" usuario@broker.local" S" senha" MQTT-JOIN
```

A placa conecta, guarda sozinha e responde na língua instalada. `.WIFI` e `.MQTT` mostram o estado. No `MQTT-JOIN`,
o usuário vai no endereço (`usuario@servidor`); broker sem login: `S" broker.local" S" " MQTT-JOIN`.
**No máximo dois `S"` digitados na mesma linha** (o padrão Forth 2012 dá duas áreas ao `S"` digitado; o terceiro
escreve por cima do primeiro).

**Mosaico:** o Wi-Fi é na tela dele, *Settings > Network*. O instalador não pede nem grava senha nenhuma.

## Atualizar

Descompacte o pacote novo e rode o `atualizar.bat` dele. Ele faz a mesma cópia dupla, troca só o programa e as
mensagens. No Mosaico, o AIA-FORTH fica na língua do pacote. **Módulos, blocos e redes gravadas ficam.** Os módulos compilados em nativo
rodam interpretados até um novo `COMPILE-NATIVE` (a placa avisa). Para trocar a língua no Mosaico, rode a atualização
do pacote na outra língua (no inglês, `update.bat`).

## Voltar a placa ao que era antes

Cada cópia fica em `Documentos\AIA-FORTH\copias-flash\`, numa pasta própria com o arquivo `COMO-VOLTAR.txt`:

```powershell
.\restaurar.bat "copias-flash\<placa>-<mac>-<data>"
```

O `restaurar.bat` confere o sha256 da cópia e o MAC da placa, pergunta e confere a gravação.

## Se não funcionar

| Problema | O que fazer |
|---|---|
| A ESP32 não responde ao instalador | segure BOOT, aperte e solte RESET, solte BOOT e rode de novo |
| A porta não aparece (ESP32) | instale o driver CP210x |
| A USB do Mosaico travou na leitura ("Write timeout") | nada foi gravado: aperte POWER, espere a tela acender e rode de novo |
| O Mosaico não liga | desligado, segure BOOT e toque POWER (tela preta = modo de gravação) e rode o `restaurar.bat` |
| Cabo não reconhecido | use um cabo USB de dados, não só de carga |

O LEIA-ME de cada pacote tem tudo isso em detalhe.
