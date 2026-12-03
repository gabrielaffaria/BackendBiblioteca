using Backendbiblioteca.Model;

namespace Backendbiblioteca.DTOs;

public class AlunoRespostaDto
{
    public int IdAluno { get; private set; }
    public string Matricula { get; private set; }
    public string Nome { get; private set; }
    public string? Telefone { get; private set; }
    public string Email { get; private set; }
    public DateOnly? DataNascimento { get; private set; }
    public bool Ativo { get; private set; }

    public AlunoRespostaDto(
        int idAluno,
        string matricula,
        string nome,
        string email,
        string? telefone,
        DateOnly? dataNascimento,
        bool ativo)
    {
        IdAluno = idAluno;
        Matricula = matricula;
        Nome = nome;
        Email = email;
        Telefone = telefone;
        DataNascimento = dataNascimento;
        Ativo = ativo;
    }

    public static AlunoRespostaDto DeAluno(Aluno aluno)
    {
        return new AlunoRespostaDto(
            aluno.IdAluno,
            aluno.Matricula,
            aluno.Nome,
            aluno.Email,
            aluno.Telefone,
            aluno.DataNascimento,
            aluno.Ativo
        );
    }
}