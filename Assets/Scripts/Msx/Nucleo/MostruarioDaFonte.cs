namespace Msx
{
    // Uma tela de MSX mostrando a fonte: as letras ASCII, o Latin-1 e os extras do
    // Windows-1252, frases em vários idiomas e letras que a fonte não tem (viram a substituta).
    // Cores do BASIC: texto 15 sobre fundo 4.
    public static class MostruarioDaFonte
    {
        public static void Desenhar(QuadroMsx q, FonteMsx fonte)
        {
            const byte frente = PaletaMsx.Branco, fundo = PaletaMsx.AzulEscuro;
            q.Limpar(PaletaMsx.Transparente);   // a borda (8 px de cada lado) mostra a cor da borda
            q.Retangulo(EscritaMsx.MargemEsquerda, 0, EscritaMsx.Colunas * FonteMsx.Largura,
                        EscritaMsx.Linhas * FonteMsx.Altura, fundo);

            void Linha(int linha, string texto) => EscritaMsx.Texto(q, fonte, 2, linha, texto, frente, fundo);

            Linha(0, "FONTE 6x8 - PRESIDENTE DA REPUBLICA");

            // ASCII (Aula 03)
            Linha(2, " !\"#$%&'()*+,-./0123456789:;<=>?");
            Linha(3, "@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_");
            Linha(4, "`abcdefghijklmnopqrstuvwxyz{|}~");

            // Latin-1 (U+00A0 a U+00FF) e os extras do Windows-1252 (Aula 04)
            Linha(6, "\u00a0¡¢£¤¥¦§¨©ª«¬\u00ad®¯°±²³´µ¶·¸¹º»¼½¾¿");
            Linha(7, "ÀÁÂÃÄÅÆÇÈÉÊËÌÍÎÏÐÑÒÓÔÕÖ×ØÙÚÛÜÝÞß");
            Linha(8, "àáâãäåæçèéêëìíîïðñòóôõö÷øùúûüýþÿ");
            Linha(9, "€‚„…†‡ˆ‰Š‹ŒŽ‘’“”•–—˜™š›œžŸ");

            // Frases em vários idiomas (no máximo 37 letras: a largura do BASIC)
            Linha(11, "Português: inflação, população, você");
            Linha(12, "Español: ¡Señor Presidente! ¿Año?");
            Linha(13, "Français: élu, déficit, côté, œuvre");
            Linha(14, "Deutsch: Größe, Bevölkerung, Ärger");
            Linha(15, "Italiano: libertà, perché, città");
            Linha(16, "Svenska: Ålder, Höjd. Dansk: Ø, æ");
            Linha(17, "MAIÚSCULAS: INFLAÇÃO, POPULAÇÃO");

            // "e" + acento combinante: a EscritaMsx normaliza e desenha uma letra só
            Linha(19, "Em duas partes: e\u0301 a\u0303 c\u0327 -> 3 letras");

            // Sem desenho: cirílico, grego, japonês (kana e kanji) viram a substituta
            Linha(21, "Sem desenho: Ж Ω ア 漢");
        }
    }
}
