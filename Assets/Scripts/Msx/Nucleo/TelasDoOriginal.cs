namespace Msx
{
    // Três telas do jogo original escritas com a TelaDeTexto, seguindo a listagem BASIC linha
    // por linha (os números das linhas estão nos comentários). Os valores são os da partida
    // que medimos no emulador (Aula 01): presidente "Mr. Prez", renúncia por inflação no
    // 3º trimestre. Servem para conferir a TelaDeTexto letra por letra contra o MSX
    // (com 40 colunas, no Gradiente Expert: veja o Extra da Aula 05).
    //
    // N(x) faz o que o PRINT faz com um número: " 100 ", " .25 ", "-50192.8 ".
    public static class TelasDoOriginal
    {
        const string Nome = "Mr. Prez";   // A$

        static string N(double x) => NumeroDoBasic.Formatar(x);

        // 1270-1450 + 2610 + o INPUT da linha 1450: a primeira tela de um trimestre.
        public static void Situacao(TelaDeTexto t)
        {
            double Y = 0, Z = 1, P = 3000819, U = 300000, WO = 100, IP = 5, GE = 118;
            double GU = 0, GI = 0, BD = 0, GDP = 440, IV = 236, nivelDeVida = 33;

            t.Limpar();                                                           // 1270
            t.EscreverLinha("Presidente:" + Nome);                                // 1280
            t.EscreverLinha("No poder ha'" + N(Y + Z / 4) + " anos.");           // 1290
            t.EscreverLinha("=====================================");             // 1300
            t.EscreverLinha("--------- SITUACAO DO PAIS ----------");             // 1310
            t.EscreverLinha("=====================================");             // 1320
            t.EscreverLinha("Populacao:" + N(P));                                 // 1330
            t.EscreverLinha("Desempregados: " + N(System.Math.Floor(U)) + "  " +
                            N(System.Math.Floor(100 * U / P)) + "%");            // 1340
            t.EscreverLinha("Sal.minimo: $" + N(System.Math.Floor(WO)) + "  Inflacao:" +
                            N(System.Math.Floor(IP)) + "%");                      // 1350
            t.EscreverLinha();                                                    // 1360
            t.EscreverLinha("Gastos no ultimo periodo:$M" + N(System.Math.Floor(GE)));
            t.EscreverLinha("Custo do desemprego:$M " + N(Decimo(GU)));           // 1370
            t.EscreverLinha();                                                    // 1380
            t.EscreverLinha("Entradas por impostos: $M" + N(Decimo(GI)));
            t.EscreverLinha("Caixa atual: $M" + N(Decimo(BD)));                   // 1390
            t.EscreverLinha("Produto Nacional Bruto: $M" + N(Decimo(GDP)));      // 1400
            t.EscreverLinha("MUDANCA NO NIVEL DE VIDA" + N(nivelDeVida) + "%");  // 1410
            t.EscreverLinha("Invest. publicos: $M " + N(Decimo(IV)));             // 1420
            t.EscreverLinha("-----------------------------------");               // 1430
            t.EscreverLinha("Sr.Presidente " + Nome + ":");                       // 1440
            ApagarParteDeBaixo(t);                                                // 1450 GOSUB 2610
            t.Escrever("Informe os gastos do governo $M? ");                     // 1450 INPUT "...";GE
        }

        // 2100-2240: a renúncia (FLAG = 3, inflação).
        public static void Renuncia(TelaDeTexto t)
        {
            t.Limpar();                                                           // 2100
            t.EscreverLinha("Presidente " + Nome + ":");                          // 2110
            t.EscreverLinha();                                                    // 2120
            t.EscreverLinha("A linha economica de sua administracao");
            t.EscreverLinha("levou o nosso pais a um inaceitavel");               // 2130
            t.EscreverLinha("indice inflacionario.");                             // 2160
            t.EscreverLinha();                                                    // 2180
            t.EscreverLinha(" A falta de eficacia na sua administra-");
            t.EscreverLinha("cao e tal que foi solicitada a sua re-");            // 2190
            t.EscreverLinha("nuncia...");                                         // 2200
            t.EscreverLinha();
            //                                                                       2210 pausa
            t.EscreverLinha(" O vice-presidente passa a ocupar o seu");           // 2220
            t.EscreverLinha("cargo.");                                            // 2230
            t.EscreverLinha();
            t.Posicionar(15, 23);                                                 // 2240
            t.EscreverLinha("TECLE ALGO.");
        }

        // 2260-2320: o relatório final.
        public static void Relatorio(TelaDeTexto t)
        {
            double Y = 0, Z = 3, P = 3002638, IP = 212.53, BD = -50192.75, UX1DOD = 0;
            const double ML = 1000000;

            t.Limpar();                                                           // 2260
            t.EscreverLinha("RELATORIO DE RENUNCIA:");
            t.EscreverLinha();
            t.EscreverLinha(Nome + " foi presidente por " + N(Y + Z * .25) + " anos."); // 2270
            t.EscreverLinha();
            t.EscreverLinha(" Durante o seu mandato a populacao");                // 2280
            t.EscreverLinha();
            t.EscreverLinha("cresceu " + N(P - 3 * ML) + " pessoas.");            // 2290
            t.EscreverLinha();
            t.Escrever("A taxa de desemprego passou a ser ");                     // 2300
            t.EscreverLinha(N(System.Math.Floor(UX1DOD / P / 10)) + "%.");
            t.EscreverLinha();
            t.EscreverLinha(" A taxa de inflacao era de" + N(Decimo(IP)) + "%."); // 2310
            t.EscreverLinha();
            t.Escrever("O balanco passou a ser $M ");                             // 2320
            t.EscreverLinha(N(Decimo(BD)) + ".");
            t.Posicionar(0, 21);                                                  // 2330
        }

        // 2610-2650: apaga as linhas 21 e 22 e volta o cursor para a linha 21.
        public static void ApagarParteDeBaixo(TelaDeTexto t)
        {
            for (int h = 1; h <= 2; h++)
            {
                t.Posicionar(0, 20 + h);
                t.EscreverLinha("                                   ");   // 35 espaços
            }
            t.Posicionar(0, 21);
        }

        // INT(X*10)/10: corta para uma casa decimal, como o jogo faz com os valores em $M.
        static double Decimo(double x) => System.Math.Floor(x * 10) / 10;
    }
}
