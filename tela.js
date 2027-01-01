// AIA-FORTH no navegador: a tela virtual (modulo SCREEN), 320 x 240 em escala 2, como a Tela do editor em
// Python. So funcoes: criaTela(tecla) devolve {ordem, mostra, aberta, fechada}; tecla(byte) manda uma tecla ao programa.
'use strict';

const CORES_TELA = ['#000000', '#0000aa', '#00aa00', '#00aaaa', '#aa0000', '#aa00aa', '#aa5500', '#aaaaaa',
  '#555555', '#5555ff', '#55ff55', '#55ffff', '#ff5555', '#ff55ff', '#ffff55', '#ffffff'];
const TECLAS_TELA = { ArrowLeft: 'a', ArrowRight: 'd', ArrowUp: 'w', ArrowDown: 's', Escape: 'q' };
let somDaTela = null;

function bipe(ms, hz) {
  if (!(hz >= 37 && hz <= 32767 && ms > 0 && ms <= 2000)) return;
  try {
    somDaTela = somDaTela || new AudioContext();
    const o = somDaTela.createOscillator(), g = somDaTela.createGain();
    o.type = 'square'; o.frequency.value = hz; g.gain.value = 0.05;
    o.connect(g); g.connect(somDaTela.destination);
    o.start(); o.stop(somDaTela.currentTime + ms / 1000);
  } catch (e) { /* sem som: o desenho segue */ }
}

function criaTela(titulo, tecla) {
  const S = 2, caixa = document.createElement('div'), cab = document.createElement('div'), x = document.createElement('button');
  const c = document.createElement('canvas'), g = c.getContext('2d');
  const eu = { aberta: false, fechada: false };
  caixa.className = 'tela-virtual'; cab.className = 'tela-cab'; cab.textContent = titulo; x.textContent = '×';
  c.width = 320 * S; c.height = 240 * S; c.tabIndex = 0;
  cab.appendChild(x); caixa.append(cab, c);
  g.fillStyle = '#000000'; g.fillRect(0, 0, c.width, c.height);
  const cor = v => CORES_TELA[(parseInt(v, 10) || 0) & 15];
  eu.mostra = () => { eu.fechada = false; if (!eu.aberta) { document.body.appendChild(caixa); eu.aberta = true; } c.focus(); };
  eu.fecha = () => { if (eu.aberta) { caixa.remove(); eu.aberta = false; eu.fechada = true; tecla('q'); } };
  x.onclick = eu.fecha;
  cab.addEventListener('pointerdown', e => {              // arrasta pela barra do titulo
    if (e.target === x) return;
    const r = caixa.getBoundingClientRect(), dx = e.clientX - r.left, dy = e.clientY - r.top;
    cab.setPointerCapture(e.pointerId);
    cab.onpointermove = v => { caixa.style.left = (v.clientX - dx) + 'px'; caixa.style.top = Math.max(0, v.clientY - dy) + 'px'; caixa.style.right = 'auto'; };
    cab.onpointerup = () => { cab.onpointermove = null; };
  });
  c.addEventListener('keydown', e => {
    const b = TECLAS_TELA[e.key] || (e.key.length === 1 && !e.ctrlKey && !e.altKey ? e.key : '');
    if (b) { e.preventDefault(); e.stopPropagation(); tecla(b); }
  });
  let dedo = null, andou = false;                          // arrastar manda a/d; clicar e soltar manda espaco
  c.addEventListener('pointerdown', e => { c.focus(); dedo = e.offsetX; andou = false; });
  c.addEventListener('pointermove', e => {
    if (dedo === null) return;
    const p = 12 * S;
    while (e.offsetX - dedo >= p) { tecla('d'); dedo += p; andou = true; }
    while (dedo - e.offsetX >= p) { tecla('a'); dedo -= p; andou = true; }
  });
  c.addEventListener('pointerup', () => { if (dedo !== null && !andou) tecla(' '); dedo = null; });
  eu.ordem = cmd => {
    const p = cmd.split(';');
    if (p[0] === 'clear') { g.fillStyle = cor(p[1]); g.fillRect(0, 0, c.width, c.height); }
    else if (p[0] === 'rect') {
      const [k, h, w, y, xx] = p.slice(1, 6).map(Number);
      g.fillStyle = cor(k); g.fillRect(xx * S, y * S, w * S, h * S);
    } else if (p[0] === 'text') {
      g.fillStyle = cor(p[1]); g.font = `${8 * S * 4 / 3}px Consolas, monospace`; g.textBaseline = 'top';
      g.fillText(p.slice(4).join(';'), Number(p[3]) * S, Number(p[2]) * S);
    } else if (p[0] === 'beep') bipe(Number(p[1]), Number(p[2]));
  };
  eu.pixel = (px, py) => [...g.getImageData(px * S, py * S, 1, 1).data];   // para os testes
  return eu;
}
