using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;
using Microsoft.AspNetCore.Mvc;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Apresentacao;

[ApiController]
[Route("provas")]
public class ProvasController : ControllerBase
{
    private readonly ServicoGeradorProva _servicoGerador;
    private readonly ServicoConsultaProva _servicoConsulta;

    public ProvasController(ServicoGeradorProva servicoGerador, ServicoConsultaProva servicoConsulta)
    {
        _servicoGerador = servicoGerador;
        _servicoConsulta = servicoConsulta;
    }

    // RF04 - POST /provas -> 201 com a prova | 400 (dados inválidos) | 422 (RN02)
    [HttpPost]
    public ActionResult<ProvaDto> Gerar(GeracaoProvaDto dados)
    {
        try
        {
            var prova = _servicoGerador.GerarProva(dados);
            return CreatedAtAction(nameof(Obter), new { id = prova.Id }, prova);
        }
        catch (RegraNegocioException ex)
        {
            return UnprocessableEntity(new { erro = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    // RF05 - GET /provas/{id} -> 200 | 404 (RN06)
    [HttpGet("{id:int}")]
    public ActionResult<ProvaDto> Obter(int id)
    {
        try
        {
            return Ok(_servicoConsulta.ObterPorId(id));
        }
        catch (RecursoNaoEncontradoException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
    }
}
