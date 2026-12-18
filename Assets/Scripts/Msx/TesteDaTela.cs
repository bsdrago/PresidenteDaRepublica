using UnityEngine;

namespace Msx
{
    // Desenha a ImagemDeTeste na TelaMsx do mesmo objeto, para conferir cores e ampliação.
    [RequireComponent(typeof(TelaMsx))]
    public class TesteDaTela : MonoBehaviour
    {
        void Start()
        {
            ImagemDeTeste.Desenhar(GetComponent<TelaMsx>().Quadro);
        }
    }
}
