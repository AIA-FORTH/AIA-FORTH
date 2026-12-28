# Comece aqui

[English](../en/getting-started.md) · Português

O que está aqui vale para **todas as placas**. O que é só da sua está na página dela.

**1.** [Escolha a sua placa](placas.md) e baixe o pacote. **2.** Instale. **3.** Digite a primeira palavra.

## Do que você precisa

- **Windows** 10 ou mais novo, 64 bits. A versão para Linux vem depois.
- Uma [placa com pacote pronto para baixar](placas.md). Hoje é o ESP-Mosaico; as outras estão em testes. Sem placa, dá para instalar só no PC e já programar.
- Um cabo USB **de dados** (alguns cabos só carregam).

Só isso. O pacote traz o resto e o `instalar.bat` instala sozinho, sem internet: o **Python 3.13** oficial (só se o
PC não tiver; sem senha de administrador), o **esptool** e o **pyserial**, e o **editor**, em Python e no navegador.
Não é preciso Arduino nem compilador.

**Cada placa tem dois pacotes, um por língua.** O nome do arquivo traz a placa, a versão e a língua: `pt` (português) ou `en` (inglês). Esta página usa os nomes de arquivo do pacote em português.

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

Termina com `Instalado e testado`. A cópia da flash tem as senhas de Wi-Fi: guarde em lugar seguro.

**Veja antes a página da sua placa.** Em algumas, a instalação apaga a placa; no Mosaico, não.

| Placa | O que muda na instalação | Wi-Fi |
|---|---|---|
| [ESP-Mosaico (ESP32-S31)](placas/esp-mosaico.md) | [Instalar](placas/esp-mosaico.md#instalar) | [Wi-Fi](placas/esp-mosaico.md#wi-fi) |
| [ESP32](placas/esp32.md) | [Instalar](placas/esp32.md#instalar) | [Wi-Fi](placas/esp32.md#wi-fi) |
| [ESP32-C3 SuperMini](placas/esp32-c3.md) | [Instalar](placas/esp32-c3.md#instalar) | [Wi-Fi](placas/esp32-c3.md#wi-fi) |
| [Arduino Nano RP2040 Connect](placas/nano-rp2040.md) | [Instalar](placas/nano-rp2040.md#instalar) | [Wi-Fi](placas/nano-rp2040.md#wi-fi) |

Mais de uma placa ligada: `instalar.bat --port COM9`.

### Escolher os módulos

Antes de gravar, o `instalar.bat` mostra os módulos do pacote e quanto da memória cada um ocupa. Você escolhe; ele faz a conta e diz o que cabe:

- **no boot:** o módulo já está pronto quando a placa liga;
- **de fora:** fica guardado na flash e entra na memória só quando for usado (`OVERLAY`);
- **não cabe:** mostra quanto falta, e não grava.

O que um módulo precisa entra junto, e recurso que a placa não tem é avisado. Para escolher depois ou mudar, rode o `modulos.bat`. Para ver só a conta, sem placa: `modulos.bat --plan c3`. Os seus módulos entram na lista se estiverem na pasta `meus-modulos`.

No Mosaico, a escolha está no [Roteiro 2](mosaico-roteiros.md#roteiro-2-instalação).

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

Passo a passo, com imagens: [O editor do AIA-FORTH](editor.md).

Os dois editores, o de janela e o do navegador, **leem de volta o que mandaram e conferem**: aparece `Lido de volta e conferido: igual`. Se você apertar Parar no meio do envio, o módulo pela metade é descartado e vale a versão anterior.

## E agora?

- **Com a sua IA:** entregue a ela o arquivo para IA (no pacote, pasta `ia`: o da ESP32 ou o do ESP-Mosaico) e peça o módulo
  que você quer. Recomendado: uma IA com acesso ao seu computador, que testa no PC antes de entregar.
  [Como fazer](guia-para-ia.md#como-pôr-a-sua-ia-para-programar). No Mosaico, a IA da própria placa também já sabe AIA-FORTH.
- **Sozinho:** faça o [primeiro módulo](modulos.md#o-primeiro-módulo-piscar-o-led), um LED piscando, e depois siga o
  [Glossário](glossario.md).
- **Aprender passo a passo:** [Programar em Forth](programar.md), com exemplos para digitar no PC ou na placa.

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
| A porta não aparece | use um cabo USB de dados, não só de carga; na ESP32, instale o driver CP210x |
| A placa não responde ao instalador | siga os botões da [página da sua placa](placas.md), na parte Instalar |
| A USB do Mosaico travou na leitura ("Write timeout") | nada foi gravado: aperte POWER, espere a tela acender e rode de novo |
| O Mosaico não liga | desligado, segure BOOT e toque POWER (tela preta = modo de gravação) e rode o `restaurar.bat` |

O LEIA-ME de cada pacote tem tudo isso em detalhe.
