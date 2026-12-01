# Compatibilidade com o padrão Forth

[English](../en/compatibility.md) · Português

O AIA-FORTH segue o padrão **Forth 2012** (o antigo ANS Forth) e preserva a experiência do livro *Starting Forth*: o que está no livro funciona como está escrito. Esta página mostra o que vem pronto, o que fica num módulo opcional e o que é diferente.

## Características gerais

| | |
|---|---|
| Célula | 32 bits |
| Maiúsculas e minúsculas | iguais (`dup` é o mesmo que `DUP`) |
| Números negativos na divisão | divisão simétrica: `-7 2 /` dá `-3` |
| Notação | pós-fixa: os valores antes, a palavra depois |
| Palavras | sempre em inglês, em qualquer língua escolhida para as mensagens |

## Conjuntos de palavras do padrão

| Conjunto | No AIA-FORTH |
|---|---|
| Core e Core extensions | sim, inclusive `?DO`, `CASE`, `:NONAME`, `DEFER`/`IS`, `VALUE`/`TO`, `BUFFER:`, `PARSE-NAME`, `HOLDS` |
| Block (blocos de 1 KB) | sim: `BLOCK`, `BUFFER`, `UPDATE`, `FLUSH`, `LOAD`, `THRU`, `LIST` |
| Exception | sim: `CATCH` e `THROW` |
| File | sim: `INCLUDED`, `INCLUDE`, `OPEN-FILE`, `READ-LINE`, `WRITE-FILE` e as demais, sobre a área de arquivos da placa |
| String | sim: `COMPARE`, `SEARCH`, `/STRING`, `-TRAILING`, `SLITERAL` |
| Tools | sim: `.S`, `?`, `DUMP`, `SEE`, `WORDS` |
| Facility | sim: `KEY?`, `MS`, `PAGE` |
| Floating point | módulo opcional `float`, com a pilha própria e as palavras do padrão (`F+`, `F*`, `F.`, `FVARIABLE`, `FSQRT`...) |
| Double number | parcial: `S>D`, `M*`, `UM*`, `UM/MOD`, `SM/REM`, `FM/MOD` e a conversão `<# # #S #>` |
| Search order (`ALSO`, `ONLY`, `WORDLIST`) | não: o AIA-FORTH organiza as palavras em **módulos** |
| Memory allocation (`ALLOCATE`, `FREE`) | não: a memória do programa é o dicionário, e os módulos devolvem a memória ao sair |

## O que é diferente

| Assunto | No AIA-FORTH |
|---|---|
| Programa permanente | em vez de salvar uma imagem do sistema, cada parte é um **módulo**: `INSTALL` grava na flash a versão testada na memória, e ela volta sozinha a cada boot |
| Corrigir uma palavra | carregue o módulo de novo (`RELOAD`): só ele muda, e as outras palavras continuam como estavam |
| Apagar | `FORGET` e `MARKER` existem; `DELETE` tira uma palavra solta sem levar as que vieram depois |
| Erro | a mensagem mostra o código (por exemplo, `(-13)`) e as pilhas voltam ao que eram antes da linha; nada é zerado. [Lista dos códigos](erros.md) |
| Pilha de retorno | um valor deixado com `>R` passa de uma linha para a outra no console. Funciona aqui, mas não é portável para outros Forths |
| Código de máquina | `COMPILE-NATIVE` compila palavras, módulos e a base na própria placa; o fonte continua sendo Forth padrão |
| Blocos | ficam no arquivo `blocks.fb` da área de arquivos da placa |

## Para quem vem do ESP32forth

O módulo opcional `esp32forth-compat` recria as palavras que não são do padrão, como `FOR NEXT`, `r|`, `z"` e `remember`. Sem ele, use `DO LOOP` e `BEGIN`, `S"` e `."`, e `INSTALL` no lugar de `remember`.
