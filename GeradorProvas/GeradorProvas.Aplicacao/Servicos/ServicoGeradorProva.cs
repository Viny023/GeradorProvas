using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;

public class ServicoGeradorProva
{
    private readonly IRepositorioQuestoes _repositorioQuestoes;
    private readonly IRepositorioProvas _repositorioProvas;
    private readonly IEmbaralhador _embaralhador;

    public ServicoGeradorProva(
        IRepositorioQuestoes repositorioQuestoes,
        IRepositorioProvas repositorioProvas,
        IEmbaralhador embaralhador)
    {
        _repositorioQuestoes = repositorioQuestoes;
        _repositorioProvas = repositorioProvas;
        _embaralhador = embaralhador;
    }

    public ProvaDto GerarProva(GeracaoProvaDto dados)
    {
        ArgumentNullException.ThrowIfNull(dados);
        ValidarDados(dados);

        // 1. Filtra as questões da disciplina cujo conteúdo está na lista.
        var conteudos = dados.Conteudos.Select(c => c.Trim()).ToList();
        var filtradas = _repositorioQuestoes.Filtrar(dados.Disciplina.Trim(), conteudos);

        // 2. RN02: questões insuficientes -> a prova não é gerada.
        if (filtradas.Count < dados.NumeroQuestoes)
            throw new RegraNegocioException(
                $"Foram solicitadas {dados.NumeroQuestoes} questões, mas o filtro encontrou apenas {filtradas.Count}.");

        // 3. RN03: sorteia sem repetir (embaralha e pega as N primeiras).
        var sorteadas = _embaralhador
            .Embaralhar(filtradas)
            .Take(dados.NumeroQuestoes);

        // 4. Cria a prova com o próximo id e guarda.
        var prova = new Prova(_repositorioProvas.ObterProximoId(), dados.Nome, dados.Disciplina, sorteadas);
        _repositorioProvas.Adicionar(prova);

        return MapeadorProva.ParaDto(prova);
    }

    private static void ValidarDados(GeracaoProvaDto dados)
    {
        if (string.IsNullOrWhiteSpace(dados.Nome))
            throw new ArgumentException("O nome da prova é obrigatório.", nameof(dados.Nome));
        if (string.IsNullOrWhiteSpace(dados.Disciplina))
            throw new ArgumentException("A disciplina é obrigatória.", nameof(dados.Disciplina));
        if (dados.Conteudos is null || dados.Conteudos.Count == 0 || dados.Conteudos.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("Informe pelo menos um conteúdo, sem valores vazios.", nameof(dados.Conteudos));
        if (dados.NumeroQuestoes <= 0)
            throw new ArgumentException("O número de questões deve ser maior que zero.", nameof(dados.NumeroQuestoes));
    }
}
