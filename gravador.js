// AIA-FORTH no navegador: grava o firmware na placa pelo cabo USB (29/12/2026).
// Programa proprio, sem esptool-js nem outra biblioteca (DEFINICOES, "Editor tambem no navegador", fase 4). Conversa com
// o programa de gravacao que ja vem de fabrica dentro do chip (a ROM): pacotes SLIP, blocos comprimidos (zlib) de 1 KB e
// o MD5 calculado pela propria placa, que confere cada area depois de gravada. So ESP32 e ESP32-C3.
//
// O firmware vem em firmware-<chip>.js, gerado por fonte/scripts/montar_navegador.py: cada parte com o endereco, o
// tamanho, o MD5 e os dados ja comprimidos. Assim a pagina funciona tambem aberta do disco, sem servidor.
'use strict';

const ROM = { SYNC: 0x08, ESCREVE_REG: 0x09, LE_REG: 0x0A, FLASH_PARAMS: 0x0B, FLASH_LIGA: 0x0D, FLASH_COMECA: 0x02,
              ZIP_COMECA: 0x10, ZIP_DADOS: 0x11, MD5: 0x13, SEGURANCA: 0x14 };
const BLOCO = 0x400;                   // o tamanho de bloco da ROM
const VELOCIDADES = [460800, 230400, 115200];  // a ROM da ESP32 descobre a velocidade sozinha; no C3 (USB) nao importa
const CHIPS = {
  esp32: { nome: 'ESP32', spi: 0x3FF42000, usr: 0x1C, usr2: 0x24, miso: 0x2C, w0: 0x80, mac: [0x3FF5A008, 0x3FF5A004], extra: false },
  esp32c3: { nome: 'ESP32-C3', spi: 0x60002000, usr: 0x18, usr2: 0x20, miso: 0x28, w0: 0x58, mac: [0x60008848, 0x60008844], extra: true },
};
const MAGICO_ESP32 = 0x00F01D83, ID_C3 = 5;
const RTC_C3 = 0x60008000;
const USB_C3 = { usbVendorId: 0x303A, usbProductId: 0x1001 };
// o que aparece na escolha da porta: a USB do C3 e os conversores das placas ESP32 (CP210x, CH340 e FTDI)
const FILTROS_USB = [USB_C3, { usbVendorId: 0x10C4 }, { usbVendorId: 0x1A86 }, { usbVendorId: 0x0403 }];

const dorme = ms => new Promise(r => setTimeout(r, ms));
const u32 = (...v) => { const u = new Uint8Array(4 * v.length), d = new DataView(u.buffer); v.forEach((x, i) => d.setUint32(4 * i, x >>> 0, true)); return u; };
const deBase64 = s => { const b = atob(s), u = new Uint8Array(b.length); for (let i = 0; i < b.length; i++) u[i] = b.charCodeAt(i); return u; };

class FalhaGravacao extends Error {    // chave: o texto em idiomas/*.json (secao web)
  constructor(chave, ...campos) { super(chave + (campos.length ? ' ' + campos.join(' ') : '')); this.chave = chave; this.campos = campos; }
}

class Gravador {
  constructor(porta) {
    this.porta = porta; this.t = null; this.chip = null; this.mac = ''; this.flashMB = 0; this.baud = 0; this.resto = '';
    const i = porta.getInfo();
    this.usbDoChip = i.usbVendorId === USB_C3.usbVendorId;
  }

  // ---- os sinais do cabo (true = ligado = pino em zero)
  async _dtr(v) { await this.porta.setSignals({ dataTerminalReady: v }); }
  async _rts(v) { await this.porta.setSignals({ requestToSend: v }); }

  async _entraNoModoDeGravacao() {
    if (this.usbDoChip) {              // a USB do proprio chip: outra ordem, passando por (1,1) e nunca por (0,0)
      await this._rts(false); await this._dtr(false); await dorme(100);
      await this._dtr(true); await this._rts(false); await dorme(100);
      await this._rts(true); await this._dtr(false); await this._rts(true); await dorme(100);
      await this._dtr(false); await this._rts(false);
    } else {
      await this._dtr(false); await this._rts(true); await dorme(100);
      await this._dtr(true); await this._rts(false); await dorme(50);
      await this._dtr(false);
    }
  }

  // ---- os pacotes
  async _manda(op, dados, soma = 0) {
    const p = new Uint8Array(8 + dados.length);
    p[1] = op; p[2] = dados.length & 255; p[3] = dados.length >> 8; p.set(u32(soma), 4); p.set(dados, 8);
    const s = [0xC0];
    for (const b of p) { if (b === 0xC0) s.push(0xDB, 0xDC); else if (b === 0xDB) s.push(0xDB, 0xDD); else s.push(b); }
    s.push(0xC0);
    await this.t.escreve(Uint8Array.from(s));
  }

  async _pacote(prazo) {               // o proximo pacote SLIP, ou null no fim do prazo
    for (;;) {
      const i = this.resto.indexOf('\xC0');
      if (i < 0) this.resto = '';
      else {
        const f = this.resto.indexOf('\xC0', i + 1);
        if (f === i + 1) { this.resto = this.resto.slice(f); continue; }
        if (f > 0) {
          const p = this.resto.slice(i + 1, f); this.resto = this.resto.slice(f + 1);
          return textoParaBytes(p.replace(/\xDB([\xDC\xDD])/g, (_, c) => c === '\xDC' ? '\xC0' : '\xDB'));
        }
      }
      if (performance.now() > prazo) return null;
      this.resto += await this.t.le();
    }
  }

  async _resposta(op, ms) {
    const prazo = performance.now() + ms;
    for (;;) {
      const p = await this._pacote(prazo);
      if (!p) return null;
      if (p.length >= 10 && p[0] === 1 && p[1] === op)
        return { valor: new DataView(p.buffer).getUint32(4, true), dados: p.slice(8) };
    }
  }

  async _pede(op, dados, ms = 3000, soma = 0, tamResposta = 0) {
    await this._manda(op, dados, soma);
    const r = await this._resposta(op, ms);
    if (!r) throw new FalhaGravacao('install_no_answer');
    const falhou = r.dados.length >= tamResposta + 2 ? r.dados[tamResposta] : r.dados[0];
    if (falhou) throw new FalhaGravacao('install_refused', '0x' + op.toString(16), r.dados[(r.dados.length >= tamResposta + 2 ? tamResposta : 0) + 1]);
    return r;
  }

  async leReg(end) { return (await this._pede(ROM.LE_REG, u32(end))).valor; }
  async escreveReg(end, v) { await this._pede(ROM.ESCREVE_REG, u32(end, v, 0xFFFFFFFF, 0)); }

  async _sincroniza() {
    const d = new Uint8Array(36).fill(0x55); d.set([7, 7, 0x12, 0x20]);
    for (let i = 0; i < 6; i++) {
      await this._manda(ROM.SYNC, d);
      if (await this._resposta(ROM.SYNC, 150)) {
        await dorme(60); while (await this.t.le()) { /* as outras respostas do mesmo SYNC */ }
        this.resto = '';
        return true;
      }
    }
    return false;
  }

  // O ESP-Mosaico aparece na USB igual ao C3 e tem instalador proprio: o console dele responde "app>" a uma linha vazia.
  async _eMosaico() {
    await this.t.escreve(textoParaBytes('\r\n'));
    let s = '';
    for (const fim = performance.now() + 800; performance.now() < fim;) { s += await this.t.le(); if (/app> *$/.test(s)) return true; }
    return false;
  }

  async liga() {                       // abre a porta, poe a placa no modo de gravacao e diz qual e
    const velocidades = this.usbDoChip ? [115200] : VELOCIDADES;
    let ok = false;
    for (const baud of velocidades) {
      this.t = new TransporteSerial(this.porta);
      try { await this.t.abre(baud); } catch (e) { this.t = null; throw new FalhaGravacao('install_port_busy'); }
      this.baud = baud; this.resto = '';
      if (this.usbDoChip && await this._eMosaico()) { await this.fecha(); throw new FalhaGravacao('install_is_mosaico'); }
      for (let i = 0; i < 2 && !ok; i++) { await this._entraNoModoDeGravacao(); await dorme(100); while (await this.t.le()) { /* o texto do boot */ } this.resto = ''; ok = await this._sincroniza(); }
      if (ok) break;
      await this.fecha();
    }
    if (!ok) throw new FalhaGravacao('install_no_answer');
    if (await this.leReg(0x40001000) === MAGICO_ESP32) this.chip = 'esp32';
    else {
      let id = -1;
      try { const r = await this._pede(ROM.SEGURANCA, new Uint8Array(0), 1000, 0, 20); id = new DataView(r.dados.buffer).getUint32(12, true); } catch (e) { /* chip sem esta ordem */ }
      if (id !== ID_C3) throw new FalhaGravacao('install_other_chip');
      this.chip = 'esp32c3';
      await this._paraOsVigias();
    }
    const c = CHIPS[this.chip], m = [await this.leReg(c.mac[0]), await this.leReg(c.mac[1])];
    const h = (v, n) => (v >>> 0).toString(16).padStart(8, '0').slice(-n);
    this.mac = (h(m[0], 4) + h(m[1], 8)).match(/../g).join(':');
    await this._pede(ROM.FLASH_LIGA, u32(0, 0));
    this.flashMB = await this._tamanhoDaFlash();
    if (this.flashMB < 4) throw new FalhaGravacao('install_small_flash', this.flashMB);
    await this._pede(ROM.FLASH_PARAMS, u32(0, this.flashMB * 1048576, 65536, 4096, 256, 0xFFFF));
  }

  async _paraOsVigias() {              // no C3 pela USB os dois vigias seguem contando e reiniciariam a placa no meio
    await this.escreveReg(RTC_C3 + 0xA8, 0x50D83AA1); await this.escreveReg(RTC_C3 + 0x90, 0); await this.escreveReg(RTC_C3 + 0xA8, 0);
    await this.escreveReg(RTC_C3 + 0xB0, 0x8F1D312A);
    await this.escreveReg(RTC_C3 + 0xAC, (await this.leReg(RTC_C3 + 0xAC) | 0x80000000) >>> 0);
    await this.escreveReg(RTC_C3 + 0xB0, 0);
  }

  async _tamanhoDaFlash() {            // a ordem 9F da propria memoria: o terceiro byte e o tamanho (2^n bytes)
    const c = CHIPS[this.chip], b = c.spi, usr = await this.leReg(b + c.usr), usr2 = await this.leReg(b + c.usr2);
    await this.escreveReg(b + c.miso, 23);
    await this.escreveReg(b + c.usr, 0x90000000); await this.escreveReg(b + c.usr2, 0x7000009F);
    await this.escreveReg(b + c.w0, 0); await this.escreveReg(b, 1 << 18);
    for (let i = 0; i < 10 && (await this.leReg(b)) & (1 << 18); i++) { /* espera a memoria responder */ }
    const n = (await this.leReg(b + c.w0) >> 16) & 255;
    await this.escreveReg(b + c.usr, usr); await this.escreveReg(b + c.usr2, usr2);
    return n >= 20 && n <= 28 ? 2 ** (n - 20) : 0;
  }

  // ---- gravar e conferir
  async md5(inicio, tamanho) {
    const r = await this._pede(ROM.MD5, u32(inicio, tamanho, 0, 0), 5000 + 10000 * tamanho / 1048576, 0, 32);
    return bytesParaTexto(r.dados.slice(0, 32)).toLowerCase();
  }

  async parte(p, anda) {               // {inicio, tamanho, md5, dados?}: sem dados, so apaga a area
    const args = v => this.chip === 'esp32c3' ? u32(...v, 0) : u32(...v);
    const apagar = 10000 + 30000 * p.tamanho / 1048576;
    if (!p.dados) await this._pede(ROM.FLASH_COMECA, args([p.tamanho, 0, BLOCO, p.inicio]), apagar);
    else {
      const z = deBase64(p.dados), n = Math.ceil(z.length / BLOCO);
      await this._pede(ROM.ZIP_COMECA, args([Math.ceil(p.tamanho / BLOCO) * BLOCO, n, BLOCO, p.inicio]), apagar);
      for (let i = 0; i < n; i++) {
        const d = z.subarray(i * BLOCO, (i + 1) * BLOCO), pac = new Uint8Array(16 + d.length);
        let soma = 0xEF; for (const x of d) soma ^= x;
        pac.set(u32(d.length, i, 0, 0)); pac.set(d, 16);
        await this._pede(ROM.ZIP_DADOS, pac, 30000, soma);
        anda(d.length);
      }
    }
    if (await this.md5(p.inicio, p.tamanho) !== p.md5) throw new FalhaGravacao('install_check_failed', '0x' + p.inicio.toString(16));
    anda(p.dados ? 0 : 1);
  }

  // ---- sair do modo de gravacao: a placa comeca o AIA-FORTH
  async reinicia() {
    if (this.chip === 'esp32c3') {     // pela USB do chip o pulso do cabo nao basta: quem reinicia e o vigia
      try {
        await this.escreveReg(RTC_C3 + 0xA8, 0x50D83AA1); await this.escreveReg(RTC_C3 + 0x94, 2000);
        await this.escreveReg(RTC_C3 + 0x90, ((1 << 31) | (5 << 28) | (1 << 8) | 2) >>> 0); await this.escreveReg(RTC_C3 + 0xA8, 0);
      } catch (e) { /* a placa ja caiu para reiniciar */ }
      await dorme(500);
    } else { await this._dtr(false); await this._rts(true); await dorme(100); await this._rts(false); }
    await this.fecha();
  }

  async fecha() { const t = this.t; this.t = null; if (t) await t.fecha(); }
}

// A placa volta do reinicio: no C3 a porta some e aparece de novo (e outro objeto para o navegador).
async function portaDeVolta(porta, segundos = 20) {
  const i = porta.getInfo();
  for (const fim = performance.now() + 1000 * segundos; performance.now() < fim; await dorme(500)) {
    const iguais = (await navigator.serial.getPorts()).filter(p => { const j = p.getInfo(); return j.usbVendorId === i.usbVendorId && j.usbProductId === i.usbProductId; });
    for (const p of [...iguais.filter(p => p === porta), ...iguais.filter(p => p !== porta)]) {
      const t = new TransporteSerial(p);
      try { await t.abre(); return t; } catch (e) { /* ainda voltando */ }
    }
  }
  throw new FalhaGravacao('install_did_not_come_back');
}

// O teste do fim, o mesmo do instalador do Windows: a base em codigo de maquina e uma conta.
async function testaNaPlaca(t) {
  const espera = async (re, seg) => { let s = ''; for (const f = performance.now() + 1000 * seg; performance.now() < f;) { s += await t.le(); if (re.test(texto(s))) break; } return texto(s); };
  const fimForth = /(ok|\(-?\d+\))\s*$/;
  await espera(/(?!)/, 4);             // o texto da partida: 4 s inteiros (nada casa com (?!), nem o texto vazio)
  await t.escreve(textoParaBytes('WIFI-OFF COMPILE-NATIVE BASE\r\n'));
  const base = (await espera(fimForth, 120)).trim();
  await t.escreve(textoParaBytes('2 3 + . DEPTH .\r\n'));
  const conta = (await espera(fimForth, 5)).trim();
  if (!/5\s+0\s+ok/.test(conta)) throw new FalhaGravacao('install_test_failed', conta.slice(-80));
  return { base, conta };
}

async function religa(t) {             // BYE reinicia a placa. O pulso do cabo nao serve: medido, nao reinicia o C3 pela USB dele
  try { await t.escreve(textoParaBytes('BYE\r\n')); await dorme(300); } catch (e) { /* a porta caiu com o reinicio */ }
}
