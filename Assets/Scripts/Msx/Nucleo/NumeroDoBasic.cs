using System;
using System.Globalization;

namespace Msx
{
    // Escreve um número do jeito do PRINT do MSX-BASIC (medido no emulador, Aula 05):
    //
    //   PRINT 100     ->  " 100 "      um espaço antes (o lugar do sinal) e um depois
    //   PRINT -7      ->  "-7 "        o sinal ocupa o lugar do espaço
    //   PRINT .25     ->  " .25 "      sem o zero antes do ponto
    //   PRINT 1/3     ->  " .33333333333333 "   até 14 algarismos, arredondados
    //   PRINT .001    ->  " 1E-03 "    notação científica abaixo de .01 ...
    //   PRINT 1E14    ->  " 1E+14 "    ... e a partir de 100000000000000 (15 algarismos)
    //
    // O MSX guarda os números em decimal (BCD) com 14 algarismos; o C# guarda em binário
    // (double, ~16 algarismos). Arredondar para 14 algarismos antes de escrever esconde a
    // diferença: INT(10*X)/10 sai "47.3" nos dois, e não "47.299999999999997".
    public static class NumeroDoBasic
    {
        const int Algarismos = 14;

        public static string Formatar(double valor)
        {
            if (valor == 0) return " 0 ";   // inclui o -0 (o MSX também escreve " 0 ")
            string sinal = valor < 0 ? "-" : " ";
            return sinal + SemSinal(Math.Abs(valor)) + " ";
        }

        static string SemSinal(double valor)
        {
            // 1. Os 17 algarismos que o double guarda, em notação científica.
            //    Ex.: 2/3 -> "6.6666666666666663E-001" (algarismos "66666666666666663", expoente -1)
            string e = valor.ToString("E16", CultureInfo.InvariantCulture);
            int posE = e.IndexOf('E');
            char[] todos = (e[0] + e.Substring(2, posE - 2)).ToCharArray();
            int expoente = int.Parse(e.Substring(posE + 1), CultureInfo.InvariantCulture);

            // 2. Arredonda para 14 algarismos como o MSX: do 5 para cima, sobe ("meio para cima").
            //    (O "E13" do C# arredondaria 123456789012345 para ...234; o MSX escreve ...235.)
            char[] quatorze = new char[Algarismos];
            System.Array.Copy(todos, quatorze, Algarismos);
            if (todos[Algarismos] >= '5')
            {
                int i = Algarismos - 1;
                while (i >= 0 && quatorze[i] == '9') { quatorze[i] = '0'; i--; }   // vai-um
                if (i >= 0) quatorze[i]++;
                else { quatorze[0] = '1'; expoente++; }   // 99999999999999.5 -> 100000000000000
            }
            string algarismos = new string(quatorze).TrimEnd('0');   // 212.5 -> "2125", expoente 2

            // Notação científica: 1 algarismo, ponto, o resto, "E", sinal e 2 algarismos.
            if (expoente >= Algarismos || expoente < -2)
            {
                string resto = algarismos.Length > 1 ? "." + algarismos.Substring(1) : "";
                string sinalDoExpoente = expoente < 0 ? "-" : "+";
                return algarismos[0] + resto + "E" + sinalDoExpoente +
                       Math.Abs(expoente).ToString("00", CultureInfo.InvariantCulture);
            }

            // Menor que 1: ponto, zeros e os algarismos (.25, .01). Sem o zero da frente.
            if (expoente < 0)
                return "." + new string('0', -expoente - 1) + algarismos;

            // A partir de 1: parte inteira (completada com zeros) e, se sobrar, a fração.
            int inteiros = expoente + 1;
            if (algarismos.Length <= inteiros)
                return algarismos + new string('0', inteiros - algarismos.Length);
            return algarismos.Substring(0, inteiros) + "." + algarismos.Substring(inteiros);
        }
    }
}
