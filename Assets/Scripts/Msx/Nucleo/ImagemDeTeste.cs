namespace Msx
{
    // Uma imagem para conferir a tela, no espírito das "telas de teste" de TV:
    //
    //   y   0..63   as 16 cores da paleta, uma faixa de 16 pixels para cada
    //   y  72..135  xadrez de 1 pixel (esquerda) e de 2 pixels (direita):
    //               se a ampliação borrar ou esticar, o xadrez de 1 pixel denuncia na hora
    //   y 144..191  a área de texto do modo de 40 colunas (x 8..247, contornada de branco)
    //               e as duas bordas de 8 pixels (vermelhas)
    //
    // Mais dois pixels de canto: (0, 0) branco e (255, 191) amarelo. Se algum deles sumir,
    // a tela está cortando uma linha ou uma coluna.
    public static class ImagemDeTeste
    {
        public static void Desenhar(QuadroMsx q)
        {
            q.Limpar(PaletaMsx.Transparente);

            // Faixas das 16 cores. A cor 0 (transparente) deixa ver a borda por trás.
            for (int cor = 0; cor < PaletaMsx.Quantidade; cor++)
                q.Retangulo(cor * 16, 0, 16, 64, (byte)cor);

            // Xadrez de 1 pixel e de 2 pixels.
            for (int y = 72; y < 136; y++)
            {
                for (int x = 8; x < 128; x++)
                    q.Pintar(x, y, (x + y) % 2 == 0 ? PaletaMsx.Branco : PaletaMsx.Preto);
                for (int x = 128; x < 248; x++)
                    q.Pintar(x, y, (x / 2 + y / 2) % 2 == 0 ? PaletaMsx.Branco : PaletaMsx.Preto);
            }

            // O modo texto de 40 colunas: 8 de borda + 40 letras x 6 pixels + 8 de borda = 256.
            q.Retangulo(0, 144, 8, 48, PaletaMsx.VermelhoMedio);
            q.Retangulo(248, 144, 8, 48, PaletaMsx.VermelhoMedio);
            q.Retangulo(8, 144, 240, 48, PaletaMsx.AzulEscuro);
            q.Retangulo(8, 144, 240, 1, PaletaMsx.Branco);   // contorno de cima
            q.Retangulo(8, 191, 240, 1, PaletaMsx.Branco);   // de baixo
            q.Retangulo(8, 144, 1, 48, PaletaMsx.Branco);    // da esquerda
            q.Retangulo(247, 144, 1, 48, PaletaMsx.Branco);  // da direita

            // Os dois cantos.
            q.Pintar(0, 0, PaletaMsx.Branco);
            q.Pintar(255, 191, PaletaMsx.AmareloClaro);
        }
    }
}
