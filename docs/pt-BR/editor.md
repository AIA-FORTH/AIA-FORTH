# O editor do AIA-FORTH

[English](../en/editor.md) · Português

Um programa só para escrever, testar, corrigir e guardar. Você testa no PC, sem placa. Depois manda para a placa, testa de novo e grava. **O firmware não é recompilado nem regravado em nenhum passo.**

| Passo | O que você faz | Onde o programa fica |
|---|---|---|
| 1. Testar no PC | escolhe **PC (aia-forth.exe)** e clica em **Salvar** | na memória do AIA-FORTH do PC, sem placa |
| 2. Testar na placa | escolhe a **placa** e clica em **Salvar** | na memória (RAM) da placa; o editor lê de volta e confere |
| 3. Guardar | clica em **INSTALL** | o texto vai para a flash; o módulo volta quando a placa liga |
| 4. Acelerar | clica em **COMPILE-NATIVE** | o texto e o código de máquina, feito pela própria placa, vão para a flash |

![Janela do editor: o programa à esquerda, a pilha e os módulos à direita, o terminal embaixo](../../assets/editor/editor-test-pt.png)

> As imagens desta página são do editor de verdade, ligado ao AIA-FORTH do PC. Com uma placa, a janela é a mesma; na barra de baixo aparece **Placa na COM** e o número da porta.

## Os dois editores

O pacote instala dois atalhos. O do navegador abre também pela [página de instalação](https://aia-forth.github.io/AIA-FORTH/), no botão **Abrir o editor**. As telas e os comandos são quase iguais.

| | AIA-FORTH (editor) | AIA-FORTH (navegador) |
|---|---|---|
| O que é | uma janela do Windows | uma página que abre no Chrome ou no Edge |
| Testar no PC, sem placa | sim | não: precisa de uma placa |
| Placa pelo cabo USB | sim | sim |
| Placa pelo Wi-Fi | sim, na ESP32, no ESP32-C3 e na Nano RP2040 Connect com o módulo NINA 1.6.0 ou mais novo | não |
| ESP-Mosaico | sim | ainda não: use o editor de janela |
| Testado em placa de verdade | ESP32, ESP32-C3, Nano RP2040 e ESP-Mosaico, pelo cabo, em 01/01/2027, já com os ajustes da versão 1.1 | ESP32, ESP32-C3 e Nano RP2040, pelo cabo, em 01/01/2027, com um programa de teste no lugar da janela em que se escolhe a porta |

**Na dúvida, use o editor de janela.** Os passos abaixo são dele.

## 1. Escrever e testar no PC, sem placa

1. Abra o atalho **AIA-FORTH (editor)**. Ele já abre ligado no PC: a barra de baixo mostra `PC (aia-forth.exe)`.
2. Clique em **Novo módulo** e dê o nome `TEMP`. Escreva, entre `MODULE` e `END-MODULE`:

   ```forth
   MODULE TEMP

   : C>F  ( c -- f )  9 * 5 / 32 + ;

   END-MODULE
   ```

3. Clique em **Salvar** (Ctrl+S). O editor guarda o arquivo no computador, manda o módulo e confere: `Lido de volta e conferido: igual`.
4. No terminal, embaixo, digite `25 C>F .` e tecle Enter. A resposta é `77  ok`.

A **pilha** aparece à direita e muda a cada comando. Para ver como uma palavra foi feita, ponha o cursor nela e aperte **F1**.

O que fica fora do `MODULE ... END-MODULE` é rascunho: não vai no Salvar. Para rodar só uma linha, ponha o cursor nela e aperte **Ctrl+Enter**.

O AIA-FORTH do PC não tem pinos, Wi-Fi nem sensores. Palavras desses recursos dão **-310** nele: teste essas na placa.

## 2. Se der erro

A linha com erro fica vermelha, e o terminal diz o motivo. **A versão anterior continua valendo**: na imagem, `C>F` ainda responde `77` depois do erro.

![Linha 4 marcada em vermelho e a mensagem de palavra desconhecida no terminal](../../assets/editor/editor-error-pt.png)

Corrija e clique em **Salvar** de novo. Se um programa não parar, clique em **Parar**.

## 3. Mandar para a placa

1. Ligue a placa na USB.
2. Clique na **barra de baixo** e escolha a **Placa na COM...**.
3. Clique em **Salvar**, com o mesmo arquivo aberto.

O módulo vai para a **memória (RAM)** da placa. O editor pede o texto de volta e compara. Nada é gravado na flash: se a placa desligar agora, o módulo some dela, mas o arquivo continua no computador.

Teste como antes: `25 C>F .` agora é calculado pela placa.

## 4. Trabalhar direto na placa

O programa também pode vir da placa, sem arquivo no computador:

1. Dê dois cliques no módulo, na lista **MÓDULOS**, à direita. Ou use **Arquivo > Abrir módulo da placa...** e escolha na lista, que mostra também os módulos guardados e fora da memória.
2. Mude o que quiser e clique em **Salvar**: o módulo volta para a memória da placa, conferido.
3. Gostou? Clique em **INSTALL**.

No terminal, cada linha que você digita roda na placa na hora. Para ter uma cópia no computador, use **Arquivo > Salvar como...**.

Com duas placas, clique em **+ Terminal**: cada placa fica numa aba.

## 5. Guardar na flash

| Botão | O que grava | Quando usar |
|---|---|---|
| **INSTALL** | o texto do módulo | quando o módulo está pronto: ele volta sozinho ao ligar a placa |
| **COMPILE-NATIVE** | o texto e o código de máquina | quando precisa de velocidade |

![Módulo TEMP instalado](../../assets/editor/editor-install-pt.png)

- O editor não instala um texto que você mudou e não salvou. Primeiro **Salvar**, depois **INSTALL**.
- O **INSTALL** guarda só o texto e descarta o código de máquina de antes. Se o módulo tem código de máquina guardado, o editor avisa e pergunta. Para tê-lo de volta, use **COMPILE-NATIVE** de novo.
- **COMPILE-NATIVE só funciona na placa.** No PC ele dá **-285**, porque o código de máquina é feito pela própria placa.
- No PC, o `INSTALL` também funciona, mas guarda só no computador.
- Para tirar um módulo da partida: `UNINSTALL TEMP`.

Pinos e ajustes ficam no **bloco 0**, e não no módulo: **Arquivo > Abrir bloco da placa...**. O editor mostra a lista dos blocos que têm texto. Os blocos são as configurações da placa, e o principal é o 0. Veja [Módulos](modulos.md#pinos-e-calibração-no-bloco-0).

**Cuidado ao mudar o bloco 0.** Ele roda sozinho sempre que a placa liga. Ele não apaga o AIA-FORTH, mas um comando errado nele pode fazer a placa ligar com defeito, ou travar, todas as vezes. Por isso:

- Antes de gravar, o editor avisa do risco e oferece guardar no computador uma cópia do bloco 0 que está na placa. Aceite. **Cancelar** não grava nada.
- A placa roda o texto novo uma vez antes de gravar. Se der erro, ela recusa, e o antigo continua. Esse teste não pega tudo: uma palavra que está só na memória passa no teste e falta quando a placa liga.
- Cada gravação feita pelo editor fica anotada na placa, com a data, no arquivo `block0.log`. Para ler: **Arquivo > Abrir um arquivo da flash da placa...**. A lista guarda as 10 últimas gravações. O que é gravado por comandos no terminal não entra nela.
- Para voltar atrás, abra a cópia, copie o texto, abra o bloco 0, cole e salve.
- Se a ESP32 ou o ESP32-C3 travar ao ligar, aperte o botão BOOT logo depois de reiniciar, em até 1 segundo. A placa liga sem os módulos e sem o bloco 0, e você pode corrigir.

## Os painéis da direita

| Painel | O que mostra | Como usar |
|---|---|---|
| **PILHA** | os números que estão na pilha; o topo é a linha 1 | muda sozinha a cada comando |
| **MÓDULOS** | os módulos carregados na memória | dois cliques abrem o módulo; **⟳** pergunta de novo à placa quais estão carregados |
| **VARIÁVEIS** | o nome e o valor das variáveis que você escolheu | escreva o nome e clique em **Vigiar**, ou tecle Enter; para tirar, clique no nome, na lista, e em **Tirar** |
| **SEE** | como uma palavra foi feita | escreva o nome e clique em **SEE**, ou tecle Enter; clicar na definição leva o nome de volta ao campo |

- O **?** ao lado de cada título explica o painel.
- Se o nome for de um módulo, **Vigiar** e **SEE** avisam. **Vigiar** também avisa quando a palavra existe, mas não é uma variável.
- Arraste as divisórias para mudar os tamanhos. O editor lembra como você deixou. Para desfazer: **Exibir > Voltar ao tamanho original**.

## Abrir um arquivo do computador

**Arquivo > Abrir arquivo do PC...** começa mostrando só os arquivos `.fs`; para ver outros, troque o tipo na própria janela. Um arquivo que não é texto, como uma imagem, é recusado com um aviso, e nada vai para a placa.

## O editor no navegador

1. Abra o atalho **AIA-FORTH (navegador)**, no Chrome ou no Edge.
2. Clique na barra de baixo e em **Acrescentar uma placa (cabo USB)...**. Escolha a porta da placa e clique em **Conectar**.
3. Escreva e use **Salvar**, **Rodar** e **INSTALL** como no outro editor.

![O editor no navegador, com o menu para escolher a placa](../../assets/editor/editor-browser-pt.png)

- Uma porta, um programa: feche a placa no outro editor antes.
- Abrir a porta pelo navegador reinicia a ESP32 uma vez, no começo. Trocar de aba não reinicia.
- É por ele que se liga a placa no Wi-Fi com a lista de redes na tela: **Placa > Ligar a placa no Wi-Fi...**.

## Atalhos

| Tecla | O que faz |
|---|---|
| Ctrl+Enter | roda a linha, a definição do cursor ou o trecho marcado |
| Ctrl+S | salva e manda o módulo |
| F1 | mostra como a palavra do cursor foi feita (`SEE`) |

## E sem cabo?

O editor de janela também fala com a placa pelo Wi-Fi. O do navegador usa só o cabo USB.

| Placa | Editor pelo Wi-Fi |
|---|---|
| ESP32 e ESP32-C3 | sim, testado nas duas |
| Nano RP2040 Connect | com o programa do módulo de Wi-Fi (NINA) 1.6.0 ou mais novo: digite `RESOURCES` e veja se `NET` aparece. Testado só em simulação |
| ESP-Mosaico | não |

Antes, a placa precisa estar na sua rede e ter a senha da placa criada (`wifi.bat`, pelo cabo).

1. Com o cabo, digite `.WIFI` no terminal do editor. O endereço da placa aparece entre parênteses, por exemplo `192.168.0.50`.
2. Clique no nome da placa, na barra de baixo, e escolha **Placa pelo Wi-Fi...**.
3. Digite o endereço e a **senha da placa** (não é a do roteador) e clique em **Conectar**.

A conversa pelo Wi-Fi não é cifrada: use só na sua própria rede. Mais detalhes em [Usar a placa pelo endereço IP](wifi.md#usar-a-placa-pelo-endereço-ip).
