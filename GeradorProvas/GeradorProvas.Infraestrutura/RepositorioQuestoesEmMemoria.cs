using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Infraestrutura;

public class RepositorioQuestoesEmMemoria : IRepositorioQuestoes
{
    private readonly List<Questao> _questoes = [];
    private readonly Lock _trava = new();
    private int _ultimoId;

    // RN05: ids sequenciais. O id só é "consumido" em Adicionar, então uma
    // questão inválida (que não chega a ser adicionada) não deixa buraco na sequência.
    public int ObterProximoId()
    {
        lock (_trava)
        {
            return _ultimoId + 1;
        }
    }

    public void Adicionar(Questao questao)
    {
        ArgumentNullException.ThrowIfNull(questao);

        lock (_trava)
        {
            if (questao.Id != _ultimoId + 1)
                throw new InvalidOperationException($"Id {questao.Id} fora da sequência esperada.");

            _questoes.Add(questao);
            _ultimoId = questao.Id;
        }
    }

    public Questao? ObterPorId(int id)
    {
        lock (_trava)
        {
            return _questoes.FirstOrDefault(q => q.Id == id);
        }
    }

    public IReadOnlyList<Questao> Listar(string disciplina, string? conteudo)
    {
        lock (_trava)
        {
            return _questoes
                .Where(q => Igual(q.Disciplina, disciplina))
                .Where(q => conteudo is null || Igual(q.Conteudo, conteudo))
                .ToList();
        }
    }

    public IReadOnlyList<Questao> Filtrar(string disciplina, IReadOnlyList<string> conteudos)
    {
        lock (_trava)
        {
            return _questoes
                .Where(q => Igual(q.Disciplina, disciplina))
                .Where(q => conteudos.Any(c => Igual(q.Conteudo, c)))
                .ToList();
        }
    }

    private static bool Igual(string a, string b) =>
        string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
}
