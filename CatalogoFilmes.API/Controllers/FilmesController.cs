using CatalogoFilmes.Application.DTOs;
using CatalogoFilmes.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoFilmes.API.Controllers;

[ApiController]
[Route("api/filmes")]
public class FilmesController(IFilmeService servico) : ControllerBase
{
    /// <summary>Lista todos os filmes (200 com lista vazia se não houver registros).</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<FilmeResponse>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<FilmeResponse>> Listar() => Ok(servico.Listar());

    /// <summary>Consulta um filme pelo identificador.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<FilmeResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<FilmeResponse> ObterPorId(int id) => Ok(servico.ObterPorId(id));

    /// <summary>Cadastra um novo filme.</summary>
    [HttpPost]
    [ProducesResponseType<FilmeResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<FilmeResponse> Cadastrar([FromBody] FilmeRequest request)
    {
        var criado = servico.Cadastrar(request);
        return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, criado);
    }

    /// <summary>Atualiza um filme existente.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Atualizar(int id, [FromBody] FilmeRequest request)
    {
        servico.Atualizar(id, request);
        return NoContent();
    }

    /// <summary>Exclui um filme.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Excluir(int id)
    {
        servico.Excluir(id);
        return NoContent();
    }
}
