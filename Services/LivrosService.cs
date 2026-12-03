using Backendbiblioteca.DTOs;
using Backendbiblioteca.Repositories;

namespace Backendbiblioteca.Services;

public class LivrosService
{
    private readonly LivrosRepository _livrosRepository;

    public LivrosService(LivrosRepository livrosRepository)
    {
        _livrosRepository = livrosRepository;
    }

    public async Task<List<LivroRespostaDto>> ListarAsync()
    {
        var livros = await _livrosRepository.ListarAsync();
        return livros.Select(LivroRespostaDto.DeLivro).ToList();
    }
}
