// Importa a biblioteca do Entity Framework Core para gerenciar o banco
using Microsoft.EntityFrameworkCore;
// Importa o modelo RegistroDiario criado no passo anterior
using DiarioPessoal.Models;

// Define o namespace da camada de dados
namespace DiarioPessoal.Data;

// Classe que representa a sessão com o banco de dados SQLite
public class DiarioDbContext : DbContext
{
    // Construtor que recebe as configurações de conexão (como o nome do arquivo .db)
    public DiarioDbContext(DbContextOptions<DiarioDbContext> options) : base(options)
    {
    }
 // Representa a tabela "Usuarios" dentro do banco SQLite
    public DbSet<Usuario> Usuarios { get; set; }

    // Representa a tabela "Registros" dentro do banco de dados SQLite
    public DbSet<RegistroDiario> Registros { get; set; }
}
