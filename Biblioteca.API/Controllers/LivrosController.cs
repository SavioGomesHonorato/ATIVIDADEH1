using Biblioteca.Application.DTOs;
using Biblioteca.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.API.Controllers;

[ApiController]
[Route("api/livros")]
[Produces("application/json")]
public sealed class LivrosController(ILivroService livroService) : ControllerBase
{
    private readonly ILivroService _livroService = livroService;

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<LivroResponse>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<LivroResponse>> ListarTodos()
    {
        var livros = _livroService.ListarTodos();
        return Ok(livros);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(LivroResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<LivroResponse> ObterPorId(int id)
    {
        var livro = _livroService.ObterPorId(id);
        return Ok(livro);
    }

    [HttpPost]
    [ProducesResponseType(typeof(LivroResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public ActionResult<LivroResponse> Criar([FromBody] CriarLivroRequest request)
    {
        var livroCriado = _livroService.Criar(request);
        return CreatedAtAction(nameof(ObterPorId), new { id = livroCriado.Id }, livroCriado);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public IActionResult Atualizar(int id, [FromBody] AtualizarLivroRequest request)
    {
        _livroService.Atualizar(id, request);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public IActionResult Excluir(int id)
    {
        _livroService.Excluir(id);
        return NoContent();
    }
}
