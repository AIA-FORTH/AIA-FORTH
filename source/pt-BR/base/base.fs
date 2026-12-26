: \  10 PARSE 2DROP ; IMMEDIATE
: (  41 PARSE 2DROP ; IMMEDIATE
\ ==========================================================================
\ AIA-FORTH - camada 2: a base em Forth (aberta, sempre carregada).
\ Feita so com as palavras do nucleo (camada 1, em C). A ordem importa:
\ cada palavra so usa as que ja foram definidas acima dela.
\ As duas linhas de cima vem antes deste comentario porque sao elas que
\ criam os comentarios: \ vai ate o fim da linha; ( vai ate o fecha-parentese.
\ Em 29/10 as palavras basicas de uso altissimo (pilha: NIP TUCK 2DUP 2DROP
\ 2SWAP 2OVER ?DUP; contas: 1+ 1- NEGATE ABS / MOD 2* 2/ CELLS CELL+ MIN MAX
\ */ */MOD FM/MOD S>D; comparacoes: > 0> <> 0<> U> WITHIN TRUE FALSE; laco:
\ I J 2>R 2R> 2R@; memoria: +! 2@ 2! COUNT FILL ERASE BLANK CMOVE CMOVE> MOVE
\ >BODY ROLL; texto: /STRING COMPARE SEARCH CR SPACE SPACES TYPE) passaram
\ para o nucleo, em C (Fernando): em Forth, o I sozinho custava ~4 us.
\ ==========================================================================

\ ---- controle ----
\ So agem na compilacao: deixam no lugar um desvio do nucleo
\ ((BRANCH) ou (0BRANCH)) e anotam na pilha onde ele deve cair.
: IF      POSTPONE (0BRANCH) HERE 0 , ; IMMEDIATE
: THEN    HERE SWAP ! ; IMMEDIATE
: ELSE    POSTPONE (BRANCH) HERE 0 ,  SWAP POSTPONE THEN ; IMMEDIATE
: BEGIN   HERE ; IMMEDIATE
: UNTIL   POSTPONE (0BRANCH) , ; IMMEDIATE
: AGAIN   POSTPONE (BRANCH) , ; IMMEDIATE
: WHILE   POSTPONE IF SWAP ; IMMEDIATE
: REPEAT  POSTPONE AGAIN POSTPONE THEN ; IMMEDIATE
\ DO guarda na pilha de retorno a saida, o limite e o indice (no topo).
: DO      POSTPONE (DO) HERE 0 , ; IMMEDIATE
: ?DO     POSTPONE (?DO) HERE 0 , ; IMMEDIATE   \ como o DO, mas nao entra se limite = inicio
: LOOP    POSTPONE (LOOP) DUP CELL+ , HERE SWAP ! ; IMMEDIATE
: +LOOP   POSTPONE (+LOOP) DUP CELL+ , HERE SWAP ! ; IMMEDIATE
: LEAVE   POSTPONE (LEAVE) ; IMMEDIATE
\ dois itens de uma vez na pilha de retorno (o R> de dentro e a volta desta palavra)

: ABORT  ( -- )  -1 THROW ;
: [']  ( "nome" -- )  ' POSTPONE LITERAL ; IMMEDIATE
\ CASE x OF ... ENDOF ... ENDCASE: o CASE marca o comeco com 0 na pilha
\ (de compilacao); o ENDCASE fecha cada ENDOF ate achar o 0.
: CASE     ( -- 0 )  0 ; IMMEDIATE
: OF       POSTPONE OVER POSTPONE = POSTPONE IF POSTPONE DROP ; IMMEDIATE
: ENDOF    POSTPONE ELSE ; IMMEDIATE
: ENDCASE  POSTPONE DROP BEGIN ?DUP WHILE POSTPONE THEN REPEAT ; IMMEDIATE
: COMPILE,  ( xt -- )  , ;
\ QUIT esvazia a pilha de retorno e volta ao teclado, sem mensagem (a sessao trata o -56)
: QUIT  ( -- )  -56 THROW ;

\ ---- dados ----
\ Uma palavra de CREATE tem: codigo, lugar do DOES> e o corpo.
: VARIABLE  ( "nome" -- )    CREATE 0 , ;
: CONSTANT  ( n "nome" -- )  CREATE , DOES> @ ;
: VALUE     ( n "nome" -- )  CREATE , DOES> @ ;
: TO  ( n "nome" -- )  ' >BODY  STATE @ IF POSTPONE LITERAL POSTPONE ! ELSE ! THEN ; IMMEDIATE
32 CONSTANT BL
: BUFFER:  ( n "nome" -- )  CREATE ALLOT ;
\ DEFER nome: palavra que executa outra, trocada depois com IS
: (DEFER-EMPTY)  ( -- )  -265 THROW ;
: DEFER   ( "nome" -- )  CREATE ['] (DEFER-EMPTY) , DOES> @ EXECUTE ;
: DEFER@  ( xt1 -- xt2 )  >BODY @ ;
: DEFER!  ( xt2 xt1 -- )  >BODY ! ;
: IS  ( xt "nome" -- )  STATE @ IF POSTPONE ['] POSTPONE DEFER! ELSE ' DEFER! THEN ; IMMEDIATE
: ACTION-OF  ( "nome" -- xt )  STATE @ IF POSTPONE ['] POSTPONE DEFER@ ELSE ' DEFER@ THEN ; IMMEDIATE

\ ---- comparacoes de conveniencia (03/12/2026) ----
\ Fora do ANS, mas comuns (gforth e outros): quem vem de la escreve sem pensar.
: >=   ( a b -- flag )  < 0= ;
: <=   ( a b -- flag )  > 0= ;
: U>=  ( u1 u2 -- flag )  U< 0= ;
: U<=  ( u1 u2 -- flag )  SWAP U< 0= ;

\ ---- memoria em bytes ----
\ MOVE copia certo mesmo quando origem e destino se sobrepoem
\ COMPARE: 0 se iguais; -1 se o primeiro vem antes (byte menor, ou e mais curto); 1 se depois
\ SEARCH: procura o texto 2 dentro do 1; achou: devolve dali ate o fim e verdadeiro

\ ---- mostrar ----
: DECIMAL  ( -- )  10 BASE ! ;
: HEX      ( -- )  16 BASE ! ;
: (DIGIT)  ( 0..35 -- caractere )  DUP 9 > IF 7 + THEN 48 + ;
\ Numero em texto (padrao ANS): <# comeca, # tira um algarismo (do fim
\ para o comeco), #S tira todos, HOLD poe um caractere, SIGN poe o "-",
\ #> entrega o texto. O numero e de dupla celula (64 bits).
CREATE (PAD)  64 ALLOT
VARIABLE (HLD)
: <#    ( -- )  (PAD) 64 + (HLD) ! ;
: HOLD  ( c -- )  (HLD) @ 1- DUP (HLD) ! C! ;
: #     ( ud -- ud' )  0 BASE @ UM/MOD >R BASE @ UM/MOD SWAP (DIGIT) HOLD R> ;
: #S    ( ud -- 0 0 )  BEGIN # 2DUP OR 0= UNTIL ;
: #>    ( ud -- a n )  2DROP (HLD) @ (PAD) 64 + OVER - ;
: SIGN  ( n -- )  0< IF 45 HOLD THEN ;
: (.)   ( n -- )  DUP ABS 0 <# #S ROT SIGN #> TYPE ;
: .     ( n -- )  (.) SPACE ;
: U.    ( u -- )  0 <# #S #> TYPE SPACE ;
: .R    ( n largura -- )  >R DUP ABS 0 <# #S ROT SIGN #> R> OVER - SPACES TYPE ;   \ alinhado a direita
: U.R   ( u largura -- )  >R 0 <# #S #> R> OVER - SPACES TYPE ;
: HOLDS ( a n -- )  BEGIN DUP WHILE 1- 2DUP + C@ HOLD REPEAT 2DROP ;
CREATE PAD  128 ALLOT     \ area de rascunho do usuario (o <# usa outra)
: ?     ( endereco -- )  @ . ;
: .S   ( -- )  60 EMIT DEPTH (.) 62 EMIT SPACE
  DEPTH BEGIN DUP 0> WHILE DUP PICK . 1- REPEAT DROP ;
: CHAR    ( "x" -- caractere )  PARSE-NAME DROP C@ ;
: [CHAR]  ( "x" -- )  CHAR POSTPONE LITERAL ; IMMEDIATE
\ S" e ." servem dentro e fora de uma definicao. Fora, o texto do S" fica
\ num lugar provisorio (ate 255 caracteres). Sao dois lugares, usados um de
\ cada vez (Forth 2012), para dois S" na mesma linha: S" a" S" b" RENAME-FILE
CREATE (S"BUF)  512 ALLOT
VARIABLE (S"TURN)
: (S"SLOT)  ( -- a )  (S"TURN) @ 1 XOR DUP (S"TURN) ! 256 * (S"BUF) + ;
: S"  ( "texto" -- a n )  34 PARSE STATE @ IF POSTPONE SLITERAL
  ELSE 255 MIN DUP >R (S"SLOT) DUP >R SWAP MOVE R> R> THEN ; IMMEDIATE
: ."  ( "texto" -- )  STATE @ IF POSTPONE S" POSTPONE TYPE ELSE 34 PARSE TYPE THEN ; IMMEDIATE
: ABORT"  ( flag "texto" -- )  POSTPONE IF POSTPONE ." POSTPONE CR POSTPONE ABORT POSTPONE THEN ; IMMEDIATE
\ ACCEPT le ate n caracteres do teclado, ate o Enter; devolve quantos leu
: ACCEPT  ( a n -- lidos )
  0 BEGIN 2DUP > WHILE
    KEY DUP 10 = OVER 13 = OR OVER 0< OR IF DROP NIP NIP EXIT THEN
    >R 2 PICK OVER + R> SWAP C! 1+
  REPEAT NIP NIP ;
: .(  ( "texto" -- )  41 PARSE TYPE ; IMMEDIATE
\ S\" texto": como o S", com escapes: \n (nova linha) \t \r \e (ESC) \q ou \" (aspas)
\ \\ (barra) \a \b \f \v \l \m (13 e 10) \z (zero) \xHH (byte em hexadecimal)
CREATE (ESC-BUF)  256 ALLOT
VARIABLE (ESC-N)
: (ESC+)    ( c -- )  (ESC-N) @ 255 < IF (ESC-BUF) (ESC-N) @ + C! 1 (ESC-N) +! ELSE DROP THEN ;
: (ESC-END?) ( -- flag )  >IN @ SOURCE NIP < 0= ;
: (ESC-READ) ( -- c )  (ESC-END?) IF 0 ELSE SOURCE DROP >IN @ + C@ 1 >IN +! THEN ;
: (HEX1)    ( c -- n )  DUP 58 < IF 48 - ELSE 32 OR 87 - THEN ;
: (ESC-ONE)  ( -- )  (ESC-READ)
  CASE
    97 OF 7 (ESC+) ENDOF   98 OF 8 (ESC+) ENDOF   101 OF 27 (ESC+) ENDOF
    102 OF 12 (ESC+) ENDOF  108 OF 10 (ESC+) ENDOF  109 OF 13 (ESC+) 10 (ESC+) ENDOF
    110 OF 10 (ESC+) ENDOF  113 OF 34 (ESC+) ENDOF  114 OF 13 (ESC+) ENDOF
    116 OF 9 (ESC+) ENDOF   118 OF 11 (ESC+) ENDOF  122 OF 0 (ESC+) ENDOF
    120 OF (ESC-READ) (HEX1) 16 * (ESC-READ) (HEX1) + (ESC+) ENDOF
    DUP (ESC+)
  ENDCASE ;
: (S\"READ)  ( -- a n )  0 (ESC-N) !
  BEGIN (ESC-END?) 0= WHILE
    (ESC-READ) DUP 34 = IF DROP (ESC-BUF) (ESC-N) @ EXIT THEN
    DUP 92 = IF DROP (ESC-ONE) ELSE (ESC+) THEN
  REPEAT (ESC-BUF) (ESC-N) @ ;
: S\"  ( "texto" -- a n )  (S\"READ) STATE @ IF POSTPONE SLITERAL
  ELSE DUP >R (S"SLOT) DUP >R SWAP MOVE R> R> THEN ; IMMEDIATE
\ WORD c: pula os c do comeco e le ate o proximo c; devolve o texto com o
\ tamanho no primeiro byte (padrao ANS; o PARSE-NAME e o jeito novo)
CREATE (WORD-BUF)  258 ALLOT
VARIABLE (WD)
: (DELIM?)  ( c -- flag )  (WD) @ 32 = IF 33 < ELSE (WD) @ = THEN ;
: WORD  ( c "<c>texto<c>" -- c-addr )  (WD) !
  SOURCE >IN @ /STRING
  BEGIN DUP 0> WHILE OVER C@ (DELIM?) WHILE 1 /STRING REPEAT THEN
  OVER >R
  BEGIN DUP 0> WHILE OVER C@ (DELIM?) 0= WHILE 1 /STRING REPEAT THEN
  0> IF 1 ELSE 0 THEN OVER + SOURCE DROP - >IN !
  R@ - 255 MIN DUP (WORD-BUF) C! R> (WORD-BUF) 1+ ROT MOVE (WORD-BUF) ;
\ >NUMBER: junta algarismos (na BASE) ao numero ud, ate achar um que nao e algarismo
: (DIGIT?)  ( c -- n flag )
  DUP 48 58 WITHIN IF 48 - ELSE DUP 65 91 WITHIN IF 55 - ELSE
  DUP 97 123 WITHIN IF 87 - ELSE DROP 99 THEN THEN THEN  DUP BASE @ U< ;
: (UD*+)  ( lo hi n d -- lo' hi' )  \ ud * n + d
  >R >R R@ * SWAP R> UM* ROT + SWAP R> TUCK + DUP ROT U< ROT SWAP - ;
: >NUMBER  ( ud a n -- ud' a' n' )
  BEGIN DUP 0> WHILE OVER C@ (DIGIT?) WHILE
    >R 2SWAP BASE @ R> (UD*+) 2SWAP 1 /STRING
  REPEAT DROP THEN ;
\ ENVIRONMENT? pergunta um limite deste Forth; o que ele nao conhece da falso
: (ENV=)  ( a n a2 n2 -- a n flag )  2OVER COMPARE 0= ;
: ENVIRONMENT?  ( a n -- falso | valor verdadeiro )
  S" /COUNTED-STRING" (ENV=) IF 2DROP 255 TRUE EXIT THEN
  S" /HOLD" (ENV=) IF 2DROP 64 TRUE EXIT THEN
  S" /PAD" (ENV=) IF 2DROP 128 TRUE EXIT THEN
  S" ADDRESS-UNIT-BITS" (ENV=) IF 2DROP 8 TRUE EXIT THEN
  S" FLOORED" (ENV=) IF 2DROP FALSE TRUE EXIT THEN
  S" MAX-CHAR" (ENV=) IF 2DROP 255 TRUE EXIT THEN
  S" MAX-N" (ENV=) IF 2DROP 2147483647 TRUE EXIT THEN
  S" MAX-U" (ENV=) IF 2DROP -1 TRUE EXIT THEN
  S" MAX-D" (ENV=) IF 2DROP -1 2147483647 TRUE EXIT THEN
  S" MAX-UD" (ENV=) IF 2DROP -1 -1 TRUE EXIT THEN
  S" RETURN-STACK-CELLS" (ENV=) IF 2DROP 64 TRUE EXIT THEN
  S" STACK-CELLS" (ENV=) IF 2DROP 64 TRUE EXIT THEN
  2DROP FALSE ;
\ SAVE-INPUT e RESTORE-INPUT: guardam e voltam a posicao na entrada atual.
\ So voltam dentro da mesma linha ou texto; fora dele o RESTORE-INPUT
\ devolve verdadeiro (= nao conseguiu), como o padrao permite.
: SAVE-INPUT  ( -- id a n in 4 )  SOURCE-ID SOURCE >IN @ 4 ;
: RESTORE-INPUT  ( id a n in 4 -- flag )
  DUP 4 <> IF 0 ?DO DROP LOOP TRUE EXIT THEN DROP
  >R SOURCE ROT = >R = R> AND SWAP SOURCE-ID = AND
  IF R> >IN ! FALSE ELSE R> DROP TRUE THEN ;
\ PAGE limpa a tela com o codigo padrao de terminal: ESC [2J apaga, ESC [H volta
\ o cursor ao canto. Fica aqui (Forth), porque depende do terminal, nao do chip.
\ ESC [3J apaga tambem o que rolou para cima, como o cls e o clear (13.AS).
: PAGE  ( -- )  27 EMIT ." [2J" 27 EMIT ." [3J" 27 EMIT ." [H" ;
\ DUMP: a memoria em hexadecimal, 16 bytes por linha, e os caracteres ao lado
: (H.)  ( u algarismos -- )  >R 0 <# R> 0 ?DO # LOOP #> TYPE ;
: DUMP  ( a n -- )  BASE @ >R HEX  OVER + SWAP
  BEGIN 2DUP > WHILE
    CR DUP 4 (H.) ." : "
    16 0 DO 2DUP I + > IF DUP I + C@ 2 (H.) SPACE ELSE 3 SPACES THEN LOOP
    16 0 DO 2DUP I + > IF DUP I + C@ DUP 32 127 WITHIN 0= IF DROP 46 THEN EMIT THEN LOOP
    16 +
  REPEAT 2DROP CR R> BASE ! ;

\ ---- dicionario ----
\ Cabecalho: ligacao (+0), modulo (+4), marcas (+8), tamanho do nome (+9), nome (+10).
: WORDS  ( -- )  LATEST
  BEGIN ?DUP WHILE
    DUP 8 + C@ 2 AND 0= IF DUP 10 + OVER 9 + C@ TYPE SPACE THEN
    @
  REPEAT CR ;
\ INCLUDE arquivo: carrega e interpreta um arquivo inteiro (vale ate o reset)
: INCLUDE  ( "arquivo" -- )  PARSE-NAME INCLUDED ;
: (XT)    ( cabecalho -- xt )  DUP 9 + C@ SWAP 10 + + ALIGNED ;
: (NAME)  ( xt -- cabecalho | 0 )
  >R LATEST BEGIN DUP WHILE DUP (XT) R@ = IF R> DROP EXIT THEN @ REPEAT R> DROP ;
: (.NAME) ( xt -- )  DUP (NAME) ?DUP IF NIP DUP 10 + SWAP 9 + C@ TYPE SPACE ELSE . THEN ;

\ FORGET nome: apaga a palavra e todas as criadas depois dela (padrao ANS).
\ MARKER nome: cria um marco; executar o nome apaga o marco e o que veio depois.
\ As palavras do nucleo e da base nao podem ser apagadas.
: FORGET  ( "nome" -- )  ' (NAME) (FORGET) ;
: MARKER  ( "nome" -- )  CREATE DOES> 2 CELLS - (NAME) (FORGET) ;

\ SEE nome: mostra como a palavra foi definida, a partir do que foi compilado.
\ O IF, o ELSE, o BEGIN... viram desvios; o THEN e o BEGIN nao deixam nada.
\ Por isso uma primeira passada anota cada desvio (onde esta, para onde vai,
\ o que e) e a segunda escreve os nomes do fonte nos lugares certos.
: (WORD-END)   ( cabecalho -- fim )   \ onde a palavra termina: no cabecalho seguinte
  >R HERE LATEST BEGIN DUP WHILE DUP @ R@ = IF NIP DUP THEN @ REPEAT DROP R> DROP ;
CREATE (SB-FROM)    64 CELLS ALLOT   \ onde esta o desvio
CREATE (SB-TO)  64 CELLS ALLOT   \ para onde ele vai
CREATE (SB-KIND)  64 CELLS ALLOT   \ 1 IF  2 ELSE  3 UNTIL  4 AGAIN  5 REPEAT  6 WHILE
CREATE (SB-THEN)  64 CELLS ALLOT   \ verdadeiro: um THEN fecha este desvio
VARIABLE (SB-N)
: (SB)   ( tabela i -- a )  CELLS + ;
: (SB@)  ( tabela i -- x )  CELLS + @ ;
: (SB+)  ( de para tipo -- )
  (SB-N) @ 64 < IF (SB-N) @ >R
    DUP 3 < (SB-THEN) R@ (SB) !  (SB-KIND) R@ (SB) !  (SB-TO) R@ (SB) !  (SB-FROM) R@ (SB) !
    R> 1+ (SB-N) !  ELSE DROP 2DROP THEN ;
\ a celula seguinte, pulando o que vem junto (numero, texto, destino)
: (SEE-NEXT)  ( ip -- ip' )
  DUP @ >R CELL+
  R@ ['] (LIT) = IF CELL+ THEN
  R@ ['] (S") = IF DUP @ + CELL+ ALIGNED THEN
  R@ ['] (C") = IF DUP C@ + 1+ ALIGNED THEN
  R@ ['] (BRANCH) = R@ ['] (0BRANCH) = OR R@ ['] (DO) = OR R@ ['] (?DO) = OR
  R@ ['] (LOOP) = OR R> ['] (+LOOP) = OR IF CELL+ THEN ;
\ Tambem acha o fim de verdade: o EXIT que nenhum desvio pula. Depois dele
\ pode vir codigo sem nome (:NONAME), que nao e desta palavra.
VARIABLE (SB-TARGET)     \ o destino mais adiante visto ate aqui
: (SB-TARGET!)  ( destino -- )  (SB-TARGET) @ MAX (SB-TARGET) ! ;
: (SEE-NOTE)  ( fim inicio -- fim' )  0 (SB-N) !  0 (SB-TARGET) !
  BEGIN 2DUP > WHILE
    DUP @ ['] EXIT = OVER (SB-TARGET) @ < 0= AND IF NIP CELL+ EXIT THEN
    DUP @ ['] (DO) = OVER @ ['] (?DO) = OR IF DUP CELL+ @ (SB-TARGET!) THEN
    DUP @ ['] (BRANCH) = OVER @ ['] (0BRANCH) = OR IF
      DUP DUP CELL+ @  DUP (SB-TARGET!)  OVER @ ['] (0BRANCH) = IF 1 ELSE 2 THEN
      >R 2DUP U< 0= IF R> 2 + ELSE R> THEN (SB+)
    THEN (SEE-NEXT)
  REPEAT DROP ;
\ IF que cai logo depois de um ELSE: quem fecha e o ELSE. IF que cai logo
\ depois de um desvio para tras: e um WHILE, e o desvio e o REPEAT.
: (SEE-LINK)  ( -- )
  (SB-N) @ 0 ?DO (SB-KIND) I (SB@) 1 = IF
    (SB-N) @ 0 ?DO (SB-FROM) I (SB@) 2 CELLS + (SB-TO) J (SB@) = IF
      (SB-KIND) I (SB@) 2 = (SB-FROM) I (SB@) (SB-FROM) J (SB@) > AND IF FALSE (SB-THEN) J (SB) ! THEN
      (SB-KIND) I (SB@) 4 = (SB-TO) I (SB@) (SB-FROM) J (SB@) > 0= AND IF
        5 (SB-KIND) I (SB) !  6 (SB-KIND) J (SB) !  FALSE (SB-THEN) J (SB) ! THEN
    THEN LOOP
  THEN LOOP ;
\ BEGIN ... WHILE ... WHILE ... REPEAT ... THEN: o IF de dentro do laco que
\ cai depois do REPEAT tambem e um WHILE (fechado por um THEN)
: (SEE-WHILE2)  ( -- )
  (SB-N) @ 0 ?DO (SB-KIND) I (SB@) 5 = IF
    (SB-N) @ 0 ?DO (SB-KIND) I (SB@) 1 =
      (SB-FROM) I (SB@) (SB-TO) J (SB@) < 0= AND  (SB-FROM) I (SB@) (SB-FROM) J (SB@) < AND
      (SB-TO) I (SB@) (SB-FROM) J (SB@) > AND IF 6 (SB-KIND) I (SB) ! THEN
    LOOP
  THEN LOOP ;
: (SEE-MARKS)  ( ip -- ip )   \ os THEN e os BEGIN que caem aqui
  (SB-N) @ 0 ?DO (SB-THEN) I (SB@) IF (SB-TO) I (SB@) OVER = IF ." THEN " THEN THEN LOOP
  (SB-N) @ 0 ?DO (SB-KIND) I (SB@) DUP 2 > SWAP 6 < AND IF
    (SB-TO) I (SB@) OVER = IF ." BEGIN " THEN THEN LOOP ;
: (SEE-KIND)  ( ip -- tipo | 0 )
  0 SWAP (SB-N) @ 0 ?DO (SB-FROM) I (SB@) OVER = IF NIP (SB-KIND) I (SB@) SWAP THEN LOOP DROP ;
: (.KIND)  ( tipo -- )
  CASE 1 OF ." IF " ENDOF 2 OF ." ELSE " ENDOF 3 OF ." UNTIL " ENDOF
    4 OF ." AGAIN " ENDOF 5 OF ." REPEAT " ENDOF 6 OF ." WHILE " ENDOF ENDCASE ;
: (SEE-TEXT)  ( ip -- )  CELL+ DUP CELL+ SWAP @ TYPE 34 EMIT SPACE ;
: (SEE-ONE)  ( ip -- ip' )
  (SEE-MARKS)
  DUP (SEE-KIND) ?DUP IF (.KIND) (SEE-NEXT) EXIT THEN
  DUP @ >R
  R@ ['] (LIT) = IF DUP CELL+ @ . R> DROP (SEE-NEXT) EXIT THEN
  R@ ['] (S") = IF R> DROP DUP (SEE-NEXT) DUP @ ['] TYPE =     \ S" ... TYPE e o ."
    IF CELL+ SWAP 46 ELSE SWAP 83 THEN EMIT 34 EMIT SPACE (SEE-TEXT) EXIT THEN
  R@ ['] (C") = IF 67 EMIT 34 EMIT SPACE DUP CELL+ COUNT TYPE 34 EMIT SPACE R> DROP (SEE-NEXT) EXIT THEN
  R@ ['] (DO) = IF ." DO " ELSE R@ ['] (?DO) = IF ." ?DO " ELSE
  R@ ['] (LOOP) = IF ." LOOP " ELSE R@ ['] (+LOOP) = IF ." +LOOP " ELSE
  R@ ['] (LEAVE) = IF ." LEAVE " ELSE R@ ['] (DOES>) = IF ." DOES> " ELSE
  R@ (.NAME) THEN THEN THEN THEN THEN THEN
  R> DROP (SEE-NEXT) ;
: SEE  ( "nome" -- )   \ nativa (campo de codigo >= 65536): avisa e mostra o corpo, que continua na RAM
  ' DUP @ DUP 65535 > IF DROP [MSG see_native] (.MSG) 0 THEN
  ?DUP IF NIP 3 < IF [MSG see_created_with_create] (.MSG) ELSE [MSG see_core_primitive] (.MSG) THEN
    CR EXIT THEN
  DUP (NAME) (WORD-END) SWAP
  2DUP CELL+ (SEE-NOTE) ROT DROP SWAP (SEE-LINK) (SEE-WHILE2)
  58 EMIT SPACE DUP (.NAME) CELL+
  BEGIN 2DUP > WHILE
    2DUP CELL+ = OVER @ ['] EXIT = AND IF (SEE-MARKS) 59 EMIT DROP DUP ELSE (SEE-ONE) THEN
  REPEAT 2DROP CR ;

\ ---- blocos: os parametros da placa (o .INI dela) ----
\ Bloco = 1 KB (16 linhas de 64 caracteres) num arquivo; o padrao e
\ blocks.fb na pasta atual (USE troca). O bloco n fica na posicao n*1024.
\ O bloco 0 e o bloco do sistema: o boot o executa por ultimo, ele se le e
\ se edita como os outros, mas nao se carrega com LOAD (padrao ANS), e so
\ e gravado no arquivo depois de testado (ver (BLK0-SAVE)).
\ Um buffer so, tirado do alto da memoria no primeiro BLOCK (quem nao usa
\ blocos nao gasta a RAM). Fora do dicionario de proposito: FORGET, MARKER
\ e RELOAD nao o apagam. Grava so no FLUSH/SAVE-BUFFERS, ou quando outro
\ bloco toma o buffer e este foi marcado com UPDATE.
CREATE (BLK-FILE)  256 ALLOT     \ nome do arquivo (tamanho no 1o byte)
: (BLK-FILE!)  ( a n -- )  255 MIN DUP (BLK-FILE) C! (BLK-FILE) 1+ SWAP MOVE ;
S" blocks.fb" (BLK-FILE!)
VARIABLE (BLK-BUF)     \ endereco do buffer (0 = ainda nao reservado)
VARIABLE (BLK-NUM)     \ bloco que esta no buffer (-1 = nenhum)
-1 (BLK-NUM) !
VARIABLE (BLK-DIRTY)    \ o UPDATE marcou: gravar antes de trocar
VARIABLE (BLK-ID)      \ arquivo aberto agora
VARIABLE (BLK-LEVEL)   \ LOAD dentro de LOAD
VARIABLE BLK           \ bloco sendo carregado pelo LOAD (0 = nenhum)
VARIABLE SCR           \ ultimo bloco mostrado pelo LIST
\ buffer de 1 KB + 8 linhas de 64 (uma por nivel de LOAD) + 1 KB onde o
\ texto do bloco 0 roda (no teste antes de gravar e no boot)
: (BLK-RESERVE)  ( -- )  (BLK-BUF) @ 0= IF 1024 8 64 * + 1024 + (RESERVE) (BLK-BUF) ! THEN ;
: (BLK0-COPY)  ( -- a )  (BLK-BUF) @ 1024 + 8 64 * + ;
: (BLK-N?)  ( n -- n )  DUP 0< IF -35 THROW THEN ;
: (BLK-OPEN)  ( -- )
  (BLK-FILE) COUNT R/W BIN OPEN-FILE IF DROP (BLK-FILE) COUNT R/W BIN CREATE-FILE THROW THEN
  (BLK-ID) ! ;
: (BLK-CLOSE)  ( -- )  (BLK-ID) @ CLOSE-FILE THROW ;
: (BLK-SEEK)  ( posicao -- )  0 (BLK-ID) @ REPOSITION-FILE THROW ;
\ o arquivo cresce com espacos ate ter "fim" bytes (o buffer ja tem espacos)
: (BLK-GROW)  ( fim -- )
  (BLK-ID) @ FILE-SIZE THROW DROP
  BEGIN 2DUP > WHILE
    DUP (BLK-SEEK)
    2DUP - 1024 MIN >R (BLK-BUF) @ R@ (BLK-ID) @ WRITE-FILE THROW R> +
  REPEAT 2DROP ;
: (BLK-READ)  ( n -- )
  (BLK-OPEN)  (BLK-BUF) @ 1024 32 FILL
  DUP 1+ 1024 * (BLK-GROW)
  DUP 1024 * (BLK-SEEK)
  (BLK-BUF) @ 1024 (BLK-ID) @ READ-FILE THROW DROP
  (BLK-NUM) !  0 (BLK-DIRTY) !  (BLK-CLOSE) ;
: (BLK-WRITE)  ( a n -- )  \ grava 1 KB, de a, no bloco n do arquivo
  (BLK-OPEN) 1024 * (BLK-SEEK) 1024 (BLK-ID) @ WRITE-FILE THROW (BLK-CLOSE) ;
: (BLK-SAVE-N)  ( -- )  (BLK-BUF) @ (BLK-NUM) @ (BLK-WRITE)  0 (BLK-DIRTY) ! ;
\ o bloco 0 roda linha por linha a partir de uma copia (um LOAD dentro dele
\ pode trocar o buffer). BLK continua 0: ele nao e carregado pelo LOAD.
VARIABLE (BLK0-TESTING)
VARIABLE (BLK0-LINE)
VARIABLE (BLK0-ADDR)    \ onde esta o texto (fora da pilha: o texto pode deixar valores nela)
: (BLK0-RUN)  ( a -- )  (BLK0-ADDR) !
  16 0 DO I 1+ (BLK0-LINE) ! (BLK0-ADDR) @ I 64 * + 64 EVALUATE LOOP ;
: (BLK0-ERROR)  ( codigo -- )  [MSG block_0_line] (.MSG) (BLK0-LINE) @ (.) ." : " (REPORT) ;
: (BLK0-BLANK?)  ( a -- flag )
  TRUE SWAP 1024 0 DO DUP I + C@ 32 > IF NIP FALSE SWAP LEAVE THEN LOOP DROP ;
\ So grava o bloco 0 depois de testar o texto novo na RAM (aplicando os
\ valores). Com erro, ou em branco (seria apagar a configuracao do sistema),
\ recusa: o arquivo fica com o antigo, e o buffer com o texto editado, ainda
\ marcado, para corrigir (EMPTY-BUFFERS desiste da edicao).
: (BLK0-SAVE)  ( -- )
  (BLK0-TESTING) @ IF 0 (BLK-DIRTY) ! EXIT THEN     \ testando: o texto esta na copia
  (BLK-BUF) @ (BLK0-BLANK?) IF -264 THROW THEN
  (BLK-BUF) @ (BLK0-COPY) 1024 MOVE
  TRUE (BLK0-TESTING) !  (BLK0-COPY) ['] (BLK0-RUN) CATCH  FALSE (BLK0-TESTING) !
  ?DUP IF NIP (BLK0-ERROR)
    (BLK-DIRTY) @ (BLK-NUM) @ 0> AND IF (BLK-SAVE-N) THEN
    (BLK0-COPY) (BLK-BUF) @ 1024 MOVE  0 (BLK-NUM) !  -1 (BLK-DIRTY) !  -263 THROW
  THEN
  (BLK0-COPY) 0 (BLK-WRITE)  (BLK-NUM) @ 0= IF 0 (BLK-DIRTY) ! THEN ;
: (BLK-SAVE)  ( -- )
  (BLK-DIRTY) @ (BLK-NUM) @ 0< 0= AND IF
    (BLK-NUM) @ IF (BLK-SAVE-N) ELSE (BLK0-SAVE) THEN
  THEN ;
: BLOCK  ( n -- a )  \ traz o bloco n para a RAM e devolve onde ele esta
  (BLK-N?) (BLK-RESERVE)
  DUP (BLK-NUM) @ = IF DROP (BLK-BUF) @ EXIT THEN
  (BLK-SAVE) (BLK-READ) (BLK-BUF) @ ;
: BUFFER  ( n -- a )  \ como o BLOCK, mas nao le o arquivo (vem com espacos)
  (BLK-N?) (BLK-RESERVE)
  DUP (BLK-NUM) @ = IF DROP (BLK-BUF) @ EXIT THEN
  (BLK-SAVE) (BLK-OPEN) (BLK-BUF) @ 1024 32 FILL DUP 1+ 1024 * (BLK-GROW) (BLK-CLOSE)
  (BLK-NUM) !  0 (BLK-DIRTY) !  (BLK-BUF) @ ;
: UPDATE         ( -- )  (BLK-NUM) @ 0< 0= IF -1 (BLK-DIRTY) ! THEN ;
: SAVE-BUFFERS   ( -- )  (BLK-SAVE) ;
: EMPTY-BUFFERS  ( -- )  -1 (BLK-NUM) !  0 (BLK-DIRTY) ! ;
: FLUSH          ( -- )  SAVE-BUFFERS EMPTY-BUFFERS ;
: USE  ( "arquivo" -- )  FLUSH PARSE-NAME (BLK-FILE!) ;
\ LOAD interpreta o bloco como texto Forth, linha por linha (cada uma com 64
\ caracteres: o \ vale ate o fim dela). Cada linha e copiada antes, porque
\ um LOAD dentro do bloco pode trocar o buffer.
VARIABLE (BLK-LINE)
: (LOAD-LINES)  ( -- )
  16 0 DO
    I 1+ (BLK-LINE) !
    BLK @ BLOCK I 64 * +
    (BLK-BUF) @ 1024 + (BLK-LEVEL) @ 1- 64 * + DUP >R 64 MOVE
    R> 64 EVALUATE
  LOOP ;
\ 0 LOAD e recusado (padrao ANS): o bloco 0 so roda pelo boot
: LOAD  ( n -- )
  DUP 1 < IF -35 THROW THEN  (BLK-LEVEL) @ 8 < 0= IF -262 THROW THEN
  BLK @ >R  BLK !  1 (BLK-LEVEL) +!
  ['] (LOAD-LINES) CATCH
  DUP IF DUP -259 <> OVER -56 <> AND IF [MSG block] (.MSG) BLK @ (.) [MSG line] (.MSG) (BLK-LINE) @ (.) ." : " THEN THEN
  -1 (BLK-LEVEL) +!  R> BLK !  THROW ;
: THRU  ( primeiro ultimo -- )  1+ SWAP ?DO I LOAD LOOP ;
: -TRAILING  ( a n -- a n' )  BEGIN DUP 0> WHILE 2DUP + 1- C@ 32 = WHILE 1- REPEAT THEN ;
: LIST  ( n -- )  DUP SCR !  [MSG block] (.MSG) DUP (.)  BLOCK
  16 0 DO CR I 1+ DUP 10 < IF SPACE THEN (.) SPACE DUP I 64 * + 64 -TRAILING TYPE LOOP DROP CR ;

\ ---- modulos em cadeia (22/11/2026) ----
\ RUN nome: carrega o modulo guardado, roda o MAIN dele e devolve a memoria (chamada:
\ quem chamou continua). CHAIN nome: dentro de um RUN, o modulo atual sai da memoria e
\ o proximo entra no lugar (troca, como as fases de um jogo). Servem no prompt e dentro
\ de uma definicao: : VENCEU  ( placar -- placar )  CHAIN FASE2 ;
\ A pilha de dados passa de um modulo para o outro.
: RUN    ( "nome" -- )  PARSE-NAME STATE @ IF POSTPONE SLITERAL POSTPONE (RUN) ELSE (RUN) THEN ; IMMEDIATE
: CHAIN  ( "nome" -- )  PARSE-NAME STATE @ IF POSTPONE SLITERAL POSTPONE (CHAIN) ELSE (CHAIN) THEN ; IMMEDIATE

\ ---- comandos compactos (a IA no mesmo canal; o receptor esta no nucleo) ----
\ COMPACT-MAX: maior conteudo de um pacote, em bytes (1 a 255). Parametro do
\ bloco 0: 128 TO COMPACT-MAX. Pacote maior e descartado sem resposta.
64 VALUE COMPACT-MAX

\ (BOOT): o boot chama por ultimo; executa o bloco 0 do arquivo de blocos,
\ se ele existir. Nao cria arquivo. Um erro e mostrado e o prompt aparece.
: (BOOT)  ( -- )
  (BLK-FILE) COUNT R/O BIN OPEN-FILE IF DROP EXIT THEN
  DUP FILE-SIZE THROW DROP SWAP CLOSE-FILE THROW  1024 < IF EXIT THEN
  0 BLOCK (BLK0-COPY) 1024 MOVE
  (BLK0-COPY) ['] (BLK0-RUN) CATCH ?DUP IF NIP (BLK0-ERROR) -259 THROW THEN ;

\ ---- 13.BE (09/12/2026): o que a placa faz quando espera (prompt, MS, PAUSE). 0 = nada. ----
\ Guarda um xt; o modulo PEERS poe aqui o atendimento dos vizinhos. Ultima palavra da Base:
\ nao muda o codigo AIA-BYTE de nenhuma palavra anterior.
VARIABLE IDLE-HOOK  0 IDLE-HOOK !
