using Backendbiblioteca.Services;
using Backendbiblioteca.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Backendbiblioteca.Controllers;

[ApiController]
[Route("api/livros")]
public class LivrosController : ControllerBase
{
    private readonly LivrosService _livrosService;

    public LivrosController(LivrosService livrosService)
    {
        _livrosService = livrosService;
    }

    [HttpGet]
    public async Task<ActionResult<List<LivroRespostaDto>>> Listar()
    {
        var livros = await _livrosService.ListarAsync();
        return Ok(livros);
    }
}