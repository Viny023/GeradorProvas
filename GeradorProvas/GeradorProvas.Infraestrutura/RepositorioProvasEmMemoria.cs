using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Infraestrutura;

public class RepositorioProvasEmMemoria : IRepositorioProvas
{
    private readonly List<Prova> _provas = [];
    private readonly Lock _trava = new();
    private int _ultimoId;

    // RN05: ids sequenciais, consumidos apenas quando a prova é adicionada.
    public int ObterProximoId()
    {
        lock (_trava)
        {
            return _ultimoId + 1;
        }
    }

    public void Adicionar(Prova prova)
    {
        ArgumentNullException.ThrowIfNull(prova);

        lock (_trava)
        {
            if (prova.Id != _ultimoId + 1)
                throw new InvalidOperationException($"Id {prova.Id} fora da sequência esperada.");

            _provas.Add(prova);
            _ultimoId = prova.Id;
        }
    }

    public Prova? ObterPorId(int id)
    {
        lock (_trava)
        {
            return _provas.FirstOrDefault(p => p.Id == id);
        }
    }
}
