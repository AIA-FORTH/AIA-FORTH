# Ligar a placa no Wi-Fi

[← Todas as placas](placas.md) · [English](../en/wifi.md) · Português

| Placa | Pelo cabo, com o `wifi.bat` | Pelo celular |
|---|---|---|
| [ESP32](placas/esp32.md) | sim | sim |
| [ESP32-C3](placas/esp32-c3.md) | sim | sim |
| [Nano RP2040 Connect](placas/nano-rp2040.md) | sim | não: ela não abre rede própria |
| [ESP-Mosaico](placas/esp-mosaico.md) | não | não |

- No **ESP-Mosaico**, o Wi-Fi é na tela dele: *Settings > Network*.
- Em qualquer uma das outras três, também dá para usar uma linha em Forth, [mais abaixo](#em-forth).

A placa só enxerga redes de **2,4 GHz**. Depois de ligada, ela conecta sozinha a cada partida e quando a rede volta.

## São duas senhas diferentes

| Senha | O que é |
|---|---|
| **do Wi-Fi da casa** | a do seu roteador |
| **da placa** | você inventa, com 8 a 32 letras, sem espaço; protege a rede própria da placa, o console e o editor pela rede |

As senhas vão direto para a placa e ficam só nela. Não ficam em nenhum arquivo do computador.

## Pelo cabo, com o `wifi.bat`

1. Ligue a placa na USB e rode o `wifi.bat`. No fim da instalação, o instalador também oferece isso.
2. Escolha a sua rede pelo número.
3. Digite a senha do Wi-Fi da casa. A placa responde que conectou ou diz o motivo da falha.
4. Crie a senha da placa.

## Pelo celular, sem cabo e sem aplicativo

Precisa da senha da placa, criada uma vez pelo `wifi.bat`. Sem ela, a rede própria não abre.

1. A placa abre a rede **AIA-FORTH-XXXXXX** quando não tem rede gravada ou quando a rede some por 3 minutos. Para abrir na hora, segure o botão **BOOT** por 5 segundos com a placa ligada, ou digite `WIFI-SETUP`.
2. No celular, entre nessa rede com a senha da placa.
3. A página da placa abre sozinha. Se não abrir, digite **4.3.2.1** no navegador do celular.
4. Escolha a sua rede, digite a senha dela e toque em **Ligar**.

A placa testa antes de trocar: se não conectar, continua com a rede de antes. Ela não reinicia, e o programa continua rodando. Depois que conecta, a rede própria fecha sozinha em 30 segundos. Ela também fecha se um programa ligar o rádio entre placas (`PEERS`).

## Pelo editor no navegador

No menu **Placa > Ligar a placa no Wi-Fi...**, escolha a rede na lista e digite a senha no campo escondido.

## Em Forth

```forth
S" minha-rede" S" minha-senha" WIFI-JOIN
S" usuario@broker.local" S" senha" MQTT-JOIN
```

A placa conecta, guarda sozinha e responde na língua instalada. `.WIFI` e `.MQTT` mostram o estado. No `MQTT-JOIN`,
o usuário vai no endereço (`usuario@servidor`); broker sem login: `S" broker.local" S" " MQTT-JOIN`.
**No máximo dois `S"` digitados na mesma linha** (o padrão Forth 2012 dá duas áreas ao `S"` digitado; o terceiro
escreve por cima do primeiro).

`WIFI-STATUS .` mostra `2` quando está conectada. `WIFI-FORGET` faz a placa esquecer a rede. Nunca escreva a senha num arquivo `.fs` nem num módulo.

## Usar a placa pelo endereço IP

Com a placa no Wi-Fi, dá para falar com ela sem cabo. Na ESP32, no ESP32-C3 e na Nano, o endereço se mantém depois de reiniciar: a placa pede ao roteador o último que recebeu (conferido em 40 reinícios de cada uma). O ESP-Mosaico, na v22, pode voltar com outro.

O editor de janela já trabalha pela rede: veja [E sem cabo?](editor.md#e-sem-cabo). O editor do navegador só usa o cabo USB. O que existe hoje:

| Placa | O que abre no endereço IP | O que dá para fazer | O que já foi testado |
|---|---|---|---|
| ESP32-C3 | console Forth, porta 23, com a senha da placa | digitar Forth e ver a resposta, como no cabo | em novembro de 2026, na placa: senha, comandos, volta depois de queda da rede |
| ESP32 | o mesmo console | o mesmo | em dezembro de 2026, na placa, com o editor de janela |
| ESP-Mosaico | a página da própria placa, no navegador | mandar arquivos `.fs` para a pasta `/aia` e conversar com a [IA da placa](mosaico-ia-da-placa.md) | na placa |
| Nano RP2040 Connect | o mesmo console, só com o programa do módulo de Wi-Fi (NINA) 1.6.0 ou mais novo | o mesmo | só em simulação: o módulo da placa de testes é o 1.5.0 |

**Para entrar no console da ESP32, do C3 e da Nano:**

1. Crie a senha da placa com o `wifi.bat`, pelo cabo. Sem ela, o console não abre.
2. Veja o endereço, pelo cabo: digite `.WIFI`.
3. No programa **PuTTY**, escolha a conexão **Raw**, o endereço da placa e a porta **23**. Digite a senha da placa.

Entra uma pessoa por vez. A senha e os comandos passam **sem criptografia**: use só na rede da sua casa. O mesmo vale para a página do Mosaico, que não pede senha.
