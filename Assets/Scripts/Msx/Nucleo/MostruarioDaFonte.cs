namespace Msx
{
    // Uma tela de MSX mostrando a fonte: as 95 letras ASCII e frases do próprio jogo,
    // com as cores do BASIC (texto 15 sobre fundo 4).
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
            Linha(2, " !\"#$%&'()*+,-./0123456789:;<=>?");
            Linha(3, "@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_");
            Linha(4, "`abcdefghijklmnopqrstuvwxyz{|}~");

            // Frases do jogo (com os espaços do BASIC, como medido na Aula 01).
            Linha(6, "DIGITE O SEU NOME, PRESIDENTE");
            Linha(7, "? Mr. Prez");
            Linha(9, "Populacao: 3000819");
            Linha(10, "Desempregados:  300000    9 %");
            Linha(11, "Sal.minimo: $ 100   Inflacao: 5 %");
            Linha(12, "MUDANCA NO NIVEL DE VIDA 33 %");
            Linha(13, "Informe os gastos do governo $M?");

            // Letras que a fonte ainda não tem (acentos: Aula 04) aparecem como a substituta.
            Linha(15, "Sem desenho ainda: \u00e7 \u00e3 \u00e9 \u00c1 \u20ac");

            // A régua das 37 colunas do BASIC (WIDTH 37): de 2 a 38.
            Linha(17, "1234567890123456789012345678901234567");
        }
    }
}
