using UnityEngine;

namespace Msx
{
    // Mostra a TelaDeTexto funcionando, na TelaMsx do mesmo objeto. Alterna, a cada poucos
    // segundos, entre as três telas do jogo original (TelasDoOriginal) e uma demonstração de
    // quebra de linha e rolagem (uma linha nova a cada 0,1 s).
    [RequireComponent(typeof(TelaMsx))]
    public class TesteDaTelaDeTexto : MonoBehaviour
    {
        [Tooltip("O arquivo da fonte desenhada em texto (Assets/Fonte/fonte-6x8.txt).")]
        public TextAsset arquivoDaFonte;

        [Tooltip("Quanto tempo cada tela fica à mostra.")]
        [Min(0.5f)] public float segundosPorTela = 4;

        FonteMsx fonte;
        QuadroMsx quadro;
        TelaDeTexto tela;

        int etapa = -1;        // 0 situação, 1 renúncia, 2 relatório, 3 rolagem
        float trocarEm;        // quando passar para a próxima etapa
        float proximaLinha;    // na rolagem: quando escrever a próxima linha
        int numeroDaLinha;

        void Start()
        {
            fonte = FonteMsx.Ler(arquivoDaFonte.text);
            quadro = GetComponent<TelaMsx>().Quadro;
            tela = new TelaDeTexto();
        }

        void Update()
        {
            if (Time.time >= trocarEm)
            {
                etapa = (etapa + 1) % 4;
                trocarEm = Time.time + segundosPorTela;
                switch (etapa)
                {
                    case 0: TelasDoOriginal.Situacao(tela); break;
                    case 1: TelasDoOriginal.Renuncia(tela); break;
                    case 2: TelasDoOriginal.Relatorio(tela); break;
                    case 3: tela.Limpar(); numeroDaLinha = 0; proximaLinha = Time.time; break;
                }
            }

            if (etapa == 3 && Time.time >= proximaLinha)
            {
                proximaLinha += 0.1f;
                numeroDaLinha++;
                // A cada 5 linhas, uma frase longa demais para a largura: quebra sozinha.
                if (numeroDaLinha % 5 == 0)
                    tela.EscreverLinha("Linha" + NumeroDoBasic.Formatar(numeroDaLinha) +
                                       "- esta frase passa de 40 colunas e quebra sozinha");
                else
                    tela.EscreverLinha("Linha" + NumeroDoBasic.Formatar(numeroDaLinha) +
                                       "- a tela sobe quando enche");
            }

            // Só as letras que mudaram são redesenhadas no quadro.
            tela.Desenhar(quadro, fonte);
        }
    }
}
