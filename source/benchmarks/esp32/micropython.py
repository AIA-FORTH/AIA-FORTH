"""Measures in the ESP32 MicroPython the same routines as in C++ and AIA-FORTH (10 Nov 2026).
Uses the raw REPL (Ctrl-A): sends the program, Ctrl-D runs it, reads the output.
Usage: python -I micropython.py COM3"""
import sys, time, serial

PROG = r'''
import time, gc, micropython
gc.collect()
def r(name, f, *a):
    gc.collect(); t = time.ticks_ms(); v = f(*a); print(name, time.ticks_diff(time.ticks_ms(), t), v)

def empty_loop(n):
    for i in range(n): pass
    return n
def sum_to(n):
    s = 0
    for i in range(n): s += i
    return s
def fib(n): return n if n < 2 else fib(n-1) + fib(n-2)
def is_prime(n):
    if n < 2: return False
    for d in range(2, n):
        if n % d == 0: return False
    return True
def primes(m):
    c = 0
    for i in range(m):
        if is_prime(i): c += 1
    return c
tab = [0]*64
def table(k):
    for j in range(k):
        for i in range(64): tab[i] = i*i
    return tab[63]

@micropython.native
def empty_loop_n(n):
    for i in range(n): pass
    return n
@micropython.native
def sum_to_n(n):
    s = 0
    for i in range(n): s += i
    return s
@micropython.native
def fib_n(n): return n if n < 2 else fib_n(n-1) + fib_n(n-2)
@micropython.native
def is_prime_n(n):
    if n < 2: return False
    for d in range(2, n):
        if n % d == 0: return False
    return True
@micropython.native
def primes_n(m):
    c = 0
    for i in range(m):
        if is_prime_n(i): c += 1
    return c
@micropython.native
def table_n(k):
    for j in range(k):
        for i in range(64): tab[i] = i*i
    return tab[63]

@micropython.viper
def empty_loop_v(n: int) -> int:
    i = 0
    while i < n: i += 1
    return i
@micropython.viper
def sum_to_v(n: int) -> int:
    s = 0; i = 0
    while i < n:
        s += i; i += 1
    return s
@micropython.viper
def fib_v(n: int) -> int:
    if n < 2: return n
    return int(fib_v(n-1)) + int(fib_v(n-2))
@micropython.viper
def primes_v(m: int) -> int:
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
def table_v(k: int) -> int:
    p = ptr32(buf); j = 0
    while j < k:
        i = 0
        while i < 64:
            p[i] = i*i; i += 1
        j += 1
    return p[63]

r('empty_loop', empty_loop, 1000000); r('sum_to', sum_to, 1000000); r('fib', fib, 22); r('primes', primes, 20000); r('table', table, 5000)
r('empty_loop_native', empty_loop_n, 1000000); r('sum_to_native', sum_to_n, 1000000); r('fib_native', fib_n, 22); r('primes_native', primes_n, 20000); r('table_native', table_n, 5000)
r('empty_loop_viper', empty_loop_v, 1000000); r('sum_to_viper', sum_to_v, 1000000); r('fib_viper', fib_v, 22); r('primes_viper', primes_v, 20000); r('table_viper', table_v, 5000)
gc.collect(); print('free_memory', gc.mem_free())
import sys; print('version', sys.version, sys.implementation)
print('END')
'''

s = serial.Serial(sys.argv[1] if len(sys.argv) > 1 else 'COM3', 115200, timeout=0.2)
s.dtr = False; s.rts = True; time.sleep(0.1); s.rts = False
time.sleep(3); s.read(5000)
s.write(b'\r\x03\x03'); time.sleep(0.3); s.write(b'\x01'); time.sleep(0.5); s.read(5000)
s.write(PROG.encode()); time.sleep(0.5); s.write(b'\x04')
r = b''; t = time.time()
while time.time() - t < 400 and b'END' not in r:
    r += s.read(500)
print(r.decode('latin-1'))
s.write(b'\x02')
