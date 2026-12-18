// emulador.mjs — liga um MSX1 no WebMSX (dentro do Edge, sem janela), põe o disco original
// do Presidente da República no drive e roda o PRES.BAS.
//
// Baseado na ferramenta tools/medir-msx do projeto castle_excelent_remake.
//
// Peças:
//   1. um servidor HTTP mínimo que entrega o WebMSX (webmsx/index.html) e o disco;
//   2. o Edge "headless" controlado pelo puppeteer-core;
//   3. funções que leem a MEMÓRIA DE VÍDEO (VRAM) e a RAM do MSX emulado.
//
// Por que ler a memória e não só tirar foto? Porque a memória dá os números EXATOS:
// em qual coluna e linha está cada letra, quais cores estão ligadas, qual a largura da tela.

import http from "node:http";
import { readFileSync, existsSync } from "node:fs";
import { join, dirname } from "node:path";
import { fileURLToPath } from "node:url";
import puppeteer from "puppeteer-core";

const aqui = dirname(fileURLToPath(import.meta.url));
const raiz = join(aqui, "..", "..");
export const DISCO = join(raiz, "Assets/MsxOriginal/PresidentDisk.dsk");

const NAVEGADORES = [
  "C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe",
  "C:/Program Files/Microsoft/Edge/Application/msedge.exe",
];

export const esperar = (ms) => new Promise((r) => setTimeout(r, ms));

// Endereços na RAM de variáveis do sistema do MSX (as "system variables" da BIOS).
// São iguais em todo MSX: o BASIC guarda nelas o estado da tela.
export const VARIAVEIS = {
  LINL40: 0xF3AE, // largura do SCREEN 0 (o WIDTH)
  LINLEN: 0xF3B0, // largura da linha em uso agora
  CRTCNT: 0xF3B1, // número de linhas da tela
  CSRY:   0xF3DC, // linha do cursor (começa em 1)
  CSRX:   0xF3DD, // coluna do cursor (começa em 1)
  FORCLR: 0xF3E9, // cor do texto (COLOR x,,)
  BAKCLR: 0xF3EA, // cor do fundo (COLOR ,x,)
  BDRCLR: 0xF3EB, // cor da borda (COLOR ,,x)
};

// maquina: modelo do WebMSX ("MSX1" = MSX1 internacional com drive de disco).
// programa: arquivo do disco que o WebMSX roda sozinho ao ligar (RUN "PRES.BAS").
export async function ligar({ porta = 8766, maquina = "MSX1", disco = DISCO, programa = "PRES.BAS", janela = false } = {}) {
  const pagina = join(aqui, "webmsx", "index.html");
  if (!existsSync(pagina)) throw new Error("Falta o WebMSX: rode `npm run baixar-webmsx`.");

  // 1. Servidor: só dois arquivos. O disco vai com nome simples na URL.
  const arquivos = { "/": pagina, "/disco.dsk": disco };
  const servidor = http.createServer((req, res) => {
    const arq = arquivos[req.url.split("?")[0]];
    if (!arq) { res.writeHead(404); return res.end(); }
    res.writeHead(200);
    res.end(readFileSync(arq));
  }).listen(porta);

  // 2. Edge sem janela (janela: true abre com janela, para ver o MSX funcionando).
  const navegador = await puppeteer.launch({ executablePath: NAVEGADORES.find(existsSync), headless: !janela });
  const pag = await navegador.newPage();
  await pag.setViewport({ width: 1100, height: 900 });

  // DISK: o disco no drive A. BASIC_RUN: o WebMSX digita RUN "PRES.BAS" assim que o BASIC liga.
  // A URL do disco é RELATIVA: URLs com "http://" o WebMSX manda por um proxy na internet.
  // programa vazio: o MSX só liga no BASIC (para usar LOAD e LIST).
  const rodar = programa ? `&BASIC_RUN=${programa}` : "";
  await pag.goto(`http://localhost:${porta}/?MACHINE=${maquina}&DISK=disco.dsk${rodar}`, { waitUntil: "load" });

  // Navegadores só liberam som depois de uma interação do usuário. Até lá, o WebMSX mostra
  // o aviso "Audio is muted. Click to unmute" por cima da tela (e ele sairia nas fotos).
  // Um clique na tela do MSX libera o áudio e tira o aviso.
  await pag.click("canvas");

  // 3. Contador de quadros: o WebMSX chama videoClockPulse() uma vez por quadro de vídeo
  //    (60 por segundo num MSX japonês/americano, 50 num europeu). Trocamos a função por
  //    outra que chama a original e soma 1: assim medimos o tempo em QUADROS do MSX.
  await pag.evaluate(() => {
    const maquina = WMSX.room.machine;
    window.__quadros = 0;
    const original = maquina.videoClockPulse;
    maquina.videoClockPulse = function () { window.__quadros++; return original.apply(this, arguments); };
  });

  const msx = {
    pag,

    // Digita um texto no MSX, como se fosse no teclado ("\r" = Enter).
    // Usa a mesma função que o WebMSX usa para digitar o RUN do BASIC_RUN.
    digitar: (texto) => pag.evaluate((t) => WMSX.room.machine.getBIOSSocket().keyboardExtensionTypeString(t), texto),

    quadro: () => pag.evaluate(() => window.__quadros),

    // Lê a tela de texto: as letras (tabela de nomes da VRAM), os registradores do VDP
    // (o chip de vídeo) e as variáveis do sistema.
    lerTela: () => pag.evaluate((vars) => {
      const m = WMSX.room.machine, vdp = m.vdp, bus = m.bus;
      const r = Array.from(atob(vdp.saveState().r), (c) => c.charCodeAt(0));
      // No modo texto de 40 colunas, a "tabela de nomes" é uma lista de 40 x 24 = 960 bytes:
      // um código de caractere por posição da tela. O endereço dela vem do registrador 2.
      const base = (r[2] & 0x0f) * 0x400;
      const codigos = Array.from(vdp.vram.slice(base, base + 960));
      const ram = {};
      for (const [nome, end] of Object.entries(vars)) ram[nome] = bus.read(end);
      return { r, codigos, ram };
    }, VARIAVEIS),

    // A tela como texto: 24 linhas de 40 caracteres (o que não for ASCII visível vira "·").
    async texto() {
      const { codigos } = await msx.lerTela();
      const linhas = [];
      for (let l = 0; l < 24; l++)
        linhas.push(codigos.slice(l * 40, l * 40 + 40).map((c) => (c >= 32 && c < 127 ? String.fromCharCode(c) : "·")).join(""));
      return linhas;
    },

    // Espera até um texto aparecer na tela (ou estourar o tempo).
    async esperarTexto(procurado, msMax = 30000) {
      const inicio = Date.now();
      while (Date.now() - inicio < msMax) {
        if ((await msx.texto()).some((l) => l.includes(procurado))) return;
        await esperar(20);
      }
      throw new Error(`Não apareceu na tela: "${procurado}"`);
    },

    // Foto da tela do MSX (só o canvas do emulador, sem a página em volta).
    async foto(arquivo) {
      const canvas = await pag.$("canvas");
      await canvas.screenshot({ path: arquivo });
    },

    async desligar() { await navegador.close(); servidor.close(); },
  };
  return msx;
}
