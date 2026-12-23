# AIA-FORTH para o ESP-Mosaico: pacote de instalação

O AIA-FORTH vai **dentro do firmware da Espressif** do ESP-Mosaico (ESP32-S31), ao lado do Lua e da IA da
placa. Junto vêm o editor e os programas em Forth, para **Windows**. A versão está no arquivo `versao.txt`.

## O que precisa

- Windows 10 ou mais novo, 64 bits.
- Cabo USB-C **de dados** (alguns cabos só carregam). O Mosaico não precisa de driver.
- Cerca de 1 GB livre no computador (a cópia de segurança e os programas).
- O Mosaico **na mesma rede Wi-Fi do computador** (na tela, *Settings > Network*): é por ela que o instalador copia os
  seus aplicativos e conversas. Num Mosaico novo, sem nada seu, dá para instalar sem a rede.
- O Mosaico com o firmware de fábrica da Espressif, **versão 0.6.0** (o instalador confere; com outra versão,
  não grava nada).

O resto vem no pacote, é gratuito e o `instalar.bat` instala sozinho, sem internet:
- o **Python 3.13** oficial (python.org, assinado pela Python Software Foundation), só se o PC não tiver; instala
  só para o seu usuário, sem pedir senha de administrador;
- os pacotes **esptool** e **pyserial** do Python;
- o **editor do AIA-FORTH**, em Python e no navegador.

## O que o instalador muda no Mosaico (e o que não muda)

A flash do Mosaico é dividida em partes. O instalador grava **só duas**:
- o **programa** (`main_app`): o firmware da Espressif com o AIA-FORTH dentro;
- as **telas** (`ui_apps`): os desenhos das telas, da mesma compilação do programa (têm de andar juntos).

O Wi-Fi, a chave da IA e as suas configurações ficam como estão.

**Os aplicativos, os programas, as conversas da IA e as fotos** ficam em outro chip (a NAND). O instalador não grava nele, mas o
firmware da Espressif às vezes **apaga essa memória sozinho ao ligar**. Isso pode acontecer em qualquer reinício,
mesmo sem instalar nada. Por isso o instalador copia esses arquivos para o computador antes, confere depois e, se
eles sumirem, devolve. Arquivo com espaço ou acento no nome não entra na cópia (o instalador mostra quais são).

## Instalar

1. Ligue o Mosaico (botão POWER) e ponha o cabo USB no PC. Feche os programas pesados do computador.
2. Clique com o botão direito no `.zip`, escolha **Extrair tudo** e abra a pasta extraída (não rode de dentro do zip).
3. Rode `instalar.bat`. Se o Windows avisar que protegeu o computador, **Mais informações > Executar assim mesmo**:
   o arquivo veio da internet e não tem assinatura digital. Escolha a língua (vale para o instalador, o editor e o AIA-FORTH no Mosaico).
4. O instalador:
   - confere o PC e instala o que falta (Python, esptool, pyserial);
   - instala o AIA-FORTH no PC (`Documentos\AIA-FORTH`) e cria os atalhos;
   - sem o Mosaico ligado, termina aqui;
   - **copia os seus arquivos** (aplicativos, programas, conversas, fotos) pela rede Wi-Fi e confere cada um;
   - leva o Mosaico ao **modo de gravação** (a tela apaga: é normal) e mostra a porta e o MAC;
   - **copia a flash inteira** (16 MB) para `Documentos\AIA-FORTH\copias-flash\esp32s31-<mac>-<data>\`, lendo
     duas vezes e conferindo que as duas leituras são iguais (sha256). Cada leitura leva cerca de 7 minutos;
   - confere que a divisão da flash e a versão do firmware são as esperadas (se não forem, para sem gravar);
   - **pergunta antes de gravar**: digite `SIM`;
   - grava o programa e as telas e **confere cada byte gravado**;
   - reinicia o Mosaico e testa `forth 2 3 + .` no console USB;
   - confere se os seus arquivos continuam lá e devolve se sumiram;
   - põe três programas de exemplo no menu do ícone AIA-FORTH, sem trocar nenhum seu.
5. Ao terminar, aparece `Instalado e testado`. Tudo leva cerca de 20 minutos, quase tudo na cópia.

Se alguma coisa falhar depois de começar a gravar, o instalador oferece voltar o Mosaico ao que era antes, a
partir da cópia.

**A cópia tem a senha do Wi-Fi, a chave da IA e as suas conversas:** guarde em lugar seguro.

### Se a USB travar

Às vezes a USB do Mosaico trava no meio da leitura ("Write timeout"). Nada foi gravado: aperte o **POWER** (ou
tire e ponha o cabo), espere a tela acender e rode de novo.

### Se faltar algum aplicativo ou conversa

Com o Mosaico ligado no cabo USB e no Wi-Fi, na pasta `Documentos\AIA-FORTH`:

```powershell
.\devolver.bat "copias-flash\esp32s31-<mac>-<data>"
```

### Se o Mosaico não ligar

Com o Mosaico **desligado**, segure o botão **BOOT** (à esquerda da USB) e dê um toque no **POWER**. A tela fica
preta: é o modo de gravação. Então rode o `restaurar.bat` com a cópia (abaixo). Isso vem do manual oficial e
sempre funciona: o Mosaico não tem trava que impeça a volta.

## Depois de instalar

- **Na tela:** o ícone **AIA-FORTH** fica na página principal, ao lado do Interaction. Tocando nele, aparecem os
  programas `.fs`; o botão **+ ÍCONE** põe um programa na tela principal como aplicativo.
- **No console USB:** `forth 2 3 + .` responde `5  ok`.
- **A IA do Mosaico programa em Forth:** na página da placa no navegador (o endereço aparece em
  *Settings > AI Model*), abra o **Web Chat**, toque em **New conversation** e peça o programa. Pedidos prontos para copiar: pasta `ia\`.
- **Código de máquina:** `COMPILE-NATIVE NOME` compila uma palavra ou um módulo para o processador do Mosaico.
- **AIA-FORTH e Lua, o mesmo cálculo:** `comparar.bat` mede os dois no próprio Mosaico, em cerca de 1 minuto.

## Ligar o Mosaico na sua rede Wi-Fi

Isso é do próprio Mosaico, não do AIA-FORTH: o instalador **não pede, não grava e não leva** senha nenhuma.

1. Na tela do Mosaico, abra **Settings > Network**, escolha a sua rede e digite a senha na própria tela.
2. O Mosaico guarda a rede dentro dele, numa parte da flash que o instalador nunca grava.
3. **Settings > AI Model** mostra o endereço da página da placa (e um QR code). Abra no navegador do PC ou do
   celular, ligado na mesma rede. Se o roteador der outro endereço depois de reiniciar, confira ali de novo.

A cópia da flash feita pelo instalador tem a senha do Wi-Fi e a chave da IA: guarde em lugar seguro e não mande
para ninguém. Se for usar o rádio entre placas (`PEERS`), a senha do grupo (`PEER-KEY`) também é digitada no
console de cada placa, nunca escrita em arquivo.

## Como se trabalha

1. **Escreva** o programa no editor (atalho **AIA-FORTH (editor)**).
2. **Teste no PC, sem placa:** na barra de baixo do editor, escolha o PC (`aia-forth.exe`). É o mesmo AIA-FORTH,
   rodando no Windows.
3. **Mande para o Mosaico** quando funcionar: o arquivo `.fs` vai para a pasta `aia` do Mosaico, pela página da
   placa no navegador. Ele aparece no menu do ícone AIA-FORTH.

## Voltar o Mosaico ao que era antes

Cada cópia fica numa pasta própria, com o arquivo `COMO-VOLTAR.txt`. Para voltar, na pasta `Documentos\AIA-FORTH`:

```powershell
.\restaurar.bat "copias-flash\esp32s31-<mac>-<data>"
```

O `restaurar.bat` confere o sha256 da cópia, avisa se o Mosaico ligado não é o mesmo da cópia (pelo MAC), pergunta
(digite `SIM`), volta **o programa e as telas** ao que está na cópia e confere. O Wi-Fi, a chave da IA, os aplicativos e
as conversas ficam como estão agora. A primeira cópia (antes do AIA-FORTH) volta o Mosaico ao de fábrica.

## Atualizar para uma versão nova

Descompacte o pacote novo e rode o `atualizar.bat` dele. É o mesmo trabalho da instalação (cópia dupla, confere,
grava o programa e as telas, testa) e mantém a língua do AIA-FORTH que já estava no Mosaico.

```powershell
.\atualizar.bat
```

## Conferir o que você baixou

O arquivo `SHA256SUMS` tem o sha256 de cada arquivo do pacote. No PowerShell, dentro da pasta do pacote:

```powershell
Get-FileHash firmware\mosaico\main_app-en.bin
```

O número tem de ser igual ao da linha `firmware/mosaico/main_app-en.bin` do `SHA256SUMS`.

## O que tem aqui

| Pasta ou arquivo | Conteúdo |
|---|---|
| `LEIA-ME.md`, `README.md` | este texto, em português e em inglês |
| `instalar.bat`, `atualizar.bat`, `restaurar.bat` | instalar, atualizar e voltar à cópia (todos usam o `instalar.py`) |
| `devolver.bat` | devolver ao Mosaico os aplicativos, programas e conversas de uma cópia |
| `comparar.bat`, `comparar\` | medir o mesmo cálculo em AIA-FORTH e em Lua no Mosaico |
| `ia\` | pedidos prontos para a IA do Mosaico, em português e em inglês |
| `versao.txt` | a versão deste pacote (MAIOR.MENOR.CORREÇÃO) |
| `SHA256SUMS` | o sha256 de cada arquivo do pacote |
| `firmware\mosaico` | o programa (um por língua, com a língua dentro), as telas e o `firmware.json` (versões e divisão da flash) |
| `editor\` | o editor e console do AIA-FORTH, em Python; `editor\web\` é o mesmo editor no navegador |
| `idiomas\` | as mensagens em cada língua |
| `base\base.fs` | a base do AIA-FORTH, em Forth (aberta) |
| `modulos\` | módulos em Forth: jogos, demonstrações e ferramentas (`catalog.txt` descreve cada um) |
| `aia-forth.exe` | o AIA-FORTH no PC, sem placa |
| `ferramentas\` | o instalador oficial do Python 3.13 e os pacotes esptool e pyserial (ficam só no pacote) |
