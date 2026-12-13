# Códigos de erro

[English](../en/errors.md) · Português

Quando algo dá errado, a placa mostra a mensagem na língua escolhida na instalação, com o código entre parênteses. Exemplo:

```forth
1 0 /
/ ? divisao por zero (-10)
```

O código é o mesmo em todas as placas e línguas. Até -56, seguem o padrão Forth; de -256 em diante, são do AIA-FORTH. No [AIA-BYTE](aia-byte.md), a resposta de erro traz o mesmo código.

Depois de um erro, a pilha é esvaziada e a definição que estava sendo feita é descartada. A placa continua funcionando: corrija a linha e mande de novo. No programa, `CATCH` pega o erro pelo código, para o programa decidir o que fazer.

## Pilha e memória

| Código | Significado | O que fazer |
|---|---|---|
| -1 | abortado | nada: foi pedido (`ABORT`) |
| -3 | pilha cheia | um laço deixa valores na pilha a cada volta: confira com `.S` e tire o que sobra (`DROP`) |
| -4 | pilha vazia | faltam valores antes da palavra: confira na ajuda quantos ela pede e em que ordem |
| -5 | pilha de retorno cheia | recursão sem fim: confira a condição de parada |
| -6 | pilha de retorno vazia | `R>` ou `EXIT` fora do lugar: confira os pares `>R`/`R>` |
| -8 | dicionário cheio | `FORGET` ou `UNINSTALL` do que não usa, ou divida o programa com `OVERLAY`; `UNUSED .` mostra o que sobra |
| -9 | endereço inválido | o endereço está fora da memória do Forth: confira o cálculo e se a variável certa foi usada |
| -10 | divisão por zero | confira o divisor antes de dividir (`?DUP IF ... THEN`) |
| -11 | resultado grande demais | use números menores ou divida a conta em partes |
| -291 | `R>` ou `R@` sem `>R` antes | ponha o `>R` correspondente, na mesma definição |
| -292 | valor deixado na pilha de retorno | tire com `R>` antes do `;` ou do `EXIT` |
| -293 | pilha de retorno desalinhada | confira os caminhos do `IF`/`ELSE`, `DO`/`LOOP`, `LEAVE` ou `UNLOOP`: todos têm de deixar a pilha de retorno igual |

## Palavras e definições

| Código | Significado | O que fazer |
|---|---|---|
| -13 | palavra desconhecida | confira a grafia (`WORDS` lista as palavras); se é de um módulo, carregue o módulo antes |
| -14 | só funciona dentro de uma definição | use entre `:` e `;` |
| -15 | palavra do núcleo ou da base: não pode ser apagada | nada a fazer: ela faz parte do AIA-FORTH |
| -16 | falta o nome | escreva o nome logo depois da palavra (`: NOME`, `VARIABLE NOME`) |
| -18 | linha longa demais | quebre em linhas menores |
| -19 | nome longo demais | use um nome mais curto |
| -22 | estrutura incompleta | falta o fim de um `IF`, `DO`, `BEGIN` ou `:` (`THEN`, `LOOP`, `UNTIL`/`REPEAT`, `;`) |
| -29 | definição dentro de definição | feche a anterior com `;` antes do próximo `:` |
| -31 | a palavra não foi criada com `CREATE` | `DOES>` e `>BODY` só valem para palavras feitas com `CREATE` |
| -56 | `QUIT` | nada: foi pedido |
| -265 | `DEFER` sem ação | diga a ação com `IS` antes de usar |
| -290 | `DELETE`: palavra de módulo | edite o módulo ou tire-o com `UNINSTALL` |
| -294 | palavra interna (como `(LIT)`) | não se executa sozinha: use a palavra normal |

## Arquivos e blocos

| Código | Significado | O que fazer |
|---|---|---|
| -35 | número de bloco inválido | confira o número do bloco |
| -37 | erro de arquivo | tente de novo; se repetir, apague arquivos que não usa (`DELETE-FILE`), porque a área de arquivos pode estar cheia |
| -38 | arquivo não encontrado | confira o nome e a pasta (os nomes são relativos à pasta atual) |
| -256 | `INCLUDE` dentro de `INCLUDE` demais | um arquivo inclui outro em círculo ou fundo demais: simplifique |
| -262 | `LOAD` dentro de `LOAD` demais | um bloco carrega outro em círculo ou fundo demais: simplifique |
| -263 | bloco 0 recusado: o antigo continua | o bloco novo tem erro: corrija e grave de novo |
| -264 | bloco 0 em branco: o antigo continua | grave um bloco com conteúdo |
| -269 | gravação na flash falhou: o antigo continua | tente de novo; se repetir, apague arquivos que não usa |
| -306 | arquivo grande demais | divida em arquivos menores |

## Módulos, overlay e código de máquina

| Código | Significado | O que fazer |
|---|---|---|
| -258 | `MODULE` dentro de `MODULE` | feche o anterior com `END-MODULE` |
| -259 | erro no arquivo (já mostrado) | corrija o erro mostrado antes e carregue de novo |
| -260 | `END-MODULE` sem `MODULE` | ponha o `MODULE` no começo |
| -261 | módulos demais | tire com `UNINSTALL` os que não usa |
| -266 | `INSTALL`: o módulo não está na RAM | carregue e teste o módulo antes de instalar |
| -267 | `UNINSTALL`: núcleo e base não saem | nada a fazer |
| -268 | módulo desconhecido | confira o nome; `MODULES` lista os módulos |
| -280 | overlays demais | no máximo 4, um dentro do outro: feche algum com `END-OVERLAY` |
| -281 | `END-OVERLAY` sem `OVERLAY` | só depois de um `OVERLAY` |
| -282 | `END-OVERLAY` de dentro do próprio overlay | chame o `END-OVERLAY` de fora do módulo |
| -283 | `OVERLAY`: o módulo já está na RAM | use direto, ou tire antes |
| -284 | módulo carregado antes do overlay | troque de overlay depois do `END-OVERLAY` |
| -285 | `COMPILE-NATIVE`: só na placa | rode na placa (o PC não gera código de máquina) |
| -286 | espaço do código de máquina cheio | `COMPILE-NATIVE` só no que precisa de velocidade |
| -287 | partição do código de máquina não encontrada | grave o firmware de novo (`instalar.bat`) |
| -288 | `COMPILE-NATIVE`: módulo em overlay | instale o módulo para o boot, sem overlay |
| -308 | o módulo não tem a palavra `MAIN` | crie a `MAIN` no módulo |
| -309 | o `CHAIN` foi pego (`CATCH`) antes de chegar ao `RUN` | não ponha `CATCH` em volta do `CHAIN` |

## Catálogo de módulos pela rede

| Código | Significado | O que fazer |
|---|---|---|
| -303 | servidor do catálogo não definido | use `CATALOG-SERVER` |
| -304 | não alcancei o servidor do catálogo | confira o Wi-Fi (`.WIFI`) e o endereço do servidor |
| -305 | não existe no servidor do catálogo | confira o nome em `CATALOG` |
| -307 | o arquivo baixado não define este módulo | o arquivo no servidor está errado: avise quem mantém o catálogo |

## Hardware e rede

| Código | Significado | O que fazer |
|---|---|---|
| -295 | parâmetro ou pino inválido para este recurso | confira o número do pino (`n GPIO-VALID? .`) e os valores pedidos |
| -296 | recurso ocupado, desligado ou ainda não configurado | configure antes (por exemplo `WIFI-JOIN`, `MQTT-CONFIG`; o `WIFI-SETUP` pede a senha da placa: `NET-PASSWORD` ou `wifi.bat`) ou libere o pino que já está em uso |
| -297 | falha no driver de hardware ou de rede | confira a ligação, os dados dados (certificado, endereço) e tente de novo |
| -298 | buffer insuficiente ou mensagem grande demais | use um espaço maior ou uma mensagem menor |
| -299 | RAM livre insuficiente para ligar o recurso | desligue o que não usa (Bluetooth, outro rádio) e tente de novo |
| -300 | recurso desmarcado nesta placa | marque com `BOOT-CONFIG` (veja `BOOT-WIFI`, `BOOT-BLE`, `BOOT-MQTT`) |
| -301 | Bluetooth e Wi-Fi não cabem juntos na RAM (ESP32 e ESP32-C3) | escolha um: `0 BOOT-BLE` para usar o Wi-Fi, ou `0 BOOT-WIFI` para usar o Bluetooth |
| -302 | MQTT precisa do Wi-Fi marcado | `1 BOOT-WIFI` |
| -310 | esta placa não tem este recurso (sensor, microfone...) | o programa roda, só esta palavra não; no programa, teste antes com `HAS?` |
| -311 | este módulo precisa de um recurso que esta placa não tem | use outra placa; `RESOURCES` mostra os recursos desta; nada do módulo ficou carregado |
| -312 | o vizinho não respondeu a tempo | confira se a outra placa está ligada e perto; `PEER-TIMEOUT` aumenta a espera |
| -313 | vizinho desconhecido | confira o nome; `PEERS` lista as placas achadas |
| -314 | `END-OVERLAY` recusado: o `IDLE-HOOK` aponta para dentro do overlay | chame `PEERS-OFF` antes |

## AIA-BYTE

| Código | Significado | O que fazer |
|---|---|---|
| -270 | pacote compacto durante uma definição | mande o pacote fora de `:` … `;` |
| -271 | a tabela de códigos mudou | chame `CODES` e use a tabela nova |
| -272 | a palavra não vai em pacote (lê texto ou só compila) | mande essa palavra como texto |
| -273 | código compacto desconhecido | chame `CODES`: a tabela do programa está velha |
| -274 | o pacote não confere com as assinaturas | confira os tipos e a quantidade de valores |
| -275 | o valor não cabe no tipo da assinatura | use um tipo maior ou um valor menor |
| -276 | assinatura inválida | confira a assinatura |
| -278 | resposta grande demais | peça menos de uma vez |
| -289 | sem memória para os vetores do pacote | mande pacotes menores |
