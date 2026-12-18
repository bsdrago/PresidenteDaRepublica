using UnityEngine;

namespace Msx
{
    // Mostra o MostruarioDaFonte na TelaMsx do mesmo objeto, para conferir a fonte.
    [RequireComponent(typeof(TelaMsx))]
    public class TesteDaFonte : MonoBehaviour
    {
        [Tooltip("O arquivo da fonte desenhada em texto (Assets/Fonte/fonte-6x8.txt).")]
        public TextAsset arquivoDaFonte;

        void Start()
        {
            var fonte = FonteMsx.Ler(arquivoDaFonte.text);
            MostruarioDaFonte.Desenhar(GetComponent<TelaMsx>().Quadro, fonte);
        }
    }
}
