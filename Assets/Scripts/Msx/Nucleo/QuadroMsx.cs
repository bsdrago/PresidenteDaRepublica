using System;

namespace Msx
{
    // O "quadro" da tela do MSX: 256 x 192 pixels, como a imagem que o chip de vídeo
    // manda para a TV. É o nosso framebuffer: tudo o que aparece na tela é desenhado aqui
    // primeiro, e o Unity só copia este quadro para a tela (TelaMsx).
    //
    // Cada pixel guarda o NÚMERO da cor (0 a 15, ver PaletaMsx), não a cor em RGB.
    // Isso é "cor indexada": para trocar o visual inteiro (um monitor de fósforo verde, por
    // exemplo) basta trocar a paleta, sem redesenhar nada.
    //
    // Coordenadas como no MSX: (0, 0) é o canto de CIMA à esquerda; y cresce para baixo.
    public sealed class QuadroMsx
    {
        public const int Largura = 256;
        public const int Altura  = 192;

        // Um byte por pixel, linha por linha, de cima para baixo:
        // o pixel (x, y) fica na posição y * Largura + x.
        public readonly byte[] Pixels = new byte[Largura * Altura];

        // Ligado quando algum pixel muda: a TelaMsx só reenvia o quadro para a placa de
        // vídeo quando precisa.
        public bool Mudou { get; private set; } = true;

        public byte Ler(int x, int y) => Pixels[y * Largura + x];

        // Pinta um pixel. Fora da tela não faz nada (como o MSX, que simplesmente não mostra).
        public void Pintar(int x, int y, byte cor)
        {
            if (x < 0 || x >= Largura || y < 0 || y >= Altura) return;
            Pixels[y * Largura + x] = cor;
            Mudou = true;
        }

        public void Retangulo(int x, int y, int largura, int altura, byte cor)
        {
            for (int j = y; j < y + altura; j++)
                for (int i = x; i < x + largura; i++)
                    Pintar(i, j, cor);
        }

        public void Limpar(byte cor)
        {
            Array.Fill(Pixels, cor);
            Mudou = true;
        }

        // A TelaMsx chama depois de copiar o quadro para a tela.
        public void MarcarComoMostrado() => Mudou = false;
    }
}
