using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;

public class ServicoCadastroQuestao
{
    private readonly IRepositorioQuestoes _repositorio;

    public ServicoCadastroQuestao(IRepositorioQuestoes repositorio)
    {
        _repositorio = repositorio;
    }

    // Apenas cadastra: obtém o próximo id, cria a Questao (que se valida - RN01) e adiciona ao repositório.
    public int Cadastrar(CadastroQuestaoDto dados)
    {
        ArgumentNullException.ThrowIfNull(dados);

        var alternativas = (dados.Alternativas ?? [])
            .Select(a => a is null
                ? throw new ArgumentException("Nenhuma alternativa pode ser nula.")
                : new Alternativa(a.Texto, a.Correta))
            .ToList();

        var questao = new Questao(
            _repositorio.ObterProximoId(),
            dados.Disciplina,
            dados.Conteudo,
            dados.Enunciado,
            alternativas);

        _repositorio.Adicionar(questao);

        return questao.Id;
    }
}
