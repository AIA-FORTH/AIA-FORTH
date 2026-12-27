# Ligar a placa no Wi-Fi

[← Todas as placas](placas.md) · [English](../en/wifi.md) · Português

Vale para a [ESP32](placas/esp32.md) e o [ESP32-C3](placas/esp32-c3.md). No C3, o jeito pelo celular ainda está em testes.

- No **ESP-Mosaico**, o Wi-Fi é na tela dele: *Settings > Network*.
- Na **Nano RP2040 Connect**, use a linha em Forth, [mais abaixo](#em-forth).

A placa só enxerga redes de **2,4 GHz**. Depois de ligada, ela conecta sozinha a cada partida e quando a rede volta.

## São duas senhas diferentes

| Senha | O que é |
|---|---|
| **do Wi-Fi da casa** | a do seu roteador |
| **da placa** | você inventa, com 8 a 32 letras, sem espaço; protege a rede própria da placa e o console pela rede |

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
3. A página da placa abre sozinha. Se não abrir, digite no navegador do celular o endereço que o `wifi.bat` mostra.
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
