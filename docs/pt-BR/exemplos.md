# Exemplos reais

[English](../en/examples.md) · Português

## NOVA: um jogo inteiro dentro do ESP32

Um jogo de nave em cinco partes: abertura, cinturão de asteroides, pouso, nave-mãe e fim com recorde.

- Roda inteiro dentro do ESP32. A imagem aparece numa janela do editor no computador (a "tela virtual"), sem display ligado na placa, e as setas do teclado controlam a nave.
- As cinco partes se revezam na memória com `CHAIN`: só uma fica carregada por vez. É assim que um programa grande cabe numa placa pequena.
- 278 das 280 palavras do jogo rodam em código de máquina gerado na própria placa, a 16 a 20 quadros por segundo.

## ILLUMINARE: um painel de 2011 comandado pelo Home Assistant

O painel de controle das luzes da sala é de 2011: não tem rede e só obedece a controle remoto infravermelho.

- Uma placa ESP32-C3 com AIA-FORTH fica na frente dele, fazendo o papel do controle remoto.
- O Home Assistant manda a ordem pelo Wi-Fi (MQTT), por exemplo "liga" ou "cena 3", e a placa envia o sinal infravermelho ao painel.
- O programa é todo em Forth, e a placa funciona sozinha, sem computador.

