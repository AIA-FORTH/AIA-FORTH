# AIA-BYTE: o protocolo das IAs

[English](../en/aia-byte.md) · Português

O AIA-BYTE é o protocolo binário compacto com que uma IA, ou qualquer programa, comanda uma placa com AIA-FORTH usando palavras Forth. Serve para qualquer equipamento: robótica, controle de produção, automação.

**O formato é aberto.** Esta página descreve tudo o que é preciso para montar e ler um pacote: moldura, tipos, ordem dos bytes, CRC, respostas, erros e a tabela `CODES`. Qualquer IA consegue aprender e falar com a placa. A implementação dentro do núcleo é fechada.

<!-- Estado em 30/11: faltam os testes na placa e no console interativo, e o aviso espontâneo da placa. Atualizar antes de publicar. -->

## A ideia em um exemplo

A ordem é a do Forth: parâmetros antes, palavra depois.

```forth
1 30 20 MOVE
```

Em texto, ocupa 13 bytes. Em pacote AIA-BYTE, 7 bytes.

## Regra de ouro

**Quem quer falar em compacto lê a tabela antes.** Os códigos das palavras são atribuídos pela placa e valem só para aquela placa. O fonte Forth só tem nomes, por isso é sempre portátil.

## Texto ou compacto

- **Texto:** palavras Forth comuns, as mesmas que você digitaria. Serve para tudo, inclusive criar e alterar palavras.
- **Compacto (AIA-BYTE):** pacotes curtos e conferidos. **Só executa** palavras que já existem na placa. Criar ou alterar palavras é sempre em texto (arquivo mais `RELOAD`).

Mandar compacto ou texto é decisão de cada projeto.

## Na placa

- O receptor fica no núcleo e custa cerca de 1 a 2 KB de flash mais 64 bytes de RAM.
- Funciona antes dos módulos e mesmo quando um módulo tem erro.
- Vem ligado de fábrica. Desliga e liga com `COMPACT-OFF` e `COMPACT-ON`, na sessão ou no bloco 0.
- No PC há uma biblioteca Python, usada também pelo console e pelo servidor MCP.

## Moldura

```
[início][tamanho] ... comandos ... [CRC-16]
```

São 4 bytes fixos.

| Campo | Conteúdo |
|---|---|
| início | bit 7 ligado; os outros 7 bits são o número do pacote, de 0 a 127 |
| tamanho | tamanho do pacote; o máximo vem do bloco 0 (de fábrica, 64 bytes) |
| CRC-16 | CRC-16/CCITT do pacote inteiro |

- A placa só executa depois de conferir o CRC.
- Um mesmo pacote pode levar vários comandos, executados em ordem.

## Tipos de dado

| Tipo | Significado |
|---|---|
| `U8`, `S8`, `S16`, `S32` | números em complemento de dois, byte menor primeiro (little-endian) |
| `TXT` | texto: 1 byte de tamanho seguido das letras |
| `VAR` | quantidade variável de parâmetros |

## Assinatura (opcional)

```forth
SIGNATURE nome tipos -- tipos
```

- Com assinatura, os números vão sem o byte de tipo.
- Sem assinatura, cada número leva 1 byte de tipo antes.
- As palavras do núcleo e da base já vêm com assinatura de fábrica.

## Códigos das palavras

- Todas as palavras têm código, inclusive as criadas pelo usuário.
- Quem atribui o código é a placa, no momento em que a palavra é definida. A IA nunca cria código, e nada precisa ser recompilado.

| Faixa | Tamanho | Uso |
|---|---|---|
| `0x00` a `0xEF` | 1 byte | fixos de fábrica, para o núcleo e a base |
| `0xF0` a `0xFF` + 1 byte | 2 bytes | 4.096 posições para o resto da base, os módulos e as palavras do usuário |

- A placa dá o próximo código livre, sem faixa reservada por módulo. Não há colisão entre módulos de autores diferentes.
- No `RELOAD`, a palavra mantém o código. No `INSTALL`, o código vai para a flash junto com o módulo. No `UNINSTALL`, o código fica livre de novo.
- Custo: cerca de 4 bytes de RAM por palavra.

## Tabela `CODES`

- Para cada palavra: código, nome, assinatura e a marca de "não executa em compacto".
- A tabela tem impressão digital (CRC-32), conferida na conexão.
- Antes do primeiro `CODES`, ou depois que a tabela mudar, a placa recusa os pacotes compactos.
- São marcadas e recusadas num pacote as palavras que leem texto depois delas (como `:` e `VARIABLE`) e as que só valem dentro de uma definição (como `IF`).

## Resposta da placa

Usa a mesma moldura e o mesmo número de pacote.

| Situação | Conteúdo |
|---|---|
| Ok, sem nada a devolver | `[início][00][CRC]`, um por pacote |
| Ok, com valores | `[00][valores][texto]` |
| Erro | `[01][índice][código do erro][valores][texto]` |

- Com vários comandos, a placa para no primeiro erro.
- Pacote repetido não é executado de novo: a placa reenvia a última resposta.
- Pacote estragado não recebe resposta; o cliente reenvia depois de um tempo.

## Tabela desatualizada

A placa responde com erro de índice 255 e não executa nada. O cliente então:

1. faz `CODES` e recebe a tabela nova;
2. refaz o pacote a partir dos nomes;
3. reenvia.

Se a palavra não está na tabela, ela não está instalada: o cliente instala o módulo em texto ou avisa o usuário. **Nunca reenvia o código velho.** O cliente guarda uma tabela por placa e nunca mistura tabelas.

## Integridade

Várias camadas somadas: CRC-16, tamanho, número do pacote, impressão digital da tabela, conferência da assinatura e marca de "lê texto".

Testes previstos: pacote corrompido, cortado, perdido, repetido, início falso, tabela velha, palavra marcada e assinatura errada.

## Boas práticas

- Junte os comandos de uma tarefa num mesmo pacote.
- Melhor ainda: defina palavras de alto nível num módulo e mande só elas.
- A meta é reduzir o tráfego em mais de 70%.

## Códigos de erro

A resposta de erro traz o mesmo código do AIA-FORTH (S16). Até -56, seguem o padrão Forth; de -256 em diante, são do AIA-FORTH.

Erros do próprio AIA-BYTE:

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

Índice 255 na resposta de erro: vale para o pacote inteiro; nada foi executado.

Lista completa dos códigos do AIA-FORTH: [A PREENCHER: docs/pt-BR/erros.md]
