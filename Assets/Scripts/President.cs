using System.Collections.Generic;
using System.Globalization;
using Enums;
using TMPro;
using UnityEngine;

// Fluxo do jogo (máquina de estados) e terminal estilo MSX.
// A simulação econômica fica em Economia.cs.
public class President : MonoBehaviour
{
    [SerializeField] private GameObject     consoleContainer;
    [SerializeField] private TMP_Text       textPrefab;
    [SerializeField] private TMP_InputField inputPrefab;

    public GameState _state = GameState.INIT;

    public List<ConsoleLine> consoleLines = new List<ConsoleLine>();

    private readonly Economia         _eco         = new Economia();
    private readonly List<GameObject> _bottomLines = new List<GameObject>();

    private bool           _canPrint = true;
    private bool           _trackBottom;
    private float          _waitUntil;
    private TMP_InputField _consoleInput;
    private ConsoleLine    _consoleData;

    private string AS; // Nome do presidente
    private string _ultimaPergunta;

    private void Start()
    {
        ChangeState(_state);
    }

    private void Update()
    {
        RefreshTerminal();
    }

    // ------------------------------------------------------------------
    // Máquina de estados: a ação de cada estado roda uma vez, ao entrar nele
    // ------------------------------------------------------------------

    private void ChangeState(GameState state)
    {
        _state = state;

        switch (_state)
        {
            case GameState.INIT:
                _eco.Inicializar();
                Cls();
                Print("DIGITE O SEU NOME, PRESIDENTE");
                InputText("name");
                break;

            case GameState.GASTOS_DO_GOVERNO:
                _eco.CrescerPopulacao();
                Impressao();
                Pergunta("Informe os gastos do governo $M", "GE");
                break;

            case GameState.GASTOS_COM_SALARIOS:
                Pergunta("e os gastos com salarios $M", "WN");
                break;

            case GameState.PERMITE_IMIGRANTES:
                Pergunta("E' a favor dos imigrantes (S/N) ?", "X$");
                break;

            case GameState.QUANTOS_IMIGRANTES:
                Pergunta("Permitira' a entrada de quantos imigrantes?", "M");
                break;

            case GameState.CALCULA:
                _eco.Calcular();
                ChangeState(_eco.Acabou ? GameState.ENDGAME : GameState.GASTOS_DO_GOVERNO);
                break;

            case GameState.ENDGAME:
                FinalizaSimulacao();
                break;
        }
    }

    // Avança a máquina de estados conforme a variável respondida
    private void OnInputReceived(string variable, string value)
    {
        switch (variable)
        {
            case "name":
                AS = value.Trim();
                ChangeState(GameState.GASTOS_DO_GOVERNO);
                break;

            case "GE":
                if (!TryParseNumber(value, out double ge)) { Reperguntar(); return; }
                _eco.GE = ge;
                ChangeState(GameState.GASTOS_COM_SALARIOS);
                break;

            case "WN":
                if (!TryParseNumber(value, out double wn)) { Reperguntar(); return; }
                _eco.DefinirSalarios(wn);
                ChangeState(GameState.PERMITE_IMIGRANTES);
                break;

            case "X$":
                string x = value.Trim().ToUpperInvariant();
                if (x != "S" && x != "N") { Reperguntar(); return; }
                Print("                    Ok... " + x);
                Wait(0.5f);
                ChangeState(x == "S" ? GameState.QUANTOS_IMIGRANTES : GameState.CALCULA);
                break;

            case "M":
                if (!TryParseNumber(value, out double m) || m < 0) { Reperguntar(); return; }
                _eco.ReceberImigrantes(m);
                ChangeState(GameState.CALCULA);
                break;

            case "TECLE":
                RelatorioDeRenuncia();
                break;

            case "DE_NOVO":
                ChangeState(GameState.INIT);
                break;
        }
    }

    // ------------------------------------------------------------------
    // Telas
    // ------------------------------------------------------------------

    // 1270 IMPRESSAO
    private void Impressao()
    {
        Cls();
        Print("Presidente: " + AS);
        Print("No poder ha' " + Num(_eco.AnosNoPoder, "0.##") + " anos.");
        Print("=====================================");
        Print("--------- SITUACAO DO PAIS ----------");
        Print("=====================================");
        Print("Populacao: " + Num(_eco.P));
        Print("Desempregados: " + Int(_eco.U) + "  " + Num(_eco.TaxaDesemprego) + "%");
        Print("Sal.minimo: $" + Int(_eco.WO) + "  Inflacao: " + Int(_eco.IP) + "%");
        Print(" ");
        Print("Gastos no ultimo periodo: $M " + Int(_eco.GE));
        Print("Custo do desemprego: $M " + Dec(_eco.GU));
        Print(" ");
        Print("Entradas por impostos: $M " + Dec(_eco.GI));
        Print("Caixa atual: $M " + Dec(_eco.BD));
        Print("Produto Nacional Bruto: $M " + Dec(_eco.GDP));
        // 1410 IF Y+7/4 > .5: no programa original é mesmo "7" (conferido nos bytes do disco),
        // então a condição é sempre verdadeira e a linha aparece desde o 1º trimestre.
        Print("MUDANCA NO NIVEL DE VIDA " + Num(_eco.MudancaNivelDeVida) + "%");
        Print("Invest. publicos: $M " + Dec(_eco.IV));
        Print("-----------------------------------");
        Print("Sr.Presidente " + AS + ":");
    }

    // 2070 FINALIZA A SIMULACAO
    private void FinalizaSimulacao()
    {
        Cls();
        Print("Presidente " + AS + ":");
        Print(" ");
        Print("A linha economica de sua administracao");
        Print("levou o nosso pais a um inaceitavel");
        switch (_eco.Motivo)
        {
            case MotivoRenuncia.Deficit:     Print("deficit de balanca."); break;
            case MotivoRenuncia.NivelDeVida: Print("nivel de vida."); break;
            case MotivoRenuncia.Inflacao:    Print("indice inflacionario."); break;
            case MotivoRenuncia.Desemprego:  Print("numero de desempregados."); break;
        }
        Print(" ");
        Print(" A falta de eficacia na sua administra-");
        Print("cao e tal que foi solicitada a sua re-");
        Print("nuncia...");
        Print(" ");
        Wait(1.5f);
        Print(" O vice-presidente passa a ocupar o seu");
        Print("cargo.");
        Print(" ");
        Print("TECLE ENTER.");
        InputText("TECLE", allowEmpty: true);
    }

    // 2260 RELATORIO DE RENUNCIA
    private void RelatorioDeRenuncia()
    {
        Cls();
        Print("RELATORIO DE RENUNCIA:");
        Print(" ");
        Print(AS + " foi presidente por " + Num(_eco.AnosNoPoder, "0.##") + " anos.");
        Print(" ");
        Print(" Durante o seu mandato a populacao");
        Print("cresceu " + Num(_eco.P - 3 * Economia.ML) + " pessoas.");
        Print(" ");
        // 2300 INT(UX1DOD/P/10): para o MSX-BASIC "UX1DOD" é a variável UX, que nunca
        // recebe valor e vale 0. O original sempre mostra 0 %.
        Print("A taxa de desemprego passou a ser " + Num(0) + "%.");
        Print(" ");
        Print(" A taxa de inflacao era de " + Dec(_eco.IP) + "%.");
        Print(" ");
        Print("O balanco passou a ser $M " + Dec(_eco.BD) + ".");
        Print(" ");
        Print("TECLE ENTER PARA JOGAR DE NOVO.");
        InputText("DE_NOVO", allowEmpty: true);
    }

    // GOSUB 2610 + pergunta: a área de perguntas mostra só a pergunta atual
    private void Pergunta(string texto, string variable)
    {
        _ultimaPergunta = texto;
        Enqueue(ConsoleLine.Type.clearBottom);
        Print(texto);
        InputText(variable);
    }

    // Resposta inválida: repete só a pergunta, sem reentrar no estado
    private void Reperguntar()
    {
        Pergunta(_ultimaPergunta, _consoleData.content);
    }

    // ------------------------------------------------------------------
    // Terminal
    // ------------------------------------------------------------------

    private void Print(string text)        => Enqueue(ConsoleLine.Type.text, text);
    private void Cls()                     => Enqueue(ConsoleLine.Type.clear);
    private void Wait(float seconds)       => Enqueue(ConsoleLine.Type.wait, Num(seconds, "0.###"));

    private void InputText(string variable, bool allowEmpty = false)
    {
        consoleLines.Add(new ConsoleLine { type = ConsoleLine.Type.input, content = variable, allowEmpty = allowEmpty });
    }

    private void Enqueue(ConsoleLine.Type type, string content = null)
    {
        consoleLines.Add(new ConsoleLine { type = type, content = content });
    }

    // Esvazia a fila em ordem. Para numa linha de input até o jogador
    // responder (_canPrint volta a true no onEndEdit) e durante as pausas.
    private void RefreshTerminal()
    {
        while (_canPrint && consoleLines.Count > 0 && Time.time >= _waitUntil)
        {
            ConsoleLine line = consoleLines[0];
            consoleLines.RemoveAt(0);

            switch (line.type)
            {
                case ConsoleLine.Type.text:
                    TMP_Text consoleLine = Instantiate(textPrefab, consoleContainer.transform);
                    consoleLine.SetText(line.content);
                    TrackBottom(consoleLine.gameObject);
                    break;

                case ConsoleLine.Type.input:
                    _canPrint     = false;
                    _consoleData  = line;
                    _consoleInput = Instantiate(inputPrefab, consoleContainer.transform);
                    _consoleInput.onEndEdit.AddListener(OnInputEnd);
                    _consoleInput.ActivateInputField();
                    TrackBottom(_consoleInput.gameObject);
                    break;

                case ConsoleLine.Type.clear:
                    foreach (Transform child in consoleContainer.transform)
                        Destroy(child.gameObject);
                    _bottomLines.Clear();
                    _trackBottom = false;
                    break;

                case ConsoleLine.Type.clearBottom:
                    foreach (GameObject go in _bottomLines)
                        Destroy(go);
                    _bottomLines.Clear();
                    _trackBottom = true;
                    break;

                case ConsoleLine.Type.wait:
                    _waitUntil = Time.time + float.Parse(line.content, CultureInfo.InvariantCulture);
                    break;
            }
        }
    }

    private void TrackBottom(GameObject go)
    {
        if (_trackBottom)
            _bottomLines.Add(go);
    }

    private void OnInputEnd(string str)
    {
        // onEndEdit também dispara ao perder o foco: ignora resposta vazia
        if (!_consoleData.allowEmpty && string.IsNullOrWhiteSpace(str))
        {
            _consoleInput.ActivateInputField();
            return;
        }

        _consoleInput.onEndEdit.RemoveListener(OnInputEnd);
        _consoleInput.interactable = false;
        _canPrint = true;

        OnInputReceived(_consoleData.content, str);
    }

    // ------------------------------------------------------------------
    // Formatação (ponto decimal, como no MSX)
    // ------------------------------------------------------------------

    private static string Num(double v, string format = "0") => v.ToString(format, CultureInfo.InvariantCulture);

    // INT(x)
    private static string Int(double v) => Num(System.Math.Floor(v));

    // INT(x*10)/10
    private static string Dec(double v) => Num(System.Math.Floor(v * 10) / 10, "0.#");

    private static bool TryParseNumber(string s, out double v)
    {
        return double.TryParse(s.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out v);
    }
}
