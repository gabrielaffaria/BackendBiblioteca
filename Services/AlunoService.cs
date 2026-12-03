using Backendbiblioteca.DTOs;
using Backendbiblioteca.Repositories;

namespace Backendbiblioteca.Services;

public class AlunoService
{
    private readonly AlunosRepository _alunosRepository;

    public AlunoService(AlunosRepository alunosRepository)
    {
        _alunosRepository = alunosRepository;
    }

    public async Task<List<AlunoRespostaDto>> ListarAtivosAsync()
    {
        var alunos = await _alunosRepository.ListarAtivosAsync();
        return alunos.Select(AlunoRespostaDto.DeAluno).ToList();
    }
}
