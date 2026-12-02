using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;
using Microsoft.AspNetCore.Mvc;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Apresentacao;

[ApiController]
[Route("questoes")]
public class QuestoesController : ControllerBase
{
    private readonly ServicoCadastroQuestao _servicoCadastro;
    private readonly ServicoConsultaQuestao _servicoConsulta;

    public QuestoesController(ServicoCadastroQuestao servicoCadastro, ServicoConsultaQuestao servicoConsulta)
    {
        _servicoCadastro = servicoCadastro;
        _servicoConsulta = servicoConsulta;
    }

    // RF01 - POST /questoes -> 201 com o id | 400 (RN01)
    [HttpPost]
    public ActionResult Cadastrar(CadastroQuestaoDto dados)
    {
        try
        {
            var id = _servicoCadastro.Cadastrar(dados);
            return CreatedAtAction(nameof(Obter), new { id }, new { id });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    // RF02 - GET /questoes/{id} -> 200 | 404 (RN06)
    [HttpGet("{id:int}")]
    public ActionResult<QuestaoDto> Obter(int id)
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

    // RF03 - GET /questoes?disciplina=POO II&conteudo=SOLID -> 200 (lista, possivelmente vazia)
    [HttpGet]
    public ActionResult<List<QuestaoDto>> Listar([FromQuery] string disciplina, [FromQuery] string? conteudo)
    {
        try
        {
            return Ok(_servicoConsulta.Listar(disciplina, conteudo));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }
}
