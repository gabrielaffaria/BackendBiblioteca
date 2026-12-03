using Backendbiblioteca.Services;
using Backendbiblioteca.Data;
using Backendbiblioteca.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Adiciona suporte aos Controllers da API
builder.Services.AddControllers();

// Configuração do Swagger / OpenAPI (opcional, mas útil para testar as rotas)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Registro da conexão com o PostgreSQL
builder.Services.AddScoped<ConexaoBanco>();

// Registro dos Repositories
builder.Services.AddScoped<LivrosRepository>();
builder.Services.AddScoped<AlunosRepository>();

// Registro dos Services
builder.Services.AddScoped<LivrosService>();
builder.Services.AddScoped<AlunoService>();

var app = builder.Build();

// Configura o pipeline de requisições HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();