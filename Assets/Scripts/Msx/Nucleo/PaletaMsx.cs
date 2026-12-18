namespace Msx
{
    // As 16 cores do chip de vídeo do MSX1 (o TMS9918), com os valores que o emulador
    // WebMSX usa. Medidas com: tools/msx-original -> npm run paleta.
    //
    // No MSX, um programa nunca fala "azul #5956D7": ele fala "cor 4". O chip de vídeo é
    // que sabe qual azul é a cor 4. Por isso o resto do código guarda e passa só o NÚMERO
    // da cor (0 a 15), e só esta classe sabe o RGB de cada uma.
    public static class PaletaMsx
    {
        public const int Quantidade = 16;

        // Os nomes que os manuais do MSX dão às cores.
        public const byte Transparente   = 0;  // mostra a cor da borda por trás
        public const byte Preto          = 1;
        public const byte VerdeMedio     = 2;
        public const byte VerdeClaro     = 3;
        public const byte AzulEscuro     = 4;  // o fundo do BASIC (COLOR 15,4,4)
        public const byte AzulClaro      = 5;
        public const byte VermelhoEscuro = 6;
        public const byte Ciano          = 7;
        public const byte VermelhoMedio  = 8;
        public const byte VermelhoClaro  = 9;
        public const byte AmareloEscuro  = 10;
        public const byte AmareloClaro   = 11;
        public const byte VerdeEscuro    = 12;
        public const byte Magenta        = 13;
        public const byte Cinza          = 14;
        public const byte Branco         = 15; // o texto do BASIC

        // RGB de cada cor no formato 0xRRGGBB (o mesmo das cores em HTML, sem o "#").
        // A cor 0 é transparente: este valor só é usado se alguém insistir em desenhá-la.
        //
        // "static" sem [AutoStaticsCleanup] de propósito: o projeto entra no Play sem recarregar
        // o código, e campos static guardam o valor de um Play para o outro. Aqui isso não importa,
        // porque esta tabela é constante (ninguém muda as cores durante o jogo). Um campo static
        // que GUARDE ESTADO precisa do atributo (e a classe, de "partial"). O núcleo nem poderia
        // usá-lo: ele não enxerga o Unity (noEngineReferences), e o atributo é do Unity.
        public static readonly uint[] Rgb =
        {
            0x000000, // 0  transparente
            0x000000, // 1  preto
            0x40B74A, // 2  verde médio
            0x75CF7E, // 3  verde claro
            0x5956D7, // 4  azul-escuro
            0x8077EF, // 5  azul-claro
            0xB85F51, // 6  vermelho-escuro
            0x66DBEE, // 7  ciano
            0xD9665A, // 8  vermelho médio
            0xFD8A7E, // 9  vermelho-claro
            0xCCC360, // 10 amarelo-escuro
            0xDED088, // 11 amarelo-claro
            0x3BA142, // 12 verde-escuro
            0xB667B4, // 13 magenta
            0xCCCCCC, // 14 cinza
            0xFFFFFF, // 15 branco
        };

        // Separa o 0xRRGGBB em três números de 0 a 255.
        public static byte Vermelho(int cor) => (byte)(Rgb[cor] >> 16);
        public static byte Verde(int cor)    => (byte)(Rgb[cor] >> 8);
        public static byte Azul(int cor)     => (byte)Rgb[cor];
    }
}
