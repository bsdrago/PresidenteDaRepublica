// medir-tela.mjs — joga uma partida do original no WebMSX e guarda, em saida/:
//   NN-nome.png  foto da tela do MSX;
//   NN-nome.txt  a tela como texto (40 colunas x 24 linhas, lida da memória de vídeo),
//                com as variáveis do sistema (largura, cursor, cores);
//   pausas.txt   quanto duram as pausas do programa (FOR H=1 TO 500 / 1000), em quadros.
//
// Uso: npm run medir   (antes, uma vez: npm install e npm run baixar-webmsx)

import { mkdirSync, writeFileSync } from "node:fs";
import { join, dirname } from "node:path";
import { fileURLToPath } from "node:url";
import { ligar } from "./emulador.mjs";

const saida = join(dirname(fileURLToPath(import.meta.url)), "saida");
mkdirSync(saida, { recursive: true });

const msx = await ligar();

// Espera a tela parar de mudar (o BASIC pode estar no meio de um PRINT ou rolando a tela).
async function esperarTelaParada() {
  let antes = "";
  for (;;) {
    const agora = (await msx.texto()).join("\n");
    if (agora === antes) return;
    antes = agora;
    const q = await msx.quadro();
    while ((await msx.quadro()) < q + 10) await new Promise((r) => setTimeout(r, 10));
  }
}

// Guarda a tela atual: foto + texto com régua de colunas.
async function guardar(nome) {
  await esperarTelaParada();
  const { r, ram } = await msx.lerTela();
  const linhas = await msx.texto();
  const regua = "    0123456789012345678901234567890123456789";
  const txt = [
    `tela "${nome}" no quadro ${await msx.quadro()}`,
    `variaveis: ${JSON.stringify(ram)}`,
    `registrador 7 do VDP (cor do texto | cor do fundo): ${r[7].toString(16)}`,
    "",
    regua,
    ...linhas.map((l, i) => String(i).padStart(2) + " |" + l + "|"),
  ].join("\n");
  writeFileSync(join(saida, nome + ".txt"), txt + "\n");
  await msx.foto(join(saida, nome + ".png"));
  console.log("guardado:", nome);
}

// Mede quantos quadros passam entre um texto aparecer e outro aparecer.
async function medirEntre(primeiro, segundo) {
  await msx.esperarTexto(primeiro);
  const q0 = await msx.quadro();
  await msx.esperarTexto(segundo);
  return (await msx.quadro()) - q0;
}

const pausas = [];

await msx.esperarTexto("DIGITE O SEU NOME");
await guardar("01-nome");

await msx.digitar("Mr. Prez\r");
await msx.esperarTexto("Informe os gastos");
await guardar("02-situacao");

await msx.digitar("0\r");
await msx.esperarTexto("salarios");
await guardar("03-salarios");

await msx.digitar("130\r");
await msx.esperarTexto("(S/N)");
await guardar("04-imigrantes");

// "Ok... S", pausa FOR H=1 TO 500, apaga a parte de baixo e pergunta quantos.
await msx.digitar("S");
pausas.push(["FOR H=1 TO 500 (depois do Ok...)", await medirEntre("Ok...", "quantos")]);
await guardar("05-quantos");

// Gastos enormes: a inflação estoura e o presidente cai já no fim deste trimestre.
await msx.digitar("1000\r");
await msx.esperarTexto("Informe os gastos");
await guardar("06-segundo-trimestre");
await msx.digitar("5000\r");
await msx.esperarTexto("salarios");
await msx.digitar("100\r");
await msx.esperarTexto("(S/N)");
await msx.digitar("N");

pausas.push(["FOR H=1 TO 1000 (renuncia)", await medirEntre("nuncia...", "vice-presidente")]);
await msx.esperarTexto("TECLE ALGO");
await guardar("07-renuncia");

await msx.digitar(" ");
await msx.esperarTexto("RELATORIO");
await msx.esperarTexto("balanco");
await guardar("08-relatorio");

const texto = pausas.map(([o, q]) => `${o}: ${q} quadros = ${(q / 60).toFixed(2)} s a 60 quadros/s`).join("\n");
writeFileSync(join(saida, "pausas.txt"), texto + "\n");
console.log(texto);

await msx.desligar();
