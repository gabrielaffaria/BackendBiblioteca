namespace Backendbiblioteca.Model;

public class Livro
{
    private int _idLivro;
    private string _titulo = string.Empty;
    private string _autor = string.Empty;
    private string _editora = string.Empty;
    private string _anoPublicacao = string.Empty;
    private string _isbn = string.Empty;
    private int _quantidadeTotal;
    private int _quantidadeDisponivel;

    public int IdLivro
    {
        get => _idLivro;
        private set
        {
            if (value < 0)
                throw new ArgumentException("ID inválido.");
            _idLivro = value;
        }
    }

    public string Titulo
    {
        get => _titulo;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Título obrigatório.");
            if (value.Trim().Length > 100)
                throw new ArgumentException("Título deve possuir no máximo 100 caracteres.");
            _titulo = value.Trim();
        }
    }

    public string Autor
    {
        get => _autor;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Autor obrigatório.");
            if (value.Trim().Length > 100)
                throw new ArgumentException("Autor deve possuir no máximo 100 caracteres.");
            _autor = value.Trim();
        }
    }

    public string Editora
    {
        get => _editora;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Editora obrigatória.");
            if (value.Trim().Length > 100)
                throw new ArgumentException("Editora deve possuir no máximo 100 caracteres.");
            _editora = value.Trim();
        }
    }

    public string AnoPublicacao
    {
        get => _anoPublicacao;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Ano de publicação obrigatório.");
            if (value.Trim().Length != 4)
                throw new ArgumentException("O ano deve ter exatamente 4 números.");
            _anoPublicacao = value.Trim();
        }
    }

    public string Isbn
    {
        get => _isbn;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("ISBN obrigatório.");

            value = value.Trim();
            if (value.Length != 10 && value.Length != 13)
                throw new ArgumentException("ISBN deve possuir 10 ou 13 dígitos.");

            foreach (char caractere in value)
            {
                if (caractere < '0' || caractere > '9')
                    throw new ArgumentException("ISBN deve possuir somente números.");
            }
            _isbn = value;
        }
    }

    public int QuantidadeTotal
    {
        get => _quantidadeTotal;
        private set
        {
            if (value < 0)
                throw new ArgumentException("Quantidade total não pode ser negativa.");
            _quantidadeTotal = value;
        }
    }

    public int QuantidadeDisponivel
    {
        get => _quantidadeDisponivel;
        private set
        {
            if (value < 0 || value > _quantidadeTotal)
                throw new ArgumentException("Quantidade disponível inválida.");
            _quantidadeDisponivel = value;
        }
    }

    public bool Ativo { get; private set; }

    public Livro(
        int idLivro,
        string titulo,
        string autor,
        string editora,
        string anoPublicacao,
        string isbn,
        int quantidadeTotal,
        int quantidadeDisponivel,
        bool ativo = true)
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
}