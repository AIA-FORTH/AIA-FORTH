// Reference measurement in C++ (Arduino-ESP32 3.3.8, the core's default -Os), 10 Nov 2026.
// The same routines measured in AIA-FORTH and in MicroPython. "volatile" keeps the
// compiler from removing the loop (without it, the empty loop and the sum vanish: 0 ms).
#include <Arduino.h>
volatile int32_t result;
static int32_t __attribute__((noinline)) empty_loop(int32_t n) { int32_t i; for (i = 0; i < n; i++) { __asm__ volatile(""); } return i; }
static int32_t __attribute__((noinline)) sum(int32_t n) { int32_t s = 0; for (int32_t i = 0; i < n; i++) s += i; return s; }
static int32_t __attribute__((noinline)) fib(int32_t n) { return n < 2 ? n : fib(n - 1) + fib(n - 2); }
static bool __attribute__((noinline)) is_prime(int32_t n) { if (n < 2) return false; for (int32_t d = 2; d < n; d++) if (n % d == 0) return false; return true; }
static int32_t tab[64];
static void __attribute__((noinline)) fill(void) { for (int32_t i = 0; i < 64; i++) tab[i] = i * i; }
void setup() {
  Serial.begin(115200); delay(1500);
  uint32_t t;
  t = millis(); result = empty_loop(1000000); Serial.printf("empty_loop %lu\n", millis() - t);
  t = millis(); result = sum(1000000); Serial.printf("sum %lu %ld\n", millis() - t, (long)result);
  t = millis(); result = fib(22); Serial.printf("fib %lu %ld\n", millis() - t, (long)result);
  t = millis(); int32_t c = 0; for (int32_t i = 0; i < 20000; i++) if (is_prime(i)) c++; result = c;
  Serial.printf("primes %lu %ld\n", millis() - t, (long)c);
  t = millis(); for (int k = 0; k < 5000; k++) { fill(); __asm__ volatile("" ::: "memory"); } Serial.printf("table %lu %ld\n", millis() - t, (long)tab[63]);
  Serial.printf("heap %lu\n", (unsigned long)ESP.getFreeHeap());
  Serial.println("END");
}
void loop() {}
