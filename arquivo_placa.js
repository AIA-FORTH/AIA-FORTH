// AIA-FORTH no navegador: os arquivos da flash da placa (no Mosaico, /nand/aia). O mesmo que o
// editor/console/arquivo_placa.py: so palavras que o Forth ja tem; o envio vai para um arquivo provisorio, que e
// lido de volta e conferido byte a byte, e so entao toma o lugar do antigo. Se o cabo cair no meio, o antigo
// continua inteiro. So funcoes; pede(linha) -> [resposta, codigo] e a conversa do console. Os dados sao strings
// em que cada letra e um byte. Os erros sao Error com {motivo, extra}.
'use strict';

const PROVISORIO = 'aia-send.tmp';
const PEDACO = 128;                    // o PAD tem 128 bytes
const LINHA_FORTH = 240;               // a linha do Forth tem no maximo 256
const NOME_ARQUIVO = /^[A-Za-z0-9_][A-Za-z0-9_.\-]{0,59}$/;

const numerosDe = resp => (resp.replace(/\s*ok\s*$/, '').match(/(?<!\S)-?\d+(?!\S)/g) || []).map(Number);
const falhaArquivo = (motivo, extra = '') => Object.assign(new Error(motivo), { motivo, extra });

async function fazNaPlaca(pede, linha) {
  const [resp, c] = await pede(linha);
  if (c !== 0) throw falhaArquivo('board', resp.trim() ? resp.trim().split('\n').pop() : String(c));
  return resp;
}

async function abreNaPlaca(pede, nome, como) {
  const n = numerosDe(await fazNaPlaca(pede, `S" ${nome}" ${como} THROW .`));
  if (!n.length) throw falhaArquivo('board', '?');
  return n.pop();
}

async function emDecimal(pede, f) {    // a base numerica de quem usa a placa volta no fim
  const base = numerosDe(await fazNaPlaca(pede, 'BASE @ DECIMAL .')).pop();
  try { return await f(); } finally { if (base !== 10) await pede(`${base} BASE !`); }
}

const arquivoExiste = (pede, nome) => emDecimal(pede, async () => {
  const n = numerosDe(await fazNaPlaca(pede, `S" ${nome}" R/O BIN OPEN-FILE . .`));
  if (n[0] !== 0) return false;
  await fazNaPlaca(pede, `${n[1]} CLOSE-FILE THROW`);
  return true;
});

function linhasDoEnvio(dados, ident, cabe) {
  const ini = 'S\\" ', fim = `" ${ident} WRITE-FILE THROW`, r = [];
  let atual = '';
  for (let i = 0; i < dados.length; i++) {
    const b = dados.charCodeAt(i);
    const p = b === 34 || b === 92 || b < 32 || b > 126 ? '\\x' + b.toString(16).padStart(2, '0') : dados[i];
    const l = ini + atual + p + fim;
    if (atual && (l.length > LINHA_FORTH || !cabe(l))) { r.push(ini + atual + fim); atual = ''; }
    atual += p;
  }
  if (atual) r.push(ini + atual + fim);
  return r;
}

async function pedacoDaPlaca(pede, ident, nome) {   // os proximos bytes do arquivo aberto (ate PEDACO)
  const resp = await fazNaPlaca(pede, `PAD ${PEDACO} ${ident} READ-FILE THROW . PAD ${PEDACO} DUMP`);
  const m = /-?\d+/.exec(resp), n = m ? parseInt(m[0], 10) : 0;
  const hex = [...resp.matchAll(/^[0-9A-F]{4}: ((?:[0-9A-F]{2} ){1,16})/gm)].map(x => x[1]).join('').trim().split(' ');
  if (n <= 0 || hex.length !== PEDACO) throw falhaArquivo('read', nome);
  return String.fromCharCode(...hex.map(x => parseInt(x, 16))).slice(0, n);
}

async function leDaPlaca(pede, nome, passo) {
  const ident = await abreNaPlaca(pede, nome, 'R/O BIN OPEN-FILE');
  let dados = '', total = 0;
  try {
    total = numerosDe(await fazNaPlaca(pede, `${ident} FILE-SIZE THROW DROP .`)).pop();
    while (dados.length < total) {
      dados += await pedacoDaPlaca(pede, ident, nome);
      if (passo) passo(dados.length, total);
    }
  } finally { await pede(`${ident} CLOSE-FILE THROW`); }
  if (dados.length !== total) throw falhaArquivo('read', nome);
  return dados;
}

const leArquivoDaPlaca = (pede, nome, passo) => emDecimal(pede, () => leDaPlaca(pede, nome, passo));

// Os blocos que tem texto: [{n, texto: a primeira linha com texto}]; o 0 vem sempre. Le o arquivo dos blocos direto: o
// BLOCK gravaria na flash uma edicao pendente e faria o arquivo crescer.
const blocosDaPlaca = (pede, cabe = () => true, passo = null) => emDecimal(pede, async () => {
  const a = numerosDe(await fazNaPlaca(pede, '(BLK-FILE) COUNT R/O BIN OPEN-FILE . .'));
  if (a[0] !== 0) return [{ n: 0, texto: '' }];        // ainda nao ha arquivo de blocos
  const ident = a[1], lista = [];
  const um = `PAD ${PEDACO} ${ident} READ-FILE THROW DROP PAD ${PEDACO} -TRAILING NIP .`;
  const junta = k => Array(k).fill(um).join(' ');
  const porLinha = [4, 2, 1].find(k => k === 1 || (junta(k).length <= LINHA_FORTH && cabe(junta(k))));
  try {
    const total = Math.floor(numerosDe(await fazNaPlaca(pede, `${ident} FILE-SIZE THROW DROP .`)).pop() / 1024);
    for (let b = 0; b < total; b++) {
      await fazNaPlaca(pede, `${b * 1024} 0 ${ident} REPOSITION-FILE THROW`);
      const cheios = [];
      for (let k = 0; k < 1024 / PEDACO / porLinha; k++) cheios.push(...numerosDe(await fazNaPlaca(pede, junta(porLinha))));
      const k = cheios.findIndex(x => x);
      if (k >= 0) {
        await fazNaPlaca(pede, `${b * 1024 + k * PEDACO} 0 ${ident} REPOSITION-FILE THROW`);
        const resp = await fazNaPlaca(pede, `PAD ${PEDACO} ${ident} READ-FILE THROW DROP PAD ${PEDACO} DUMP`);
        const t = [...resp.matchAll(/^[0-9A-F]{4}: ((?:[0-9A-F]{2} ){1,16})/gm)].flatMap(m => m[1].trim().split(' '))
          .map(h => String.fromCharCode(parseInt(h, 16))).join('').replace(/[\x00-\x1f\x7f]/g, ' ');
        lista.push({ n: b, texto: t.slice(0, 64).trim() || t.slice(64).trim() });
      } else if (b === 0) lista.push({ n: 0, texto: '' });
      if (passo) passo(b + 1, total);
    }
  } finally { await pede(`${ident} CLOSE-FILE THROW`); }
  return lista.length ? lista : [{ n: 0, texto: '' }];
});

// Os 1024 bytes do bloco n, como estao na flash. Le o arquivo direto: o BLOCK faria o arquivo crescer ate caber o bloco,
// e com o bloco 0 no arquivo a placa gasta 2.560 bytes a cada partida. O que falta no arquivo vem em branco.
const blocoDaPlaca = (pede, n) => emDecimal(pede, async () => {
  const a = numerosDe(await fazNaPlaca(pede, '(BLK-FILE) COUNT R/O BIN OPEN-FILE . .'));
  if (a[0] !== 0) return ' '.repeat(1024);             // ainda nao ha arquivo de blocos
  const ident = a[1];
  let dados = '';
  try {
    const total = numerosDe(await fazNaPlaca(pede, `${ident} FILE-SIZE THROW DROP .`)).pop();
    const falta = Math.max(0, Math.min(1024, total - n * 1024));
    if (falta) await fazNaPlaca(pede, `${n * 1024} 0 ${ident} REPOSITION-FILE THROW`);
    while (dados.length < falta) dados += await pedacoDaPlaca(pede, ident, 'blocks');
  } finally { await pede(`${ident} CLOSE-FILE THROW`); }
  return dados.slice(0, 1024).padEnd(1024);
});

// O provisorio toma o lugar do antigo. Onde o RENAME-FILE nao passa por cima, o antigo sai com outro nome e so e
// apagado depois de o novo estar no lugar.
async function trocaNaPlaca(pede, nome) {
  const renomeia = async (a, b) => numerosDe(await fazNaPlaca(pede, `S" ${a}" S" ${b}" RENAME-FILE .`)).pop() === 0;
  if (await renomeia(PROVISORIO, nome)) return;
  const velho = nome + '.old';
  await pede(`S" ${velho}" DELETE-FILE DROP`);
  if (!await renomeia(nome, velho)) throw falhaArquivo('board', 'RENAME-FILE');
  if (!await renomeia(PROVISORIO, nome)) { await renomeia(velho, nome); throw falhaArquivo('board', 'RENAME-FILE'); }
  await pede(`S" ${velho}" DELETE-FILE DROP`);
}

const enviaArquivoPlaca = (pede, nome, dados, cabe, passo) => emDecimal(pede, async () => {
  const ident = await abreNaPlaca(pede, PROVISORIO, 'W/O BIN CREATE-FILE');
  try {
    const linhas = linhasDoEnvio(dados, ident, cabe);
    for (let i = 0; i < linhas.length; i++) { await fazNaPlaca(pede, linhas[i]); if (passo) passo(i + 1, linhas.length); }
  } catch (e) {
    await pede(`${ident} CLOSE-FILE DROP`); await pede(`S" ${PROVISORIO}" DELETE-FILE DROP`);
    throw e;
  }
  await fazNaPlaca(pede, `${ident} CLOSE-FILE THROW`);
  if (await leDaPlaca(pede, PROVISORIO) !== dados) {
    await pede(`S" ${PROVISORIO}" DELETE-FILE DROP`);
    throw falhaArquivo('different', nome);
  }
  await trocaNaPlaca(pede, nome);
});

// Poe uma linha no fim de um arquivo da placa (cria, se nao houver) e deixa so as ultimas: a mais nova toma o lugar da
// mais antiga. Vai pelo enviaArquivoPlaca: se o cabo cair, o arquivo antigo continua inteiro.
async function anotaNaPlaca(pede, nome, linha, maximo, cabe) {
  const antes = await arquivoExiste(pede, nome) ? (await leArquivoDaPlaca(pede, nome)).split('\n') : [];
  const linhas = [...antes.filter(l => l.trim()), linha.replace(/[^\x00-\xff]/g, '?')].slice(-maximo);
  await enviaArquivoPlaca(pede, nome, linhas.map(l => l + '\n').join(''), cabe);
}

const poeNoMenu = (pede, programa, icone) => fazNaPlaca(pede, `S" ${programa}" S" ${icone || ''}" SAVE-APP`);
