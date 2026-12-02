namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

public class Prova
{
    private readonly List<Questao> _questoes;

    public int Id { get; }
    public string Nome { get; }
    public string Disciplina { get; }
    public IReadOnlyList<Questao> Questoes => _questoes.AsReadOnly();

    public Prova(int id, string nome, string disciplina, IEnumerable<Questao> questoes)
    {
        if (id <= 0)
            throw new ArgumentException("O id da prova deve ser maior que zero.", nameof(id));
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("O nome da prova é obrigatório.", nameof(nome));
        if (string.IsNullOrWhiteSpace(disciplina))
            throw new ArgumentException("A disciplina da prova é obrigatória.", nameof(disciplina));
        if (questoes is null)
            throw new ArgumentException("As questões são obrigatórias.", nameof(questoes));

        var lista = questoes.ToList();

        if (lista.Count == 0)
            throw new ArgumentException("A prova deve ter pelo menos uma questão.", nameof(questoes));
        if (lista.Any(q => q is null))
            throw new ArgumentException("Nenhuma questão pode ser nula.", nameof(questoes));

        // RN03: as questões da prova não se repetem.
        if (lista.Select(q => q.Id).Distinct().Count() != lista.Count)
            throw new ArgumentException("A prova não pode ter questões repetidas.", nameof(questoes));

        Id = id;
        Nome = nome.Trim();
        Disciplina = disciplina.Trim();
        _questoes = lista;
    }
}
