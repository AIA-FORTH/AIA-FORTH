# A história do AIA-FORTH

[English](../en/about.md) · Português

## Um sonho de quarenta anos

Fernando, analista de sistemas de Curitiba, conheceu o Forth entre 1986 e 1988, pelo livro *Starting Forth*, de Leo Brodie, num Atari. A linguagem o fascinou, mas a implementação que ele tinha não batia com o livro, e ele nunca conseguiu fazer nada prático com ela.

## A volta, com um robô

Em 2026, ele voltou ao Forth para construir um braço robótico com ESP32. Chegou longe: aprendeu a pilha, criou as primeiras palavras e calibrou o servo da base. Mas as ferramentas da época o fizeram desistir três vezes: um dia inteiro só para achar um editor que funcionasse, travamentos, comportamentos que não batiam com o padrão. O braço foi para C++, a contragosto. O que ficou foi a vontade: ter um Forth do jeito dele.

## Um Forth feito com IA, para ser usado com IA

Em outubro de 2026, o projeto recomeçou do zero, com a ajuda do Claude e do ChatGPT. O nome diz o que ele é: **AIA-FORTH**, *Artificial Intelligence Assisted Forth*.

As regras vieram da experiência de quem desistiu antes:
- o que está no *Starting Forth* tem de funcionar como está escrito;
- corrigir uma palavra não pode apagar as outras;
- testar na placa tem de levar segundos, sem recompilar o firmware;
- o programa instalado tem de voltar sozinho depois de desligar, sem truques;
- só módulos e palavras pequenas, nada de programa monolítico;
- a IA tem de conseguir conversar com a placa, mas a segurança do equipamento nunca depende dela.

## Onde chegou

- O AIA-FORTH roda no ESP32, no ESP32-C3, na Arduino Nano RP2040 Connect e no ESP-Mosaico, e gera código de máquina na própria placa. No ESP32, ganha do MicroPython em todos os testes de [desempenho](desempenho.md).
- No [ESP-Mosaico](mosaico.md), roda dentro do firmware da Espressif, e a IA da placa programa em Forth sozinha.
- O primeiro aplicativo real, o [ILLUMINARE](illuminare.md), controla as luzes da casa pelo Home Assistant.
- O jogo [NOVA](exemplos.md#nova-um-jogo-inteiro-dentro-do-esp32) mostra um programa grande rodando numa placa pequena.

E o robô, que começou tudo, continua no horizonte: agora em Forth.
