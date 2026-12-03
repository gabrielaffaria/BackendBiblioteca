using Backendbiblioteca.Data;
using Backendbiblioteca.Model;
using Npgsql;

namespace Backendbiblioteca.Repositories;

public class AlunosRepository
{
    private readonly ConexaoBanco _conexaoBanco;

    public AlunosRepository(ConexaoBanco conexaoBanco)
    {
        _conexaoBanco = conexaoBanco;
    }

    public async Task<List<Aluno>> ListarAtivosAsync()
    {
        List<Aluno> alunos = new();

        await using NpgsqlConnection conexao = await _conexaoBanco.CriarConexaoAsync();

        const string sql = """
            SELECT
                id_alunos,
                nome,
                matricula,
                cpf,
                email,
                telefone,
                data_nascimento,
                ativo
            FROM alunos
            WHERE ativo = TRUE
            ORDER BY nome, id_alunos;
            """;

        await using NpgsqlCommand comando = new NpgsqlCommand(sql, conexao);
        await using NpgsqlDataReader leitor = await comando.ExecuteReaderAsync();

        int colId = leitor.GetOrdinal("id_alunos");
        int colNome = leitor.GetOrdinal("nome");
        int colMatricula = leitor.GetOrdinal("matricula");
        int colCpf = leitor.GetOrdinal("cpf");
        int colEmail = leitor.GetOrdinal("email");
        int colTelefone = leitor.GetOrdinal("telefone");
        int colDataNasc = leitor.GetOrdinal("data_nascimento");
        int colAtivo = leitor.GetOrdinal("ativo");

        while (await leitor.ReadAsync())
        {
            string? telefone = leitor.IsDBNull(colTelefone) ? null : leitor.GetString(colTelefone);
            DateOnly? dataNascimento = leitor.IsDBNull(colDataNasc) ? null : leitor.GetFieldValue<DateOnly>(colDataNasc);

            Aluno aluno = new Aluno(
                leitor.GetInt32(colId),
                leitor.GetString(colNome),
                leitor.GetString(colMatricula),
                leitor.GetString(colCpf),
                leitor.GetString(colEmail),
                telefone,
                dataNascimento,
                leitor.GetBoolean(colAtivo)
            );

            alunos.Add(aluno);
        }

        return alunos;
    }
}