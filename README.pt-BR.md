# AIA-FORTH

**Faz a placa entender você e a sua IA em tempo real.**

Um sistema Forth para a família ESP32. Você (ou a sua IA) escreve, testa, corrige e compila o programa **na própria placa**, sem recompilar nem regravar o firmware.

[English](README.md) · Português

<!-- GIF real: editor + placa, uma palavra testada, corrigida e guardada; troca de um jogo NOVA para o próximo. [A PREENCHER] -->

---

## O que é

O nome vem de *Artificial Intelligence Assisted Forth*: Forth assistido por inteligência artificial. O AIA-FORTH é um sistema Forth que roda dentro da placa (família ESP32), com editor no computador, feito para ser usado por uma pessoa e pela IA dela ao mesmo tempo.

## Por que existe

Quem programa ESP32 conhece o ciclo: mudou uma linha, compila, grava, espera, repete. E agora as IAs escrevem código, mas não conhecem a placa: chutam pinos e sensores, e quem testa é você.

O AIA-FORTH muda isso. A placa guarda um vocabulário de **palavras** (ações com nome). Você ou a sua IA consulta esse vocabulário, cria palavras novas na hora, testa e corrige só aquela palavra, em segundos. Quando o código está bom, um comando o transforma em código de máquina, ali mesmo.

**Você não precisa conhecer Forth. A sua IA conhece.**

## O que você consegue fazer

- **Corrigir em segundos:** mande só a palavra corrigida. O resto continua como estava. Sem recompilar, sem regravar.
- **Código de máquina feito na placa:** `COMPILE-NATIVE` transforma o seu código Forth em código nativo. A mesma soma que levava 2 segundos passa a levar 8 milésimos.
- **Programa grande em placa pequena:** módulos entram na memória, rodam e saem, devolvendo cada byte. O jogo [NOVA](#nova-um-jogo-inteiro-dentro-do-esp32) tem cinco partes; só uma fica na memória por vez.
- **A IA conversa com a placa:** em texto, com palavras Forth comuns, ou em pacotes compactos e conferidos pelo [AIA-BYTE](docs/pt-BR/aia-byte.md), um protocolo de formato aberto. Também por MCP, pelo Wi-Fi.
- **Sem cabo:** pelo Wi-Fi, `RUN` seguido do nome de um programa guardado na placa carrega o programa e o inicia. Com `RUN NOVA`, o jogo começa e a tela aparece no computador.
- **Rede sem cabo desde o primeiro minuto:** no ESP32-C3, a placa nova recebe o nome e a senha do Wi-Fi pelo Bluetooth.
- **Casa conectada:** Wi-Fi, Bluetooth, MQTT e Home Assistant. Veja o [ILLUMINARE](#illuminare-um-painel-de-2011-comandado-pelo-home-assistant).

## Forth em quatro linhas

Forth trabalha com uma **pilha** e com **palavras**. Os valores vêm antes, a ação depois:

```forth
2 3 + .                 \ mostra 5
: SQUARE  DUP * ;       \ cria a palavra SQUARE (quadrado)
7 SQUARE .              \ mostra 49
```

Uma palavra criada vira parte da linguagem e pode ser usada para montar palavras maiores. [Introdução ao Forth](docs/pt-BR/introducao-forth.md) <!-- [A PREENCHER] -->

## Exemplos reais

### NOVA: um jogo inteiro dentro do ESP32

Um jogo de nave em cinco partes: abertura, cinturão de asteroides, pouso, nave-mãe e fim com recorde.

- Roda inteiro dentro do ESP32. A imagem aparece numa janela do editor no computador (a "tela virtual"), sem display ligado na placa, e as setas do teclado controlam a nave.
- As cinco partes se revezam na memória com `CHAIN`: só uma fica carregada por vez. É assim que um programa grande cabe numa placa pequena.
- 278 das 280 palavras do jogo rodam em código de máquina gerado na própria placa, a 16 a 20 quadros por segundo.

### ILLUMINARE: um painel de 2011 comandado pelo Home Assistant

O painel de controle das luzes da sala é de 2011: não tem rede e só obedece a controle remoto infravermelho.

- Uma placa ESP32-C3 com AIA-FORTH fica na frente dele, fazendo o papel do controle remoto.
- O Home Assistant manda a ordem pelo Wi-Fi (MQTT), por exemplo "liga" ou "cena 3", e a placa envia o sinal infravermelho ao painel.
- O programa é todo em Forth, e a placa funciona sozinha, sem computador.

## Desempenho

Medido numa placa ESP32 de verdade (ESP32-D0WD-V3, 240 MHz), cada rotina 5 vezes, valendo a mediana.

Mais rápido que o MicroPython em todos os testes, inclusive no modo viper, sem precisar declarar tipos. No laço simples, melhor performance que o C++; na soma, mesmo resultado que ele. O C++ ainda ganha em Fibonacci, primos e tabela.

| Rotina (ms) | C++ | AIA-FORTH nativo | MicroPython viper |
|---|---:|---:|---:|
| Laço vazio, 1 milhão | 21 | **8** | 88 |
| Soma de 1 milhão | 8 | **8** | 107 |
| Fibonacci de 22 (recursivo) | 4 | **35** | 310 |
| Primos até 20.000 | 866 | **4.005** | 8.611 |
| Tabela de 64 quadrados × 5.000 | 6 | **9** | 79 |

Tabela completa, condições e programas para repetir o teste: [docs/pt-BR/desempenho.md](docs/pt-BR/desempenho.md) <!-- [A PREENCHER] -->

## Placas

| | ESP32 | ESP32-C3 SuperMini | ESP-Mosaico (ESP32-S31) | ESP32-S3 |
|---|:---:|:---:|:---:|:---:|
| **Situação** | suportada | suportada | em preparação | prevista |
| Arquitetura | Xtensa | RISC-V | RISC-V | Xtensa |
| Forth completo: base, módulos, blocos, `INSTALL`, `RELOAD`, `UNINSTALL` | ✔ | ✔ | | |
| `COMPILE-NATIVE`: código de máquina gerado na própria placa | ✔ | ✔ | | |
| Overlay, `RUN` e `CHAIN` | ✔ | ✔ | | |
| Catálogo de módulos pela rede | ✔ | ✔ | | |
| Wi-Fi, console pela rede e MQTT | ✔ | ✔ | | |
| Infravermelho, GPIO, ADC e PWM | ✔ | ✔ | | |
| Bluetooth (BLE) | | ✔ | | |
| Aplicação real | jogos com tela virtual (NOVA) | ILLUMINARE (Home Assistant → MQTT → placa → infravermelho) | | |

Detalhes de cada placa, pinos e configuração: [Placas](docs/pt-BR/placas.md).

## Comece

Você precisa de: Windows 10 ou 11 (64 bits), Python 3.13 e uma placa ESP32 ou ESP32-C3 com cabo USB de dados.

1. Instale os pacotes do Python: `python -m pip install esptool pyserial`
2. Baixe e descompacte o pacote do AIA-FORTH. [A PREENCHER: link da página de Releases]
3. Ligue a placa na USB e rode `instalar.bat` (em português: `instalar.bat --idioma pt`). O instalador reconhece a placa, guarda uma cópia da flash dela, pergunta antes de apagar e grava o AIA-FORTH.
4. Rode `abrir_editor.bat` e escolha a placa na barra de baixo.
5. Digite `2 3 + .` e veja `5  ok`.

Sem placa? O pacote traz o AIA-FORTH para o PC (`aia-forth.exe`).

Passo a passo completo, Wi-Fi e solução de problemas: [Comece aqui](docs/pt-BR/comece.md).

Linux e Mac: previstos.

## Licença e distribuição

O AIA-FORTH é distribuído em componentes:

| Componente | Forma de distribuição | Licença |
|---|---|---|
| Firmware (núcleo do sistema) | binário pré-compilado para cada placa | gratuito para uso pessoal; uso comercial mediante licença |
| Base em Forth, módulos, exemplos e programas de medição | código-fonte neste repositório | MIT |
| Documentação | neste repositório | [A PREENCHER] |
| Especificação do protocolo AIA-BYTE | neste repositório | aberta: qualquer cliente, IA ou ferramenta pode implementá-la |

O que você escreve em Forth (palavras, módulos e aplicações) é seu e não precisa ser publicado.

Licenciamento comercial: aiaforth.dev@gmail.com

## Em boa companhia

O Forth existe há mais de 50 anos porque muita gente não deixou a ideia morrer. Agradeço a esses projetos, em especial ao **ESP32forth**, ao **Mecrisp** e ao **zeptoforth**, que me serviram de inspiração.

Segue o padrão Forth 2012, com as diferenças documentadas em [compatibilidade](docs/pt-BR/compatibilidade.md). <!-- [A PREENCHER] -->

## Autor

Criado por Fernando, de Curitiba, Brasil, que conheceu o Forth num Atari nos anos 1980 e voltou a ele décadas depois para construir um robô. Desenvolvido com a ajuda do Claude e do ChatGPT. [A história completa](docs/pt-BR/sobre.md) <!-- [A PREENCHER] -->

Contato: aiaforth.dev@gmail.com
