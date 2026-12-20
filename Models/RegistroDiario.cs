// Define o namespace das classes de modelo do projeto
namespace DiarioPessoal.Models;

// Representa uma página/registro do diário pessoal no banco de dados SQLite
public class RegistroDiario
{
    // Chave primária (ID único do registro no diário)
    public int Id { get; set; }

    // Guarda o título do dia
    public string Titulo { get; set; } = string.Empty;

    // Guarda o texto descritivo contando como foi o dia
    public string Texto { get; set; } = string.Empty;

    // Guarda o caminho relativo da foto salva na pasta wwwroot/uploads (opcional)
    public string? CaminhoFoto { get; set; }

    // Guarda a data e hora exata em que o registro foi criado
    public DateTime DataCriacao { get; set; } = DateTime.Now;

    // Chave estrangeira: guarda o ID do usuário dono deste registro
    public int UsuarioId { get; set; }
}
