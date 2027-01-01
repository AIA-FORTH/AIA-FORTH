# Comece aqui

[English](../en/getting-started.md) · Português

O que está aqui vale para **todas as placas**. O que é só da sua está na página dela.

**1.** [Escolha a sua placa](placas.md). **2.** Instale, [pelo Windows](#pelo-windows) ou [pelo navegador](#pelo-navegador). **3.** Digite a primeira palavra.

## Do que você precisa

- **Windows** 10 ou mais novo, 64 bits. A versão para Linux vem depois.
- Uma das quatro [placas](placas.md): ESP32, ESP32-C3 SuperMini, Arduino Nano RP2040 Connect ou ESP-Mosaico. Sem placa, dá para instalar só no PC e já programar.
- Um cabo USB **de dados** (alguns cabos só carregam).

Só isso. O pacote traz o resto e o `instalar.bat` instala sozinho, sem internet: o **Python 3.13** oficial (só se o
PC não tiver; sem senha de administrador), o **esptool** e o **pyserial**, e o **editor**, em Python e no navegador.
Não é preciso Arduino nem compilador.

**Um instalador para as quatro placas.** O mesmo arquivo traz o português e o inglês. Cada comando tem também o nome em inglês (`instalar.bat` e `install.bat` fazem a mesma coisa); esta página usa os nomes em português.

## Instalar

| Placa | Pelo Windows | Pelo navegador |
|---|---|---|
| ESP32 | sim | sim |
| ESP32-C3 SuperMini | sim | sim |
| Arduino Nano RP2040 Connect | sim | não: a página tem um botão que baixa o instalador do Windows |
| ESP-Mosaico | sim, com o instalador próprio dele | não |

Na dúvida, use o do Windows: ele copia a placa antes de gravar, deixa escolher os módulos e instala também o editor.

### Pelo Windows

1. [Baixe o instalador](https://github.com/AIA-FORTH/AIA-FORTH/releases/download/v1.1/AIA-FORTH-1.1-Windows.zip) e descompacte o zip inteiro numa pasta.
2. Ligue a placa na USB (ou nenhuma, para instalar só no PC).
3. Rode `instalar.bat`.
4. Responda às perguntas, nesta ordem:
   - a **língua**: português ou inglês;
   - a **placa**: ESP32, ESP32-C3, Nano RP2040 Connect ou ESP-Mosaico;
   - o que vale para a placa escolhida, como os módulos, o Bluetooth e o Wi-Fi.

Se você escolher o **ESP-Mosaico**, abre o instalador próprio dele, na mesma língua. O resto é como está na [página dele](placas/esp-mosaico.md#instalar).

O instalador:
- instala o AIA-FORTH no PC (`Documentos\AIA-FORTH`), com os atalhos **AIA-FORTH (editor)** e **AIA-FORTH (navegador)**;
- **copia a flash inteira** da placa, lendo duas vezes e conferindo pelo sha256 que as leituras são iguais
  (sem duas iguais, para sem apagar nada);
- **pergunta antes de gravar**: digite `SIM` (no pacote em inglês, `YES`);
- confere se a placa ligada é a que você escolheu, grava, **confere cada byte gravado** e testa `2 3 + .` na placa;
- se algo falhar depois de começar a gravar, oferece voltar a placa ao que era, pela cópia.

Termina com `Instalado e testado`. A cópia da flash tem as senhas de Wi-Fi: guarde em lugar seguro.

Na Nano, a cópia e a conferência de cada byte precisam de um [driver](placas/nano-rp2040.md#driver-para-a-cópia).

### Pelo navegador

Só para a **ESP32** e o **ESP32-C3**, no Chrome ou no Edge, num computador. Não é preciso baixar nada.

1. Ligue a placa na USB e feche o editor e qualquer programa que use a porta dela.
2. Abra a [página de instalação](https://aia-forth.github.io/AIA-FORTH/), em português ou em inglês.
3. Clique em **Instalar na placa**. O navegador mostra a lista de portas: escolha a da sua placa e clique em **Conectar**. A ESP32 aparece como **CP2102** ou **CH340**; o ESP32-C3, como **USB JTAG/serial debug unit**.
4. Escolha **Atualizar** ou **Instalar do zero**. **Atualizar** só aparece se a placa já tem o AIA-FORTH: troca o programa e mantém módulos, blocos e redes. **Instalar do zero** apaga tudo.
5. Espere a página avisar que terminou. Ela grava, confere, reinicia a placa e faz o teste.

**A página não faz cópia da placa antes de gravar.** Se há algo na placa que você quer guardar, use o instalador do Windows. Os módulos também não são perguntados aqui: depois, mande os que quiser pelo [editor](editor.md).

### O que muda em cada placa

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

- **Com a sua IA:** entregue a ela o arquivo para IA da sua placa (no pacote, pasta `ia`, ou no [Guia para IA](guia-para-ia.md#como-pôr-a-sua-ia-para-programar)) e peça o módulo
  que você quer. Recomendado: uma IA com acesso ao seu computador, que testa no PC antes de entregar.
  [Como fazer](guia-para-ia.md#como-pôr-a-sua-ia-para-programar). No Mosaico, a IA da própria placa também já sabe AIA-FORTH.
- **Sozinho:** faça o [primeiro módulo](modulos.md#o-primeiro-módulo-piscar-o-led), um LED piscando, e depois siga o
  [Glossário](glossario.md).
- **Aprender passo a passo:** [Programar em Forth](programar.md), com exemplos para digitar no PC ou na placa.

## Atualizar

Descompacte o pacote novo e rode o `atualizar.bat` dele. Ele faz a mesma cópia dupla, troca só o programa e as
mensagens. **Módulos, blocos e redes gravadas ficam.** Os módulos que estavam em código de máquina continuam na placa; só ficam
mais lentos até você usar `COMPILE-NATIVE` de novo.

- **ESP32, ESP32-C3 e Nano:** a placa continua na língua em que estava. Na ESP32 e no ESP32-C3, dá para atualizar também [pelo navegador](#pelo-navegador), sem a cópia.
- **ESP-Mosaico:** o AIA-FORTH fica na língua do pacote dele. Para trocar a língua, rode a atualização do pacote na outra língua (no inglês, `update.bat`).

## Voltar a placa ao que era antes

Cada cópia fica em `Documentos\AIA-FORTH\copias-flash\`, numa pasta própria com o arquivo `COMO-VOLTAR.txt`:

```powershell
.\restaurar.bat "copias-flash\<placa>-<mac>-<data>"
```

O `restaurar.bat` confere o sha256 da cópia e o MAC da placa (na Nano, o número de série), pergunta e confere a gravação.

## Se não funcionar

| Problema | O que fazer |
|---|---|
| A porta não aparece | use um cabo USB de dados, não só de carga; na ESP32, instale o driver CP210x; na Nano, use o [fio entre REC e GND](placas/nano-rp2040.md#se-a-placa-não-aparecer) |
| No navegador, a porta está ocupada | feche o editor e os outros programas que usam a placa e tente de novo |
| A placa não responde ao instalador | siga os botões da [página da sua placa](placas.md), na parte Instalar |
| A USB do Mosaico travou na leitura ("Write timeout") | nada foi gravado: aperte POWER, espere a tela acender e rode de novo |
| O Mosaico não liga | desligado, segure BOOT e toque POWER (tela preta = modo de gravação) e rode o `restaurar.bat` |

O LEIA-ME de cada pacote tem tudo isso em detalhe.
