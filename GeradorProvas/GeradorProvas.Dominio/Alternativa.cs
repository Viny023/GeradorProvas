namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

public class Alternativa
{
    public string Texto { get; }
    public bool Correta { get; }

    public Alternativa(string texto, bool correta)
    {
        if (string.IsNullOrWhiteSpace(texto))
            throw new ArgumentException("O texto da alternativa é obrigatório.", nameof(texto));

        Texto = texto.Trim();
        Correta = correta;
    }
}
