using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Infraestrutura;

public class EmbaralhadorAleatorio : IEmbaralhador
{
    private readonly Random _aleatorio;

    // O Random vem por injeção (DIP): nada de "new Random()" aqui dentro.
    public EmbaralhadorAleatorio(Random aleatorio)
    {
        _aleatorio = aleatorio;
    }

    // Fisher-Yates: devolve uma cópia embaralhada, sem alterar a lista original.
    public List<Questao> Embaralhar(IReadOnlyList<Questao> questoes)
    {
        ArgumentNullException.ThrowIfNull(questoes);

        var copia = questoes.ToList();

        for (var i = copia.Count - 1; i > 0; i--)
        {
            var j = _aleatorio.Next(i + 1);
            (copia[i], copia[j]) = (copia[j], copia[i]);
        }

        return copia;
    }
}
