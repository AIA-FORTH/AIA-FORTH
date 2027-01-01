// AIA-FORTH no navegador: a janela. E o editor/aia_forth_console.py (o editor em Python) passado para
// HTML e JavaScript proprios, sem biblioteca: o editor no meio, a coluna da direita (pilha, variaveis,
// SEE) e o terminal da placa embaixo, com uma aba por placa.
//
//   Ctrl+Enter   roda na placa a linha do cursor (ou a definicao inteira, ou o trecho marcado)
//   Ctrl+S       salva; num .fs, manda o modulo inteiro para a placa
//   F1           SEE da palavra do cursor
//   Shift+Enter  nunca envia nada
//
// Fase 1 (10/12/2026): console e editor dos .fs pelo cabo USB (Web Serial, Chrome e Edge).
// Fase 2 (23/12/2026): modulos, INSTALL, COMPILE-NATIVE, blocos, tela virtual e arquivos da flash da placa.
'use strict';

const TITULO = 'AIA-FORTH';
const MIN_PILHA = 8;
const TEMA_FABRICA = 'escuro';         // autor, 30/10: o escuro e o de fabrica
const TEMAS = { escuro: 'dark', claro: 'light', padrao: 'default' };   // as cores ficam no aia-forth.css
const CHAVE_CONFIG = 'aia-forth.config';
const ASPAS = new Set(['."', 'S"', 'C"', 'ABORT"', 'S\\"']);
const NUMERO = /^-?(\d+|\$[0-9A-Fa-f]+|%[01]+)\.?$/;
const WINDOWS = /Windows/.test(navigator.userAgent);

// 01/12/2026: o nome da placa pelo codigo da USB (VID, PID). PID null: qualquer um daquele fabricante.
// 10/12/2026: o ESP32-C3 e o ESP-Mosaico tem o mesmo codigo; ao ligar, o Console.descobre diz qual e.
const C3_OU_MOSAICO = 'ESP32-C3 / ' + MOSAICO;
const PLACAS_USB = [
  [0x2341, 0x005E, 'Nano RP2040 Connect'],
  [0x2E8A, null, 'RP2040'],
  [0x303A, 0x1001, C3_OU_MOSAICO],     // a USB do proprio chip: o editor descobre qual e ao ligar
  [0x10C4, 0xEA60, 'ESP32'],           // o conversor CP2102
  [0x1A86, null, 'ESP32 (CH340)'],     // 30/12/2026: os outros conversores das placas ESP32
  [0x0403, null, 'ESP32 (FTDI)'],
];
// o que aparece na janela de portas do navegador: so as placas do AIA-FORTH
const FILTROS_PLACAS = [...new Set(PLACAS_USB.map(p => p[0]))].map(v => ({ usbVendorId: v }));
function nomeDaPlaca(vid, pid) {
  if (vid == null) return null;
  for (const [v, p, nome] of PLACAS_USB) if (v === vid && (p === null || p === pid)) return nome;
  return null;
}
const hex4 = n => (n == null ? '----' : n.toString(16).toUpperCase().padStart(4, '0'));

function leConfig() { try { return JSON.parse(localStorage.getItem(CHAVE_CONFIG) || '{}') || {}; } catch (e) { return {}; } }
function gravaConfig(k) {
  const c = Object.assign(leConfig(), k);
  try { localStorage.setItem(CHAVE_CONFIG, JSON.stringify(c)); } catch (e) { /* sem lugar: vale ate fechar */ }
}

// false para imagem, programa e outros binarios: byte zero ou letra de controle que texto nao usa (valem tab, fim de
// linha, nova pagina e o Ctrl+Z dos arquivos antigos). O mesmo do arquivo_pc.py.
const eTexto = b => !b.some(c => c < 32 && c !== 9 && c !== 10 && c !== 12 && c !== 13 && c !== 26);

// As explicacoes curtas: o balao aparece com o mouse parado em cima; com clique, fica ate o proximo clique.
function balaoSome() { const b = $('balao'); b.hidden = true; b.dono = null; b.fixo = false; }
function balaoMostra(dono, chave, fixo = false) {
  const b = $('balao');
  b.textContent = T(chave); b.hidden = false; b.dono = dono; b.fixo = fixo;
  const r = dono.getBoundingClientRect();
  b.style.left = Math.max(4, Math.min(r.left, window.innerWidth - b.offsetWidth - 8)) + 'px';
  b.style.top = (r.bottom + b.offsetHeight + 8 < window.innerHeight ? r.bottom + 4 : Math.max(4, r.top - b.offsetHeight - 4)) + 'px';
}
function poeBalao(dono, chave, clique = false) {
  let espera = null;
  dono.addEventListener('mouseenter', () => { if (!$('balao').fixo) espera = setTimeout(() => balaoMostra(dono, chave), 450); });
  dono.addEventListener('mouseleave', () => { clearTimeout(espera); if ($('balao').dono === dono && !$('balao').fixo) balaoSome(); });
  if (clique) dono.addEventListener('click', e => {
    e.stopPropagation(); clearTimeout(espera);
    if ($('balao').dono === dono && $('balao').fixo) balaoSome(); else balaoMostra(dono, chave, true);
  });
}

// As palavras que contam, com [linha, palavra em maiusculas], pulando comentarios (\ e ( ) de varias
// linhas), textos (." S" C" ABORT" .( ) e o caractere depois de CHAR, [CHAR], ' e ['].
function* palavrasUteis(linhas) {
  let emPar = false;
  for (let n = 1; n <= linhas.length; n++) {
    const linha = linhas[n - 1];
    let pos = 0;
    if (emPar) {
      const f = linha.indexOf(')');
      if (f < 0) continue;
      emPar = false; pos = f + 1;
    }
    let pular = false;
    const re = /\S+/g;
    let m;
    while ((m = re.exec(linha))) {
      if (m.index < pos) continue;
      const w = m[0], W = w.toUpperCase(), fim = m.index + w.length;
      if (pular) { pular = false; continue; }
      if (w === '\\') break;
      if (w === '(' || w === '.(') {
        const f = linha.indexOf(')', fim);
        if (f < 0) { emPar = w === '('; break; }
        pos = f + 1; continue;
      }
      if (ASPAS.has(W)) {
        const f = linha.indexOf('"', fim + 1);
        if (f < 0) break;
        pos = f + 1; continue;
      }
      if (W === 'CHAR' || W === '[CHAR]' || W === "'" || W === "[']") pular = true;
      yield [n, W];
    }
  }
}

// O que o Ctrl+Enter manda com o cursor na linha n: a definicao inteira (do : ao ;) ou so a linha.
function blocoDaLinha(linhas, n) {
  let ini = null;
  for (const [k, W] of palavrasUteis(linhas)) {
    if (k > n && ini === null) break;
    if ((W === ':' || W === ':NONAME') && ini === null) ini = k;
    else if ((W === ';' || W === ';CODE') && ini !== null) {
      if (ini <= n && n <= k) return [ini, k];
      ini = null;
    }
  }
  return [n, n];
}

// [primeira, ultima] linha do MODULE ao END-MODULE, ou null (palavras avulsas). O resto e rascunho.
function trechoDoModulo(linhas) {
  let ini = null;
  for (const [k, W] of palavrasUteis(linhas)) {
    if (W === 'MODULE' && ini === null) ini = k;
    else if (W === 'END-MODULE' && ini !== null) return [ini, k];
  }
  return null;
}

const $ = id => document.getElementById(id);
const el = (tag, cls, txt) => { const e = document.createElement(tag); if (cls) e.className = cls; if (txt != null) e.textContent = txt; return e; };
const html = s => s.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');

// ---------------------------------------------------------------- o motor de uma aba

// Roda um Console para uma aba: os pedidos entram numa fila e sao atendidos um por vez; entre um e outro,
// le a porta (o que a placa escrever sozinha aparece na hora). Um alvo por motor.
class Motor {
  constructor(app, aba) { this.app = app; this.aba = aba; this.fila = []; this.console = null; this.ocupado = false; this.geracao = 0; this.ativo = false; }

  // a ligacao nova espera a antiga soltar a porta (ate 5 s): abrir antes daria "porta ocupada" na mesma placa
  liga(cria) {
    this.desliga(); this.ativo = true;
    const antes = this.rodando || Promise.resolve(), g = ++this.geracao;
    const lim = new Promise(r => setTimeout(r, 5000));
    this.rodando = Promise.race([antes, lim]).then(() => g === this.geracao ? this._roda(cria, g) : undefined);
  }

  desliga() {
    this.geracao++; this.ativo = false;
    if (this.console) this.console.parar = true;
    this.fila = []; this.console = null;
  }

  pede(q) { if (this.ativo) this.fila.push(q); }
  parar() {
    if (!this.console) return;
    this.console.parar = true;
    if (this.console.mosaico && !this.ocupado) this.pede({ op: 'para' });   // no Mosaico da para parar o programa
  }
  tecla(b) { if (this.console && this.ocupado) this.console.tecla(b).catch(() => {}); }

  _poe(ev, g) { if (g === this.geracao) this.app.trata(ev, this.aba); }

  async _roda(cria, g) {
    let alvo;
    try { alvo = await cria(); } catch (e) {
      this._poe({ ev: 'erro_alvo', texto: e && e.message || String(e), nome: e && e.name }, g); return;
    }
    if (g !== this.geracao) { try { await alvo.fecha(); } catch (e) { /* ja fechado */ } return; }
    const c = new Console(alvo, ev => this._poe(ev, g));
    this.console = c;
    try { await c.acalma(); } catch (e) { /* a queda aparece no laco abaixo */ }   // a placa pode estar reiniciando
    try { await c.descobre(); } catch (e) { /* idem */ }                         // AIA-FORTH ou o console do Mosaico
    if (g !== this.geracao) { try { await alvo.fecha(); } catch (e) { /* ja fechado */ } return; }
    this._poe({ ev: 'pronto', placa: alvo.placa }, g);
    try {
      while (g === this.geracao) {
        const q = this.fila.shift();
        if (!q) { await c.ocioso(); continue; }
        if (!Console.OPS.includes(q.op)) continue;
        this.ocupado = true;
        try { await c[q.op](q); } finally { this.ocupado = false; }
      }
    } catch (e) {
      this._poe({ ev: 'caiu', texto: e && e.message || String(e) }, g);
      if (g === this.geracao) { this.ativo = false; this.console = null; }
    } finally {
      try { await alvo.fecha(); } catch (e) { /* ja fechado */ }
    }
  }
}

// ---------------------------------------------------------------- uma aba de terminal

// Os modulos que o texto manda gravar com INSTALL (fora de comentario e de texto entre aspas).
function modulosDoInstall(texto) {
  const p = [...palavrasUteis(texto.split('\n'))].map(x => x[1]);
  return p.filter((w, i) => i && p[i - 1] === 'INSTALL');
}

class Aba {
  constructor(app, n) {
    this.n = n;
    this.tipo = null;                  // null (nenhuma), "usb" (cabo, Web Serial), "ponte" ou "pc" (ponte de teste)
    this.porta = null;                 // o SerialPort, ou o nome do alvo na ponte
    this.rotuloPorta = null;           // "USB", "USB 2", "COM3"
    this.nomePlaca = null;             // "ESP32", pelo VID/PID
    this.motor = new Motor(app, this);
    this.ligado = false;
    this.pendente = new Map();         // id do pedido -> o que fazer no "fim"
    this.rotuloPlaca = null;           // a lingua que a placa disse ter ("pt-BR"); null: nao disse
    this.estado = null; this.see = null; this.modulos = null; this.tela = null;
    this.naoVigia = null;              // o aviso do Vigiar (e um modulo, nao e variavel)
    this.saida = [];                   // o que vai para o terminal no proximo quadro
    this.term = el('pre', 'term');
    this.term.tabIndex = 0;
    this.botao = el('button', 'aba');
    this.botao.onclick = () => app.selecionaAba(this);
    this.term.addEventListener('keydown', e => {
      if (e.ctrlKey && e.key.toLowerCase() === 'c' && !String(window.getSelection())) { e.preventDefault(); app.parar(); }
    });
    this.term.addEventListener('mouseup', () => { if (!String(window.getSelection())) app.entrada.focus(); });
  }

  // 10/12/2026: com duas placas, a aba diz qual placa e ("Terminal 2 (ESP-Mosaico)")
  rotulo() { return T('terminal_2', this.n, this.tipo === 'pc' ? 'PC' : (this.nomePlaca || this.rotuloPorta || '—')); }
  aberta() { return !!this.tipo && (this.ligado || this.motor.ativo); }
}

// ---------------------------------------------------------------- a janela

class App {
  constructor() {
    this.arquivo = null;               // {handle, nome}: o arquivo do PC aberto no editor
    this.modificado = false;
    this.abas = new Map(); this.aba = null; this.nAbas = 0;
    this.historico = []; this.histI = 0;
    this.seeUltima = ''; this.busca = ''; this.achado = null;
    this.proxId = 1;
    this.placaDoc = null;              // modo placa: {nome, aba} do modulo aberto da placa
    this.blocoDoc = null;              // um bloco aberto da placa: {n, aba}
    this.naoInstalar = null;           // modulo cuja copia na placa saiu diferente do texto
    this.forma = null; this.lido = null;   // fim de linha, codificacao e texto do arquivo aberto
    this.ponte = null;                 // os alvos da ponte de teste, se a pagina veio dela
    this.envio = [0, 0]; this.linhaErro = 0;

    this.ed = $('texto'); this.cores = $('cores'); this.numeros = $('numeros');
    this.entrada = $('entrada');
    this.tema = leConfig().tema in TEMAS ? leConfig().tema : TEMA_FABRICA;

    this._secoes();
    this._teclas();
    this._divisorias();
    this._tamanhos();
    this.novaAba(null);
    this.aplicaTema(this.tema, false);
    this.rotula();
    this._carrega('', null);
    this.ed.focus();
    this._procuraPonte();
    // a primeira consulta das portas leva alguns segundos no Windows: feita ja, o menu abre na hora
    if ('serial' in navigator) navigator.serial.getPorts().catch(() => {});
    window.addEventListener('beforeunload', e => { if (this.modificado) { e.preventDefault(); e.returnValue = ''; } });
  }

  // -- montagem

  _menu() {
    const barra = $('menu');
    barra.textContent = '';
    const temas = Object.entries(TEMAS).map(([k, nome]) => ({ rotulo: T(nome), marcado: this.tema === k, acao: () => this.aplicaTema(k) }));
    const linguas = Object.entries(disponiveis()).map(([k, nome]) => ({ texto: nome, marcado: preferencia() === k, acao: () => this.escolheIdioma(k) }));
    const M = [
      ['file', [
        ['new', 'Ctrl+N', () => this.novo()],
        ['new_module', '', () => this.novoModulo()],
        ['open_pc_file', 'Ctrl+O', () => this.abrir()],
        ['open_module_from_board', '', () => this.abrirDaPlaca()],
        ['open_block_from_board', '', () => this.abrirBloco()],
        null,
        ['save_and_send_to_the_board', 'Ctrl+S', () => this.salvar()],
        ['save_as', '', () => this.salvarComo()],
        null,
        ['open_file_from_flash', '', () => this.abrirArquivoDaPlaca()],
        ['send_file_to_flash', '', () => this.enviarArquivo()],
        ['put_in_mosaico_menu', '', () => this.porNoMenu()],
      ]],
      ['edit', [
        ['undo', 'Ctrl+Z', () => this._desfaz('undo')],
        ['redo', 'Ctrl+Y', () => this._desfaz('redo')],
        null,
        ['find', 'Ctrl+F', () => this.buscar()],
        ['find_again', 'F3', () => this.buscarDeNovo()],
      ]],
      ['view', [
        { sub: 'theme', itens: temas },
        { sub: 'language', itens: linguas },
        ['screen', '', () => this.telaAbre(this.aba)],
        null,
        ['restore_layout', '', () => this.voltaTamanhos()],
      ]],
      ['board', [
        ['run_the_line_on_the_board', 'Ctrl+Enter', () => this.rodarLinha()],
        ['send_the_module_or_the_file_of_loose_words', 'Ctrl+S', () => this.salvar()],
        ['see_the_word_at_the_cursor', 'F1', () => this.seeCursor()],
        ['open_block_from_board', '', () => this.abrirBloco()],
        ['load_the_open_block_load', '', () => this.carregarBloco()],
        ['stop', T('ctrl_c_in_the_terminal'), () => this.parar()],
        null,
        ['wifi_menu', '', () => this.ligarWifi()],
        null,
        ['choose_the_board_for_this_terminal', '', e => this.menuAlvo(e)],
        ['new_terminal_another_board', '', e => this.menuNovaAba(e)],
        ['close_this_terminal', '', () => this.fechaAba()],
      ]],
      ['help', [['how_to_use', '', () => this.ajuda()]]],
    ];
    for (const [chave, itens] of M) {
      const topo = el('div', 'menu-topo');
      const bt = el('button', 'menu-bt', T(chave));
      const lista = el('div', 'menu-lista');
      for (const it of itens) lista.appendChild(this._itemMenu(it));
      bt.onmousedown = e => e.preventDefault();          // o foco fica no editor (Desfazer, Refazer)
      bt.onclick = () => { const aberto = topo.classList.contains('aberto'); this.fechaMenus(); if (!aberto) topo.classList.add('aberto'); };
      bt.onmouseenter = () => { if (barra.querySelector('.menu-topo.aberto') && !topo.classList.contains('aberto')) { this.fechaMenus(); topo.classList.add('aberto'); } };
      topo.append(bt, lista);
      barra.appendChild(topo);
    }
  }

  _itemMenu(it) {
    if (it === null) return el('div', 'menu-sep');
    if (it.sub) {
      const d = el('div', 'menu-item menu-sub');
      d.appendChild(el('span', '', T(it.sub)));
      d.appendChild(el('span', 'menu-atalho', '▸'));
      const l = el('div', 'menu-lista');
      for (const s of it.itens) {
        const i = el('div', 'menu-item');
        i.appendChild(el('span', 'menu-marca', s.marcado ? '●' : ''));
        i.appendChild(el('span', '', s.rotulo || s.texto));
        i.onmousedown = e => e.preventDefault();
        i.onclick = () => { this.fechaMenus(); s.acao(); };
        l.appendChild(i);
      }
      d.appendChild(l);
      return d;
    }
    const [chave, atalho, acao] = it;
    const d = el('div', 'menu-item');
    d.appendChild(el('span', 'menu-marca', ''));
    d.appendChild(el('span', '', T(chave)));
    d.appendChild(el('span', 'menu-atalho', atalho));
    d.onmousedown = e => e.preventDefault();
    d.onclick = e => { this.fechaMenus(); acao(e); };
    return d;
  }

  fechaMenus() {
    for (const m of document.querySelectorAll('.menu-topo.aberto')) m.classList.remove('aberto');
    const p = $('popup'); if (p) p.remove();
  }

  _secoes() {
    // cada secao da coluna da direita abre e fecha pelo titulo; o "?" ao lado explica o painel
    this.secoes = {};
    for (const s of document.querySelectorAll('.secao')) {
      const cab = s.querySelector('.secao-cab');
      const sec = { el: s, chave: s.dataset.titulo, extra: '' };
      const rot = el('span', 'rot'), aj = el('button', 'ajudinha', '?');
      cab.append(rot, aj);
      poeBalao(aj, 'tip_' + sec.chave.toLowerCase(), true);
      sec.rotulo = extra => {
        sec.extra = extra;
        rot.textContent = (s.classList.contains('fechada') ? '▶ ' : '▼ ') + (sec.chave === 'SEE' ? 'SEE' : T(sec.chave)) + (extra ? '  ' + extra : '');
      };
      sec.abre = () => { if (!s.classList.contains('fechada')) return; s.classList.remove('fechada'); sec.rotulo(sec.extra); this.guardaTamanhos(); };
      cab.onclick = () => { s.classList.toggle('fechada'); sec.rotulo(sec.extra); this.guardaTamanhos(); };
      this.secoes[s.id] = sec;
    }
    $('bt-vigiar').onclick = () => this.vigiar();
    $('bt-tirar').onclick = () => this.tirar();
    $('bt-see').onclick = () => this.see($('ent-see').value, true);
    $('ent-see').addEventListener('keydown', e => { if (e.key === 'Enter') this.see($('ent-see').value, true); });
    // clicar numa variavel da lista, ou na definicao do SEE, leva so o nome de volta para o campo
    $('txt-vars').onclick = e => { const s = e.target.closest('[data-nome]'); if (s) $('ent-var').value = s.dataset.nome; };
    $('txt-see').onclick = () => { const v = this.aba.see; if (v && v.palavra && !String(window.getSelection())) $('ent-see').value = v.palavra; };
    poeBalao($('aj-term'), 'tip_terminal', true);
    poeBalao($('bt-atualiza-mod'), 'refresh_modules_tip');
    document.addEventListener('mousedown', e => { const b = $('balao'); if (!b.hidden && b.dono !== e.target) balaoSome(); }, true);
    $('ent-var').addEventListener('keydown', e => { if (e.key === 'Enter') this.vigiar(); });
    $('bt-salvar').onclick = () => this.salvar();
    $('bt-carregar').onclick = () => this.carregarBloco();
    $('lista-mod').ondblclick = () => { const n = this._moduloMarcado(); if (n) this.abrirDaPlaca(n); };
    $('bt-install').onclick = () => this.noModulo('INSTALL');
    $('bt-native').onclick = () => this.noModulo('COMPILE-NATIVE');
    $('bt-atualiza-mod').onclick = () => this.pedeModulos();
    let regua = '';                    // as 64 colunas do bloco
    for (let c = 1; c <= 64; c++) regua += c % 10 === 5 ? '+' : c % 10 === 0 ? String(c / 10 % 10) : '.';
    $('regua').textContent = regua + '|';
    $('bt-rodar').onclick = () => this.rodarLinha();
    $('bt-parar').onclick = () => this.parar();
    $('bt-ajuda').onclick = () => this.ajuda();
    $('bt-novo-mod').onclick = () => this.novoModulo();
    $('bt-mais').onclick = e => this.menuNovaAba(e);
    $('bt-fecha').onclick = () => this.fechaAba();
    $('bt-limpa').onclick = () => this.limpar();
    $('bt-para').onclick = () => this.parar();
    $('alvo').onclick = e => this.menuAlvo(e);
    for (const b of document.querySelectorAll('#barra-bt button, .term-topo button')) b.onmousedown = e => e.preventDefault();
  }

  _divisorias() {
    // as divisorias se arrastam, como as do editor em Python
    const arrasta = (div, move) => {
      div.addEventListener('pointerdown', e => {
        e.preventDefault(); div.setPointerCapture(e.pointerId);
        const mv = ev => move(ev);
        const up = () => { div.removeEventListener('pointermove', mv); div.removeEventListener('pointerup', up); this._ajusta(); this.guardaTamanhos(); };
        div.addEventListener('pointermove', mv); div.addEventListener('pointerup', up);
      });
    };
    arrasta($('div-v'), e => {
      const r = $('cima').getBoundingClientRect();
      const w = Math.min(Math.max(r.right - e.clientX, 320), r.width - 250);
      document.documentElement.style.setProperty('--largura-col', w + 'px'); this._ajusta();
    });
    arrasta($('div-p'), e => {         // PILHA | MODULOS: dentro do espaco das duas
      const r = $('par').getBoundingClientRect();
      const w = Math.min(Math.max(e.clientX - r.left - 3, 90), r.width - 96);
      document.documentElement.style.setProperty('--largura-pilha', (100 * w / r.width) + '%');
    });
    arrasta($('div-h'), e => {
      const r = $('principal').getBoundingClientRect();
      const h = Math.min(Math.max(r.bottom - e.clientY, 100), r.height - 120);
      document.documentElement.style.setProperty('--altura-term', h + 'px'); this._ajusta();
    });
    window.addEventListener('resize', () => this._ajusta());
  }

  _ajusta() { this._largura(); this._rola(); }

  // -- os tamanhos que a pessoa deixou (guardados neste navegador, junto com o tema), em partes da janela

  guardaTamanhos() {
    const L = id => $(id).getBoundingClientRect(), pct = (a, b) => (100 * a / b).toFixed(2) + '%';
    const s = document.documentElement.style, t = leConfig().tamanhos || {};
    if (s.getPropertyValue('--largura-col')) t.col = pct(L('coluna').width, L('cima').width);
    if (s.getPropertyValue('--altura-term')) t.term = pct(L('baixo').height, L('principal').height);
    if (s.getPropertyValue('--largura-pilha')) t.pilha = s.getPropertyValue('--largura-pilha');
    t.fechadas = Object.keys(this.secoes).filter(k => this.secoes[k].el.classList.contains('fechada'));
    gravaConfig({ tamanhos: t });
    this._tamanhos();
  }

  _tamanhos() {
    const t = leConfig().tamanhos || {};
    for (const [p, v] of [['--largura-col', t.col], ['--altura-term', t.term], ['--largura-pilha', t.pilha]]) {
      if (/^\d+(\.\d+)?%$/.test(v || '')) document.documentElement.style.setProperty(p, v);
      else document.documentElement.style.removeProperty(p);
    }
    for (const [k, s] of Object.entries(this.secoes)) {
      s.el.classList.toggle('fechada', (t.fechadas || []).includes(k)); s.rotulo(s.extra);
    }
  }

  voltaTamanhos() {                    // Exibir > Voltar ao tamanho original
    gravaConfig({ tamanhos: undefined });
    this._tamanhos(); this._ajusta();
  }

  _teclas() {
    const ed = this.ed;
    ed.addEventListener('keydown', e => {
      if (e.key === 'Enter' && e.ctrlKey) { e.preventDefault(); this.rodarLinha(); return; }
      if (e.key === 'Tab' && !e.ctrlKey && !e.altKey) { e.preventDefault(); document.execCommand('insertText', false, '\t'); return; }
    });
    ed.addEventListener('input', () => {
      this.modificado = true; this.linhaErro = 0; this.achado = null;
      this.atualizaTitulo(); this._agenda();
    });
    ed.addEventListener('scroll', () => this._rola());
    for (const ev of ['keyup', 'mouseup', 'focus']) ed.addEventListener(ev, () => this._posicao());
    document.addEventListener('selectionchange', () => { if (document.activeElement === ed) this._posicao(); });

    document.addEventListener('keydown', e => {
      if ($('modal').classList.contains('aberto')) return;     // o dialogo cuida das teclas dele
      if (e.key === 'Escape') { this.fechaMenus(); return; }
      const k = e.key.toLowerCase();
      const acao = e.ctrlKey && !e.altKey ? { s: () => this.salvar(), o: () => this.abrir(), n: () => this.novo(), f: () => this.buscar() }[k]
                 : !e.ctrlKey && !e.altKey ? { f3: () => this.buscarDeNovo(), f1: () => this.seeCursor() }[k] : null;
      if (acao) { e.preventDefault(); e.stopPropagation(); this.fechaMenus(); acao(); }
    }, true);
    document.addEventListener('mousedown', e => {
      if (!e.target.closest('.menu-topo') && !e.target.closest('#popup')) this.fechaMenus();
    });

    const en = this.entrada;
    en.addEventListener('keydown', e => {
      if (e.key === 'Enter' && !e.shiftKey) { e.preventDefault(); this.enviaEntrada(); }
      else if (e.key === 'Enter') e.preventDefault();          // Shift+Enter nunca envia
      else if (e.key === 'ArrowUp') { e.preventDefault(); this._historia(-1); }
      else if (e.key === 'ArrowDown') { e.preventDefault(); this._historia(+1); }
      else if (e.ctrlKey && e.key.toLowerCase() === 'c' && en.selectionStart === en.selectionEnd) { e.preventDefault(); this.parar(); }
    });
  }

  // -- temas

  aplicaTema(nome, gravar = true) {
    if (!(nome in TEMAS)) nome = TEMA_FABRICA;
    this.tema = nome;
    document.body.classList.remove(...Object.keys(TEMAS).map(k => 'tema-' + k));
    document.body.classList.add('tema-' + nome);
    if (gravar) { gravaConfig({ tema: nome }); this._menu(); }
  }

  // -- idioma

  escolheIdioma(k) {                   // a preferencia: vale sem placa ligada; com placa, a lingua dela
    definePreferencia(k);
    this.aplicaIdioma();
    this._menu();
    if (this.linguaDaAba(this.aba) !== k) this.aviso(T('the_board_language_prevails'));
  }

  linguaDaAba(a) {
    if (!a.rotuloPlaca) return preferencia();
    return paraORotulo(a.rotuloPlaca) || IDIOMA_PADRAO;
  }

  aplicaIdioma() {
    if (!this.aba) return;
    const k = this.linguaDaAba(this.aba);
    if (k !== IDIOMA) { defineIdioma(k); this.rotula(); }
  }

  rotula() {                           // troca os textos da janela, com ela aberta; o texto do editor e o terminal ficam
    this._menu();
    for (const e of document.querySelectorAll('[data-t]')) e.textContent = T(e.dataset.t);
    for (const e of document.querySelectorAll('[data-p]')) e.placeholder = T(e.dataset.p);
    for (const s of Object.values(this.secoes)) s.rotulo(s.extra);
    balaoSome(); this._mostraNaoVigia(); this._mostraSee(this.aba.see || {});
    document.documentElement.lang = (LINGUAS[IDIOMA] && LINGUAS[IDIOMA].meta.language) || 'en';
    for (const a of this.abas.values()) a.botao.textContent = a.rotulo();
    this._mostraAlvo(this.aba.ligado || this.aba.motor.ativo ? '' : 'desligado');
    this.atualizaTitulo(); this._posicao();
  }

  ajuda() {
    const t = ajuda() + '\n' + T('help_usb');
    this.dialogo({ titulo: T('help_2', TITULO), pre: t, botoes: [[T('close'), true]] });
  }

  // -- as abas de terminal (uma placa em cada)

  novaAba(tipo, porta, extra) {
    this.nAbas++;
    const a = new Aba(this, this.nAbas);
    this.abas.set(a.n, a);
    $('abas').appendChild(a.botao);
    $('terminais').appendChild(a.term);
    this.selecionaAba(a);
    if (tipo) this.liga(tipo, porta, extra);
    return a;
  }

  fechaAba() {
    if (this.abas.size <= 1) { this.mostra(T('this_is_the_only_terminal_to_change_the_board_clic'), 'aviso'); return; }
    const a = this.aba;
    a.motor.desliga();
    a.botao.remove(); a.term.remove();
    this.abas.delete(a.n);
    this.selecionaAba([...this.abas.values()].pop());
  }

  selecionaAba(a) {
    this.aba = a;
    for (const b of this.abas.values()) { b.botao.classList.toggle('ativa', b === a); b.term.classList.toggle('ativa', b === a); }
    a.term.scrollTop = a.term.scrollHeight;
    this.aplicaIdioma();
    this._mostraAlvo(a.ligado || a.motor.ativo ? '' : 'desligado');
    this._mostraPilha(a.estado || { pilha: [], r: null, vars: {} });
    this._mostraSee(a.see || {});
    this._mostraNaoVigia();
    this._mostraModulos(a.modulos || []);
    if (a.ligado) a.motor.pede({ op: 'estado' });
  }

  _mostraAlvo(situacao = '') {
    const a = this.aba;
    const t = situacao === 'desligado' || !a.tipo ? T('off_click_to_choose', this.nomeAlvo())
            : !a.ligado ? T('connecting', this.nomeAlvo()) : '● ' + this.nomeAlvo();
    $('alvo').textContent = t;
    a.botao.textContent = a.rotulo();
  }

  // -- o alvo

  nomeAlvo(a = this.aba) {
    if (!a.tipo) return T('board');
    if (a.tipo === 'pc') return T('pc_aia_forth_exe');
    return a.nomePlaca ? T('board_on_2', a.rotuloPorta, ' — ' + a.nomePlaca) : T('board_on', a.rotuloPorta);
  }

  // Liga a aba ativa: tipo "usb" (porta = o SerialPort) ou "ponte"/"pc" (porta = o alvo na ponte de teste).
  liga(tipo, porta, extra = {}) {
    const a = this.aba;
    a.tipo = tipo; a.porta = porta; a.ligado = false;
    a.rotuloPorta = extra.rotulo || null; a.nomePlaca = extra.nome || null;
    a.rotuloPlaca = null;              // a outra placa diz a dela ao ligar
    this.aplicaIdioma();
    a.estado = null; a.modulos = null;
    this._mostraAlvo();
    this.mostra(T('connecting_2', this.nomeAlvo()), 'aviso');
    a.motor.liga(async () => {
      const t = tipo === 'usb' ? new TransporteSerial(porta) : new TransportePonte(porta);
      await t.abre();
      return t;
    });
  }

  // A aba que ja tem esta porta aberta (o SerialPort, ou o nome do alvo na ponte), ou null.
  abaDaPorta(porta) {
    for (const a of this.abas.values()) if (a.porta === porta && a.aberta()) return a;
    return null;
  }

  // O menu das placas: as que este navegador ja pode usar, e "Acrescentar uma placa..." para as outras. O navegador
  // so mostra a pagina as portas que a pessoa ja autorizou; as outras nao da nem para saber que estao ligadas (30/12/2026).
  // 10/12/2026: uma placa ja aberta num terminal so troca de aba: a porta nao fecha nem abre de novo, e a
  // placa nao reinicia (abrir a porta pode reiniciar a ESP32 e o Mosaico).
  async _menuPortas(acao, ev) {
    const itens = [];
    const item = (texto, tipo, porta, extra) => {
      const a = this.abaDaPorta(porta);
      if (a) return [texto + T('already_open_in', a.n), () => this.selecionaAba(a)];
      return [texto, () => acao(tipo, porta, extra)];
    };
    if ('serial' in navigator) {
      let portas = [];
      try { portas = await navigator.serial.getPorts(); } catch (e) { portas = []; }
      const vistas = {};
      for (const p of portas) {
        const i = p.getInfo(), nome = nomeDaPlaca(i.usbVendorId, i.usbProductId) || `${hex4(i.usbVendorId)}:${hex4(i.usbProductId)}`;
        vistas[nome] = (vistas[nome] || 0) + 1;
        const rotulo = 'USB' + (vistas[nome] > 1 ? ' ' + vistas[nome] : '');
        const a = this.abaDaPorta(p);
        itens.push(item(T('board_on_2', rotulo, ' — ' + (a && a.nomePlaca || nome)), 'usb', p, { rotulo, nome }));
      }
      if (itens.length) itens.push(null);
      itens.push([T('board_missing'), null], [T('board_ports_hint'), null]);
      const acrescenta = opcoes => () => {
        // a escolha da porta tem de sair direto do clique (o navegador exige)
        navigator.serial.requestPort(opcoes).then(p => {
          const a = this.abaDaPorta(p);
          if (a) { this.selecionaAba(a); return; }
          const i = p.getInfo(), nome = nomeDaPlaca(i.usbVendorId, i.usbProductId) || `${hex4(i.usbVendorId)}:${hex4(i.usbProductId)}`;
          acao('usb', p, { rotulo: 'USB', nome });
        }).catch(() => {});                                  // a pessoa desistiu da escolha
      };
      itens.push([T('board_over_usb'), acrescenta({ filters: FILTROS_PLACAS })], [T('board_other_port'), acrescenta({})]);
    } else itens.push([T('browser_without_serial'), null]);
    if (this.ponte && this.ponte.length) {
      itens.push(null);
      for (const p of this.ponte) {
        if (p.alvo === 'pc') itens.push(item(T('pc_aia_forth_exe'), 'pc', 'pc', {}));
        else {
          const a = this.abaDaPorta(p.alvo), nome = a && a.nomePlaca || p.nome;
          itens.push(item(T('board_on_2', p.alvo, nome ? ' — ' + nome : ''), 'ponte', p.alvo, { rotulo: p.alvo, nome: p.nome }));
        }
      }
    }
    this._popup(itens, ev);
  }

  _popup(itens, ev) {
    this.fechaMenus();
    const p = el('div', 'menu-lista popup');
    p.id = 'popup';
    for (const it of itens) {
      if (it === null) { p.appendChild(el('div', 'menu-sep')); continue; }
      const d = el('div', 'menu-item' + (it[1] ? '' : ' desligado'));
      d.appendChild(el('span', 'menu-marca', ''));
      d.appendChild(el('span', '', it[0]));
      if (it[1]) { d.onmousedown = e => e.preventDefault(); d.onclick = () => { this.fechaMenus(); it[1](); }; }
      p.appendChild(d);
    }
    document.body.appendChild(p);
    const r = (ev && ev.target && ev.target.getBoundingClientRect) ? ev.target.getBoundingClientRect() : { left: 20, top: 40, bottom: 40 };
    const h = p.offsetHeight, w = p.offsetWidth;
    const y = r.bottom + h < window.innerHeight ? r.bottom : Math.max(4, r.top - h);
    p.style.left = Math.min(r.left, window.innerWidth - w - 4) + 'px';
    p.style.top = y + 'px';
  }

  // 10/12/2026: escolher outra placa num terminal que ja tem uma ligada abre a outra num terminal novo; a
  // primeira continua ligada na aba dela (fechar e abrir a porta de novo poderia reiniciar a placa).
  menuAlvo(ev) {
    this._menuPortas((t, p, x) => {
      const velha = this.aba;
      if (!velha.aberta()) { this.liga(t, p, x); return; }
      const a = this.novaAba(t, p, x);
      this.mostra(T('the_other_board_stays_connected', this.nomeAlvo(velha), velha.n), 'aviso', a);
    }, ev);
  }
  menuNovaAba(ev) { this._menuPortas((t, p, x) => this.novaAba(t, p, x), ev); }

  async _procuraPonte() {             // a pagina veio da ponte de teste? (editor/web/teste/ponte.py)
    if (!/^https?:$/.test(location.protocol)) return;
    try {
      const r = await fetch('/ponte/alvos');
      if (r.ok) this.ponte = await r.json();
    } catch (e) { this.ponte = null; }
  }

  // -- eventos dos motores

  trata(ev, a) {
    if (!this.abas.has(a.n)) return;  // aba ja fechada
    const ativa = a === this.aba;
    switch (ev.ev) {
      case 'tela': this.telaOrdem(ev.cmd, a); return;
      case 'andamento': if (ativa) $('pos').textContent = `${Math.floor(ev.i * 100 / Math.max(ev.n, 1))}%`; return;
      case 'saida': this.mostra(ev.texto, ev.tag || null, a); break;   // tag 'log': aviso do firmware, em cinza
      case 'placa':                    // o Console.descobre disse qual console e
        if (ev.mosaico) { a.nomePlaca = MOSAICO; this.mostra(T('mosaico_console'), 'aviso', a); }
        else if (a.nomePlaca === C3_OU_MOSAICO) a.nomePlaca = 'ESP32-C3';
        if (ativa) this._mostraAlvo(); else a.botao.textContent = a.rotulo();
        break;
      case 'pronto':
        a.ligado = true;
        if (ativa) this._mostraAlvo(); else a.botao.textContent = a.rotulo();
        this.mostra(T('ready_type_below_and_press_enter', this.nomeAlvo(a)), 'aviso', a);
        a.motor.pede({ op: 'estado' });
        a.motor.pede({ op: 'modulos' });
        if (ev.placa) a.motor.pede({ op: 'lingua' });
        break;
      case 'erro_alvo':
      case 'caiu': {
        a.ligado = false;
        const o = ev.ev === 'erro_alvo' ? T('did_not_open') : T('dropped');
        let msg = ev.texto;
        if (ev.ev === 'erro_alvo' && (ev.nome === 'NetworkError' || ev.nome === 'InvalidStateError')) msg = T('port_busy');
        else if (ev.ev === 'caiu' && a.tipo !== 'pc') msg = T('the_board_disappeared_from', a.rotuloPorta, msg);
        if (ativa) this._mostraAlvo('desligado');
        this.mostra(T('text', this.nomeAlvo(a), o, msg), 'erro', a);
        const espera = [...a.pendente.values()];   // nada fica esperando a resposta de uma placa que sumiu
        a.pendente.clear();
        for (const f of espera) f({ ok: false, caiu: true, erro: { linha: null, codigo: null, msg: o } });
        break;
      }
      case 'modulos':
        if (ev.lista) { a.modulos = ev.lista; if (ativa) this._mostraModulos(ev.lista); }
        if (a.pendente.has(ev.id)) { const f = a.pendente.get(ev.id); a.pendente.delete(ev.id); f(ev); }
        break;
      case 'texto_modulo':
        if (ev.texto == null) { this.aviso(T('could_not_open_module', ev.nome || '', ev.erro)); break; }
        this._carrega(ev.texto, null);     // modo placa: o texto e o da placa; Salvar volta para ela
        this.placaDoc = { nome: ev.nome, aba: a };
        this.atualizaTitulo();
        this.mostra(T('opened_from_the_board_save_sends_it_back', ev.nome, this.nomeAlvo(a)), 'aviso', a);
        break;
      case 'texto_bloco':
        if (ev.texto == null) { this.aviso(T('could_not_open_block', ev.n, ev.erro)); break; }
        this._carrega(ev.texto, null);     // o texto e o da flash da placa; Salvar grava nela
        this.blocoDoc = { n: ev.n, aba: a, texto: ev.texto };
        this._render(); this.atualizaTitulo();
        this.mostra(T('block_opened_from_the_board_save_writes_to_flash_l', ev.n, this.nomeAlvo(a)), 'aviso', a);
        break;
      case 'bloco':
      case 'arquivo':
      case 'wifi':
      case 'fim': {
        const f = a.pendente.get(ev.id);
        a.pendente.delete(ev.id);
        if (f) f(ev);
        break;
      }
      case 'estado':
        if (ev.pilha != null) a.estado = ev;
        if (ativa) this._mostraPilha(ev);
        break;
      case 'lingua': {
        const rotulo = ev.rotulo;
        if (rotulo !== a.rotuloPlaca || rotulo === '') {
          a.rotuloPlaca = rotulo;
          if (ativa) this.aplicaIdioma();
          if (rotulo === '') this.mostra(T('board_has_no_messages'), 'aviso', a);
          else if (rotulo && !paraORotulo(rotulo)) this.mostra(T('board_language_not_on_this_pc', rotulo), 'aviso', a);
        }
        break;
      }
      case 'see':
        a.see = ev;
        if (ativa) this._mostraSee(ev);
        break;
      case 'nao_vigia':
        a.naoVigia = ev;
        if (ativa) this._mostraNaoVigia();
        break;
    }
  }

  // So "SEE" no titulo. A resposta que nao diz o nome (uma primitiva) ganha o nome na frente.
  _mostraSee(ev) {
    const nome = (ev.palavra || '').toUpperCase();
    let t = ev.texto || '';
    if (ev.modulo) t = T(ev.modulo === 'modulo' ? 'see_is_a_module' : 'is_a_stored_module', nome);
    else if (t && nome && !t.toUpperCase().split(/\s+/).includes(nome)) t = `${nome}: ${t}`;
    $('txt-see').textContent = t;
  }

  _mostraNaoVigia() {                  // o aviso do Vigiar fica no painel, em cima da lista, ate a proxima acao
    const ev = this.aba.naoVigia, d = $('nao-vigia');
    d.hidden = !ev;
    if (ev) d.textContent = T(ev.que === 'modulo' ? 'watch_is_a_module' : ev.que === 'guardado' ? 'is_a_stored_module' : 'not_a_variable', ev.nome);
  }

  _mostraPilha(ev) {
    if (ev.pilha == null) {
      if (ev.compilando || ev.modulo) this.secoes['sec-pilha'].rotulo(T('compiling'));
      return;
    }
    const p = ev.pilha, r = ev.r;
    $('lbl-r').textContent = '  R: ' + String(r == null ? '' : r).padStart(14);
    const linhas = [];
    const n = Math.max(p.length, MIN_PILHA);
    for (let i = n; i >= 1; i--) {             // o topo embaixo, na posicao 1 (como a HP)
      const v = i <= p.length ? p[p.length - i] : '';
      linhas.push(String(i).padStart(3) + ': ' + String(v).padStart(14));
    }
    const t = $('txt-pilha');
    t.textContent = linhas.join('\n');
    t.scrollTop = t.scrollHeight;
    this.secoes['sec-pilha'].rotulo(`<${p.length}>`);
    const vs = ev.vars || {};
    const tv = $('txt-vars');
    tv.textContent = '';
    for (const [k, v] of Object.entries(vs)) {
      const s = el('span', '', k.padEnd(12) + ' ' + String(v).padStart(8));
      s.dataset.nome = k;
      if (tv.firstChild) tv.appendChild(document.createTextNode('\n'));
      tv.appendChild(s);
    }
  }

  _mostraModulos(lista) {
    const l = $('lista-mod');
    l.textContent = '';
    for (const m of lista) { const o = el('option', '', T(m.palavras === 1 ? 'word_count_1' : 'words', m.nome, m.palavras)); o.value = m.nome; o.title = o.textContent; l.appendChild(o); }
    this.secoes['sec-mod'].rotulo(`(${lista.length})`);
  }

  // -- tela virtual (tela.js): abre sozinha na primeira ordem; fechada pela pessoa, so volta com outro programa

  telaAbre(a) {
    if (!a.tela) a.tela = criaTela(`${TITULO} - ${T('screen')}`, b => a.motor.tecla(b));
    a.tela.mostra();
    return a.tela;
  }
  telaOrdem(cmd, a) {
    if (a.tela && a.tela.fechada && a.motor.ocupado) return;
    (a.tela && a.tela.aberta ? a.tela : this.telaAbre(a)).ordem(cmd);
  }

  // -- terminal

  mostra(texto, tag = null, aba = null) {
    const a = aba || this.aba;
    a.saida.push([texto, tag]);
    if (!this._quadro) this._quadro = requestAnimationFrame(() => this._descarrega());
  }

  _descarrega() {                       // junta o que chegou e escreve uma vez por quadro
    this._quadro = null;
    for (const a of this.abas.values()) {
      if (!a.saida.length) continue;
      const f = document.createDocumentFragment();
      let solto = '';
      for (const [t, tag] of a.saida) {
        if (!tag) { solto += t; continue; }
        if (solto) { f.appendChild(document.createTextNode(solto)); solto = ''; }
        f.appendChild(el('span', tag, t));
      }
      if (solto) f.appendChild(document.createTextNode(solto));
      a.saida = [];
      a.term.appendChild(f);
      if (a.term.childNodes.length > 4000) while (a.term.childNodes.length > 3000) a.term.removeChild(a.term.firstChild);
      a.term.scrollTop = a.term.scrollHeight;
    }
  }

  limpar() { this.aba.term.textContent = ''; }

  enviaEntrada() {
    const s = this.entrada.value;
    this.entrada.value = '';
    if (s.trim() && (!this.historico.length || this.historico[this.historico.length - 1] !== s)) this.historico.push(s);
    this.histI = this.historico.length;
    this.roda(s);
  }

  _historia(d) {
    if (!this.historico.length) return;
    this.histI = Math.max(0, Math.min(this.historico.length, this.histI + d));
    this.entrada.value = this.histI < this.historico.length ? this.historico[this.histI] : '';
  }

  parar() { this.aba.motor.parar(); }

  // Manda texto para a placa da aba ativa. depois(ev) roda quando chegar o "fim".
  roda(texto, linha0 = 1, depois = null, extra = {}) {
    const a = this.aba;
    if (!a.ligado) { this.mostra(T('is_not_connected_click_the_bottom_bar_to_choose', this.nomeAlvo()), 'erro'); return false; }
    const manda = () => {
      const i = this.proxId++;
      if (depois) a.pendente.set(i, depois);
      if (a.tela) a.tela.fechada = false;
      a.motor.pede(Object.assign({ op: 'run', id: i, texto, linha0 }, extra));
    };
    const nomes = modulosDoInstall(texto);
    if (nomes.length) this._antesDoInstall(a, nomes, manda); else manda();
    return true;
  }

  // O INSTALL descarta o codigo de maquina que o COMPILE-NATIVE guardou: se houver, pergunta antes.
  async _antesDoInstall(a, nomes, manda) {
    const ev = await this._pede(a, { op: 'nativos', nome: 'nat', nomes });
    const perde = (ev.nomes || []).join(', ');
    if (perde && !await this.dialogo({ texto: T('install_discards_native', perde), botoes: [[T('cancel'), false], [T('ok'), true]], cancela: false })) {
      this.mostra(T('install_cancelled', perde), 'aviso', a); return;
    }
    if (a.ligado) manda();
  }

  // -- Wi-Fi da placa (12/12/2026): a placa procura as redes, a pessoa escolhe e digita a senha escondida
  // (o mesmo caminho do wifi.bat). A senha vai so para a placa da aba; nada fica guardado aqui.

  _pedeWifi(a, q) {
    return new Promise(res => { const i = this.proxId++; a.pendente.set(i, res); a.motor.pede(Object.assign({ id: i }, q)); });
  }

  async ligarWifi() {
    const a = this.aba;
    if (!a.ligado) { this.mostra(T('is_not_connected_click_the_bottom_bar_to_choose', this.nomeAlvo()), 'erro'); return; }
    if (a.nomePlaca === MOSAICO) { await this.aviso(T('wifi_mosaico')); return; }
    if (a.tipo === 'pc') { await this.aviso(T('wifi_only_board')); return; }
    this.mostra(T('wifi_scanning') + '\n', 'aviso', a);
    const r = await this._pedeWifi(a, { op: 'wifi_redes' });
    if (r.caiu) return;
    if (r.erro === 'ocupada') { await this.aviso(T('wifi_busy')); return; }
    if (r.erro === 'nao_e_placa') { await this.aviso(T('wifi_only_board')); return; }
    if (r.erro) { await this.aviso(T('wifi_board_without_wifi', r.texto || '?')); return; }
    for (let escolha = null; ;) {
      escolha = await this._dialogoWifi(r.redes, escolha);
      if (!escolha) return;
      this.mostra(T('wifi_connecting', escolha.mostra) + '\n', 'aviso', a);
      const nome = escolha.nome;
      const res = await this._pedeWifi(a, { op: 'wifi_liga', nome, senha: escolha.senha });
      escolha.senha = '';
      if (res.caiu) return;
      if (res.erro) { await this.aviso(T('wifi_busy')); return; }
      if (res.ok) {
        this.mostra(res.texto + '\n', 'aviso', a);
        await this.aviso(T('wifi_ok', escolha.mostra));
        return;
      }
      const de_novo = await this.dialogo({ texto: T('wifi_failed', escolha.mostra, res.texto || '?'),
                                           botoes: [[T('wifi_try_again'), true], [T('cancel'), false]], cancela: false });
      if (!de_novo) return;
    }
  }

  // A tela da escolha: a lista das redes, "outra rede", e a senha num campo escondido. Devolve
  // {nome (bytes, como a placa mandou), mostra, senha} ou null.
  _dialogoWifi(redes, antes) {
    return new Promise(res => {
      const m = $('modal');
      const caixa = m.querySelector('.modal-caixa');
      caixa.textContent = '';
      caixa.appendChild(el('div', 'modal-titulo', T('wifi_title')));
      const OUTRA = -1;
      const lista = el('select', 'modal-entrada');
      if (redes.length) {
        caixa.appendChild(el('div', 'modal-texto', T('wifi_choose_network')));
        lista.size = Math.min(Math.max(redes.length + 1, 3), 10);
        redes.forEach((x, i) => {
          const sinal = x.rssi >= -60 ? T('wifi_signal_good') : x.rssi >= -75 ? T('wifi_signal_medium') : T('wifi_signal_weak');
          const o = el('option', '', `${x.mostra}   (${sinal}${x.aberta ? ', ' + T('wifi_open') : ''})`);
          o.value = String(i); lista.appendChild(o);
        });
      } else caixa.appendChild(el('div', 'modal-texto', T('wifi_no_network_found')));
      const outra = el('option', '', T('wifi_other_network')); outra.value = String(OUTRA); lista.appendChild(outra);
      caixa.appendChild(lista);
      const rotNome = el('div', 'modal-texto', T('wifi_network_name'));
      const nome = el('input', 'modal-entrada'); nome.spellcheck = false; nome.autocomplete = 'off';
      const rotSenha = el('div', 'modal-texto', T('wifi_password_label'));
      const senha = el('input', 'modal-entrada'); senha.type = 'password'; senha.autocomplete = 'new-password'; senha.spellcheck = false;
      const mostrar = el('label', 'modal-texto');
      const caixinha = el('input', ''); caixinha.type = 'checkbox';
      mostrar.append(caixinha, ' ' + T('wifi_show_password'));
      caixinha.onchange = () => { senha.type = caixinha.checked ? 'text' : 'password'; senha.focus(); };
      const nota = el('div', 'modal-texto', T('wifi_password_note'));
      const aviso = el('div', 'modal-texto');
      aviso.style.color = 'var(--erro, #c33)';
      caixa.append(rotNome, nome, rotSenha, senha, mostrar, nota, aviso);
      const atual = () => { const v = parseInt(lista.value, 10); return v >= 0 ? redes[v] : null; };
      const ajusta = () => {
        const r = atual(), sem = !!(r && r.aberta);
        rotNome.style.display = nome.style.display = r ? 'none' : '';
        for (const x of [rotSenha, senha, mostrar, nota]) x.style.display = sem ? 'none' : '';
        aviso.textContent = '';
      };
      lista.onchange = ajusta;
      let i0 = antes && antes.indice != null ? antes.indice : (redes.length ? 0 : OUTRA);
      lista.value = String(i0);
      if (antes && antes.indice === OUTRA) nome.value = antes.mostra;
      ajusta();
      const bb = el('div', 'modal-botoes');
      const fecha = v => {
        senha.value = ''; m.classList.remove('aberto'); document.removeEventListener('keydown', tecla, true);
        res(v); setTimeout(() => this.ed.focus(), 0);
      };
      const confirma = () => {
        const r = atual();
        const mostra = r ? r.mostra : nome.value.trim();
        const bytesNome = r ? r.nome : bytesParaTexto(new TextEncoder().encode(mostra));
        const s = r && r.aberta ? '' : senha.value;
        const tam = new TextEncoder().encode(s).length;
        if (!mostra || bytesNome.length > 32) { aviso.textContent = T('wifi_network_name_size'); (r ? lista : nome).focus(); return; }
        if (mostra.includes('"') || s.includes('"')) { aviso.textContent = T('wifi_quote'); return; }
        if (!(r && r.aberta) && !(tam >= 8 && tam <= 63 || /^[0-9a-fA-F]{64}$/.test(s))) {
          aviso.textContent = T('wifi_password_size'); senha.focus(); return;
        }
        fecha({ nome: bytesNome, mostra, senha: s, indice: r ? redes.indexOf(r) : OUTRA });
      };
      const b1 = el('button', 'principal', T('wifi_connect')); b1.onclick = confirma;
      const b2 = el('button', '', T('cancel')); b2.onclick = () => fecha(null);
      bb.append(b1, b2);
      caixa.appendChild(bb);
      const tecla = e => {
        if (e.key === 'Escape') { e.preventDefault(); e.stopPropagation(); fecha(null); }
        else if (e.key === 'Enter' && document.activeElement !== b2) { e.preventDefault(); e.stopPropagation(); confirma(); }
      };
      document.addEventListener('keydown', tecla, true);
      m.classList.add('aberto');
      setTimeout(() => { (atual() && atual().aberta ? lista : atual() ? senha : nome).focus(); }, 0);
    });
  }

  // -- editor: Ctrl+Enter, Ctrl+S

  linhas() { return this.ed.value.split('\n'); }
  linhaDoIndice(i) { let n = 1; const v = this.ed.value; for (let k = v.indexOf('\n'); k >= 0 && k < i; k = v.indexOf('\n', k + 1)) n++; return n; }
  indiceDaLinha(n) { const v = this.ed.value; let i = 0; for (let k = 1; k < n; k++) { const j = v.indexOf('\n', i); if (j < 0) return v.length; i = j + 1; } return i; }
  fimDaLinha(n) { const i = this.indiceDaLinha(n); const j = this.ed.value.indexOf('\n', i); return j < 0 ? this.ed.value.length : j; }

  rodarLinha() {
    const ed = this.ed;
    let texto, linha0;
    if (ed.selectionStart !== ed.selectionEnd) {
      const ini = ed.value.lastIndexOf('\n', ed.selectionStart - 1) + 1;
      texto = ed.value.slice(ini, ed.selectionEnd);
      linha0 = this.linhaDoIndice(ini);
    } else {                           // a definicao inteira em que o cursor esta, ou a linha
      const [a, b] = this.blocoDoCursor();
      const ls = this.linhas();
      texto = ls.slice(a - 1, b).join('\n'); linha0 = a;
      const alvo = b < ls.length ? this.fimDaLinha(b + 1) : this.fimDaLinha(b);
      ed.setSelectionRange(alvo, alvo);
      this._mostraLinha(this.linhaDoIndice(alvo));
      this._posicao();
    }
    this.roda(texto, linha0, ev => { if (!ev.ok && ev.erro && ev.erro.linha) this.marcaErro(ev.erro.linha); this.pedeModulos(); });
  }

  nomeModulo() {
    const m = /^\s*MODULE\s+(\S+)/im.exec(this.ed.value);
    return m ? m[1].toUpperCase() : null;
  }

  async salvar() {
    if (this.blocoDoc) { await this.gravaBloco(); return; }   // um bloco: grava direto na flash da placa
    if (this.placaDoc) {               // modo placa: volta para a RAM da placa, sem arquivo no PC
      const a = this.placaDoc.aba;
      if (!this.abas.has(a.n) || !a.ligado) { await this.aviso(T('the_board_of_is_not_connected_the_module_was_not_s', this.placaDoc.nome)); return; }
      if (a !== this.aba) this.selecionaAba(a);
      this.mandaModulo(); return;
    }
    if (!this.arquivo) { if (!await this.salvarComo()) return; }
    else if (!await this._grava(this.arquivo.handle)) return;
    if (this.arquivo && /\.(fs|fth|4th)$/i.test(this.arquivo.nome)) this.mandaModulo();
  }

  mandaModulo() {
    const linhas = this.linhas();
    const tr = trechoDoModulo(linhas);
    let texto, linha0, fora = 0;
    if (tr) {                          // so do MODULE ao END-MODULE; o resto e rascunho
      texto = linhas.slice(tr[0] - 1, tr[1]).join('\n'); linha0 = tr[0];
      const s = new Set();             // linhas fora com alguma palavra (comentario e linha em branco nao contam)
      for (const [k] of palavrasUteis(linhas)) if (k < tr[0] || k > tr[1]) s.add(k);
      fora = s.size;
    } else { texto = this.ed.value; linha0 = 1; }
    const modulo = tr ? this.nomeModulo() : null;
    const nome = this.nomeModulo() || (this.arquivo ? this.arquivo.nome : T('text_2'));
    this.marcaErro(0);
    const nLinhas = texto.split('\n').length - (texto.endsWith('\n') ? 1 : 0) || 1;
    const ok = this.roda(texto, linha0, ev => {
      if (ev.ok && modulo && ev.conferido === false) {   // o que esta na placa nao e o que foi mandado
        this.naoInstalar = modulo;
        this.marcaErro(ev.diferente);
        this.mostra(T('module_is_different', nome, ev.diferente) + '\n', 'erro');
      } else if (ev.ok) {
        this.naoInstalar = null;
        const aviso = (modulo ? T(ev.conferido ? 'module_checked' : 'module_not_checked') : '') + (fora ? T(fora === 1 ? 'line_outside_module_end_module_was_not_sent_use_ru' : 'lines_outside_module_end_module_were_not_sent_use', fora) : '');
        this.mostra(T(ev.linhas === 1 ? 'line_ok_s' : 'lines_ok_s', nome, ev.linhas, ev.tempo, aviso), 'aviso');
        if (this.placaDoc) { this.modificado = false; this.atualizaTitulo(); }   // o texto da placa agora e este
        if (ev.mudaram && ev.mudaram.length) this.mostra(T('letters_the_board_drops', nome, ev.mudaram.slice(0, 20).join(', ')), 'aviso');
      } else if (ev.erro) {
        if (ev.erro.linha) this.marcaErro(ev.erro.linha);
        this.mostra(T('error_at_line', nome, ev.erro.linha, ev.erro.msg), 'erro');
      }
      this.pedeModulos();
    }, { eco: false, mostrar: false, modulo });
    if (ok) this.mostra(T(nLinhas <= 1 ? 'sending_line' : 'sending_lines', nome, nLinhas), 'aviso');
  }

  marcaErro(n) {                       // n = 0 tira a marca
    this.linhaErro = n;
    this._linhasMarcadas();
    if (!n) return;
    const i = this.indiceDaLinha(n);
    this.ed.focus();
    this.ed.setSelectionRange(i, i);
    this._mostraLinha(n);
    this._posicao();
  }

  // -- coluna da direita

  see(palavra, foco = false) {         // mostra a definicao e deixa o campo vazio, pronto para o proximo nome
    palavra = (palavra || '').trim().split(/\s+/)[0];
    if (!palavra) return;
    this.seeUltima = palavra;
    this.secoes['sec-see'].abre();
    if (!this.aba.ligado) return;
    this.aba.motor.pede({ op: 'see', palavra });
    $('ent-see').value = '';
    if (foco) $('ent-see').focus();
  }

  seeCursor() {
    const ed = this.ed, pos = ed.selectionStart;
    const ini = ed.value.lastIndexOf('\n', pos - 1) + 1;
    const fim = ed.value.indexOf('\n', pos);
    const linha = ed.value.slice(ini, fim < 0 ? undefined : fim), col = pos - ini;
    const re = /\S+/g;
    let m;
    while ((m = re.exec(linha))) if (m.index <= col && col <= m.index + m[0].length) { this.see(m[0]); return; }
    this.see(this.seeUltima);
  }

  vigiar() {
    const n = $('ent-var').value.trim();
    this.secoes['sec-vars'].abre();
    if (!n || !this.aba.ligado) return;
    this.aba.naoVigia = null; this._mostraNaoVigia();
    this.aba.motor.pede({ op: 'watch', nome: n });
    $('ent-var').value = ''; $('ent-var').focus();
  }

  tirar() {
    const n = $('ent-var').value.trim();
    if (!n || !this.aba.ligado) return;
    this.aba.naoVigia = null; this._mostraNaoVigia();
    this.aba.motor.pede({ op: 'unwatch', nome: n });
    $('ent-var').value = ''; $('ent-var').focus();
  }

  // -- modulos da placa

  pedeModulos() { if (this.aba.ligado) this.aba.motor.pede({ op: 'modulos' }); }
  _moduloMarcado() { return $('lista-mod').value || null; }

  async abrirDaPlaca(nome = null) {
    if (!await this._podeDescartar()) return;
    const a = this.aba;
    if (!a.ligado) { this.mostra(T('connect_the_board_bottom_bar_to_open_one_of_its_mo'), 'erro'); return; }
    if (!nome) nome = await this._escolheModulo(a);
    if (!nome || !nome.trim()) return;
    a.motor.pede({ op: 'texto_modulo', nome: nome.trim().toUpperCase() });
  }

  async _escolheModulo(a) {            // mostra os modulos da placa, para clicar; devolve o nome ou null
    const ev = await this._pede(a, { op: 'modulos' });
    if (ev.caiu) return null;
    if (!ev.lista) { await this.aviso(T('wait_for_the_current_definition_module_or_word_to')); return null; }
    const nomes = [...ev.lista.map(m => m.nome), ...ev.outros];
    if (!nomes.length) { await this.aviso(T('no_modules_on_the_board')); return null; }
    const itens = [...ev.lista.map(m => T(m.palavras === 1 ? 'word_count_1' : 'words', m.nome, m.palavras)), ...ev.outros.map(n => T('stored_module', n))];
    const i = await this.escolhe(T('open_module_from_board').replace(/\.+$/, ''), T('choose_a_module'), itens);
    return i === null ? null : nomes[i];
  }

  async noModulo(palavra) {            // INSTALL ou COMPILE-NATIVE do modulo que esta no editor
    const n = trechoDoModulo(this.linhas()) ? this.nomeModulo() : null;
    if (!n) { await this.aviso(T('open_or_write_a_module_module_name_end_module_in_t')); return; }
    if (this.naoInstalar === n) { await this.aviso(T('module_is_different', n, '?')); return; }
    if (this.modificado) { await this.aviso(T('module_changed_and_was_not_saved_save_first_save_s', n, palavra)); return; }
    this.roda(`${palavra} ${n}`, 1, () => this.pedeModulos());
  }

  // -- blocos (16 linhas de 64, na flash da placa)

  async abrirBloco(n = null) {
    if (!await this._podeDescartar()) return;
    if (!this.aba.ligado) { await this.aviso(T('the_board_is_not_connected_connect_it_bottom_bar_t')); return; }
    if (n === null) {                  // mostra os blocos que tem texto, para clicar
      this.mostra(T('reading_the_board'), 'aviso');
      const ev = await this._pedeArquivo({ op: 'blocos', nome: 'blocks' });
      if (!ev) return;
      const itens = ev.blocos.map(b => `${b.n === 0 ? T('block_0_main') : T('block_n', b.n)}   ${b.texto || T('block_is_empty')}`);
      const i = await this.escolhe(T('open_block_from_board').replace(/\.+$/, ''), T('choose_a_block'), itens, T('another_number'));
      if (i === null) return;
      n = i === 'outro' ? await this.pergunta(T('block_number_on_the_board')) : ev.blocos[i].n;
    }
    if (n === null || !/^\s*\d+\s*$/.test(String(n))) return;
    this.aba.motor.pede({ op: 'texto_bloco', n: parseInt(n, 10) });
  }

  linhasDoBloco() {                    // como vao para o bloco: tab vira 4 espacos, sem espacos no fim
    const r = this.linhas().map(s => semFim(s.replace(/\t/g, '    ')));
    while (r.length && !r[r.length - 1]) r.pop();
    return r;
  }

  async gravaBloco() {                 // devolve se gravou
    const d = this.blocoDoc, a = d.aba, linhas = this.linhasDoBloco();
    if (!this.abas.has(a.n) || !a.ligado) { await this.aviso(T('the_board_of_block_is_not_connected_the_block_was', d.n)); return false; }
    const longas = linhas.map((s, k) => s.length > 64 ? k + 1 : 0).filter(k => k), partes = [];
    if (longas.length) partes.push(T(longas.length === 1 ? 'line_goes_past_column_64' : 'lines_go_past_column_64', longas.join(', ')));
    if (linhas.length > 16) partes.push(T('the_text_goes_past_line_16'));
    if (partes.length) { await this.aviso(T('block_was_not_saved_what_goes_past_is_in_red', d.n, partes.join('; '))); return false; }
    if (d.n === 0 && !await this._alertaBloco0(d.texto)) return false;
    if (a !== this.aba) this.selecionaAba(a);
    this.marcaErro(0);
    this.mostra(T('saving_block', d.n), 'aviso', a);
    const texto = this.ed.value;
    const ev = await this._pede(a, { op: 'grava_bloco', n: d.n, linhas });
    if (ev.ok) {
      d.texto = linhas.join('\n') + '\n';
      this.mostra(T('block_saved_to_flash', d.n, this.nomeAlvo(a)), 'aviso', a);
      if (this.ed.value === texto) this.modificado = false;
      this.atualizaTitulo();
      return true;
    }
    const e = ev.erro || {};
    const msg = e.codigo === -264 ? T('an_all_blank_block_0_is_not_accepted_the_old_one_s')
              : e.codigo === -263 ? T('block_0_failed_when_run_the_old_one_stays_263', e.msg) : e.msg || T('error_2');
    if (e.linha) this.marcaErro(e.linha);
    this.mostra(T('block_was_not_saved', d.n, msg), 'erro', a);
    return false;
  }

  // O risco de mudar o bloco 0, e o backup do texto que esta na placa (antes). Devolve se e para gravar.
  async _alertaBloco0(antes) {
    if (!antes.trim() || !window.showSaveFilePicker) {   // nao ha o que guardar, ou o navegador nao grava arquivos
      return this.dialogo({ texto: T('block_0_risk') + T('block_0_save_it'), botoes: [[T('cancel'), false], [T('ok'), true]], cancela: false });
    }
    const r = await this.simNaoCancela(T('block_0_risk') + T('block_0_backup_first'));
    if (!r) return r === false;
    let h;
    try {
      h = await window.showSaveFilePicker({ suggestedName: T('block_0_backup_name'), types: [{ description: 'Forth', accept: { 'text/plain': ['.fs'] } }] });
    } catch (e) { return false; }      // desistiu
    try { const w = await h.createWritable(); await w.write(antes); await w.close(); }
    catch (e) { await this.aviso(T('block_0_backup_failed', e.message)); return false; }
    this.mostra(T('block_0_backup_saved', h.name), 'aviso');
    return true;
  }

  async carregarBloco() {              // n LOAD
    const d = this.blocoDoc;
    if (!d) { await this.aviso(T('open_a_block_from_the_board_first_file_open_block')); return; }
    if (d.n === 0) { await this.aviso(T('block_0_runs_by_itself_on_every_boot_of_the_board')); return; }
    if (this.modificado) {
      const r = await this.simNaoCancela(T('block_changed_and_was_not_saved_yes_save_and_load', d.n));
      if (r === null || (r && !await this.gravaBloco())) return;
    }
    if (d.aba !== this.aba) this.selecionaAba(d.aba);
    this.roda(`${d.n} LOAD`, 1, ev => {
      const m = !ev.ok && ev.erro ? LINHA_BLOCO.exec(ev.erro.msg || '') : null;
      if (m) this.marcaErro(parseInt(m[1], 10));
      this.pedeModulos();
    });
  }

  // Com um bloco aberto aparecem Carregar e a regua; INSTALL e COMPILE-NATIVE so com MODULE ... END-MODULE.
  _modoDoc(modulo) {
    const bloco = !!this.blocoDoc;
    $('bt-carregar').hidden = !bloco; $('bt-novo-mod').hidden = bloco; $('regua').hidden = !bloco;
    $('bt-install').hidden = $('bt-native').hidden = bloco || !modulo;
    $('dica').textContent = T(bloco ? 'save_writes_the_block_to_the_board_s_flash_load_ru' : 'save_ctrl_s_sends_to_the_board_run_ctrl_enter_the');
    if (bloco) {                       // a regua alinhada com a primeira coluna do texto
      const e = getComputedStyle(this.ed), r = $('regua');
      r.style.font = e.font; r.style.paddingLeft = (this.ed.getBoundingClientRect().left - $('edw').getBoundingClientRect().left + parseFloat(e.paddingLeft)) + 'px';
    }
  }

  // -- arquivos da flash da placa (no Mosaico, /nand/aia): so quando a pessoa pede pelo menu

  _pede(a, q) {
    return new Promise(res => { const i = this.proxId++; a.pendente.set(i, res); a.motor.pede(Object.assign({ id: i }, q)); });
  }

  async _pedeArquivo(q) {              // o evento, ou null (o erro ja foi mostrado)
    const a = this.aba;
    if (!a.ligado) { await this.aviso(T('is_not_connected_click_the_bottom_bar_to_choose', this.nomeAlvo())); return null; }
    const ev = await this._pede(a, q);
    this._posicao();
    if (ev.ok || ev.existe) return ev;
    this.mostra(T('file_failed', q.nome, ev.erro && ev.erro.msg || ev.erro), 'erro', a);
    return null;
  }

  async abrirArquivoDaPlaca(nome = null) {
    if (!await this._podeDescartar()) return;
    nome = (nome || await this.pergunta(T('file_name_on_the_board')) || '').trim();
    if (!nome) return;
    const ev = await this._pedeArquivo({ op: 'le_arquivo', nome });
    if (!ev) return;
    if (!eTexto(textoParaBytes(ev.dados))) { await this.aviso(T('not_a_text_file', nome)); return; }
    this._carrega(utf8(ev.dados).replace(/\r\n/g, '\n'), null);
    this.mostra(T('file_opened', nome), 'aviso');
  }

  async _envia(nome, dados) {          // se o arquivo ja existe na placa, pergunta antes de trocar; devolve se foi
    this.mostra(T('file_sending', nome, dados.length), 'aviso');
    let ev = await this._pedeArquivo({ op: 'envia_arquivo', nome, dados, trocar: false });
    if (ev && ev.existe) {
      if (!await this.confirma(T('file_exists_replace', nome))) return false;
      ev = await this._pedeArquivo({ op: 'envia_arquivo', nome, dados, trocar: true });
    }
    if (ev) this.mostra(T('file_sent', nome), 'aviso');
    return !!ev;
  }

  async _arquivoSalvo() {              // {nome, dados} do arquivo do computador, ja salvo; null se a pessoa desistiu
    if (!this.arquivo) { if (!await this.salvarComo()) return null; }
    else if (this.modificado && !await this._grava(this.arquivo.handle)) return null;
    return { nome: this.arquivo.nome, dados: bytesParaTexto(new Uint8Array(await (await this.arquivo.handle.getFile()).arrayBuffer())) };
  }

  async enviarArquivo(nome = null) {
    const f = await this._arquivoSalvo();
    if (!f) return;
    nome = (nome || await this.pergunta(T('file_name_on_the_board'), f.nome) || '').trim();
    if (nome) await this._envia(nome, f.dados);
  }

  // O programa vai para /nand/aia e entra no menu do Mosaico. O navegador nao deixa ler o arquivo vizinho sozinho:
  // por isso a pessoa escolhe o .icon, ou diz que nao tem.
  async porNoMenu() {
    if (this.aba.nomePlaca !== MOSAICO) { await this.aviso(T('only_on_the_mosaico')); return; }
    const f = await this._arquivoSalvo();
    if (!f) return;
    let icone = '';
    const quer = await this.simNaoCancela(T('choose_an_icon_file'));
    if (quer === null) return;
    if (quer) {
      let h;
      try { [h] = await window.showOpenFilePicker({ types: [{ description: 'Icon', accept: { 'text/plain': ['.icon'] } }] }); } catch (e) { return; }
      icone = h.name;
      if (!await this._envia(icone, bytesParaTexto(new Uint8Array(await (await h.getFile()).arrayBuffer())))) return;
    }
    if (!await this._envia(f.nome, f.dados)) return;
    const ev = await this._pedeArquivo({ op: 'no_menu', nome: f.nome, icone });
    if (ev) this.mostra(T('in_the_menu', f.nome, ev.resposta || ''), 'aviso');
  }

  // -- arquivos (File System Access do Chrome e do Edge: Salvar grava no mesmo arquivo)

  _carrega(texto, arquivo) {
    this.ed.value = texto;             // trocar o valor zera o Desfazer, como o edit_reset do Python
    this.ed.setSelectionRange(0, 0);
    this.ed.scrollTop = 0; this.ed.scrollLeft = 0;
    this.arquivo = arquivo;
    this.placaDoc = this.blocoDoc = this.forma = this.lido = null;
    this.modificado = false; this.linhaErro = 0; this.achado = null;
    this._render(); this.atualizaTitulo(); this._posicao();
  }

  // Grava no computador, com o fim de linha, o BOM e a codificacao que o arquivo tinha. O navegador escreve numa copia
  // e so troca no close(); depois le de volta e confere. Devolve se gravou.
  async _grava(handle) {
    let t = this.ed.value;
    try {
      if (t !== this.lido) {           // sem mudanca, nao toca no arquivo
        if (!t.endsWith('\n')) t += '\n';
        const f = this.forma || { fim: WINDOWS ? '\r\n' : '\n', bom: false, latin1: false };
        const s = t.replace(/\n/g, f.fim);
        const b = f.latin1 && !/[^\x00-\xff]/.test(s) ? textoParaBytes(s) : new TextEncoder().encode((f.bom ? '\ufeff' : '') + s);
        const w = await handle.createWritable();
        try { await w.write(b); } catch (e) { try { await w.abort(); } catch (x) { /* ja solto */ } throw e; }
        await w.close();
        const veio = new Uint8Array(await (await handle.getFile()).arrayBuffer());
        if (veio.length !== b.length || veio.some((x, k) => x !== b[k])) throw new Error('the copy read back is different');
        this.lido = null;
      }
    } catch (e) {
      if (e && e.name !== 'AbortError') await this.aviso(T('file_was_not_saved', String(e && e.message || e)));
      return false;
    }
    if (this.ed.value === t || this.ed.value + '\n' === t) this.modificado = false;   // mudou enquanto gravava: continua por salvar
    this.atualizaTitulo();
    return true;
  }

  async _podeDescartar() {
    if (!this.modificado) return true;
    const r = await this.simNaoCancela(T('the_text_changed_save_first'));
    if (r === null) return false;
    if (r) {
      await this.salvar();
      if (this.arquivo && this.modificado) return false;   // nao conseguiu gravar: o texto fica
    }
    return true;
  }

  async novo() { if (await this._podeDescartar()) this._carrega('', null); }   // palavras soltas, do jeito ANSI

  async novoModulo() {
    if (!await this._podeDescartar()) return;
    let nome = await this.pergunta(T('name_of_the_new_module'), '');
    nome = (nome || '').trim().toUpperCase();
    if (!nome) return;
    if (!/^\S+$/.test(nome)) { await this.aviso(T('a_module_name_is_a_single_word_without_spaces')); return; }
    this._carrega(`MODULE ${nome}\n\n\nEND-MODULE\n`, null);
    const i = this.indiceDaLinha(2);
    this.ed.focus(); this.ed.setSelectionRange(i, i); this._posicao();
  }

  async abrir() {
    if (!await this._podeDescartar()) return;
    if (!window.showOpenFilePicker) { this.aviso(T('browser_without_files')); return; }
    let h;
    try {
      [h] = await window.showOpenFilePicker({ types: [   // tipo proprio: com text/plain o navegador acrescentaria os .txt
        { description: 'Forth', accept: { 'text/x-forth': ['.fs'] } }, { description: T('other_forth_files'), accept: { 'text/x-forth': ['.fth', '.4th'] } }] });
    } catch (e) { return; }            // a pessoa desistiu
    const b = new Uint8Array(await (await h.getFile()).arrayBuffer());
    if (!eTexto(b)) { await this.aviso(T('not_a_text_file', h.name)); return; }   // imagem, programa...: o editor fica como estava
    let texto, latin1 = false;
    const bom = b[0] === 0xEF && b[1] === 0xBB && b[2] === 0xBF;
    try { texto = new TextDecoder('utf-8', { fatal: true }).decode(b); } catch (e) { texto = bytesParaTexto(b); latin1 = true; }
    const crlf = (texto.match(/\r\n/g) || []).length, lf = (texto.match(/\n/g) || []).length;
    this._carrega(texto.replace(/\r\n/g, '\n'), { handle: h, nome: h.name });
    this.forma = { fim: lf ? (crlf * 2 >= lf ? '\r\n' : '\n') : (WINDOWS ? '\r\n' : '\n'), bom, latin1 };
    this.lido = this.ed.value;
    this.ed.focus();
  }

  async salvarComo() {
    if (!window.showSaveFilePicker) { this.aviso(T('browser_without_files')); return false; }
    let h;
    try {
      h = await window.showSaveFilePicker({
        suggestedName: (this.blocoDoc ? `bloco${this.blocoDoc.n}` : (this.nomeModulo() || 'modulo').toLowerCase()) + '.fs',
        types: [{ description: 'Forth', accept: { 'text/plain': ['.fs'] } }],
      });
    } catch (e) { return false; }
    this.lido = null;
    if (!await this._grava(h)) return false;
    this.arquivo = { handle: h, nome: h.name };
    this.placaDoc = this.blocoDoc = null;   // vira modo copia: o arquivo do PC
    this._render(); this.atualizaTitulo();
    return true;
  }

  atualizaTitulo() {
    const nome = this.blocoDoc ? T('block', this.blocoDoc.n, this.nomeAlvo(this.blocoDoc.aba))
               : this.placaDoc ? `${this.placaDoc.nome} · ${this.nomeAlvo(this.placaDoc.aba)}`
               : this.arquivo ? this.arquivo.nome : T('untitled');
    document.title = `${this.modificado ? '• ' : ''}${nome} — ${TITULO}`;
  }

  // -- editar

  _desfaz(op) { this.ed.focus(); document.execCommand(op); }

  async buscar() {
    const s = await this.pergunta(T('find_2'), this.busca);
    if (s) { this.busca = s; this.buscarDeNovo(); }
  }

  buscarDeNovo() {
    if (!this.busca) { this.buscar(); return; }
    const v = this.ed.value.toLowerCase(), b = this.busca.toLowerCase();
    let i = v.indexOf(b, this.ed.selectionStart + 1);
    if (i < 0) i = v.indexOf(b);
    if (i < 0) { $('pos').textContent = T('not_found', this.busca); return; }
    this.achado = [i, i + b.length];
    this.ed.focus();
    this.ed.setSelectionRange(i, i);
    this._render();
    this._mostraLinha(this.linhaDoIndice(i));
    this._posicao();
  }

  _posicao() {
    const ed = this.ed, p = ed.selectionStart;
    const l = this.linhaDoIndice(p), c = p - (ed.value.lastIndexOf('\n', p - 1) + 1);
    $('pos').textContent = T('line_column', l, c + 1);
    this._marcaEnvio();
  }

  blocoDoCursor() { return blocoDaLinha(this.linhas(), this.linhaDoIndice(this.ed.selectionStart)); }

  // Fundo de outra cor no que o Ctrl+Enter vai mandar: a selecao, ou a definicao inteira do cursor, ou a linha.
  _marcaEnvio() {
    const ed = this.ed;
    this.envio = ed.selectionStart !== ed.selectionEnd ? [0, 0] : this.blocoDoCursor();
    this._linhasMarcadas();
  }

  _linhasMarcadas() {
    const ls = this.cores.children;
    for (const d of this.cores.querySelectorAll('.envio, .erro')) d.classList.remove('envio', 'erro');
    for (let n = this.envio[0]; n && n <= this.envio[1]; n++) if (ls[n - 1]) ls[n - 1].classList.add('envio');
    if (this.linhaErro && ls[this.linhaErro - 1]) ls[this.linhaErro - 1].classList.add('erro');
  }

  _mostraLinha(n) {                    // rola o editor ate a linha n, se ela estiver fora
    const lh = this._alturaLinha(), ed = this.ed, y = (n - 1) * lh;
    if (y < ed.scrollTop || y + lh > ed.scrollTop + ed.clientHeight - lh) ed.scrollTop = Math.max(0, y - ed.clientHeight / 2);
  }

  _alturaLinha() { return parseFloat(getComputedStyle(this.ed).lineHeight) || 20; }

  // -- as cores: o texto do editor fica transparente e, por baixo, uma copia pintada acompanha a rolagem

  _agenda() { if (!this._pintando) { this._pintando = true; requestAnimationFrame(() => { this._pintando = false; this._render(); }); } }

  // Cores simples: comentarios, definicoes, numeros e textos entre aspas (o colore do Python).
  _tokens(linhas) {
    const r = [];
    let emPar = false;
    for (const linha of linhas) {
      const t = [];
      let pos = 0, proxNome = false;
      r.push(t);
      if (emPar) {
        const f = linha.indexOf(')');
        t.push([0, f >= 0 ? f + 1 : linha.length, 'comentario']);
        if (f < 0) continue;
        emPar = false; pos = f + 1;
      }
      const re = /\S+/g;
      let m;
      while ((m = re.exec(linha))) {
        if (m.index < pos) continue;
        const w = m[0], W = w.toUpperCase(), s = m.index, e = s + w.length;
        if (w === '\\') { t.push([s, linha.length, 'comentario']); break; }
        if (w === '(' || w === '.(') {
          const f = linha.indexOf(')', e);
          t.push([s, f >= 0 ? f + 1 : linha.length, 'comentario']);
          if (f < 0) { emPar = w === '('; break; }
          pos = f + 1; continue;
        }
        if (ASPAS.has(W)) {
          const f = linha.indexOf('"', e + 1);
          t.push([s, f >= 0 ? f + 1 : linha.length, 'texto']);
          pos = f >= 0 ? f + 1 : linha.length; continue;
        }
        if (proxNome || W === ':' || W === ';' || W === 'MODULE' || W === 'END-MODULE') {
          t.push([s, e, 'definicao']);
          proxNome = (W === ':' || W === 'MODULE') && !proxNome;
          continue;
        }
        if (NUMERO.test(w)) t.push([s, e, 'numero']);
      }
    }
    return r;
  }

  _render() {
    const linhas = this.linhas();
    const toks = this._tokens(linhas);
    const tr = this.blocoDoc ? null : trechoDoModulo(linhas);
    this._modoDoc(!!tr);
    let achado = null;                 // [linha, ini, fim] do que o Buscar achou
    if (this.achado) {
      const n = this.linhaDoIndice(this.achado[0]), i0 = this.indiceDaLinha(n);
      achado = [n, this.achado[0] - i0, this.achado[1] - i0];
    }
    const partes = [];
    for (let k = 0; k < linhas.length; k++) {
      const n = k + 1, linha = linhas[k];
      const fora = tr && (n < tr[0] || n > tr[1]);    // fora do modulo: rascunho, apagado
      const marcas = toks[k].slice();
      if (this.blocoDoc) {             // o que passa da coluna 64 (o tab conta 4) ou da linha 16
        let col = 0, i = 0;
        if (n <= 16) while (i < linha.length && (col += linha[i] === '\t' ? 4 : 1) <= 64) i++;
        if (linha.slice(i).trim()) marcas.push([i, linha.length, 'excesso']);
      }
      if (achado && achado[0] === n) marcas.push([achado[1], achado[2], 'achado']);
      partes.push(`<div class="l${fora ? ' rascunho' : ''}">${this._pinta(linha, marcas)}</div>`);
    }
    this.cores.innerHTML = partes.join('');
    if (this._nLinhas !== linhas.length) {
      this._nLinhas = linhas.length;
      let s = '';
      for (let n = 1; n <= linhas.length; n++) s += n + '\n';
      this.numeros.textContent = s;
    }
    this._linhasMarcadas();
    this._largura(); this._rola();
  }

  _pinta(linha, marcas) {
    if (!marcas.length) return html(linha);
    const cortes = new Set([0, linha.length]);
    for (const [a, b] of marcas) { cortes.add(Math.max(0, Math.min(a, linha.length))); cortes.add(Math.max(0, Math.min(b, linha.length))); }
    const cs = [...cortes].sort((x, y) => x - y);
    let s = '';
    for (let i = 0; i + 1 < cs.length; i++) {
      const a = cs[i], b = cs[i + 1];
      if (a === b) continue;
      const cl = marcas.filter(m => m[0] <= a && b <= m[1]).map(m => m[2]);
      const t = html(linha.slice(a, b));
      s += cl.length ? `<span class="${cl.join(' ')}">${t}</span>` : t;
    }
    return s;
  }

  _largura() { this.cores.style.minWidth = Math.max(this.ed.scrollWidth, this.ed.clientWidth) + 'px'; }

  _rola() {
    const x = this.ed.scrollLeft, y = this.ed.scrollTop;
    this.cores.style.transform = `translate(${-x}px, ${-y}px)`;
    this.numeros.style.transform = `translateY(${-y}px)`;
  }

  // -- dialogos proprios (nada de janela do sistema)

  dialogo({ titulo = TITULO, texto = '', pre = null, entrada = null, lista = null, botoes, cancela = null }) {
    return new Promise(res => {
      const m = $('modal');
      const caixa = m.querySelector('.modal-caixa');
      caixa.textContent = '';
      caixa.appendChild(el('div', 'modal-titulo', titulo));
      if (texto) caixa.appendChild(el('div', 'modal-texto', texto));
      if (pre !== null) caixa.appendChild(el('pre', 'modal-pre', pre));
      let ent = null;
      if (entrada !== null) { ent = el('input', 'modal-entrada'); ent.value = entrada; ent.spellcheck = false; caixa.appendChild(ent); }
      let esc = null;
      if (lista) {                     // __lista__: o indice do item marcado
        esc = el('select', 'modal-entrada'); esc.size = Math.min(Math.max(lista.length, 4), 14);
        lista.forEach((s, i) => { const o = el('option', '', s); o.value = String(i); esc.appendChild(o); });
        esc.selectedIndex = 0; esc.ondblclick = () => { if (esc.selectedIndex >= 0) fecha(esc.selectedIndex); };
        caixa.appendChild(esc);
      }
      const valor = v => v === '__entrada__' ? ent.value : v === '__lista__' ? (esc.selectedIndex < 0 ? cancela : esc.selectedIndex) : v;
      const bb = el('div', 'modal-botoes');
      const fecha = v => { m.classList.remove('aberto'); document.removeEventListener('keydown', tecla, true); res(v); setTimeout(() => this.ed.focus(), 0); };
      botoes.forEach(([rot, v], i) => {
        const b = el('button', i === 0 ? 'principal' : '', rot);
        b.onclick = () => fecha(valor(v));
        bb.appendChild(b);
      });
      caixa.appendChild(bb);
      const tecla = e => {
        if (e.key === 'Escape') { e.preventDefault(); e.stopPropagation(); fecha(cancela); }
        else if (e.key === 'Enter' && (ent || esc ? document.activeElement === (ent || esc) : true)) {
          e.preventDefault(); e.stopPropagation(); fecha(valor(botoes[0][1]));
        }
      };
      document.addEventListener('keydown', tecla, true);
      m.classList.add('aberto');
      setTimeout(() => { if (ent) { ent.focus(); ent.select(); } else if (esc) esc.focus(); else bb.firstChild.focus(); }, 0);
    });
  }

  pergunta(texto, valor = '') { return this.dialogo({ texto, entrada: valor, botoes: [[T('ok'), '__entrada__'], [T('cancel'), null]], cancela: null }); }
  escolhe(titulo, texto, lista, outro = null) {   // o indice, "outro" (o botao a mais) ou null (desistiu)
    return this.dialogo({ titulo, texto, lista, botoes: [[T('open'), '__lista__'], [T('cancel'), null], ...(outro ? [[outro, 'outro']] : [])], cancela: null });
  }
  confirma(texto) { return this.dialogo({ texto, botoes: [[T('ok'), true], [T('cancel'), false]], cancela: false }); }
  aviso(texto) { return this.dialogo({ texto, botoes: [[T('ok'), true]], cancela: true }); }
  simNaoCancela(texto) { return this.dialogo({ texto, botoes: [[T('yes'), true], [T('no'), false], [T('cancel'), null]], cancela: null }); }
}

window.addEventListener('DOMContentLoaded', () => {
  if (!inglesOk()) {                   // sem a lingua de base a instalacao esta quebrada: nao abre
    document.body.textContent = 'AIA-FORTH: the language file idiomas/en.json is missing or damaged. Please install AIA-FORTH again.';
    return;
  }
  preparaMarcas();
  window.app = new App();
});
