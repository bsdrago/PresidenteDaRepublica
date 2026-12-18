using System;
using System.Collections.Generic;
using System.Globalization;

namespace Msx
{
    // A fonte 6x8 do jogo, lida do arquivo de texto Assets/Fonte/fonte-6x8.txt.
    //
    // No arquivo, cada letra é um bloco:
    //     U+0041 A        <- o número Unicode da letra (hexadecimal) e um nome qualquer
    //     .###..          <- 8 linhas de 6 caracteres: '#' = pixel aceso, '.' = apagado
    //     #...#.
    //     ...
    //
    // Aqui cada letra vira 8 bytes, um por linha, no mesmo formato que o MSX guarda as letras
    // na memória de vídeo (a "tabela de padrões"): o bit 7 é a coluna da esquerda, o bit 6 a
    // seguinte, e assim por diante. Com 6 colunas, usamos os bits 7 a 2.
    public sealed class FonteMsx
    {
        public const int Largura = 6;
        public const int Altura = 8;

        // A letra que aparece quando o texto pede uma que não tem desenho.
        // U+FFFD é o "caractere de substituição" oficial do Unicode.
        public const int Substituta = 0xFFFD;

        readonly Dictionary<int, byte[]> _letras = new Dictionary<int, byte[]>();

        public int Quantidade => _letras.Count;

        public bool Tem(int codigo) => _letras.ContainsKey(codigo);

        // Os 8 bytes da letra; se ela não existir, os da substituta.
        public byte[] Desenho(int codigo) =>
            _letras.TryGetValue(codigo, out var desenho) ? desenho : _letras[Substituta];

        // Lê o texto do arquivo da fonte. Erros de formato viram exceção com a linha do problema.
        public static FonteMsx Ler(string texto)
        {
            var fonte = new FonteMsx();
            string[] linhas = texto.Replace("\r\n", "\n").Split('\n');

            for (int i = 0; i < linhas.Length; i++)
            {
                // Fora de uma letra, só interessam os cabeçalhos "U+...". O resto (linhas vazias
                // e comentários) é pulado. Dentro de uma letra lemos 8 linhas seguidas, sem
                // perguntar nada: por isso uma linha de desenho pode começar com '#' sem ser
                // confundida com comentário.
                if (!linhas[i].StartsWith("U+")) continue;

                string numero = linhas[i].Substring(2).Split(' ')[0];
                int codigo = int.Parse(numero, NumberStyles.HexNumber, CultureInfo.InvariantCulture);

                var desenho = new byte[Altura];
                for (int y = 0; y < Altura; y++)
                {
                    int n = i + 1 + y;
                    string linha = n < linhas.Length ? linhas[n] : "";
                    if (linha.Length != Largura)
                        throw new FormatException($"Fonte, linha {n + 1}: esperava {Largura} caracteres em \"{linha}\"");
                    for (int x = 0; x < Largura; x++)
                    {
                        if (linha[x] == '#') desenho[y] |= (byte)(0x80 >> x);   // coluna x = bit 7 - x
                        else if (linha[x] != '.')
                            throw new FormatException($"Fonte, linha {n + 1}: só vale '#' ou '.'");
                    }
                }

                fonte._letras[codigo] = desenho;
                i += Altura;
            }

            if (!fonte.Tem(Substituta))
                throw new FormatException("Fonte sem a letra substituta U+FFFD");
            return fonte;
        }
    }
}
