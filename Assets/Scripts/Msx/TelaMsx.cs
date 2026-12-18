using UnityEngine;
using UnityEngine.UI;

namespace Msx
{
    // Mostra o QuadroMsx (256 x 192, cores indexadas) na tela do PC, como uma TV mostraria:
    //
    //   - cada pixel do MSX vira um quadrado de N x N pixels do monitor, com N INTEIRO
    //     (2, 3, 4...), sem filtro: nada borra e nenhuma coluna fica mais larga que outra;
    //   - a imagem fica centralizada, e o resto da janela é a BORDA do MSX, na cor da borda.
    //
    // Como funciona:
    //   1. o QuadroMsx guarda o número da cor de cada pixel;
    //   2. quando o quadro muda, convertemos os números em cores (PaletaMsx) e copiamos para
    //      uma Texture2D de 256 x 192;
    //   3. uma RawImage (UI) mostra essa textura no tamanho certo.
    //
    // O componente cria sozinho o que precisa (Canvas, RawImage, textura): basta colocá-lo
    // num objeto da cena.
    public class TelaMsx : MonoBehaviour
    {
        [Tooltip("Cor da borda, o terceiro número do COLOR do BASIC. O original usa 4 (azul-escuro).")]
        [Range(0, 15)] public int corDaBorda = PaletaMsx.AzulEscuro;

        // O framebuffer: quem quiser desenhar na tela desenha aqui.
        public QuadroMsx Quadro { get; } = new QuadroMsx();

        Texture2D _textura;
        readonly Color32[] _cores = new Color32[QuadroMsx.Largura * QuadroMsx.Altura];
        RawImage _imagem;
        Camera _camera;
        int _larguraDaJanela, _alturaDaJanela;

        void Awake()
        {
            CriarTextura();
            CriarImagem();
            _camera = Camera.main;
        }

        // LateUpdate roda depois de todos os Update: quem desenhou no quadro neste frame
        // já terminou quando copiamos para a tela.
        void LateUpdate()
        {
            AjustarTamanho();
            if (_camera != null) _camera.backgroundColor = ParaColor32(corDaBorda);
            if (Quadro.Mudou) MostrarQuadro();
        }

        // A textura que recebe o quadro. Point = sem filtro (pixel duro); Clamp = não repete
        // as bordas da imagem; false = sem mipmaps (versões reduzidas, que aqui só borrariam).
        void CriarTextura()
        {
            _textura = new Texture2D(QuadroMsx.Largura, QuadroMsx.Altura, TextureFormat.RGBA32, false)
            {
                name = "Quadro MSX",
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
            };
        }

        // Um Canvas próprio, por cima de tudo, com 1 unidade de UI = 1 pixel do monitor
        // (Constant Pixel Size): assim a conta da ampliação inteira é exata.
        void CriarImagem()
        {
            var canvas = new GameObject("Canvas da Tela MSX", typeof(Canvas), typeof(CanvasScaler));
            canvas.transform.SetParent(transform, false);
            var c = canvas.GetComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 100;
            canvas.GetComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;

            var objeto = new GameObject("Quadro", typeof(RawImage));
            objeto.transform.SetParent(canvas.transform, false);
            _imagem = objeto.GetComponent<RawImage>();
            _imagem.texture = _textura;
            _imagem.raycastTarget = false; // a imagem não precisa receber cliques

            // Âncora e pivô no canto de baixo à esquerda: a posição é medida em pixels a
            // partir desse canto, sem frações.
            var rt = _imagem.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = Vector2.zero;
        }

        // Escolhe a maior ampliação inteira que cabe na janela e centraliza a imagem.
        void AjustarTamanho()
        {
            if (Screen.width == _larguraDaJanela && Screen.height == _alturaDaJanela) return;
            _larguraDaJanela = Screen.width;
            _alturaDaJanela = Screen.height;

            int escala = Mathf.Max(1, Mathf.Min(Screen.width / QuadroMsx.Largura, Screen.height / QuadroMsx.Altura));
            int largura = QuadroMsx.Largura * escala;
            int altura = QuadroMsx.Altura * escala;

            var rt = _imagem.rectTransform;
            rt.sizeDelta = new Vector2(largura, altura);
            // Divisão inteira: a posição cai sempre num pixel inteiro do monitor.
            // Com meio pixel, algumas colunas sairiam mais largas que outras.
            rt.anchoredPosition = new Vector2((Screen.width - largura) / 2, (Screen.height - altura) / 2);
        }

        // Converte os números de cor em cores de verdade e manda para a placa de vídeo.
        void MostrarQuadro()
        {
            byte[] pixels = Quadro.Pixels;
            for (int y = 0; y < QuadroMsx.Altura; y++)
            {
                // No MSX a linha 0 é a de CIMA; numa Texture2D a linha 0 é a de BAIXO.
                int linhaNaTextura = QuadroMsx.Altura - 1 - y;
                for (int x = 0; x < QuadroMsx.Largura; x++)
                {
                    int cor = pixels[y * QuadroMsx.Largura + x];
                    // Cor 0 é transparente: no MSX, por trás dela aparece a cor da borda.
                    if (cor == PaletaMsx.Transparente) cor = corDaBorda;
                    _cores[linhaNaTextura * QuadroMsx.Largura + x] = ParaColor32(cor);
                }
            }
            _textura.SetPixels32(_cores);
            _textura.Apply(false);
            Quadro.MarcarComoMostrado();
        }

        static Color32 ParaColor32(int cor) =>
            new Color32(PaletaMsx.Vermelho(cor), PaletaMsx.Verde(cor), PaletaMsx.Azul(cor), 255);
    }
}
