using Backendbiblioteca.Model;

namespace Backendbiblioteca.DTOs;

public class LivroRespostaDto
{
    public int IdLivro { get; private set; }
    public string Titulo { get; private set; }
    public string Autor { get; private set; }
    public string Editora { get; private set; }
    public string AnoPublicacao { get; private set; }
    public string Isbn { get; private set; }
    public int QuantidadeTotal { get; private set; }
    public int QuantidadeDisponivel { get; private set; }
    public bool Ativo { get; private set; }

    public LivroRespostaDto(
        int idLivro,
        string titulo,
        string autor,
        string editora,
        string anoPublicacao,
        string isbn,
        int quantidadeTotal,
        int quantidadeDisponivel,
        bool ativo)
    {
        IdLivro = idLivro;
        Titulo = titulo;
        Autor = autor;
        Editora = editora;
        AnoPublicacao = anoPublicacao;
        Isbn = isbn;
        QuantidadeTotal = quantidadeTotal;
        QuantidadeDisponivel = quantidadeDisponivel;
        Ativo = ativo;
    }

    public static LivroRespostaDto DeLivro(Livro livro)
    {
        return new LivroRespostaDto(
            livro.IdLivro,
            livro.Titulo,
            livro.Autor,
            livro.Editora,
            livro.AnoPublicacao,
            livro.Isbn,
            livro.QuantidadeTotal,
            livro.QuantidadeDisponivel,
            livro.Ativo
        );
    }
}