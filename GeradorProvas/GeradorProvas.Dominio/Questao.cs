namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

public class Questao
{
    private const int MinimoAlternativas = 2;
    private const int MaximoAlternativas = 5;

    private readonly List<Alternativa> _alternativas;

    public int Id { get; }
    public string Disciplina { get; }
    public string Conteudo { get; }
    public string Enunciado { get; }
    public IReadOnlyList<Alternativa> Alternativas => _alternativas.AsReadOnly();

    // RN01: a questão só existe se todos os campos forem válidos.
    public Questao(int id, string disciplina, string conteudo, string enunciado, IEnumerable<Alternativa> alternativas)
    {
        if (id <= 0)
            throw new ArgumentException("O id da questão deve ser maior que zero.", nameof(id));
        if (string.IsNullOrWhiteSpace(disciplina))
            throw new ArgumentException("A disciplina é obrigatória.", nameof(disciplina));
        if (string.IsNullOrWhiteSpace(conteudo))
            throw new ArgumentException("O conteúdo é obrigatório.", nameof(conteudo));
        if (string.IsNullOrWhiteSpace(enunciado))
            throw new ArgumentException("O enunciado é obrigatório.", nameof(enunciado));
        if (alternativas is null)
            throw new ArgumentException("As alternativas são obrigatórias.", nameof(alternativas));

        var lista = alternativas.ToList();

        if (lista.Count < MinimoAlternativas || lista.Count > MaximoAlternativas)
            throw new ArgumentException(
                $"A questão deve ter de {MinimoAlternativas} a {MaximoAlternativas} alternativas.", nameof(alternativas));
        if (lista.Any(a => a is null))
            throw new ArgumentException("Nenhuma alternativa pode ser nula.", nameof(alternativas));
        if (lista.Count(a => a.Correta) != 1)
            throw new ArgumentException("Exatamente uma alternativa deve ser a correta.", nameof(alternativas));

        Id = id;
        Disciplina = disciplina.Trim();
        Conteudo = conteudo.Trim();
        Enunciado = enunciado.Trim();
        _alternativas = lista;
    }
}
