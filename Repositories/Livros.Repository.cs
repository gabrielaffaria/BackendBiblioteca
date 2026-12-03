using Backendbiblioteca.Data;
using Backendbiblioteca.Model;
using Npgsql;

namespace Backendbiblioteca.Repositories;

public class LivrosRepository
{
    private readonly ConexaoBanco _conexaoBanco;

    public LivrosRepository(ConexaoBanco conexaoBanco)
    {
        _conexaoBanco = conexaoBanco;
    }

    public async Task<List<Livro>> ListarAsync()
    {
        List<Livro> livros = new();

        await using NpgsqlConnection conexao = await _conexaoBanco.CriarConexaoAsync();

        const string sql = """
            SELECT 
                id_livro, 
                titulo, 
                autor, 
                editora,
                ano_publicacao,
                isbn,
                quantidade_total,
                quantidade_disponivel,
                ativo
            FROM livros
            ORDER BY titulo;
            """;

        await using NpgsqlCommand comando = new NpgsqlCommand(sql, conexao);
        await using NpgsqlDataReader leitor = await comando.ExecuteReaderAsync();

        int colId = leitor.GetOrdinal("id_livro");
        int colTitulo = leitor.GetOrdinal("titulo");
        int colAutor = leitor.GetOrdinal("autor");
        int colEditora = leitor.GetOrdinal("editora");
        int colAno = leitor.GetOrdinal("ano_publicacao");
        int colIsbn = leitor.GetOrdinal("isbn");
        int colQtdTotal = leitor.GetOrdinal("quantidade_total");
        int colQtdDisp = leitor.GetOrdinal("quantidade_disponivel");
        int colAtivo = leitor.GetOrdinal("ativo");

        while (await leitor.ReadAsync())
        {
            Livro livro = new Livro(
                leitor.GetInt32(colId),
                leitor.GetString(colTitulo),
                leitor.GetString(colAutor),
                leitor.GetString(colEditora),
                leitor.GetString(colAno),
                leitor.GetString(colIsbn),
                leitor.GetInt32(colQtdTotal),
                leitor.GetInt32(colQtdDisp),
                leitor.GetBoolean(colAtivo)
            );

            livros.Add(livro);
        }

        return livros;
    }
}