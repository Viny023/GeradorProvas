namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;

public class ServicoConsultaProva
{
    private readonly IRepositorioProvas _repositorio;

    public ServicoConsultaProva(IRepositorioProvas repositorio)
    {
        _repositorio = repositorio;
    }

    // Apenas consulta a prova guardada: não sorteia de novo (RF05).
    public ProvaDto ObterPorId(int id)
    {
        var prova = _repositorio.ObterPorId(id)
            ?? throw new RecursoNaoEncontradoException($"Prova {id} não encontrada."); // RN06

        return MapeadorProva.ParaDto(prova);
    }
}
