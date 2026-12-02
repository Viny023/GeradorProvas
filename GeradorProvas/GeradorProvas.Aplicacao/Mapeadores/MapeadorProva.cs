using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;

// Usado por ServicoGeradorProva e ServicoConsultaProva, para não repetir a conversão.
public static class MapeadorProva
{
    public static ProvaDto ParaDto(Prova prova)
    {
        // Questões numeradas a partir de 1, na ordem em que estão na prova.
        var questoes = prova.Questoes
            .Select((questao, indice) => new QuestaoProvaDto(
                indice + 1,
                questao.Enunciado,
                // RN04: alternativas na ordem do cadastro, com letras A, B, C...
                questao.Alternativas
                    .Select((alternativa, i) => new AlternativaDto((char)('A' + i), alternativa.Texto))
                    .ToList()))
            .ToList();

        return new ProvaDto(prova.Id, prova.Nome, prova.Disciplina, questoes);
    }
}
