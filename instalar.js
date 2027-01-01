// AIA-FORTH: a pagina que instala o firmware pelo navegador (29/12/2026). O trabalho com a placa esta no gravador.js; aqui
// ficam os passos, os textos e os botoes. Passos: escolher a porta -> reconhecer -> perguntar -> gravar e conferir ->
// reiniciar -> testar. Nada e apagado antes de a pessoa responder.
'use strict';

const pega = id => document.getElementById(id);
const VERSAO_FIRMWARE = (window.AIA_FIRMWARE_VERSAO || '');
let trabalhando = false, desenha = () => {};
let ligado = null;                     // o Gravador com a porta aberta, para soltar a placa se a pessoa sair da pagina
let desistir = null;                   // o que o "Voltar" do navegador faz nesta tela: o mesmo que o botao Cancelar

function mostra(recado, { tipo = '', nota = '', botoes = [], barra = null } = {}) {
  pega('nano').hidden = trabalhando;     // no meio de uma instalacao, so o que e dela
  desistir = (botoes.find(b => b[0] === 'cancel') || [])[1] || null;
  desenha = () => {                    // guardado para refazer quando a lingua muda
    const valor = x => typeof x === 'function' ? x() : x;
    pega('recado').textContent = valor(recado); pega('recado').hidden = !valor(recado); pega('recado').className = tipo;
    pega('nota').textContent = valor(nota).replaceAll('COMPILE-NATIVE', 'COMPILE\u2011NATIVE');   // nao parte no fim da linha
    pega('nota').hidden = !valor(nota);
    pega('barra').hidden = barra === null; if (barra !== null) pega('barra').value = barra;
    pega('botoes').replaceChildren(...botoes.map(([chave, faz, forte]) => {
      const b = document.createElement('button');
      b.textContent = T(chave); b.onclick = faz; if (forte) b.className = 'forte';
      return b;
    }));
  };
  desenha();
}

function aplicaLingua() {
  document.documentElement.lang = LINGUAS[IDIOMA].meta.language;
  document.title = T('install_title');
  for (const e of document.querySelectorAll('[data-t]')) e.textContent = T(e.dataset.t);
  pega('versao').textContent = VERSAO_FIRMWARE ? T('install_version', VERSAO_FIRMWARE) : '';
  const ls = disponiveis();
  pega('linguas').replaceChildren(...Object.keys(ls).map(k => {
    const b = document.createElement('button');
    b.textContent = ls[k]; b.lang = LINGUAS[k].meta.language; b.setAttribute('aria-pressed', String(k === IDIOMA));
    b.onclick = () => { definePreferencia(k); defineIdioma(k); aplicaLingua(); };
    return b;
  }));
  desenha();
}

function trazFirmware(chip) {          // so o arquivo da placa ligada; por <script> funciona tambem aberto do disco
  window.AIA_FIRMWARE = window.AIA_FIRMWARE || {};
  if (window.AIA_FIRMWARE[chip]) return Promise.resolve(window.AIA_FIRMWARE[chip]);
  return new Promise((res, rej) => {
    const s = document.createElement('script');
    s.src = 'firmware/firmware-' + chip + '.js';
    s.onload = () => window.AIA_FIRMWARE[chip] ? res(window.AIA_FIRMWARE[chip]) : rej(new FalhaGravacao('install_no_firmware'));
    s.onerror = () => { s.remove(); rej(new FalhaGravacao('install_no_firmware')); };
    document.head.append(s);
  });
}

// os nomes das portas vem antes da janela do navegador, em toda tela cujo botao a abre
function inicio() { trabalhando = false; mostra('', { nota: () => T('install_ports'), botoes: [['install_button', comeca, true], ['install_open_editor', abreEditor]] }); }

// 31/12/2026: "Voltar" no meio deixava a placa no modo de gravacao, sem a porta. Agora ele vale como Cancelar; durante a
// gravacao nao faz nada. Saindo mesmo da pagina, a placa e reiniciada e a porta, fechada.
function marcaVolta() { if (!(history.state && history.state.aia)) history.pushState({ aia: 1 }, ''); }
window.addEventListener('popstate', () => {
  if (!trabalhando) return;
  marcaVolta();
  if (desistir) desistir();
});
window.addEventListener('pagehide', () => { const g = ligado; ligado = null; if (g) (g.chip ? g.reinicia() : g.fecha()).catch(() => g.fecha()); });
window.addEventListener('pageshow', e => { if (e.persisted) location.reload(); });
function abreEditor() { location.href = 'AIA-FORTH.html'; }   // o mesmo editor para todas as placas: ele reconhece a que esta ligada

function falhou(e, gravando = false) {
  trabalhando = false;
  console.error(e);
  const texto = () => e instanceof FalhaGravacao ? T(e.chave, ...e.campos) : T('install_unexpected', e.message || String(e));
  mostra(texto, { tipo: 'erro', nota: () => (gravando ? T('install_failed_while_writing') + '\n\n' : '') + T('install_ports'), botoes: [['install_retry', comeca, true]] });
}

async function comeca() {
  if (trabalhando) return;
  let porta;
  try { porta = await navigator.serial.requestPort({ filters: FILTROS_USB }); } catch (e) { inicio(); return; }   // desistiu da escolha
  trabalhando = true; marcaVolta();
  mostra(() => T('install_connecting'));
  const g = ligado = new Gravador(porta);
  try {
    await g.liga();
    const fw = await trazFirmware(g.chip);
    const nossa = await g.md5(fw.tabela.inicio, fw.tabela.tamanho) === fw.tabela.md5;
    const achada = () => T('install_found', CHIPS[g.chip].nome, g.flashMB, g.mac);
    const desiste = ['cancel', async () => { ligado = null; try { await g.reinicia(); } catch (e) { await g.fecha(); } inicio(); }];
    const tudo = () => grava(g, fw, false), so = () => grava(g, fw, true);
    mostra(achada, nossa
      ? { nota: () => T('install_ask_update'), botoes: [['install_do_update', so, true], ['install_do_scratch', tudo], desiste] }
      : { nota: () => T('install_ask_new'), botoes: [['install_do_erase', tudo, true], desiste] });
  } catch (e) { ligado = null; try { if (g.chip) await g.reinicia(); else await g.fecha(); } catch (f) { /* a porta ja caiu */ } falhou(e); }
}

async function grava(g, fw, atualizar) {
  const lingua = fw.linguas[IDIOMA] ? IDIOMA : IDIOMA_PADRAO;
  const partes = [...fw.partes.filter(p => !atualizar || p.programa), fw.linguas[lingua]];
  const total = partes.reduce((s, p) => s + (p.dados ? p.dados.length * 3 / 4 : 1), 0);
  let feito = 0;
  const anda = n => { feito += n; const c = Math.min(100, Math.floor(100 * feito / total)); mostra(() => T('install_writing', c), { barra: c }); };
  window.onbeforeunload = e => e.preventDefault();
  try {
    anda(0);
    for (const p of partes) await g.parte(p, anda);
  } catch (e) { window.onbeforeunload = null; ligado = null; try { await g.fecha(); } catch (f) { /* a porta ja caiu */ } falhou(e, true); return; }
  window.onbeforeunload = null; ligado = null;
  mostra(() => T('install_testing'), { barra: 100 });
  try { await g.reinicia(); } catch (e) { falhou(e); return; }
  await termina(g.porta, atualizar);
}

async function termina(porta, atualizar) {   // a placa volta, faz a base em codigo de maquina e uma conta
  let t = null;
  try {
    t = await portaDeVolta(porta);
    window.aiaTeste = await testaNaPlaca(t);
    await religa(t);                   // o teste desliga o Wi-Fi: a placa parte de novo, do jeito de sempre
    trabalhando = false;
    mostra(() => T('install_done'), { tipo: 'certo', nota: () => (atualizar ? T('install_native_note') + '\n\n' : '') + T('install_next'),
      botoes: [['install_open_editor', abreEditor, true], ['install_again', inicio]] });
    pega('botoes').scrollIntoView({ block: 'nearest' });   // janela baixa: os botoes nao ficam cortados embaixo
  } catch (e) { falhou(e); } finally { if (t) await t.fecha(); }
}

// ---- a Nano RP2040 Connect: so o instalador do Windows a instala (01/01/2027, decisao do autor). Aqui ha so o botao que
// o baixa. No site o arquivo vem da publicacao no GitHub; com a pagina aberta do disco, vem da pasta ao lado (os testes no PC).
function enderecoDoInstalador() {
  const { nome, endereco } = window.AIA_INSTALADOR_WINDOWS || { nome: '', endereco: 'https://github.com/AIA-FORTH/AIA-FORTH/releases' };
  return location.protocol === 'file:' && nome ? '../' + nome : endereco;
}
pega('nano_baixa').onclick = () => { location.href = enderecoDoInstalador(); };

aplicaLingua();
if ('serial' in navigator) inicio(); else mostra(() => T('browser_without_serial'), { tipo: 'erro' });
