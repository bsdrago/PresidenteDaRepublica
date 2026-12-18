using System.Collections.Generic;
using System.Text;

namespace Msx
{
    // Escreve letras da FonteMsx no QuadroMsx.
    //
    // Aqui fica só o básico: desenhar uma letra numa posição, e um texto numa linha da grade de
    // 40 colunas. A tela de texto de verdade (cursor, quebra de linha, rolagem) é a TelaDeTexto.
    public static class EscritaMsx
    {
        // No modo texto de 40 colunas, a área das letras começa 8 pixels depois da borda esquerda
        // (8 + 40 x 6 + 8 = 256: veja a Aula 02).
        public const int MargemEsquerda = 8;
        public const int Colunas = 40;
        public const int Linhas = 24;

        // Desenha uma letra com o canto de cima à esquerda em (x, y), em pixels.
        // Pixel aceso = cor da frente; apagado = cor do fundo (como no MSX: cada célula de
        // texto tem só essas duas cores).
        public static void Letra(QuadroMsx quadro, FonteMsx fonte, int x, int y, int codigo, byte frente, byte fundo)
        {
            byte[] desenho = fonte.Desenho(codigo);
            for (int linha = 0; linha < FonteMsx.Altura; linha++)
                for (int coluna = 0; coluna < FonteMsx.Largura; coluna++)
                {
                    bool aceso = (desenho[linha] & (0x80 >> coluna)) != 0;
                    quadro.Pintar(x + coluna, y + linha, aceso ? frente : fundo);
                }
        }

        // Escreve um texto a partir de (coluna, linha) da grade de 40 x 24.
        // Letras que passarem da coluna 39 simplesmente não aparecem.
        public static void Texto(QuadroMsx quadro, FonteMsx fonte, int coluna, int linha, string texto, byte frente, byte fundo)
        {
            foreach (int codigo in Codigos(texto))
            {
                if (coluna >= 0 && coluna < Colunas)
                    Letra(quadro, fonte, MargemEsquerda + coluna * FonteMsx.Largura, linha * FonteMsx.Altura,
                          codigo, frente, fundo);
                coluna++;
            }
        }

        // As letras de um texto, uma por vez, como números Unicode.
        public static IEnumerable<int> Codigos(string texto)
        {
            // Um "é" pode chegar em duas partes: "e" + o acento combinante U+0301 (acontece com
            // texto copiado do Mac ou de algumas ferramentas de tradução). Normalizar na forma
            // C ("composta") junta as partes numa letra só, a que existe na fonte.
            texto = texto.Normalize(NormalizationForm.FormC);

            for (int i = 0; i < texto.Length; i++)
            {
                // Letras fora do "plano básico" do Unicode (como emojis) ocupam dois char em C#
                // (um "par substituto"). ConvertToUtf32 junta os dois num número só.
                if (char.IsSurrogatePair(texto, i)) { yield return char.ConvertToUtf32(texto, i); i++; }
                else yield return texto[i];
            }
        }
    }
}
