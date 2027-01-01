[English](README.md) · **Português**

<img src="assets/aia-forth-logo.png" alt="AIA-FORTH" width="160">

# AIA-FORTH

**Faz a placa entender você e a sua IA em tempo real.**

*Artificial Intelligence Assisted Forth*: um sistema Forth que roda dentro de microcontroladores (ESP32, ESP32-C3, ESP-Mosaico e Arduino Nano RP2040 Connect), com editor no computador, para você e a sua IA programarem a placa juntos. Escreva, teste, corrija e [compile em código de máquina](docs/pt-BR/desempenho.md) **na própria placa**, sem recompilar nem regravar o firmware.

**Você não precisa conhecer Forth. Com o arquivo para IA, a sua IA conhece.**

## O editor: teste no PC, depois na placa

<a href="docs/pt-BR/editor.md"><img src="assets/editor/editor-test-pt.png" alt="Editor do AIA-FORTH: programa, pilha, módulos e terminal numa janela só" width="640"></a>

1. **Escreva e teste no PC**, sem placa nenhuma.
2. **Salvar** manda o programa para a memória da placa e confere se chegou igual.
3. **Teste e corrija na placa.** Com erro, a linha fica vermelha e a versão anterior continua valendo.
4. **INSTALL** grava na flash. **COMPILE-NATIVE** grava também em código de máquina, feito pela própria placa.

[Conheça o editor, passo a passo](docs/pt-BR/editor.md)

## Escolha a sua placa

**Um instalador para as quatro placas:** [baixar o instalador do Windows](https://github.com/AIA-FORTH/AIA-FORTH/releases/download/v1.1/AIA-FORTH-1.1-Windows.zip). Ele pergunta a língua (português ou inglês), depois a placa, e daí em diante só o que vale para ela.

| Placa | Situação | Como instalar | Boa para |
|---|---|---|---|
| **[ESP-Mosaico (ESP32-S31)](docs/pt-BR/placas/esp-mosaico.md)** | **pronta para baixar** (v22) | [pelo Windows](docs/pt-BR/placas/esp-mosaico.md#instalar) | tela de toque, aplicativos com ícone e IA na própria placa |
| **[ESP32](docs/pt-BR/placas/esp32.md)** | **pronta para baixar** (1.1) | [pelo Windows](docs/pt-BR/placas/esp32.md#pelo-windows) ou [pelo navegador](docs/pt-BR/placas/esp32.md#pelo-navegador) | programas grandes, jogos com tela no computador, Wi-Fi |
| **[ESP32-C3 SuperMini](docs/pt-BR/placas/esp32-c3.md)** | **pronta para baixar** (1.1) | [pelo Windows](docs/pt-BR/placas/esp32-c3.md#pelo-windows) ou [pelo navegador](docs/pt-BR/placas/esp32-c3.md#pelo-navegador) | pequena e barata, para automação da casa |
| **[Arduino Nano RP2040 Connect](docs/pt-BR/placas/nano-rp2040.md)** | **pronta para baixar** (1.1) | [pelo Windows](docs/pt-BR/placas/nano-rp2040.md#instalar) | sensor de movimento e microfone na placa |
| ESP32-S3 | prevista | — |  |

Toque no nome da placa para abrir a página dela. O que ainda não foi testado está escrito lá.

O programa em Forth é o mesmo em todas. [Compare os recursos das placas](docs/pt-BR/placas.md#o-que-cada-placa-tem).

## O que já foi medido

- **No ESP-Mosaico,** pedimos à IA da placa os mesmos programas em Lua e em AIA-FORTH. Em código de máquina, o AIA-FORTH foi de **3,5 a 29 vezes mais rápido**, em quatro programas. [Tabela, programas e limites](docs/pt-BR/mosaico-ia-da-placa.md#para-o-programa-ficar-rápido).
- **No ESP32,** foi mais rápido que o MicroPython em todos os testes, inclusive no modo viper. [Tabela completa e como repetir](docs/pt-BR/desempenho.md).
- **No ESP32-C3,** o [ILLUMINARE](docs/pt-BR/illuminare.md) controla as luzes de uma casa de verdade, sem computador.

**Leia os programas:** [Pong, os módulos, os exemplos e as medições](source/pt-BR/README.md), todos em código-fonte.

## O que você consegue fazer

- **Corrigir em segundos:** mande só a palavra corrigida. O resto continua como estava. Sem recompilar, sem regravar.
- **Código de máquina feito na placa:** a mesma soma que levava 2 segundos passa a levar 8 milésimos. [Veja os números](docs/pt-BR/desempenho.md).
- **Programa grande em placa pequena:** partes do programa entram na memória, rodam e saem, devolvendo cada byte. [Veja o jogo NOVA](docs/pt-BR/exemplos.md#nova-um-jogo-inteiro-dentro-do-esp32).
- **A IA conversa com a placa:** em texto, com palavras Forth comuns, ou em pacotes compactos e conferidos pelo protocolo aberto [AIA-BYTE](docs/pt-BR/aia-byte.md).
- **Sem cabo:** na ESP32 e no ESP32-C3, o [editor do Windows fala com a placa pelo Wi-Fi](docs/pt-BR/editor.md#e-sem-cabo), com senha. Também pela rede, `RUN` seguido do nome de um programa guardado na placa carrega o programa e o inicia.
- **Casa conectada:** Wi-Fi, Bluetooth, MQTT e Home Assistant. [Veja o ILLUMINARE](docs/pt-BR/illuminare.md).

## Dois jeitos de programar

- **Com a sua IA (o jeito mais rápido).** Entregue à IA o arquivo para IA da sua placa e diga o que quer: "um módulo para o sensor de gás no pino 34 que avisa pelo MQTT quando passar do limite". Recomendado: uma IA com acesso ao seu computador, que testa o módulo no `aia-forth.exe` antes de entregar. [Como fazer](docs/pt-BR/guia-para-ia.md#como-pôr-a-sua-ia-para-programar).
- **Sozinho.** Quem conhece Forth vai direto ao que o AIA-FORTH tem a mais; quem está começando faz o primeiro módulo, um LED piscando. [Os dois caminhos](docs/pt-BR/modulos.md#dois-caminhos-com-a-sua-ia-ou-sozinho).

## Comece

1. [Baixe o instalador do Windows](https://github.com/AIA-FORTH/AIA-FORTH/releases/download/v1.1/AIA-FORTH-1.1-Windows.zip). É um arquivo só, para as quatro placas, em português e em inglês.
2. Extraia o zip inteiro, ligue a placa na USB e rode `instalar.bat`. Escolha a língua e a placa. Ele instala sozinho tudo o que o PC precisa.
3. Abra o atalho **AIA-FORTH (editor)**, escolha a placa e digite `2 3 + .` → `5  ok`

A ESP32 e o ESP32-C3 também se instalam [pelo navegador](docs/pt-BR/comece.md#pelo-navegador), sem baixar nada. Requisitos, cópia de segurança e solução de problemas: [Comece aqui](docs/pt-BR/comece.md).

## Forth em quatro linhas

Forth trabalha com uma **pilha** e com **palavras**. Os valores vêm antes, a ação depois:

```forth
2 3 + .                 \ mostra 5
: SQUARE  DUP * ;       \ cria a palavra SQUARE (quadrado)
7 SQUARE .              \ mostra 49
```

## Mais detalhes

- **Aprender:** do zero até um módulo guardado na placa. [Programar em Forth](docs/pt-BR/programar.md).
- **Editor:** do teste no PC à gravação na placa, com imagens. [O editor](docs/pt-BR/editor.md).
- **Placas:** a página de cada uma, com pinos e limites. [Placas](docs/pt-BR/placas.md).
- **Wi-Fi:** pelo cabo, ou pelo celular na ESP32 e no ESP32-C3. [Ligar a placa no Wi-Fi](docs/pt-BR/wifi.md).
- **ESP-Mosaico em detalhe:** desempenho, aplicativos e a IA da placa. [AIA-FORTH no ESP-Mosaico](docs/pt-BR/mosaico.md).
- **Exemplos:** o jogo NOVA, o [ILLUMINARE](docs/pt-BR/illuminare.md) e o Catch. [Como funcionam](docs/pt-BR/exemplos.md).
- **Glossário:** todas as palavras, com exemplo e resultado. [Glossário](docs/pt-BR/glossario.md).
- **Módulos:** escrever, testar, guardar, overlay, `RUN`, `CHAIN` e catálogo. [Módulos](docs/pt-BR/modulos.md).
- **Protocolo das IAs:** [AIA-BYTE](docs/pt-BR/aia-byte.md).
- **Para a sua IA escrever programas:** [Guia para IA](docs/pt-BR/guia-para-ia.md), com módulos em Forth e [extensões em C/C++](docs/pt-BR/extensoes.md).

## Licença e distribuição

O AIA-FORTH é distribuído em componentes:

| Componente | Forma de distribuição | Licença |
|---|---|---|
| Firmware (núcleo do sistema) | binário pré-compilado para cada placa | [grátis para uso pessoal, estudo e pesquisa; uso comercial com autorização](LICENSE.md) |
| Base em Forth, módulos, exemplos e programas de medição | [código-fonte neste repositório](source/pt-BR/README.md) | [MIT](LICENSE-MIT.txt) |
| Instalador e editor | em cada pacote de instalação | [MIT](LICENSE-MIT.txt) |
| Componentes de terceiros | em cada pacote de instalação | [cada um tem a sua licença](LICENSE.md#componentes-de-terceiros) |
| Documentação | neste repositório | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/deed.pt-br) |
| Especificação do protocolo AIA-BYTE | neste repositório | aberta: qualquer cliente, IA ou ferramenta pode implementá-la |

O que você escreve em Forth (palavras, módulos e aplicações) é seu e não precisa ser publicado.

**Firmware:** grátis para uso pessoal, estudo e pesquisa. Para uso comercial, peça autorização: aiaforth.dev@gmail.com. Autorização não significa pagamento: para microempresas e projetos pequenos, ela pode ser gratuita.

## Em boa companhia

O Forth existe há mais de 50 anos porque muita gente não deixou a ideia morrer. Agradeço a esses projetos, em especial ao **ESP32forth**, ao **Mecrisp** e ao **zeptoforth**, que me serviram de inspiração.

Segue o padrão Forth 2012, com as diferenças documentadas em [compatibilidade](docs/pt-BR/compatibilidade.md).

## Autor

Criado por Fernando, de Curitiba, Brasil, que conheceu o Forth num Atari nos anos 1980 e voltou a ele décadas depois para construir um robô. Desenvolvido com a ajuda do Claude e do ChatGPT. [A história completa](docs/pt-BR/sobre.md)

Contato: aiaforth.dev@gmail.com
