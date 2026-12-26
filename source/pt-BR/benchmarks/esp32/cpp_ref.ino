// Medicao de referencia em C++ (Arduino-ESP32 3.3.8, -Os padrao do core), 10/11/2026.
// As mesmas rotinas medidas no AIA-FORTH e no MicroPython. "volatile" impede o
// compilador de apagar o laco (sem ele, o laco vazio e a soma somem: 0 ms).
#include <Arduino.h>
volatile int32_t sai;
static int32_t __attribute__((noinline)) laco(int32_t n) { int32_t i; for (i = 0; i < n; i++) { __asm__ volatile(""); } return i; }
static int32_t __attribute__((noinline)) soma(int32_t n) { int32_t s = 0; for (int32_t i = 0; i < n; i++) s += i; return s; }
static int32_t __attribute__((noinline)) fib(int32_t n) { return n < 2 ? n : fib(n - 1) + fib(n - 2); }
static bool __attribute__((noinline)) primo(int32_t n) { if (n < 2) return false; for (int32_t d = 2; d < n; d++) if (n % d == 0) return false; return true; }
static int32_t tab[64];
static void __attribute__((noinline)) enche(void) { for (int32_t i = 0; i < 64; i++) tab[i] = i * i; }
void setup() {
  Serial.begin(115200); delay(1500);
  uint32_t t;
  t = millis(); sai = laco(1000000); Serial.printf("laco %lu\n", millis() - t);
  t = millis(); sai = soma(1000000); Serial.printf("soma %lu %ld\n", millis() - t, (long)sai);
  t = millis(); sai = fib(22); Serial.printf("fib %lu %ld\n", millis() - t, (long)sai);
  t = millis(); int32_t c = 0; for (int32_t i = 0; i < 20000; i++) if (primo(i)) c++; sai = c;
  Serial.printf("primos %lu %ld\n", millis() - t, (long)c);
  t = millis(); for (int k = 0; k < 5000; k++) { enche(); __asm__ volatile("" ::: "memory"); } Serial.printf("tabela %lu %ld\n", millis() - t, (long)tab[63]);
  Serial.printf("heap %lu\n", (unsigned long)ESP.getFreeHeap());
  Serial.println("FIM");
}
void loop() {}
