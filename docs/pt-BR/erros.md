# Códigos de erro

[English](../en/errors.md) · Português

Quando algo dá errado, a placa mostra a mensagem na língua escolhida na instalação, com o código entre parênteses. Exemplo:

```forth
1 0 /
/ ? divisao por zero (-10)
```

O código é o mesmo em todas as placas e línguas. Até -56, seguem o padrão Forth; de -256 em diante, são do AIA-FORTH. No [AIA-BYTE](aia-byte.md), a resposta de erro traz o mesmo código.

## Pilha e memória

| Código | Significado |
|---|---|
| -1 | abortado |
| -3 | pilha cheia |
| -4 | pilha vazia |
| -5 | pilha de retorno cheia |
| -6 | pilha de retorno vazia |
| -8 | dicionário cheio |
| -9 | endereço inválido |
| -10 | divisão por zero |
| -11 | resultado grande demais |
| -291 | `R>` ou `R@` sem `>R` antes |
| -292 | valor deixado na pilha de retorno (tire com `R>` antes do `;` ou do `EXIT`) |
| -293 | pilha de retorno desalinhada (caminhos do `IF`/`ELSE`, `DO`/`LOOP`, `LEAVE` ou `UNLOOP`) |

## Palavras e definições

| Código | Significado |
|---|---|
| -13 | palavra desconhecida |
| -14 | só funciona dentro de uma definição |
| -15 | palavra do núcleo ou da base: não pode ser apagada |
| -16 | falta o nome |
| -18 | linha longa demais |
| -19 | nome longo demais |
| -22 | estrutura incompleta |
| -29 | definição dentro de definição |
| -31 | a palavra não foi criada com `CREATE` |
| -56 | `QUIT` |
| -265 | `DEFER` sem ação (falta o `IS`) |
| -290 | `DELETE`: palavra de módulo (edite o módulo ou tire-o com `UNINSTALL`) |
| -294 | palavra interna (como `(LIT)`): não se executa sozinha |

## Arquivos e blocos

| Código | Significado |
|---|---|
| -35 | número de bloco inválido |
| -37 | erro de arquivo |
| -38 | arquivo não encontrado |
| -256 | `INCLUDE` dentro de `INCLUDE` demais |
| -262 | `LOAD` dentro de `LOAD` demais |
| -263 | bloco 0 recusado: o antigo continua |
| -264 | bloco 0 em branco: o antigo continua |
| -269 | gravação na flash falhou: o antigo continua |
| -306 | arquivo grande demais |

## Módulos, overlay e código de máquina

| Código | Significado |
|---|---|
| -258 | `MODULE` dentro de `MODULE` |
| -259 | erro no arquivo (já mostrado) |
| -260 | `END-MODULE` sem `MODULE` |
| -261 | módulos demais |
| -266 | `INSTALL`: o módulo não está na RAM (carregue e teste antes) |
| -267 | `UNINSTALL`: núcleo e base não saem |
| -268 | módulo desconhecido |
| -280 | overlays demais (no máximo 4, um dentro do outro) |
| -281 | `END-OVERLAY` sem `OVERLAY` |
| -282 | `END-OVERLAY` de dentro do próprio overlay |
| -283 | `OVERLAY`: o módulo já está na RAM |
| -284 | módulo carregado antes do overlay: troque depois do `END-OVERLAY` |
| -285 | `COMPILE-NATIVE`: só na placa (o PC não gera código de máquina) |
| -286 | espaço do código de máquina cheio |
| -287 | partição do código de máquina não encontrada (grave o firmware de novo) |
| -288 | `COMPILE-NATIVE`: módulo em overlay (o código de máquina vai para o boot) |
| -308 | o módulo não tem a palavra `MAIN` |
| -309 | o `CHAIN` foi pego (`CATCH`) antes de chegar ao `RUN` |

## Catálogo de módulos pela rede

| Código | Significado |
|---|---|
| -303 | servidor do catálogo não definido (use `CATALOG-SERVER`) |
| -304 | não alcancei o servidor do catálogo |
| -305 | não existe no servidor do catálogo |
| -307 | o arquivo baixado não define este módulo |

## Hardware e rede

| Código | Significado |
|---|---|
| -295 | parâmetro ou pino inválido para este recurso |
| -296 | recurso ocupado, desligado ou ainda não configurado |
| -297 | falha no driver de hardware ou de rede |
| -298 | buffer insuficiente ou mensagem grande demais |
| -299 | RAM livre insuficiente para ligar o recurso |
| -300 | recurso desmarcado nesta placa: veja `BOOT-CONFIG` |
| -301 | Bluetooth e Wi-Fi não cabem juntos na RAM (ESP32-C3) |
| -302 | MQTT precisa do Wi-Fi marcado: `1 BOOT-WIFI` |
| -310 | esta placa não tem este recurso (sensor, microfone...); o programa roda, só esta palavra não |
| -311 | este módulo precisa de um recurso que esta placa não tem (veja `RESOURCES`); nada do módulo ficou carregado |
| -312 | o vizinho não respondeu a tempo (`PEER-TIMEOUT`, 3 tentativas) |
| -313 | vizinho desconhecido: nenhuma placa com esse nome (veja `PEERS`) |
| -314 | `END-OVERLAY` recusado: o `IDLE-HOOK` aponta para dentro do overlay (chame `PEERS-OFF` antes) |

## AIA-BYTE

| Código | Significado |
|---|---|
| -270 | pacote compacto durante uma definição |
| -271 | a tabela de códigos mudou: chame `CODES` |
| -272 | a palavra não vai em pacote (lê texto ou só compila) |
| -273 | código compacto desconhecido |
| -274 | o pacote não confere com as assinaturas |
| -275 | o valor não cabe no tipo da assinatura |
| -276 | assinatura inválida |
| -278 | resposta grande demais |
| -289 | sem memória para os vetores do pacote |
