namespace Msx
{
    // A tela de texto do MSX (SCREEN 0, 40 colunas): uma grade de 40 x 24 letras e um cursor,
    // com os comandos do BASIC que o jogo usa. Os nomes em português, o BASIC nos comentários:
    //
    //   Limpar()              CLS
    //   Posicionar(c, l)      LOCATE c, l
    //   Escrever("A")         PRINT "A";     (o cursor fica depois do texto)
    //   EscreverLinha("A")    PRINT "A"      (o cursor vai para o começo da linha de baixo)
    //   Largura = 40          WIDTH 40
    //
    // Como o MSX (medido na Aula 01 e na Aula 05):
    //   - a linha tem LARGURA colunas, com uma margem à esquerda de (41 - largura) / 2;
    //   - a largura começa em 40, como nos MSX brasileiros (o Gradiente Expert liga com WIDTH 40;
    //     o MSX1 internacional liga com 37). O jogo foi escrito para 40 colunas;
    //   - ao escrever a última coluna, o cursor já pula para a linha de baixo. Por isso um texto
    //     que ocupa a linha inteira, seguido de PRINT, deixa uma linha em branco;
    //   - pular da última linha (23) faz a tela inteira subir uma linha (rolagem).
    //
    // A grade guarda só os NÚMEROS das letras (Unicode). Desenhar() é que transforma em pixels.
    public sealed class TelaDeTexto
    {
        public const int Colunas = 40;
        public const int Linhas = 24;
        const int Espaco = ' ';

        readonly int[] letras = new int[Colunas * Linhas];
        readonly bool[] mudou = new bool[Colunas * Linhas];   // quais células redesenhar

        int largura = 40;
        byte frente = PaletaMsx.Branco, fundo = PaletaMsx.AzulEscuro;

        public TelaDeTexto() => Limpar();

        // WIDTH: a largura da linha (1 a 40). Como no MSX, mudar a largura limpa a tela.
        public int Largura
        {
            get => largura;
            set { largura = value < 1 ? 1 : value > Colunas ? Colunas : value; Limpar(); }
        }

        // Quantas colunas ficam vazias à esquerda (medido: WIDTH 40 -> 0, WIDTH 37 -> 2).
        public int Margem => (Colunas + 1 - largura) / 2;

        // O cursor, contado como no LOCATE: coluna 0 = a primeira coluna depois da margem.
        public int CursorColuna { get; private set; }
        public int CursorLinha { get; private set; }

        // COLOR frente, fundo. No modo texto do MSX a cor vale para a tela inteira.
        public byte Frente { get => frente; set { frente = value; MarcarTudo(); } }
        public byte Fundo  { get => fundo;  set { fundo = value;  MarcarTudo(); } }

        // CLS
        public void Limpar()
        {
            for (int i = 0; i < letras.Length; i++) letras[i] = Espaco;
            MarcarTudo();
            CursorColuna = 0;
            CursorLinha = 0;
        }

        // LOCATE coluna, linha (valores fora da tela são trazidos para a borda mais próxima)
        public void Posicionar(int coluna, int linha)
        {
            CursorColuna = coluna < 0 ? 0 : coluna >= largura ? largura - 1 : coluna;
            CursorLinha  = linha  < 0 ? 0 : linha  >= Linhas  ? Linhas - 1  : linha;
        }

        // PRINT texto;
        public void Escrever(string texto)
        {
            foreach (int codigo in EscritaMsx.Codigos(texto))
            {
                int i = CursorLinha * Colunas + Margem + CursorColuna;
                letras[i] = codigo;
                mudou[i] = true;
                CursorColuna++;
                if (CursorColuna >= largura) PularLinha();   // quebra automática
            }
        }

        // PRINT texto
        public void EscreverLinha(string texto = "")
        {
            Escrever(texto);
            PularLinha();
        }

        // O que o PRINT faz no fim: volta para a coluna 0 e desce uma linha (rolando, se preciso).
        public void PularLinha()
        {
            CursorColuna = 0;
            if (CursorLinha < Linhas - 1) CursorLinha++;
            else Rolar();
        }

        // Tudo sobe uma linha; a de cima se perde e a de baixo fica vazia.
        void Rolar()
        {
            System.Array.Copy(letras, Colunas, letras, 0, Colunas * (Linhas - 1));
            for (int i = Colunas * (Linhas - 1); i < letras.Length; i++) letras[i] = Espaco;
            MarcarTudo();
        }

        void MarcarTudo()
        {
            for (int i = 0; i < mudou.Length; i++) mudou[i] = true;
        }

        // A letra numa posição da TELA (coluna 0 a 39, sem descontar a margem).
        public int Letra(int coluna, int linha) => letras[linha * Colunas + coluna];

        // Uma linha inteira como texto (40 colunas), para conferir com o MSX original.
        public string LinhaComoTexto(int linha)
        {
            var sb = new System.Text.StringBuilder(Colunas);
            for (int c = 0; c < Colunas; c++) sb.Append(char.ConvertFromUtf32(Letra(c, linha)));
            return sb.ToString();
        }

        // Desenha no quadro só as células que mudaram desde o último desenho.
        public void Desenhar(QuadroMsx quadro, FonteMsx fonte)
        {
            for (int linha = 0; linha < Linhas; linha++)
                for (int coluna = 0; coluna < Colunas; coluna++)
                {
                    int i = linha * Colunas + coluna;
                    if (!mudou[i]) continue;
                    EscritaMsx.Letra(quadro, fonte,
                                     EscritaMsx.MargemEsquerda + coluna * FonteMsx.Largura,
                                     linha * FonteMsx.Altura, letras[i], frente, fundo);
                    mudou[i] = false;
                }
        }
    }
}
