# AIA-FORTH

**Faz a placa entender você e a sua IA em tempo real.**

*Artificial Intelligence Assisted Forth*: um sistema Forth que roda dentro de microcontroladores (ESP32, ESP32-C3, ESP-Mosaico e Arduino Nano RP2040 Connect), com editor no computador, para você e a sua IA programarem a placa juntos. Escreva, teste, corrija e [compile em código de máquina](docs/pt-BR/desempenho.md) **na própria placa**, sem recompilar nem regravar o firmware.

[English](README.md) · Português

**Você não precisa conhecer Forth. Com o arquivo para IA, a sua IA conhece.**

## No ESP-Mosaico, da Espressif

O AIA-FORTH roda dentro do firmware de fábrica do Mosaico, ao lado do Lua. A IA da própria placa escreve, testa, corrige e salva programas em Forth, que viram aplicativos na tela, com ícone desenhado por ela.

Pedimos à IA da placa os mesmos programas nas duas linguagens e medimos, sem corrigir nada:

| Programa escrito pela IA da placa | Lua | AIA-FORTH nativo | Diferença |
|---|---:|---:|---:|
| 8 rainhas, 92 soluções | 228 ms | **18,5 ms** | **12 vezes mais rápido** |
| ordenar 200 números | 26 ms | **7,4 ms** | **3,5 vezes** |
| Collatz até 2999 | 763 ms | **26 ms** | **29 vezes** |
| primos até 8192 | 31 ms | **1,8 ms** | **17 vezes** |

Só o cálculo, firmware v22, em 26 e 27/12/2026. No AIA-FORTH, três programas escritos pela IA para cada tarefa; a tabela mostra o do meio. O resultado muda com o que a IA escreve: na ordenação, de 1,9 a 7,4 ms. [Como foi medido, os programas e os limites](docs/pt-BR/mosaico-ia-da-placa.md#para-o-programa-ficar-rápido).

Em outra comparação, com os dois programas das rainhas escritos por nós com o mesmo método, em 23/12: 18,4 ms no AIA-FORTH nativo, 181,7 ms no interpretado e 306,5 ms no Lua. [Os dois programas](docs/pt-BR/mosaico.md).

> [!IMPORTANT]
> **A instalação no ESP-Mosaico foi testada numa placa de verdade em 26/12/2026**, partindo da fábrica, com a volta ao que
> era antes. Foi uma placa só: **faça antes um backup do seu ESP-Mosaico**, a flash inteira (16 MB) e também os arquivos da
> memória NAND (aplicativos, programas, conversas e fotos). O instalador copia os dois. Passo a passo:
> [backup, instalação e restauração](docs/pt-BR/mosaico-roteiros.md). O backup contém as senhas de Wi-Fi: guarde em lugar seguro.

**Leia os programas:** [Pong, os módulos, os exemplos e as medições](source/pt-BR/README.md), todos em código-fonte.

## O que você consegue fazer

- **Corrigir em segundos:** mande só a palavra corrigida. O resto continua como estava. Sem recompilar, sem regravar.
- **Código de máquina feito na placa:** a mesma soma que levava 2 segundos passa a levar 8 milésimos. [Veja os números](docs/pt-BR/desempenho.md).
- **Programa grande em placa pequena:** partes do programa entram na memória, rodam e saem, devolvendo cada byte. [Veja o jogo NOVA](docs/pt-BR/exemplos.md#nova-um-jogo-inteiro-dentro-do-esp32).
- **A IA conversa com a placa:** em texto, com palavras Forth comuns, ou em pacotes compactos e conferidos pelo protocolo aberto [AIA-BYTE](docs/pt-BR/aia-byte.md). Também por MCP, pelo Wi-Fi.
- **Sem cabo:** pelo Wi-Fi, `RUN` seguido do nome de um programa guardado na placa carrega o programa e o inicia.
- **Casa conectada:** Wi-Fi, Bluetooth, MQTT e Home Assistant. [Veja o ILLUMINARE](docs/pt-BR/illuminare.md).

## Dois jeitos de programar

- **Com a sua IA (o jeito mais rápido).** Entregue à IA o arquivo para IA da sua placa e diga o que quer: "um módulo para o sensor de gás no pino 34 que avisa pelo MQTT quando passar do limite". Recomendado: uma IA com acesso ao seu computador, que testa o módulo no `aia-forth.exe` antes de entregar. [Como fazer](docs/pt-BR/guia-para-ia.md#como-pôr-a-sua-ia-para-programar).
- **Sozinho.** Quem conhece Forth vai direto ao que o AIA-FORTH tem a mais; quem está começando faz o primeiro módulo, um LED piscando. [Os dois caminhos](docs/pt-BR/modulos.md#dois-caminhos-com-a-sua-ia-ou-sozinho).

## Comece

1. Baixe o pacote do ESP-Mosaico na página de [Releases](https://github.com/AIA-FORTH/AIA-FORTH/releases). São dois: o `pt` é todo em português, o `en` é todo em inglês.
2. Extraia o zip inteiro, ligue a placa na USB e rode `instalar.bat`. Ele instala sozinho tudo o que o PC precisa.
3. Abra o atalho **AIA-FORTH (editor)**, escolha a placa e digite `2 3 + .` → `5  ok`

O pacote disponível agora é o do ESP-Mosaico. O da ESP32 vem em seguida.

Requisitos, Wi-Fi e solução de problemas: [Comece aqui](docs/pt-BR/comece.md).

## Forth em quatro linhas

Forth trabalha com uma **pilha** e com **palavras**. Os valores vêm antes, a ação depois:

```forth
2 3 + .                 \ mostra 5
: SQUARE  DUP * ;       \ cria a palavra SQUARE (quadrado)
7 SQUARE .              \ mostra 49
```

## Mais detalhes

- **Aprender:** do zero até um módulo guardado na placa. [Programar em Forth](docs/pt-BR/programar.md).
- **Desempenho:** no ESP32, mais rápido que o MicroPython em todos os testes, inclusive no modo viper. [Tabela completa e como repetir](docs/pt-BR/desempenho.md).
- **Placas:** ESP32, ESP32-C3, Arduino Nano RP2040 Connect e ESP-Mosaico suportadas. [Recursos, pinos e configuração](docs/pt-BR/placas.md).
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
