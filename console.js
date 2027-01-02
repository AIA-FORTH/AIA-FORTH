// AIA-FORTH no navegador: a conversa com a placa.
// E o mesmo protocolo do editor/console/aia_console.py (o editor em Python), passado para JavaScript:
// cada linha vai com CR LF e a resposta termina em "ok" ou num erro "(-13)". As perguntas da pilha e do
// SEE vao escondidas (a resposta nao aparece no terminal) e nunca no meio de uma definicao ou de um
// MODULE aberto. O editor nao decide nada lendo frase da placa: olha as marcas neutras (ESC ] 777 ...).
//
// Os textos da placa sao tratados como bytes: cada caractere de uma string daqui e um byte (latin-1),
// como os bytes do Python. Dois caminhos ate a placa, o mesmo console:
//   TransporteSerial  o cabo USB, pela Web Serial do Chrome e do Edge (1.500.000 baud)
//   TransportePonte   a ponte de teste (editor/web/teste/ponte.py), pela rede local do proprio PC
'use strict';

const ESPERA = 120;                    // segundos sem resposta antes de desistir
const BAUD = 1500000;                  // a velocidade do firmware (DEFINICOES 6.1)
const BANNER = 'AIA-FORTH 0.1';        // a placa (re)comecou

const FIM = /(ok|\(-?\d+\))[ \t\n\r\f\v]*$/;          // cada linha termina em "ok" ou num erro "(-13)"
const ERRO = /\((-?\d+)\)[ \t\n\r\f\v]*$/;
// 01/01/2027: a resposta chega aos pedacos, e o texto de um modulo pode ter "(0)" ou "ok" bem onde um pedaco acaba. Por isso
// o fim se reconhece pela forma exata que a placa escreve: " ok" e fim de linha, ou "palavra ? mensagem (-13)" e fim de linha.
const FIM_ERRO = /\? ?[^\n]*\(-?\d+\)[ \t\r]*\n\s*$/, FIM_LINHA = / ok[ \t\r]*\n\s*$/;
const FIM_DUMP = /(?:^|\n)[ \t\r]*ok[ \t\r]*\n\s*$/;     // o DUMP mostra o texto ao lado dos numeros: o "ok" vem sozinho na linha
const acabou = r => { r = r.slice(-400); return FIM_LINHA.test(r) || FIM_ERRO.test(r); };
const acabouDump = r => { r = r.slice(-400); return FIM_DUMP.test(r) || FIM_ERRO.test(r); };
// LIST-MODULE: o texto vai do MODULE ao END-MODULE; o erro e uma linha so, a resposta inteira.
const acabouModulo = r => {
  if (FIM_TEXTO.test(r.slice(-300).replace(/\r/g, '')) && /\n[ \t\r]*$/.test(r.slice(-20))) return true;
  const t = texto(r).trim();
  return FIM_ERRO.test(r.slice(-400)) && !t.includes('\n') && !/^MODULE\s/.test(t);
};
const fimDe = linha => /^\s*LIST-MODULE\s+\S+\s*$/i.test(linha) ? acabouModulo : /\bDUMP\s*$/i.test(linha) ? acabouDump : acabou;
const PILHA = /<(-?\d+)>\s*([\s\S]*?)\s*ok\s*$/;
const MARCA_PAROU = '\x1b]777;aia:parou\x07', MARCA_SAIU = '\x1b]777;aia:saiu\x07', MARCA_PARADO = '\x1b]777;aia:parado\x07';
const TELA = /\x1b\]777;aia:tela;([^\x07]*)\x07/y;   // tela virtual (modulo SCREEN), em texto
const CONTROLE = /\x1b\][^\x07]*\x07|\x1b\[[0-9;?]*[A-Za-z]/g;   // marcas e cores: nao vao para o terminal

// 10/12/2026: o ESP-Mosaico (ESP32-S31) tem o AIA-FORTH dentro do firmware da Espressif. O cabo USB cai no
// console "app>" do firmware, e o Forth roda pelo comando "forth <texto>" (cap_aia_forth, cmd_forth). O
// console separa a linha em palavras (esp_console_split_argv): espaco separa, e \ e " sao especiais. Por isso
// cada \, " e espaco vai com uma \ na frente: o texto chega inteiro, como uma palavra so. O console tambem
// devolve cada letra (eco), pula os caracteres de controle (o TAB vira espaco aqui) e joga fora as letras
// com acento. A linha inteira cabe em 511 letras (max_cmdline_length 512).
const PROMPT_MOSAICO = /(?:^|\n)app> *$/;
// 11/12/2026: o firmware escreve os avisos dele (ESP_LOG) no mesmo cabo, a qualquer hora, por exemplo
// "I (10994629) mosaico_module_mgr: Module claimed...". Saem da resposta do Forth e vao em cinza depois dela.
const LOG_IDF = /^[EWIDV] \(\d+\) [^\s:]+:/;
const LINHA_MOSAICO = 500;
const MOSAICO = 'ESP-Mosaico';

const agora = () => performance.now() / 1000;
const escapa = s => s.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
// "forth" sem texto so recolhe a saida: por isso a linha em branco vai como um espaco (23/12/2026)
const argMosaico = s => (s.replace(/[\x00-\x1f\x7f]/g, ' ') || ' ').replace(/[\\" ]/g, '\\$&');
const cabeNoMosaico = s => new TextEncoder().encode('forth ' + argMosaico(s)).length <= LINHA_MOSAICO;
// o que o firmware poe no fim da resposta (cap_aia_forth.c); as mesmas regras do editor/console/mosaico.py
const AINDA_RODANDO = /\n?\[still running(?: after \d+ ms; use aia_forth_stop)?\]\s*$/;
const RODANDO_ANTES = /\n?\[AIA-FORTH is still running a previous program; use aia_forth_stop\]\s*$/;
const SAIDA_CORTADA = /\n?\[the beginning of the output was lost\]/;
const RECUSOU = /(?:^|\n)Error: AIA-FORTH is (?:not running|busy)[^\n]*\s*$/;

const FIM_TEXTO = /END-MODULE[^\n]*\n\s*ok\s*$/i;       // fim do LIST-MODULE
const LOG_BLOCO_0 = 'block0.log', LINHAS_LOG = 10;     // na placa: uma linha por gravacao do bloco 0, so as ultimas
const LINHAS_BLOCO = 16, COLUNAS_BLOCO = 64;
const LINHA_BLOCO = /^[^:?\n]*?\d+[^:?\n]*?(\d+): /m;   // "<bloco> 2 <linha> 3: ..." em qualquer lingua
const MODULO_FORA = /^[ \r]*(\S+) \((?!\d+ )[^)\n]*\)/gm;  // "VELO (<guardado, fora da memoria>)"
const MODULO_LISTA = /(\S+) \((\d+) [^)\n]*\)/g;       // "VELO (6 <palavras>)" em qualquer lingua
const ABORTA = '(EDITOR-ABORT)';       // palavra que nao existe: o erro -13 desfaz a definicao e o modulo abertos
const semFim = s => s.replace(/\s+$/, '');

function utf8(s) {                     // os bytes (latin-1, como chegam) lidos como UTF-8
  try { return new TextDecoder('utf-8', { fatal: true }).decode(textoParaBytes(s)); } catch (e) { return s; }
}

function bytesParaTexto(u8) {
  let s = '';
  for (let i = 0; i < u8.length; i += 8192) s += String.fromCharCode.apply(null, u8.subarray(i, i + 8192));
  return s;
}

function textoParaBytes(s) {           // latin-1; o que nao cabe vira "?" (como o "replace" do Python)
  const u = new Uint8Array(s.length);
  for (let i = 0; i < s.length; i++) { const c = s.charCodeAt(i); u[i] = c < 256 ? c : 63; }
  return u;
}

// ---------------------------------------------------------------- tela virtual (modulo SCREEN)
// 23/11: ordens binarias, no estilo do AIA-BYTE. Um byte de 1 a 5 (que texto nunca tem) diz a ordem; os
// dados vem em bytes com o bit 7 ligado (7 bits uteis cada): um byte perdido nao desalinha o resto.
//   1 rect : A(3) B(3)   A = x | y<<9 | cor<<17   B = w | h<<9
//   2 clear: cor(1)      3 show       5 beep: hz(3) ms(2)
//   4 text : A(3) n(1) e n letras
const INICIO = /[\x01-\x05\x1b]/g;
const TAM = { 1: 6, 2: 1, 3: 0, 5: 5 };
const PREFIXO_TELA = '\x1b]777;aia:tela;';

function num7(d, i, n) {
  let v = 0;
  for (let k = 0; k < n; k++) v |= (d.charCodeAt(i + k) & 127) << (7 * k);
  return v;
}

// Tira as ordens da tela do que a placa mandou. Devolve [o resto, as ordens em texto, o fim partido].
function separaTela(b) {
  const out = [], ordens = [];
  let i = 0;
  const n = b.length;
  while (i < n) {
    INICIO.lastIndex = i;
    const m = INICIO.exec(b);
    if (!m) { out.push(b.slice(i)); break; }
    const j = m.index;
    out.push(b.slice(i, j));
    const c = b.charCodeAt(j);
    if (c === 0x1b) {
      TELA.lastIndex = j;
      const t = TELA.exec(b);
      if (t) { ordens.push(t[1]); i = TELA.lastIndex; continue; }
      if (n - j < 300 && b.indexOf('\x07', j) < 0 && PREFIXO_TELA.startsWith(b.slice(j, j + PREFIXO_TELA.length)))
        return [out.join(''), ordens, b.slice(j)];        // ordem de texto partida: espera o resto
      out.push('\x1b'); i = j + 1; continue;
    }
    let tam = TAM[c];
    if (tam === undefined) tam = j + 4 < n ? 4 + (b.charCodeAt(j + 4) & 127) : null;   // texto: o tamanho no 4o byte
    const fim = j + 1 + (tam !== null ? tam : 4);
    let quebrada = false;
    for (let k = j + 1; k < Math.min(fim, n); k++) if (b.charCodeAt(k) < 0x80) { quebrada = true; break; }
    if (quebrada) { i = j + 1; continue; }                 // some so o byte da ordem
    if (tam === null || fim > n) return [out.join(''), ordens, b.slice(j)];   // partida: espera o resto
    if (c === 1) {
      const a = num7(b, j + 1, 3), q = num7(b, j + 4, 3);
      ordens.push(`rect;${(a >> 17) & 15};${(q >> 9) & 255};${q & 511};${(a >> 9) & 255};${a & 511}`);
    } else if (c === 2) ordens.push(`clear;${b.charCodeAt(j + 1) & 15}`);
    else if (c === 3) ordens.push('show');
    else if (c === 5) ordens.push(`beep;${num7(b, j + 4, 2)};${num7(b, j + 1, 3)}`);
    else {
      const a = num7(b, j + 1, 3);
      let letras = '';
      for (let k = j + 5; k < fim; k++) letras += String.fromCharCode(b.charCodeAt(k) & 127);
      ordens.push(`text;${(a >> 17) & 15};${(a >> 9) & 255};${a & 511};${letras}`);
    }
    i = fim;
  }
  return [out.join(''), ordens, ''];
}

function texto(b) {
  return separaTela(b)[0].replace(CONTROLE, '').replace(/\r\n/g, '\n').replace(/\r/g, '');
}

// ---------------------------------------------------------------- as marcas do boot parado (13.Y)
// O editor olha as marcas neutras do firmware; os textos dos arquivos de lingua ficam so para firmware
// antigo, sem as marcas (como no aia_console.py).
function umaDe(...chaves) {
  const r = [];
  for (const k of chaves) for (const s of daPlaca(k)) { const t = s.trim(); if (t) r.push(t); }
  return r;
}
function alternativas(...chaves) {
  const a = umaDe(...chaves).map(escapa);
  return a.length ? a.join('|') : '(?!)';             // nenhuma: nunca casa
}
let PAROU, SAIU_PARADO, FIM_PARADO, LEMBRA_PARADO;
function preparaMarcas() {
  PAROU = [MARCA_PAROU, ...umaDe('boot_stopped_at_module')];
  SAIU_PARADO = [MARCA_SAIU, ...umaDe('continuing_without', 'boot_stopped_the_other_modules_and_block_0_were_not_loaded',
                                      'no_answer_boot_continues_without_module')];
  FIM_PARADO = new RegExp('(' + escapa(MARCA_PARADO) + '|' + escapa(MARCA_SAIU) + '|' + alternativas('boot_stopped_c_continues_s_stops') +
                          '|(?:' + alternativas('continuing_without', 'boot_stopped_the_other_modules_and_block_0_were_not_loaded') +
                          ')[^\\n]*)[ \\t\\n\\r\\f\\v]*$');
  LEMBRA_PARADO = new RegExp('(?:' + alternativas('boot_stopped_c_continues_s_stops') + '|' + escapa(MARCA_PARADO) + ')');
}

// ---------------------------------------------------------------- o que chega da porta

// Guarda o que chegou ate o console ler. le() devolve tudo o que ja chegou; sem nada, espera o primeiro
// pedaco ate 50 ms (como o Placa.le do Python).
class Entrada {
  constructor() { this.partes = []; this.acorda = null; this.erro = null; }
  poe(u8) {
    if (u8.length) this.partes.push(bytesParaTexto(u8));
    this._acorda();
  }
  falhou(e) { this.erro = e; this._acorda(); }
  _acorda() { const f = this.acorda; this.acorda = null; if (f) f(); }
  async le(ms = 50) {
    if (!this.partes.length && !this.erro) {
      await new Promise(res => {
        const t = setTimeout(() => { if (this.acorda === f) this.acorda = null; res(); }, ms);
        const f = () => { clearTimeout(t); res(); };
        this.acorda = f;
      });
    }
    if (this.partes.length) { const s = this.partes.join(''); this.partes = []; return s; }
    if (this.erro) throw this.erro;
    return '';
  }
}

// 01/12/2026: a Nano RP2040 Connect (USB do proprio chip) so manda texto com o DTR ligado, e o DTR nao a
// reinicia. No ESP32 e no C3, DTR e RTS ficam desligados (reiniciariam a placa).
const VIDS_DTR = [0x2341, 0x2E8A];        // Arduino (Nano RP2040 Connect) e Raspberry Pi (RP2040)

class TransporteSerial {
  constructor(porta) { this.porta = porta; this.entrada = new Entrada(); this.placa = true; this.fechando = false; }

  async abre(baud = BAUD) {
    const info = this.porta.getInfo();
    await this.porta.open({ baudRate: baud, bufferSize: 65536 });
    try {
      if (VIDS_DTR.includes(info.usbVendorId)) await this.porta.setSignals({ dataTerminalReady: true });
      else {
        // O navegador abre a porta com DTR e RTS ligados. Na ESP32 (circuito de reset do CP210x), RTS
        // ligado com DTR desligado poe o EN em zero e reinicia a placa: por isso o RTS sai primeiro.
        await this.porta.setSignals({ requestToSend: false });
        await this.porta.setSignals({ dataTerminalReady: false });
      }
    } catch (e) { /* porta sem esses sinais: segue */ }
    this.escritor = this.porta.writable.getWriter();
    this.lendo = this._le();
  }

  async _le() {
    while (this.porta.readable && !this.fechando) {
      this.leitor = this.porta.readable.getReader();
      try {
        for (;;) {
          const { value, done } = await this.leitor.read();
          if (done) break;
          if (value) this.entrada.poe(value);
        }
      } catch (e) {
        // erros de leitura (byte com defeito) deixam a porta aberta; sem porta (cabo tirado) e queda
        if (!this.porta.readable && !this.fechando) this.entrada.falhou(e);
      } finally {
        try { this.leitor.releaseLock(); } catch (e) { /* ja solto */ }
      }
    }
    if (!this.fechando) this.entrada.falhou(new Error('USB'));
  }

  async escreve(u8) { this.mandando = (this.mandando || 0) + 1; try { await this.escritor.write(u8); } finally { this.mandando--; } }
  le() { return this.entrada.le(); }

  async fecha() {
    this.fechando = true;
    // 31/12/2026: se a placa parou de ler, a ultima escrita nunca termina e o close esperava por ela para sempre, com a
    // porta presa. Passados 300 ms, essa escrita e descartada; e nenhum passo daqui espera mais de 2 s.
    const ate = (p, ms) => Promise.race([Promise.resolve(p).catch(() => {}), new Promise(r => setTimeout(r, ms))]);
    for (let i = 0; i < 6 && this.mandando; i++) await new Promise(r => setTimeout(r, 50));
    if (this.mandando) await ate((async () => this.escritor.abort())(), 2000);
    if (this.leitor) await ate((async () => this.leitor.cancel())(), 2000);
    await ate(this.lendo, 2000);
    try { this.escritor.releaseLock(); } catch (e) { /* ja solto */ }
    await ate((async () => this.porta.close())(), 2000);
  }
}

// A ponte de teste: o ponte.py abre a COM (ou o aia-forth.exe) e passa os bytes por HTTP. So para testar
// o editor sem a escolha da porta do navegador; o usuario usa o cabo USB (TransporteSerial).
class TransportePonte {
  constructor(alvo) {
    this.alvo = alvo; this.entrada = new Entrada(); this.placa = alvo !== 'pc'; this.fechando = false;
    this.q = '?alvo=' + encodeURIComponent(alvo);       // 10/12/2026: uma placa por aba, varias ao mesmo tempo
  }
  async abre() {
    const r = await fetch('/ponte/abre' + this.q, { method: 'POST' });
    if (!r.ok) { const e = new Error(await r.text()); e.name = r.status === 409 ? 'NetworkError' : 'Error'; throw e; }
    this.lendo = this._le();
  }
  async _le() {
    while (!this.fechando) {
      try {
        const r = await fetch('/ponte/le' + this.q);
        if (!r.ok) throw new Error(await r.text());
        this.entrada.poe(new Uint8Array(await r.arrayBuffer()));
      } catch (e) { if (!this.fechando) this.entrada.falhou(e); return; }
    }
  }
  async escreve(u8) { await fetch('/ponte/escreve' + this.q, { method: 'POST', body: u8 }); }
  le() { return this.entrada.le(); }
  async fecha() { this.fechando = true; try { await fetch('/ponte/fecha' + this.q, { method: 'POST' }); } catch (e) { /* ja fechada */ } }
}

// ---------------------------------------------------------------- estado do interpretador

// Acompanha, pelo texto enviado, se o Forth ficou compilando ou com um MODULE aberto. E aproximado, mas
// basta para nao fazer pergunta escondida na hora errada.
class Rastro {
  constructor() { this.compilando = false; this.modulo = false; }
  linha(s) {
    const p = s.split(/\s+/).filter(x => x);
    let i = 0;
    while (i < p.length) {
      const w = p[i].toUpperCase(); i++;
      if (w === '\\') break;
      if (w === '(' || w === '.(') { while (i < p.length && !p[i - 1].endsWith(')')) i++; continue; }
      if (Rastro.ATE_ASPAS.has(w)) { while (i < p.length && !p[i].endsWith('"')) i++; i++; continue; }
      if (w === ':' || w === ':NONAME') { this.compilando = true; if (w === ':') i++; continue; }
      if (w === ';' || w === '[') { this.compilando = false; continue; }
      if (w === ']') { this.compilando = true; continue; }
      if (w === 'MODULE' && !this.compilando) { this.modulo = true; i++; continue; }
      if (w === 'END-MODULE' && !this.compilando) { this.modulo = false; continue; }
      if (Rastro.LEEM_NOME.has(w)) i++;
    }
  }
  erro() { this.compilando = false; this.modulo = false; }   // um erro volta ao interpretador e aborta o modulo
  livre() { return !(this.compilando || this.modulo); }
}
Rastro.LEEM_NOME = new Set(['CHAR', '[CHAR]', "'", "[']", 'POSTPONE', 'VARIABLE', 'CONSTANT', 'VALUE', 'CREATE', 'DEFER',
  'TO', 'IS', 'SEE', 'MARKER', 'FORGET', 'INSTALL', 'UNINSTALL', 'RELOAD', 'COMPILE-NATIVE', 'OVERLAY', 'BUFFER:', 'INCLUDE']);
Rastro.ATE_ASPAS = new Set(['."', 'S"', 'C"', 'ABORT"', 'S\\"']);

// ---------------------------------------------------------------- o console

class Console {
  constructor(alvo, emite) {
    this.alvo = alvo;
    this.emite = emite;                // cada evento vai para a janela: {ev: "saida", texto: ...}
    this.rastro = new Rastro();
    this.vigiadas = [];
    this.parar = false;
    this.devendo = false;              // uma palavra interrompida ainda vai mandar o "ok" dela
    this.bootParado = false;           // 13.Y: a placa parou o boot e esta perguntando
    this.janela = '';                  // o fim do que chegou, para achar marcas partidas
    this.posBoot = null;               // a placa reiniciou: atualizar o estado quando acalmar
    this.ultimo = 0;                   // quando chegou o ultimo byte fora de hora
    this.restoDev = '';                // o que chegou depois do Parar (espera o "ok")
    this.restoCtl = '';                // uma marca partida entre duas leituras da porta
    this.querLingua = false;           // a placa reiniciou, ou estava parada: perguntar de novo
    this.mosaico = false;              // o console "app>" do ESP-Mosaico (descobre)
    this.dec = new TextDecoder('utf-8');
    this.avisouAcento = false;
    this.cortada = false;              // Mosaico: a ultima resposta perdeu o comeco (mais de 16 KB)
    this.avisouOcupada = false;
    this.semPacotes = false;           // COMPACT-OFF mandado por causa de acentos (ver _acentos)
    this.abortar = false;              // um modulo ficou pela metade na placa: desfazer quando ela responder
    this.logs = [];                    // Mosaico: linhas de log do firmware tiradas da ultima resposta
  }

  tx(b) {                              // o que vai para o terminal, aos pedacos
    b = this.restoCtl + b; this.restoCtl = '';
    const [resto0, ordens, resto] = separaTela(b);
    b = resto0;
    if (resto) this.restoCtl = resto;
    else {
      const i = b.lastIndexOf('\x1b');
      if (i >= 0 && b.length - i < 300) {
        CONTROLE.lastIndex = 0;
        const m = new RegExp(CONTROLE.source, 'y'); m.lastIndex = i;
        if (!m.test(b)) { this.restoCtl = b.slice(i); b = b.slice(0, i); }
      }
    }
    for (const o of ordens) this.emite({ ev: 'tela', cmd: o });
    if (this.mosaico) return this.dec.decode(textoParaBytes(texto(b)), { stream: true });   // o Mosaico fala UTF-8
    return texto(b);
  }

  // no Mosaico, nao: o console dele guardaria a letra e ela grudaria no proximo comando
  async tecla(b) { if (!this.mosaico) await this.alvo.escreve(textoParaBytes(b)); }   // tecla da tela virtual: direto para a placa

  _olha(b) {                           // reinicio, boot parado (13.Y) e a saida dele
    this.janela = (this.janela + b).slice(-400);
    if (this.janela.includes(BANNER)) {
      this.rastro = new Rastro(); this.devendo = this.bootParado = this.semPacotes = false;
      this.posBoot = agora();
      this.janela = this.janela.slice(this.janela.lastIndexOf(BANNER) + BANNER.length);
    }
    for (const marca of PAROU) {
      if (this.janela.includes(marca)) {
        this.bootParado = true; this.rastro = new Rastro();
        this.janela = this.janela.slice(this.janela.lastIndexOf(marca) + marca.length);
      }
    }
    if (this.bootParado && SAIU_PARADO.some(m => this.janela.includes(m))) { this.bootParado = false; this.janela = ''; }
  }

  livre() { return this.rastro.livre() && !this.bootParado && !this.devendo; }

  async _sobra() {                     // o que chegou fora de hora vai para o terminal
    let b = await this.alvo.le();
    while (b) {
      this.emite({ ev: 'saida', texto: this.tx(b) }); this._olha(b);
      b = await this.alvo.le();
    }
  }

  // Entre um pedido e outro: le a porta e mostra na hora o que a placa escrever sozinha (o boot depois
  // de um reset, a pergunta da 13.Y, avisos).
  async ocioso() {
    const b = await this.alvo.le();
    if (b) {
      this.emite({ ev: 'saida', texto: this.tx(b) }); this._olha(b); this.ultimo = agora();
      if (this.devendo) {
        this.restoDev = (this.restoDev + b).slice(-4096);
        if (acabou(this.restoDev)) this.devendo = false;   // o "ok" da palavra interrompida
      }
      return;
    }
    if (this.abortar && !this.devendo && !this.bootParado) await this._aborta();
    if (this.posBoot && agora() - this.ultimo > 1.5 && !this.bootParado) {
      this.posBoot = null;
      await this.estado();             // a placa voltou ao comeco: pilha vazia
      await this.lingua();             // e pode ter outra lingua
    } else if (this.querLingua && this.livre()) await this.lingua();
  }

  // O Parar so deixa de esperar: a placa termina a palavra sozinha e manda o "ok" dela. Antes da
  // proxima linha, espera esse "ok". Devolve false se o usuario apertou Parar de novo.
  async _esperaResto() {
    let r = '', limite = agora() + ESPERA;
    while (agora() < limite) {
      const b = await this.alvo.le();
      if (b) {
        this.emite({ ev: 'saida', texto: this.tx(b) }); r = (r + b).slice(-4096); limite = agora() + ESPERA;
        if (acabou(r)) break;
      } else if (this.parar) return false;
    }
    this.devendo = false;
    return true;
  }

  // 10/12/2026: ao abrir a porta pelo navegador, ele liga o DTR e o RTS, e isso pode reiniciar a ESP32
  // (o circuito de reset da placa). Na primeira vez no Edge o editor mandou a pergunta escondida (.S) no
  // meio do boot: ela se perdeu e o editor ficou esperando, sem mostrar nada. Agora, antes de perguntar,
  // mostra o que a placa estiver escrevendo (o boot) e espera ela ficar quieta.
  async acalma() {
    let quieto = agora() + 0.4;
    const fim = agora() + 10;
    while (agora() < fim) {
      const b = await this.alvo.le();
      if (b) { this.emite({ ev: 'saida', texto: this.tx(b) }); this._olha(b); quieto = agora() + 1.5; }
      else if (agora() > quieto) break;
    }
    this.posBoot = null;
  }

  // 10/12/2026: qual console e? Manda uma linha vazia: o AIA-FORTH responde "ok"; o console do ESP-Mosaico
  // devolve o prompt "app>". As duas respostas sao inofensivas. O PC (aia-forth.exe) nao precisa.
  async descobre() {
    if (!this.alvo.placa || this.bootParado) return;
    await this.alvo.escreve(textoParaBytes('\r\n'));
    let r = '';
    const fim = agora() + 2;
    while (agora() < fim) {
      const b = await this.alvo.le();
      if (!b) continue;
      r += b;
      if (PROMPT_MOSAICO.test(texto(r))) { this.mosaico = true; break; }
      if (FIM.test(r)) break;
    }
    this._olha(r);
    // no Mosaico pode vir mais de um prompt (o que ficou guardado no USB antes de abrir a porta)
    const sobra = this.mosaico ? r.replace(/app> */g, '') : r.replace(FIM, '');
    if (texto(sobra).trim()) this.emite({ ev: 'saida', texto: this.tx(sobra) });   // o que chegou junto (fim do boot)
    this.emite({ ev: 'placa', mosaico: this.mosaico });
    await this._desfazMetade();
  }

  // O cabo caiu (ou outro programa fechou) no meio de uma definicao ou de um MODULE: a placa continua esperando o
  // resto, e as perguntas do editor entrariam no texto. Descobre e desfaz; a versao anterior do modulo vale. O
  // UNINSTALL de um nome que nao existe nao grava nada: -258 quer dizer modulo aberto.
  async _desfazMetade() {
    if (this.bootParado) return;
    let [resp, c] = await this.pergunta('STATE @ .');
    if (c !== 0) return;
    let aberto = !/-?\d+\s+ok\s*$/.test(resp);
    if (!aberto) {
      [resp, c] = await this.pergunta('S" UNINSTALL (NADA)" \' EVALUATE CATCH . 2DROP');
      aberto = c === 0 && /-258\s+ok\s*$/.test(resp);
    }
    if (aberto) await this._aborta();
  }

  async _aborta() {
    this.abortar = false;
    await this.pergunta(ABORTA);
    this.rastro.erro();
    this.emite({ ev: 'saida', texto: T('unfinished_module_discarded') });
  }

  // Manda uma linha e espera o "ok" ou o erro. Devolve [resposta, codigo]: codigo 0, o numero do erro,
  // null (sem resposta) ou "parado".
  async troca(linha, mostrar = true, avisar = true) {   // avisar false: o WIFI-JOIN demora ate 15 s de proposito
    if (this.devendo) {
      this.emite({ ev: 'saida', texto: T('waiting_for_the_interrupted_word_to_finish_on_the') });
      if (!await this._esperaResto()) return ['', 'parado'];
    }
    await this._sobra();
    if (this.abortar && !this.bootParado) await this._aborta();
    if (this.mosaico) return this._trocaMosaico(linha, mostrar);
    if (this.bootParado) return this._trocaParado(linha, mostrar);
    if (this.alvo.placa && linha.trim().toUpperCase() === 'BYE') return this._reinicia(linha, mostrar);
    await this.alvo.escreve(textoParaBytes(linha + '\r\n'));
    let r = '', mostrado = 0, limite = agora() + ESPERA, avisou = false;
    const fim = fimDe(linha);
    const enviado = agora();
    while (agora() < limite) {
      const b = await this.alvo.le();
      if (!b) {
        if (agora() - enviado > 0.5 && this.parar) return [texto(r), 'parado'];
        if (!r && !avisou && avisar && agora() - enviado > 3) {   // a placa calada: diz, em vez de parecer travado
          avisou = true; this.emite({ ev: 'saida', texto: T('board_not_answering') });
        }
        continue;
      }
      r += b; limite = agora() + ESPERA;
      if (fim(r)) break;                           // o "ok" so pode estar no fim
      if (mostrar) {                               // palavra demorada: mostra o que ja chegou
        this.emite({ ev: 'saida', texto: this.tx(r.slice(mostrado)) }); mostrado = r.length;
        if (r.length > 65536) { r = r.slice(-4096); mostrado = r.length; }
      }
    }
    if (mostrar && r.length > mostrado) this.emite({ ev: 'saida', texto: this.tx(r.slice(mostrado)) });
    this._olha(r);
    if (!fim(r)) return [texto(r), null];
    const e = ERRO.exec(r);
    return [texto(r), e ? parseInt(e[1], 10) : 0];
  }

  // 13.Y: com o boot parado, C continua, P para, e o resto e Forth normal.
  async _trocaParado(linha, mostrar) {
    await this.alvo.escreve(textoParaBytes(linha + '\r\n'));
    let r = '', limite = agora() + ESPERA;
    const enviado = agora();
    while (agora() < limite) {
      const b = await this.alvo.le();
      if (!b) {
        if (agora() - enviado > 0.5 && this.parar) return [texto(r), 'parado'];
        continue;
      }
      r += b; limite = agora() + ESPERA;
      if (mostrar) this.emite({ ev: 'saida', texto: this.tx(b) });
      if (FIM_PARADO.test(r.replace(/\r/g, ''))) break;
    }
    this._olha(r);
    if (!FIM_PARADO.test(r.replace(/\r/g, ''))) return [texto(r), null];
    const e = ERRO.exec(r.split(LEMBRA_PARADO)[0].trimEnd());
    return [texto(r), e ? parseInt(e[1], 10) : 0];
  }

  // BYE na placa reinicia: nao vem "ok". Espera o boot ate a placa ficar quieta.
  async _reinicia(linha, mostrar) {
    await this.alvo.escreve(textoParaBytes(linha + '\r\n'));
    let r = '', quieto = null;
    const fim = agora() + 10;
    while (agora() < fim) {
      const b = await this.alvo.le();
      if (b) {
        r += b; quieto = agora() + 1.5;
        if (mostrar) this.emite({ ev: 'saida', texto: this.tx(b) });
      } else if (quieto && r.includes('AIA-FORTH') && agora() > quieto) break;
    }
    this.rastro = new Rastro(); this.semPacotes = false;
    if (!r.includes('AIA-FORTH')) return [texto(r), null];
    if (mostrar) this.emite({ ev: 'saida', texto: T('the_board_restarted') });
    return [texto(r), 0];
  }

  // ESP-Mosaico: "forth <linha>" no console app>. O firmware roda o texto, espera o Forth terminar (no
  // maximo 10 s) e so entao escreve a saida dele, uma linha em branco e o prompt "app>". A resposta acaba
  // no prompt; o "ok" do Forth vem dentro dela, e o erro tambem: "(-13)" no fim.
  // Se o programa passa dos 10 s, recolhe a saida aos poucos ("forth" sem texto) ate ele acabar: so assim a
  // proxima linha nao se perde.
  async _trocaMosaico(linha, mostrar) {
    this.cortada = false;
    if (!cabeNoMosaico(linha)) {
      const t = T('line_too_long_for_the_board') + '\n';
      if (mostrar) this.emite({ ev: 'saida', texto: t });
      return [t, 'longa'];
    }
    if (mostrar && /[^\x00-\x7f]/.test(linha) && !this.avisouAcento) {
      this.avisouAcento = true;
      this.emite({ ev: 'saida', texto: T('mosaico_ascii_only') });
    }
    let cmd = 'forth ' + argMosaico(linha), tudo = '', parou = false;
    for (;;) {
      this.cmd = cmd;
      await this.alvo.escreve(new TextEncoder().encode(cmd + '\n'));
      let [r, chegou, para] = await this._esperaApp('', ESPERA, true);
      if (para) { parou = true; [r, chegou] = await this._esperaApp(r, 15, false); }   // o console so le a proxima linha no fim do prazo dele
      this._olha(r);
      let t = this._limpaMosaico(r);
      if (!chegou) {
        if (mostrar) this.emite({ ev: 'saida', texto: t });
        this._logs();
        return [tudo + t, parou ? 'parado' : null];
      }
      if (RECUSOU.test(t) || RODANDO_ANTES.test(t)) {
        t = t.replace(RODANDO_ANTES, '').replace(/^\n+|\n+$/g, '') + '\n' + T('mosaico_program_running') + '\n';
        if (mostrar || !this.avisouOcupada) this.emite({ ev: 'saida', texto: t.replace(/^\n/, '') });
        this.avisouOcupada = true; this._logs();
        return [t, 'ocupada'];
      }
      this.avisouOcupada = false;
      if (SAIDA_CORTADA.test(t)) this.cortada = true;
      const roda = AINDA_RODANDO.test(t);
      t = t.replace(AINDA_RODANDO, '');
      if (mostrar && t.trim()) this.emite({ ev: 'saida', texto: t.replace(/\n*$/, '\n') });
      this._logs();
      tudo += t;
      if (!roda) break;
      if (parou || this.parar) { await this._paraMosaico(); return [tudo, 'parado']; }
      cmd = 'forth';
    }
    if (parou) return [tudo, 'parado'];
    if (linha.trim().toUpperCase() === 'BYE') { this.rastro = new Rastro(); return [tudo, 0]; }
    if (!FIM.test(tudo.slice(-96))) return [tudo, null];
    const e = ERRO.exec(tudo);
    return [tudo, e ? parseInt(e[1], 10) : 0];
  }

  // Le ate o prompt "app>". Devolve [o que chegou, chegou o prompt?, apertaram Parar?].
  async _esperaApp(r, prazo, ouveParar) {
    let limite = agora() + prazo, avisou = false;
    const enviado = agora();
    while (agora() < limite) {
      const b = await this.alvo.le();
      if (b) {
        r += b; limite = agora() + prazo;
        if (PROMPT_MOSAICO.test(texto(r.slice(-400)))) return [r, true, false];
        continue;
      }
      if (ouveParar && agora() - enviado > 0.5 && this.parar) return [r, false, true];
      if (ouveParar && !r && !avisou && agora() - enviado > 3) { avisou = true; this.emite({ ev: 'saida', texto: T('board_not_answering') }); }
    }
    return [r, false, false];
  }

  // Tira o eco da linha mandada e o prompt; a tela vai para a janela dela. As linhas de log do firmware
  // ficam em this.logs (as da ultima resposta lida), e o _logs as mostra depois da resposta.
  _limpaMosaico(r) {
    const [resto, ordens] = separaTela(r);
    for (const o of ordens) this.emite({ ev: 'tela', cmd: o });
    let s = utf8(resto.replace(CONTROLE, '').replace(/\r\n/g, '\n').replace(/\r/g, ''));
    this.logs = [];
    s = s.split('\n').filter(l => !(LOG_IDF.test(l) && this.logs.push(l))).join('\n');
    const i = this.cmd ? s.indexOf(this.cmd) : -1;
    if (i >= 0) { const j = s.indexOf('\n', i); s = s.slice(0, i) + (j >= 0 ? s.slice(j + 1) : ''); }
    s = s.replace(/^(?:app> *\n?)+/, '').replace(/(?:^|\n)app> *$/, '');
    return s.trim() ? s.replace(/\n+$/, '') + '\n' : '\n';
  }

  _logs() {                            // os logs do firmware, em cinza, depois da resposta
    if (!this.logs.length) return;
    this.emite({ ev: 'saida', texto: this.logs.join('\n') + '\n', tag: 'log' });
    this.logs = [];
  }

  // "forth --stop" para o programa que ficou rodando (MS e PAUSE param com -28).
  async _paraMosaico() {
    this.parar = false;
    this.cmd = 'forth --stop';
    this.emite({ ev: 'saida', texto: this.cmd + '  ' });
    await this.alvo.escreve(new TextEncoder().encode(this.cmd + '\n'));
    const [r] = await this._esperaApp('', 15, false);
    this._olha(r);
    const t = this._limpaMosaico(r);
    this.emite({ ev: 'saida', texto: t });
    this._logs();
    if (t.includes('restarted')) this.rastro = new Rastro();
  }

  // -- pedidos

  async run(q) {                       // uma linha (Ctrl+Enter, terminal) ou um modulo inteiro (Ctrl+S)
    const linhas = (q.texto || '').split(/\r?\n/);
    if (linhas.length > 1 && linhas[linhas.length - 1] === '') linhas.pop();   // como o splitlines do Python
    const linha0 = q.linha0 || 1, parar = q.parar !== false, eco = q.eco !== false, mostrar = q.mostrar !== false;
    this.parar = false;
    const inicio = agora();
    let erro = null;
    if (this.mosaico) {                // antes de mandar a primeira: um modulo nao pode parar no meio por isso
      const k = linhas.findIndex(l => !cabeNoMosaico(l));
      if (k >= 0) {
        erro = { linha: linha0 + k, codigo: null, msg: T('line_too_long_for_the_board') };
        if (q.arquivo || mostrar) this.emite({ ev: 'saida', texto: erro.msg + '\n' });
        this.emite({ ev: 'fim', id: q.id, ok: false, linhas: linhas.length, erro, tempo: 0, arquivo: q.arquivo });
        return;
      }
    }
    const falta = await this._acentos(linhas.join(''));
    if (falta) {
      const k = Math.max(0, linhas.findIndex(l => /[^\x00-\x7f]/.test(l)));
      if (q.arquivo || mostrar) this.emite({ ev: 'saida', texto: falta + '\n' });
      this.emite({ ev: 'fim', id: q.id, ok: false, linhas: linhas.length, tempo: 0, arquivo: q.arquivo,
                   erro: { linha: linha0 + k, codigo: null, msg: falta } });
      return;
    }
    for (let k = 0; k < linhas.length; k++) {
      const n = linha0 + k, linha = linhas[k];
      if (this.parar) {                // Parar entre duas linhas rapidas: esta nem vai; o que ficou aberto se desfaz
        if (q.modulo || !this.rastro.livre()) { this.abortar = true; this.rastro.erro(); }
        erro = { linha: n, codigo: null, msg: T('interrupted') }; break;
      }
      if (eco) this.emite({ ev: 'saida', texto: linha + '  ' });
      const [resp, c] = await this.troca(linha, mostrar);
      if (c === 'parado') {
        if (!this.mosaico) { this.devendo = true; this.restoDev = ''; }
        if (q.modulo) { this.abortar = true; this.rastro.erro(); }
        erro = { linha: n, codigo: null, msg: T('interrupted') }; break;
      }
      if (c === 'ocupada') {
        if (q.modulo) { this.abortar = true; this.rastro.erro(); }
        erro = { linha: n, codigo: null, msg: T('mosaico_program_running') }; break;
      }
      if (c === null) { erro = { linha: n, codigo: null, msg: T('no_answer_in_s', ESPERA) }; break; }
      if (c) {
        this.rastro.erro();
        if (!mostrar) this.emite({ ev: 'saida', texto: resp });
        const t = resp.trim();
        erro = { linha: n, codigo: c, msg: t ? t.split('\n').pop() : T('error', c) };
        if (parar) break;
        continue;
      }
      this.rastro.linha(linha);
    }
    if (erro && q.arquivo) this.emite({ ev: 'saida', texto: T('error_at_line', q.arquivo, erro.linha, erro.msg) });
    const conf = erro === null && q.modulo ? await this._confereModulo(q.modulo, linhas, linha0) : {};
    await this._religaPacotes();
    this.emite(Object.assign({ ev: 'fim', id: q.id, ok: erro === null, linhas: linhas.length, erro,
                 tempo: Math.round((agora() - inicio) * 100) / 100, arquivo: q.arquivo }, conf));
    await this.estado();
  }

  pergunta(cmd) { return this.troca(cmd, false); }   // pergunta escondida: nada vai para o terminal

  async estado() {
    if (this.devendo) return;          // a placa ainda esta na palavra interrompida
    if (!this.livre()) {
      this.emite({ ev: 'estado', pilha: null, r: null, vars: {}, compilando: this.rastro.compilando, modulo: this.rastro.modulo });
      return;
    }
    let [resp, c] = await this.pergunta('.S');
    let pilha = null;
    const m = c === 0 ? PILHA.exec(resp) : null;
    if (m) pilha = m[2].split(/\s+/).filter(x => x).map(x => /^-?\d+$/.test(x) ? parseInt(x, 10) : x);
    [resp, c] = await this.pergunta('R@ .');   // o topo da pilha de retorno, se houver (6.4)
    let r = null;
    if (c === 0) { const v = resp.replace(/ok/g, '').trim(); r = /^-?\d+$/.test(v) ? parseInt(v, 10) : v; }
    const vars = {};
    for (const nome of this.vigiadas) {        // so VARIABLE
      [resp, c] = await this.pergunta(`${nome} @ .`);
      vars[nome] = c === 0 ? resp.replace(/ok/g, '').trim() : `? (${c})`;
    }
    this.emite({ ev: 'estado', pilha, r, vars, compilando: false, modulo: false });
  }

  async lingua() {                     // a lingua gravada na placa; firmware antigo nao tem a palavra (-13)
    if (!this.livre()) { this.querLingua = true; return; }
    this.querLingua = false;
    const [resp, c] = await this.pergunta('(.LANG)');
    this.emite({ ev: 'lingua', rotulo: c === 0 ? resp.replace(/\s*ok\s*$/, '').trim() : null });
  }

  async see(q) {
    if (!this.livre()) {
      this.emite({ ev: 'see', palavra: q.palavra, texto: T('wait_for_the_definition_or_module_to_finish') });
      return;
    }
    const [resp, c] = await this.pergunta(`SEE ${q.palavra || ''}`);
    const modulo = c === -13 ? await this._moduloE(q.palavra || '') : null;   // nao e palavra: e o nome de um modulo?
    this.emite({ ev: 'see', palavra: q.palavra, texto: resp.replace(/\s*ok\s*$/, '').trimEnd(), codigo: c, modulo });
  }

  // A linha como a placa a guarda: o Mosaico perde os acentos; as outras falam latin-1.
  // Com o AIA-BYTE ligado (de fabrica), a placa e o PC tomam todo byte >= 0x80 por comeco de pacote, e a linha inteira
  // some, sem erro. COMPACT-OFF antes, COMPACT-ON depois. No meio de uma definicao ou de um modulo ele entraria no
  // texto: ai recusa. Devolve null ou a mensagem do erro.
  async _acentos(t) {
    if (this.mosaico || !/[^\x00-\x7f]/.test(t)) { await this._religaPacotes(); return null; }
    if (this.semPacotes) return null;
    if (!this.rastro.livre()) return T('accents_not_now');
    const [resp, c] = await this.troca('COMPACT-OFF', false);
    if (c === 0) { this.semPacotes = true; return null; }
    return c === null ? T('no_answer_in_s', ESPERA) : resp.trim() || T('error_2');
  }

  async _religaPacotes() {
    if (!this.semPacotes || this.abortar || !this.livre()) return;   // fica para o proximo pedido
    if ((await this.troca('COMPACT-ON', false))[1] === 0) this.semPacotes = false;
  }

  comoChega(l) {
    if (this.mosaico) return l.replace(/[\x00-\x1f\x7f]/g, ' ').replace(/[^\x20-\x7e]/g, '');
    return bytesParaTexto(textoParaBytes(l));
  }

  // Le o modulo de volta (LIST-MODULE) e compara com o que foi mandado, linha por linha; os espacos no fim da linha
  // nao contam. conferido: true, false ou null (nao deu para conferir); mudaram: linhas com letras que a placa perde.
  async _confereModulo(nome, linhas, linha0) {
    const mudaram = [], quer = linhas.map(l => semFim(this.comoChega(l)));
    linhas.forEach((l, k) => { if (quer[k] !== semFim(this.mosaico ? l.replace(/\t/g, ' ') : l)) mudaram.push(linha0 + k); });
    let diferente = null;
    for (let vez = 0; vez < 2; vez++) {  // um aviso do firmware pode cair no meio da leitura: le mais uma vez
      const { texto: t } = await this._leModulo(nome);
      if (t == null) return { conferido: null, diferente: null, mudaram };
      const veio = t.replace(/\n+$/, '').split('\n').map(semFim);
      let k = 0;
      while (k < quer.length && k < veio.length && quer[k] === veio[k]) k++;
      if (k === quer.length && k === veio.length) return { conferido: true, diferente: null, mudaram };
      diferente = linha0 + k;
    }
    return { conferido: false, diferente, mudaram };
  }

  async modulos(q) {
    if (!this.livre()) { this.emite({ ev: 'modulos', id: q.id, lista: null, outros: [] }); return; }
    this.emite(Object.assign({ ev: 'modulos', id: q.id }, await this._modulos()));
  }

  async _modulos() {                   // {lista: os carregados, outros: os nomes dos guardados fora da memoria}
    const [resp, c] = await this.pergunta('MODULES');
    const lista = [...resp.matchAll(MODULO_LISTA)].map(m => ({ nome: m[1], palavras: parseInt(m[2], 10) }));
    const outros = c !== 0 ? [] : [...resp.matchAll(MODULO_FORA)].map(m => m[1]).filter(n => !lista.some(m => m.nome === n));
    return { lista, outros };
  }

  async _moduloE(nome) {               // "modulo" (carregado), "guardado" (na flash, fora da memoria) ou null
    const { lista, outros } = await this._modulos();
    nome = nome.trim().toUpperCase();
    if (lista.some(m => m.nome.toUpperCase() === nome)) return 'modulo';
    return outros.some(n => n.toUpperCase() === nome) ? 'guardado' : null;
  }

  // O que e o nome, sem rodar a palavra: "variavel", "modulo", "guardado", "palavra" ou null (nao existe). A primeira
  // celula da palavra e o codigo dela: 1 = VARIABLE e CREATE (C_DOVAR, em nucleo.h).
  async _queE(nome) {
    if (['BASE', 'STATE', '>IN'].includes(nome)) return 'variavel';   // variaveis feitas em C
    const [resp, c] = await this.pergunta(`' ${nome} @ .`);
    if (c === 0 && /(^|\s)1\s+ok\s*$/.test(resp)) return 'variavel';
    return await this._moduloE(nome) || (c === 0 ? 'palavra' : null);
  }

  // Manda uma linha e le ate o fim dado: uma linha do texto pode terminar em "ok" bem na hora de uma pausa.
  async _leAte(cmd, fim) {
    await this._sobra();
    await this.alvo.escreve(textoParaBytes(cmd + '\r\n'));
    let r = '', limite = agora() + ESPERA;
    while (agora() < limite) {
      const b = await this.alvo.le();
      if (!b) continue;
      r += b; limite = agora() + ESPERA;
      if (fim(r)) break;
    }
    return r;
  }

  // LIST-MODULE nome: {texto} ou {texto: null, erro, codigo}
  async _leModulo(nome) {
    let t;
    if (this.mosaico) {
      [t] = await this.troca(`LIST-MODULE ${nome}`, false);
      if (this.cortada) return { texto: null, erro: T('mosaico_module_too_big') };
    } else t = texto(await this._leAte(`LIST-MODULE ${nome}`, acabouModulo));
    if (FIM_TEXTO.test(t)) {
      t = t.replace(/\s*ok\s*$/, '');
      if (this.mosaico) t = t.replace(/^ $/gm, '');      // a linha em branco foi como um espaco
      return { texto: t.replace(/ +$/, '') + '\n' };
    }
    const e = ERRO.exec(t), msg = t.trim().split('\n').pop();
    return e ? { texto: null, erro: msg || T('error', e[1]), codigo: parseInt(e[1], 10) } : { texto: null, erro: T('no_answer_in_s', ESPERA) };
  }

  async texto_modulo(q) {
    const nome = (q.nome || '').trim().toUpperCase();
    const r = this.livre() ? await this._leModulo(nome) : { texto: null, erro: T('wait_for_the_current_definition_module_or_word_to') };
    this.emite(Object.assign({ ev: 'texto_modulo', id: q.id, nome }, r));
  }

  // -- arquivos da flash da placa (arquivo_placa.js): so por ordem de quem usa

  async _arquivo(q, f) {
    const fim = x => this.emite(Object.assign({ ev: 'arquivo', id: q.id, nome: q.nome }, x));
    if (!this.livre()) { fim({ ok: false, erro: T('wait_for_the_current_definition_module_or_word_to') }); return; }
    if (!NOME_ARQUIVO.test(q.nome || '')) { fim({ ok: false, erro: T('file_name_not_accepted') }); return; }
    this.parar = false;
    try { fim(await f(l => this._pedeArquivo(l), (i, n) => this.emite({ ev: 'andamento', i, n }))); } catch (e) {
      fim({ ok: false, erro: this._erroArquivo(e) });
    }
  }
  async _pedeArquivo(l) {
    const [r, c] = await this.troca(l, false);
    return c === 0 && this.parar ? [T('interrupted'), 'parado'] : [r, c];
  }
  _erroArquivo(e) {
    if (!e.motivo) throw e;            // a placa sumiu: o motor avisa
    return e.motivo === 'different' ? T('file_copy_is_different') : e.motivo === 'read' ? T('file_could_not_be_read') : T('board_said', e.extra);
  }

  envia_arquivo(q) {
    return this._arquivo(q, async (pede, passo) => {
      if (!q.trocar && await arquivoExiste(pede, q.nome)) return { ok: false, existe: true };
      await enviaArquivoPlaca(pede, q.nome, q.dados, this.mosaico ? cabeNoMosaico : () => true, passo);
      return { ok: true };
    });
  }
  le_arquivo(q) { return this._arquivo(q, async (pede, passo) => ({ ok: true, dados: await leArquivoDaPlaca(pede, q.nome, passo) })); }
  blocos(q) {
    return this._arquivo(q, async (pede, passo) => ({ ok: true, blocos: await blocosDaPlaca(pede, this.mosaico ? cabeNoMosaico : () => true, passo) }));
  }
  nativos(q) {                         // os modulos que tem codigo de maquina guardado na flash: o INSTALL o descarta
    return this._arquivo(q, async pede => {
      const nomes = [];
      for (const n of q.nomes) if (!n.includes('"') && await arquivoExiste(pede, `flash/${n.toUpperCase()}.nat`)) nomes.push(n);
      return { ok: true, nomes };
    });
  }
  no_menu(q) { return this._arquivo(q, async pede => ({ ok: true, resposta: (await poeNoMenu(pede, q.nome, q.icone)).replace(/\s*ok\s*$/, '').trim() })); }

  // -- blocos (16 linhas de 64, na flash), como no aia_console.py

  async _leBloco(n) {                  // {linhas} ou {linhas: null, erro}; le da flash, sem gravar nada
    let corpo;
    try { corpo = await blocoDaPlaca(l => this._pedeArquivo(l), n); } catch (e) { return { linhas: null, erro: this._erroArquivo(e) }; }
    const linhas = [];
    for (let k = 0; k < LINHAS_BLOCO; k++) linhas.push(semFim(corpo.slice(k * COLUNAS_BLOCO, (k + 1) * COLUNAS_BLOCO).replace(/[\x00-\x1f\x7f]/g, ' ')));
    while (linhas.length && !linhas[linhas.length - 1]) linhas.pop();
    return { linhas };
  }

  // O mini log: a data deste computador e quantas linhas. O bloco ja esta gravado: se falhar, so avisa.
  async _anotaBloco0(linhas) {
    const d = new Date(), z = x => String(x).padStart(2, '0');
    const data = `${d.getFullYear()}-${z(d.getMonth() + 1)}-${z(d.getDate())} ${z(d.getHours())}:${z(d.getMinutes())}`;
    try { await anotaNaPlaca(l => this._pedeArquivo(l), LOG_BLOCO_0, T('block_0_log_line', data, linhas), LINHAS_LOG, this.mosaico ? cabeNoMosaico : () => true); }
    catch (e) { this.emite({ ev: 'saida', texto: T('block_0_log_failed', this._erroArquivo(e)) }); }
  }

  async texto_bloco(q) {
    if (!this.livre()) { this.emite({ ev: 'texto_bloco', n: q.n, texto: null, erro: T('wait_for_the_current_definition_module_or_word_to') }); return; }
    this.parar = false;
    const r = await this._leBloco(q.n);
    this.emite({ ev: 'texto_bloco', n: q.n, texto: r.linhas && r.linhas.join('\n') + '\n', erro: r.erro });
  }

  // Os comandos que escrevem o texto no bloco n (com o BLANK, sem o UPDATE), juntos ate umas 200 letras. A aspa e a
  // letra com acento vao pelo numero: o Mosaico perde o acento, e nas outras o byte >= 0x80 comeca um pacote do AIA-BYTE.
  comandosBloco(n, linhas) {
    const cmds = [`${n} BLOCK 1024 BLANK`];
    let atual = '';
    const poe = p => { if (atual && atual.length + 1 + p.length > 200) { cmds.push(atual); atual = ''; } atual = atual ? atual + ' ' + p : p; };
    linhas.forEach((s, k) => {
      let col = k * COLUNAS_BLOCO;
      for (const p of s.match(/[\x20\x21\x23-\x7e]+|[\s\S]/g) || []) {
        if (p === '"' || !/^[\x20-\x7e]/.test(p)) poe(`${p.charCodeAt(0)} ${n} BLOCK ${col} + C!`);
        else poe(`S" ${p}" ${n} BLOCK ${col} + SWAP MOVE`);
        col += p.length;
      }
    });
    if (atual) cmds.push(atual);
    return cmds;
  }

  async grava_bloco(q) {
    const n = q.n, linhas = q.linhas;
    const fim = (ok, erro = null) => this.emite({ ev: 'bloco', id: q.id, n, ok, erro });
    if (linhas.length > LINHAS_BLOCO) { fim(false, { linha: LINHAS_BLOCO + 1, codigo: null, msg: T('a_block_has_only_lines', LINHAS_BLOCO) }); return; }
    for (let k = 0; k < linhas.length; k++) {
      if (linhas[k].length > COLUNAS_BLOCO) { fim(false, { linha: k + 1, codigo: null, msg: T('line_goes_past_column', k + 1, COLUNAS_BLOCO) }); return; }
      if (/[^\x00-\xff]/.test(linhas[k])) { fim(false, { linha: k + 1, codigo: null, msg: T('block_letter_not_accepted', k + 1) }); return; }
    }
    if (!this.livre()) { fim(false, { linha: null, codigo: null, msg: T('wait_for_the_current_definition_module_or_word_to') }); return; }
    this.parar = false;
    for (const cmd of [...this.comandosBloco(n, linhas), 'UPDATE FLUSH']) {
      const [resp, c] = await this.troca(cmd, false);
      if (c !== 0) {
        await this.troca('EMPTY-BUFFERS', false);
        const m = LINHA_BLOCO.exec(resp), t = resp.trim();
        fim(false, { linha: m ? parseInt(m[1], 10) : null, codigo: c, msg: t ? t.split('\n').pop() : T('error', c) }); return;
      }
    }
    const r = await this._leBloco(n);   // confere o que ficou na flash (o FLUSH soltou o buffer)
    if (!r.linhas || r.linhas.join('\n') !== linhas.join('\n')) {
      const k = r.linhas ? linhas.findIndex((l, i) => l !== r.linhas[i]) : -1;
      fim(false, { linha: k >= 0 ? k + 1 : null, codigo: null, msg: r.erro || T('block_copy_is_different') }); return;
    }
    if (n === 0) await this._anotaBloco0(linhas.length);
    fim(true);
    await this.estado();
  }

  async watch(q) {
    const n = ((q.nome || '').trim().split(/\s+/)[0] || '').toUpperCase();
    if (n && !this.vigiadas.includes(n)) {
      const que = this.livre() ? await this._queE(n) : null;
      if (que === null || que === 'variavel') this.vigiadas.push(n);
      else this.emite({ ev: 'nao_vigia', nome: n, que });
    }
    await this.estado();
  }

  async unwatch(q) {
    const n = (q.nome || '').trim().toUpperCase();
    const i = this.vigiadas.indexOf(n);
    if (i >= 0) this.vigiadas.splice(i, 1);
    await this.estado();
  }

  // 12/12/2026: ligar a placa no Wi-Fi sem digitar Forth (o mesmo caminho do wifi.bat do instalador).
  // autor: "Nao existe ainda a opcao para digitar senha pelo browser." A placa procura as redes; a
  // pessoa escolhe e digita a senha num campo escondido. A linha com a senha vai so para a placa: nao
  // aparece no terminal, nao entra no rastro e nao fica guardada aqui.
  async wifi_redes(q) {
    const fim = (x) => this.emite(Object.assign({ ev: 'wifi', id: q.id }, x));
    if (this.mosaico || !this.alvo.placa) { fim({ erro: 'nao_e_placa' }); return; }
    if (!this.livre()) { fim({ erro: 'ocupada' }); return; }
    let [resp, c] = await this.troca('WIFI-SCAN .', false, false);
    const m = c === 0 ? /(-?\d+)\s+ok\s*$/.exec(resp) : null;
    if (!m) { fim({ erro: 'sem_wifi', texto: resp.replace(/\s*ok\s*$/, '').trim() }); return; }
    const achadas = new Map();
    for (let i = 0; i < Math.min(parseInt(m[1], 10), 40); i++) {
      [resp, c] = await this.troca(`${i} PAD 33 WIFI-NET . . .( [) PAD SWAP TYPE .( ])`, false);
      const r = c === 0 ? /(-?\d+)\s+(-?\d+)\s+\[([\s\S]*)\]/.exec(resp) : null;
      if (!r || !r[3]) continue;
      const nome = r[3], rssi = parseInt(r[2], 10), aberta = r[1] === '0';
      if (!achadas.has(nome) || achadas.get(nome).rssi < rssi) achadas.set(nome, { nome, rssi, aberta });
    }
    await this.troca('WIFI-SCAN-FREE', false);
    fim({ redes: [...achadas.values()].sort((a, b) => b.rssi - a.rssi).map(x => Object.assign(x, { mostra: utf8(x.nome) })) });
  }

  async wifi_liga(q) {                 // q.nome: como a placa mandou (bytes); q.senha: texto digitado
    const fim = (x) => this.emite(Object.assign({ ev: 'wifi', id: q.id }, x));
    if (this.mosaico || !this.alvo.placa) { fim({ erro: 'nao_e_placa' }); return; }
    if (!this.livre()) { fim({ erro: 'ocupada' }); return; }
    let senha = bytesParaTexto(new TextEncoder().encode(q.senha || ''));
    q.senha = '';
    const falta = await this._acentos(q.nome + senha);
    if (falta) { fim({ ok: false, texto: falta, codigo: null }); return; }
    let [resp, c] = await this.troca(`S" ${q.nome}" S" ${senha}" WIFI-JOIN`, false, false);
    if (senha) resp = resp.split(senha).join('*'.repeat(senha.length));
    senha = '';
    const disse = utf8(resp.replace(/\s*ok\s*$/, '').trim());
    const [st] = await this.troca('WIFI-STATUS .', false);
    await this._religaPacotes();
    fim({ ok: c === 0 && /(^|\s)2\s+ok\s*$/.test(st), texto: disse, codigo: c });
  }

  async para() {                       // Parar com nada esperando: no Mosaico, para o programa que ficou rodando
    this.parar = false;
    if (!this.mosaico) return;
    await this._paraMosaico();
    await this.estado();
  }
}
Console.OPS = ['run', 'estado', 'see', 'watch', 'unwatch', 'lingua', 'para', 'wifi_redes', 'wifi_liga',
  'modulos', 'texto_modulo', 'texto_bloco', 'grava_bloco', 'envia_arquivo', 'le_arquivo', 'no_menu', 'blocos', 'nativos'];
