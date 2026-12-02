using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;

public class ServicoConsultaQuestao
{
    private readonly IRepositorioQuestoes _repositorio;

    public ServicoConsultaQuestao(IRepositorioQuestoes repositorio)
    {
        _repositorio = repositorio;
    }

    public QuestaoDto ObterPorId(int id)
    {
        var questao = _repositorio.ObterPorId(id)
            ?? throw new RecursoNaoEncontradoException($"Questão {id} não encontrada."); // RN06

        return ParaDto(questao);
    }

    public List<QuestaoDto> Listar(string disciplina, string? conteudo)
    {
        if (string.IsNullOrWhiteSpace(disciplina))
            throw new ArgumentException("A disciplina é obrigatória.", nameof(disciplina));

        return _repositorio
            .Listar(disciplina.Trim(), string.IsNullOrWhiteSpace(conteudo) ? null : conteudo.Trim())
            .Select(ParaDto)
            .ToList();
    }

    private static QuestaoDto ParaDto(Questao questao)
    {
        // RN04: alternativas na ordem do cadastro, com letras A, B, C...
        var alternativas = questao.Alternativas
            .Select((alternativa, i) => new AlternativaDto((char)('A' + i), alternativa.Texto))
            .ToList();

        var indiceCorreta = questao.Alternativas
            .Select((alternativa, i) => (alternativa, i))
            .First(x => x.alternativa.Correta).i;

        return new QuestaoDto(
            questao.Id,
            questao.Disciplina,
            questao.Conteudo,
            questao.Enunciado,
            alternativas,
            (char)('A' + indiceCorreta));
    }
}
