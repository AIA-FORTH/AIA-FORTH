# Programar em Forth

[English](../en/programming.md) · Português

Um caminho curto, do zero até um módulo guardado na placa. Digite os exemplos no terminal do editor, na ordem: funciona no PC (`aia-forth.exe`, sem placa) e em qualquer placa. O que aparece na tela está depois de `\ →`.

Para consultar uma palavra: [Glossário](glossario.md). Para a IA escrever por você: [Guia para IA](guia-para-ia.md).

## 1. A pilha

Os números entram na pilha. As palavras tiram de lá o que precisam e deixam o resultado.

```forth
2 3 + .              \ → 5
10 4 - .             \ → 6
17 5 /MOD . .        \ → 3 2
```

`/MOD` deixa o resto e o quociente; o `.` mostra primeiro o que está em cima.

| Palavra | Efeito | Para que serve |
|---|---|---|
| `DUP` | `( a -- a a )` | copia |
| `DROP` | `( a -- )` | joga fora |
| `SWAP` | `( a b -- b a )` | troca |
| `OVER` | `( a b -- a b a )` | copia o de baixo |

O comentário `( antes -- depois )` diz o que a palavra tira e o que deixa. `.S` mostra a pilha sem mexer nela.

## 2. Criar palavras

`:` começa, `;` termina. A palavra nova vale na hora, e outras podem usá-la.

```forth
: SQUARE ( n -- n*n )  DUP * ;
: CUBE ( n -- n*n*n )  DUP SQUARE * ;
7 SQUARE .           \ → 49
3 CUBE .             \ → 27
```

Escreva palavras pequenas e teste cada uma antes da próxima. Errou? Defina de novo com o mesmo nome.

## 3. Guardar valores

```forth
VARIABLE COUNT
5 COUNT !            \ grava 5
3 COUNT +!           \ soma 3
COUNT @ .            \ → 8
100 CONSTANT LIMIT
LIMIT COUNT @ - .    \ → 92
CREATE TABLE 4 CELLS ALLOT
: CELL-ADDR ( i -- a )  CELLS TABLE + ;
42 2 CELL-ADDR !
2 CELL-ADDR @ .      \ → 42
```

`!` grava, `@` lê. `CREATE` com `ALLOT` reserva uma tabela.

## 4. Decidir e repetir

`IF`, `DO` e `BEGIN` só valem dentro de uma definição. Verdadeiro é -1, falso é 0.

```forth
: SIGN ( n -- )  DUP 0< IF ." negative" ELSE ." positive" THEN DROP ;
-4 SIGN              \ → negative
: SUM ( n -- total )  0 SWAP 1+ 1 ?DO I + LOOP ;
100 SUM .            \ → 5050
: COUNTDOWN ( n -- )  BEGIN DUP WHILE DUP . 1- REPEAT DROP ;
3 COUNTDOWN          \ → 3 2 1
: GCD ( a b -- c )  BEGIN ?DUP WHILE SWAP OVER MOD REPEAT ;
48 36 GCD .          \ → 12
: DAY ( n -- )  CASE 1 OF ." Monday" ENDOF 2 OF ." Tuesday" ENDOF ." other" ENDCASE ;
2 DAY                \ → Tuesday
: FACT ( n -- n! )  DUP 1 > IF DUP 1- RECURSE * ELSE DROP 1 THEN ;
5 FACT .             \ → 120
```

Num laço longo, chame `MS` ou `PAUSE`: a rede e o console continuam atendidos.

## 5. Tratar erros

Um erro mostra a palavra e um código, e a placa continua funcionando. `CATCH` pega o código em vez de parar; `THROW` cria um erro.

```forth
: LEVEL! ( n -- )  DUP 0 101 WITHIN 0= IF -24 THROW THEN COUNT ! ;
50 LEVEL! COUNT @ .  \ → 50
: TRY-LEVEL ( n -- )  ['] LEVEL! CATCH IF DROP ." refused" ELSE ." ok" THEN ;
200 TRY-LEVEL        \ → refused
COUNT @ .            \ → 50
```

Todos os códigos: [Erros](erros.md).

## 6. O mesmo programa em qualquer placa

```forth
: SOUND? ( -- )  S" MIC" HAS? IF ." microphone" ELSE ." no microphone" THEN ;
SOUND?               \ → no microphone
```

`HAS?` pergunta se a placa tem o recurso; `NEEDS`, na segunda linha de um módulo, para ali se ela não tiver. `RESOURCES` mostra a lista. Veja [Placas](placas.md#toda-palavra-existe-em-toda-placa).

## 7. Juntar num módulo

Um módulo é um arquivo `.fs` com um assunto só. Este guarda as últimas 8 leituras de um sensor e dá a média:

```forth
MODULE AVERAGE
CREATE SAMPLES 8 CELLS ALLOT
VARIABLE NEXT-SAMPLE
: SAMPLE! ( n -- )  NEXT-SAMPLE @ 7 AND CELLS SAMPLES + !  1 NEXT-SAMPLE +! ;
: MEAN ( -- n )  0  8 0 DO  I CELLS SAMPLES + @ +  LOOP  8 / ;
: AVERAGE-START ( n -- )  0 NEXT-SAMPLE !  8 0 DO DUP SAMPLE! LOOP DROP ;
END-MODULE
100 AVERAGE-START
180 SAMPLE!
MEAN .               \ → 110
```

Com um sensor no pino 34 de uma ESP32, seria `34 ADC@ SAMPLE!`.

## 8. Guardar, acelerar e tirar

| Você quer | Digite |
|---|---|
| que o módulo volte ao ligar a placa | `INSTALL AVERAGE` |
| o mesmo, em código de máquina | `COMPILE-NATIVE AVERAGE` |
| ver o que está na placa | `MODULES` |
| ver o texto de uma palavra | `SEE MEAN` |
| tirar do início | `UNINSTALL AVERAGE` |
| apagar da placa | `DELETE-MODULE AVERAGE` |

Compile para código de máquina só depois de testado. Quanto se ganha: [Desempenho](desempenho.md).

## 9. Programa grande em placa pequena

| Palavra | Quando usar |
|---|---|
| `OVERLAY nome` ... `END-OVERLAY` | uma rotina de uso eventual: entra, trabalha e devolve a memória |
| `RUN nome` | um aplicativo: carrega, roda o `MAIN` e volta |
| `CHAIN nome` | um programa em partes: a próxima toma o lugar da atual |

Exemplos completos e medidas: [Módulos](modulos.md#overlay-memória-só-enquanto-usa).

## 10. Os módulos que já vêm no pacote

| Módulo | O que é |
|---|---|
| `SCREEN` | tela virtual numa janela do editor |
| `IMU` | sensor de movimento LSM6DSOX |
| `IR` | envio e aprendizado de controle remoto (NEC e RC5) |
| `PEERS`, `PEERS-CALL` | placas que rodam palavras umas das outras pelo rádio |
| `NOVA` | jogo de nave em cinco partes |
| `BREAKOUT`, `CORRIDA`, `FOGUETE`, `BOLA` | jogos e desenhos na tela virtual |
| `FASE1`, `FASE2`, `PRIMOS` | demonstrações de `CHAIN`, `RUN` e de medição |

## Próximos passos

- [Módulos](modulos.md): pinos no bloco 0, catálogo pela rede, placas que conversam.
- [Mosaico](mosaico.md): tela, toque e a IA da placa.
- [ILLUMINARE](illuminare.md): um aplicativo de verdade, explicado.
