using Backendbiblioteca.Services;
using Backendbiblioteca.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Backendbiblioteca.Controllers;

[ApiController]
[Route("api/alunos")]
public class AlunosController : ControllerBase
{
    private readonly AlunoService _service;

    public AlunosController(AlunoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<AlunoRespostaDto>>> Listar()
    {
        return Ok(await _service.ListarAtivosAsync());
    }
}