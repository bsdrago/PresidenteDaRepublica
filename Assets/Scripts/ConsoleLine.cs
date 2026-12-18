using System;

// Um item da fila do terminal, processado em ordem por President.RefreshTerminal
[Serializable]
public class ConsoleLine
{
    public enum Type
    {
        text,        // imprime content
        input,       // pede um valor; content é o nome da variável
        clear,       // CLS
        clearBottom, // GOSUB 2610: apaga a área de perguntas
        wait         // pausa (FOR H=1 TO ...: NEXT H); content são os segundos
    }

    public Type   type;
    public string content;
    public bool   allowEmpty; // input: aceita só ENTER ("TECLE ALGO")

    public override string ToString()
    {
        return type + " " + content;
    }
}
