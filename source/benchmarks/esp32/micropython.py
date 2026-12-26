"""Mede no MicroPython do ESP32 as mesmas rotinas do C++ e do AIA-FORTH (10/11/2026).
Usa o REPL bruto (Ctrl-A): manda o programa, Ctrl-D executa, le a saida.
Uso: python -I medir.py COM3"""
import sys, time, serial

PROG = r'''
import time, gc, micropython
gc.collect()
def r(nome, f, *a):
    gc.collect(); t = time.ticks_ms(); v = f(*a); print(nome, time.ticks_diff(time.ticks_ms(), t), v)

def laco(n):
    for i in range(n): pass
    return n
def soma(n):
    s = 0
    for i in range(n): s += i
    return s
def fib(n): return n if n < 2 else fib(n-1) + fib(n-2)
def primo(n):
    if n < 2: return False
    for d in range(2, n):
        if n % d == 0: return False
    return True
def primos(m):
    c = 0
    for i in range(m):
        if primo(i): c += 1
    return c
tab = [0]*64
def tabela(k):
    for j in range(k):
        for i in range(64): tab[i] = i*i
    return tab[63]

@micropython.native
def laco_n(n):
    for i in range(n): pass
    return n
@micropython.native
def soma_n(n):
    s = 0
    for i in range(n): s += i
    return s
@micropython.native
def fib_n(n): return n if n < 2 else fib_n(n-1) + fib_n(n-2)
@micropython.native
def primo_n(n):
    if n < 2: return False
    for d in range(2, n):
        if n % d == 0: return False
    return True
@micropython.native
def primos_n(m):
    c = 0
    for i in range(m):
        if primo_n(i): c += 1
    return c
@micropython.native
def tabela_n(k):
    for j in range(k):
        for i in range(64): tab[i] = i*i
    return tab[63]

@micropython.viper
def laco_v(n: int) -> int:
    i = 0
    while i < n: i += 1
    return i
@micropython.viper
def soma_v(n: int) -> int:
    s = 0; i = 0
    while i < n:
        s += i; i += 1
    return s
@micropython.viper
def fib_v(n: int) -> int:
    if n < 2: return n
    return int(fib_v(n-1)) + int(fib_v(n-2))
@micropython.viper
def primos_v(m: int) -> int:
    c = 0; i = 2
    while i < m:
        d = 2; p = 1
        while d < i:
            if i % d == 0:
                p = 0; break
            d += 1
        c += p; i += 1
    return c
buf = bytearray(256)
@micropython.viper
def tabela_v(k: int) -> int:
    p = ptr32(buf); j = 0
    while j < k:
        i = 0
        while i < 64:
            p[i] = i*i; i += 1
        j += 1
    return p[63]

r('laco', laco, 1000000); r('soma', soma, 1000000); r('fib', fib, 22); r('primos', primos, 20000); r('tabela', tabela, 5000)
r('laco_native', laco_n, 1000000); r('soma_native', soma_n, 1000000); r('fib_native', fib_n, 22); r('primos_native', primos_n, 20000); r('tabela_native', tabela_n, 5000)
r('laco_viper', laco_v, 1000000); r('soma_viper', soma_v, 1000000); r('fib_viper', fib_v, 22); r('primos_viper', primos_v, 20000); r('tabela_viper', tabela_v, 5000)
gc.collect(); print('memoria_livre', gc.mem_free())
import sys; print('versao', sys.version, sys.implementation)
print('FIM')
'''

s = serial.Serial(sys.argv[1] if len(sys.argv) > 1 else 'COM3', 115200, timeout=0.2)
s.dtr = False; s.rts = True; time.sleep(0.1); s.rts = False
time.sleep(3); s.read(5000)
s.write(b'\r\x03\x03'); time.sleep(0.3); s.write(b'\x01'); time.sleep(0.5); s.read(5000)
s.write(PROG.encode()); time.sleep(0.5); s.write(b'\x04')
r = b''; t = time.time()
while time.time() - t < 400 and b'FIM' not in r:
    r += s.read(500)
print(r.decode('latin-1'))
s.write(b'\x02')
