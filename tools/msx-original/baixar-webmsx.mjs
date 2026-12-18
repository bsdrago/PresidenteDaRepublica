// baixar-webmsx.mjs — baixa o WebMSX (emulador de MSX em JavaScript, de Paulo Peccin)
// para webmsx/index.html. A página do webmsx.org é um arquivo único com tudo dentro.
// Não guardamos esse arquivo no git: é de terceiros e pode ser baixado de novo.
import { mkdirSync, writeFileSync } from "node:fs";
import { join, dirname } from "node:path";
import { fileURLToPath } from "node:url";

const pasta = join(dirname(fileURLToPath(import.meta.url)), "webmsx");
mkdirSync(pasta, { recursive: true });
const resposta = await fetch("https://webmsx.org/");
if (!resposta.ok) throw new Error("Falha ao baixar: HTTP " + resposta.status);
writeFileSync(join(pasta, "index.html"), await resposta.text());
console.log("WebMSX salvo em", join(pasta, "index.html"));
