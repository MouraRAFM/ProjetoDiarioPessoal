// Define o namespace das classes de modelo do projeto
namespace DiarioPessoal.Models;

// Representa um usuário cadastrado no sistema de diário pessoal
public class Usuario
{
    // Chave primária gerada automaticamente pelo SQLite
    public int Id { get; set; }

    // Nome de exibição do usuário
    public string Nome { get; set; } = string.Empty;

    // E-mail único usado para login
    public string Email { get; set; } = string.Empty;

    // Senha criptografada (Hash)
    public string SenhaHash { get; set; } = string.Empty;

    // Palavra-chave de segurança para recuperação de senha (ex.: nome do primeiro pet)
    public string PalavraSeguranca { get; set; } = string.Empty;

    // Caminho relativo da foto de perfil salva em wwwroot/uploads (opcional)
    public string? FotoPerfil { get; set; }
}
