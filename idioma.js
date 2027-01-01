// A lingua do editor no navegador: os mesmos idiomas/<lingua>.json do editor em Python (05/11), trazidos
// para o navegador pelo montar_idiomas.py (o idiomas.js). E o editor/console/idioma.py em JavaScript.
//
// A regra (autor, 06/11): a preferencia vale sem placa; com placa ligada, o editor segue a lingua da
// placa; se este computador nao tiver essa lingua, fica em ingles. Cada aba segue a sua placa.
// O en.json e obrigatorio: sem ele o editor nao abre. As palavras do Forth nunca mudam.
// Aqui nada pode derrubar o programa: arquivo ruim ou chave faltando caem no ingles, ou na propria chave.
'use strict';

const IDIOMA_PADRAO = 'en';
const CHAVE_PREFERENCIA = 'aia-forth.idioma';      // o navegador lembra a preferencia (localStorage)
const LINGUAS = (typeof window !== 'undefined' && window.AIA_IDIOMAS) || {};

function _inteira(d) {
  return !!(d && typeof d.meta === 'object' && d.meta && d.meta.name && d.meta.language &&
            d.editor && typeof d.editor === 'object' && Object.keys(d.editor).length &&
            d.board && typeof d.board === 'object' && Object.keys(d.board).length);
}

function inglesOk() { return _inteira(LINGUAS[IDIOMA_PADRAO]); }

function disponiveis() {               // {codigo: nome da lingua}, so das inteiras
  const r = {};
  for (const k of Object.keys(LINGUAS).sort()) if (_inteira(LINGUAS[k])) r[k] = LINGUAS[k].meta.name;
  return r;
}

function _prefGuardada() {
  let i = null;
  try { i = localStorage.getItem(CHAVE_PREFERENCIA); } catch (e) { i = null; }
  if (i && _inteira(LINGUAS[i])) return i;
  i = typeof window !== 'undefined' && window.AIA_LINGUA_PACOTE;   // 26/12/2026: um pacote por lingua
  return i && _inteira(LINGUAS[i]) ? i : IDIOMA_PADRAO;
}

let _preferencia = _prefGuardada();
let IDIOMA = _preferencia;
let _textos = LINGUAS[IDIOMA] || {};
const _reserva = LINGUAS[IDIOMA_PADRAO] || {};

function preferencia() { return _preferencia; }

function definePreferencia(k) {
  if (!_inteira(LINGUAS[k])) return;
  _preferencia = k;
  try { localStorage.setItem(CHAVE_PREFERENCIA, k); } catch (e) { /* sem lugar para guardar: vale ate fechar */ }
}

function defineIdioma(k) {             // troca a lingua dos textos; a janela reaplica os rotulos
  if (_inteira(LINGUAS[k])) { IDIOMA = k; _textos = LINGUAS[k]; }
}

function paraORotulo(rotulo) {         // o arquivo da lingua com este rotulo ("pt-BR"), ou null
  for (const k of Object.keys(disponiveis())) if (LINGUAS[k].meta.language === rotulo) return k;
  return null;
}

function _formata(s, valores) {        // "{0}" e "{1}", como o format do Python
  let falta = false;
  const r = s.replace(/\{(\d+)\}/g, (_, n) => {
    if (+n >= valores.length) { falta = true; return ''; }
    return String(valores[+n]);
  });
  return falta ? null : r;
}

// Os textos do editor: a parte "editor" (a mesma do editor em Python) e a parte "web" (so do navegador).
function T(chave, ...valores) {
  for (const origem of [_textos, _reserva]) {
    for (const parte of ['editor', 'web']) {
      const s = origem[parte] && origem[parte][chave];
      if (typeof s === 'string') {
        const r = valores.length ? _formata(s, valores) : s;
        if (r !== null) return r;
      }
    }
  }
  return [chave, ...valores.map(String)].join(' ');
}

function ajuda() { return ((_textos.help || _reserva.help || [])).join('\n'); }

function daPlaca(chave) {              // como a placa escreve esta mensagem em cada lingua (firmware antigo)
  const vistos = [];
  for (const k of Object.keys(disponiveis())) {
    const s = LINGUAS[k].board[chave];
    if (typeof s === 'string' && s && !vistos.includes(s)) vistos.push(s);
  }
  return vistos;
}
