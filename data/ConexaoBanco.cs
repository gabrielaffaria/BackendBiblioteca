using Npgsql;

namespace Backendbiblioteca.Data;

public class ConexaoBanco
{
    private readonly string _connectionString;

    public ConexaoBanco(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("String de conexão 'DefaultConnection' não encontrada.");
    }

    public async Task<NpgsqlConnection> CriarConexaoAsync()
    {
        var conexao = new NpgsqlConnection(_connectionString);
        await conexao.OpenAsync();
        return conexao;
    }
}