// Importa bibliotecas de autenticação por Cookies e Claims (identidade do usuário)
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
// Importa o contexto do banco e os modelos do projeto
using DiarioPessoal.Data;
using DiarioPessoal.Models;

// Cria o construtor da aplicação web ASP.NET Core
var builder = WebApplication.CreateBuilder(args);

// Lê a string de conexão da variável de ambiente "DATABASE_URL" (configurada no Render)
var connectionStringNuvem = Environment.GetEnvironmentVariable("DATABASE_URL");

// Configura o banco: usa PostgreSQL se estiver online no Render, ou SQLite se estiver no seu PC
builder.Services.AddDbContext<DiarioDbContext>(options =>
{
    if (!string.IsNullOrWhiteSpace(connectionStringNuvem))
    {
        // Conecta no banco PostgreSQL gratuito na nuvem (Neon)
        options.UseNpgsql(connectionStringNuvem);
    }
    else
    {
        // Mantém o arquivo local SQLite quando você rodar no VS Code
        options.UseSqlite("Data Source=diario.db");
    }
});

// Registra o cliente HTTP para o C# poder consultar a API pública de ortografia
builder.Services.AddHttpClient();

// Registra o serviço nativo do .NET para criptografar e verificar senhas com segurança
builder.Services.AddSingleton<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

// Configura a autenticação baseada em Cookie seguro no navegador
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        // Define o nome do cookie de sessão
        options.Cookie.Name = "DiarioPessoalAuth";
        // Retorna 401 Unauthorized em vez de redirecionar HTML quando o fetch não está logado
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
    });

// Habilita o serviço de autorização de rotas
builder.Services.AddAuthorization();

// Constrói a aplicação web
var app = builder.Build();

// Garante que as tabelas sejam criadas automaticamente no banco (SQLite ou PostgreSQL) ao iniciar
using (var escopo = app.Services.CreateScope())
{
    // Obtém o contexto do banco configurado acima
    var db = escopo.ServiceProvider.GetRequiredService<DiarioDbContext>();
    // Cria o banco e as tabelas caso ainda não existam
    db.Database.EnsureCreated();
}

// Permite abrir o "index.html" automaticamente ao acessar a raiz do site
app.UseDefaultFiles();
// Habilita o servidor a entregar HTML, CSS e JS de dentro de "wwwroot"
app.UseStaticFiles();

// Ativa a verificação de identidade (quem é o usuário) e permissão (o que ele pode acessar)
app.UseAuthentication();
app.UseAuthorization();

// =========================================================================
// FUNÇÃO AUXILIAR PARA CONVERTER IMAGEM EM BASE64 (NÃO SOME NO SERVIDOR GRÁTIS)
// =========================================================================
async Task<string?> SalvarImagemAsync(IFormFile? arquivo)
{
    // Se nenhum arquivo foi enviado ou estiver vazio, retorna nulo
    if (arquivo == null || arquivo.Length == 0) return null;

    // Cria um fluxo em memória para ler os bytes da imagem enviada
    using var memoryStream = new MemoryStream();
    await arquivo.CopyToAsync(memoryStream);
    var bytesImagem = memoryStream.ToArray();

    // Converte os bytes da imagem para texto Base64
    var base64 = Convert.ToBase64String(bytesImagem);
    // Identifica o tipo do arquivo (ex: image/jpeg, image/png)
    var tipoConteudo = string.IsNullOrWhiteSpace(arquivo.ContentType) ? "image/jpeg" : arquivo.ContentType;

    // Retorna no formato Data URL, que funciona direto no src="..." da tag <img> do HTML
    return $"data:{tipoConteudo};base64,{base64}";
}

// =========================================================================
// ROTAS DE AUTENTICAÇÃO, FOTO DE PERFIL E RECUPERAÇÃO DE SENHA
// =========================================================================

// ROTA A: Cadastrar novo usuário (recebe FormData com foto de perfil opcional)
app.MapPost("/api/auth/registrar", async (HttpRequest request, DiarioDbContext db, IPasswordHasher<Usuario> hasher) =>
{
    // Lê os campos e arquivo enviados pelo formulário de cadastro
    var form = await request.ReadFormAsync();
    var nome = form["nome"].ToString().Trim();
    var email = form["email"].ToString().Trim().ToLower();
    var senha = form["senha"].ToString();
    var palavraSeguranca = form["palavraSeguranca"].ToString().Trim().ToLower();

    // Valida se todos os campos obrigatórios foram preenchidos
    if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(email) ||
        string.IsNullOrWhiteSpace(senha) || string.IsNullOrWhiteSpace(palavraSeguranca))
    {
        return Results.BadRequest(new { mensagem = "Preencha nome, e-mail, senha e palavra de segurança." });
    }

    // Verifica se o e-mail já existe no banco de dados
    if (await db.Usuarios.AnyAsync(u => u.Email == email))
    {
        return Results.BadRequest(new { mensagem = "Este e-mail já está cadastrado." });
    }

    // Converte a foto de perfil para Base64 caso o usuário tenha escolhido uma imagem
    var caminhoFotoPerfil = await SalvarImagemAsync(form.Files["fotoPerfil"]);

    // Cria o objeto Usuario e gera o Hash seguro da senha
    var novoUsuario = new Usuario
    {
        Nome = nome,
        Email = email,
        PalavraSeguranca = palavraSeguranca,
        FotoPerfil = caminhoFotoPerfil
    };
    novoUsuario.SenhaHash = hasher.HashPassword(novoUsuario, senha);

    // Grava o novo usuário no banco
    db.Usuarios.Add(novoUsuario);
    await db.SaveChangesAsync();

    return Results.Ok(new { mensagem = "Conta criada com sucesso! Faça login abaixo." });
});

// ROTA B: Recuperar / Redefinir senha usando E-mail + Palavra de Segurança
app.MapPost("/api/auth/recuperar-senha", async (DadosRecuperacao dados, DiarioDbContext db, IPasswordHasher<Usuario> hasher) =>
{
    var emailLimpo = dados.Email?.Trim().ToLower() ?? "";
    var palavraLimpa = dados.PalavraSeguranca?.Trim().ToLower() ?? "";

    // Valida se os dados foram informados
    if (string.IsNullOrWhiteSpace(emailLimpo) || string.IsNullOrWhiteSpace(palavraLimpa) || string.IsNullOrWhiteSpace(dados.NovaSenha))
    {
        return Results.BadRequest(new { mensagem = "Preencha o e-mail, a palavra de segurança e a nova senha." });
    }

    // Busca o usuário pelo e-mail no banco
    var usuario = await db.Usuarios.FirstOrDefaultAsync(u => u.Email == emailLimpo);

    // Verifica se o usuário existe e se a palavra de segurança confere
    if (usuario == null || usuario.PalavraSeguranca != palavraLimpa)
    {
        return Results.BadRequest(new { mensagem = "E-mail ou palavra de segurança incorretos." });
    }

    // Gera o novo Hash da nova senha e salva no banco
    usuario.SenhaHash = hasher.HashPassword(usuario, dados.NovaSenha);
    await db.SaveChangesAsync();

    return Results.Ok(new { mensagem = "Senha redefinida com sucesso! Já pode entrar." });
});

// ROTA C: Fazer login e gravar Cookie de sessão no navegador
app.MapPost("/api/auth/login", async (DadosLogin dados, DiarioDbContext db, IPasswordHasher<Usuario> hasher, HttpContext http) =>
{
    var emailLimpo = dados.Email?.Trim().ToLower() ?? "";
    var usuario = await db.Usuarios.FirstOrDefaultAsync(u => u.Email == emailLimpo);

    // Verifica se o usuário existe e se a senha digitada bate com o Hash salvo
    if (usuario == null || hasher.VerifyHashedPassword(usuario, usuario.SenhaHash, dados.Senha ?? "") == PasswordVerificationResult.Failed)
    {
        return Results.BadRequest(new { mensagem = "E-mail ou senha inválidos." });
    }

    // Cria as Claims (identidade) que ficarão dentro do cookie criptografado
    var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
        new Claim(ClaimTypes.Name, usuario.Nome),
        new Claim(ClaimTypes.Email, usuario.Email)
    };

    var identidade = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    await http.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identidade));

    return Results.Ok(new { id = usuario.Id, nome = usuario.Nome, fotoPerfil = usuario.FotoPerfil });
});

// ROTA D: Fazer logout (apaga o cookie de sessão)
app.MapPost("/api/auth/logout", async (HttpContext http) =>
{
    await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Ok(new { mensagem = "Sessão encerrada." });
});

// ROTA E: Retorna dados do usuário logado (nome, e-mail e foto de perfil)
app.MapGet("/api/auth/eu", async (ClaimsPrincipal user, DiarioDbContext db) =>
{
    if (user.Identity?.IsAuthenticated != true) return Results.Unauthorized();

    var usuarioId = int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
    var usuario = await db.Usuarios.FindAsync(usuarioId);
    if (usuario == null) return Results.Unauthorized();

    return Results.Ok(new
    {
        nome = usuario.Nome,
        email = usuario.Email,
        fotoPerfil = usuario.FotoPerfil
    });
});

// ROTA F: Atualizar foto de perfil a qualquer momento dentro da área logada
app.MapPost("/api/auth/foto-perfil", async (HttpRequest request, ClaimsPrincipal user, DiarioDbContext db) =>
{
    var usuarioId = int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
    var usuario = await db.Usuarios.FindAsync(usuarioId);
    if (usuario == null) return Results.NotFound();

    var form = await request.ReadFormAsync();
    var novaFoto = await SalvarImagemAsync(form.Files["fotoPerfil"]);

    if (novaFoto == null)
    {
        return Results.BadRequest(new { mensagem = "Selecione uma imagem válida." });
    }

// Atualiza a nova foto em Base64 direto no banco de dados
usuario.FotoPerfil = novaFoto;
await db.SaveChangesAsync();
return Results.Ok(new { fotoPerfil = usuario.FotoPerfil });
}).RequireAuthorization();
// =========================================================================
// ROTAS PROTEGIDAS DO DIÁRIO (COM FILTRO OPCIONAL POR DATA)
// =========================================================================
// ROTA 1 (GET): Lista os registros do usuário logado (aceita ?data=YYYY-MM-DD para filtrar)
app.MapGet("/api/diario", async (string? data, ClaimsPrincipal user, DiarioDbContext db) =>
{
var usuarioId = int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
// Inicia a consulta filtrando apenas os registros do dono logado
var consulta = db.Registros.Where(r => r.UsuarioId == usuarioId);
// Se o frontend enviou uma data específica no calendário, filtra por esse dia
if (!string.IsNullOrWhiteSpace(data) && DateOnly.TryParse(data, out var dataFiltro))
{
consulta = consulta.Where(r => DateOnly.FromDateTime(r.DataCriacao) == dataFiltro);
}
// Ordena do registro mais recente para o mais antigo
var lista = await consulta
.OrderByDescending(r => r.DataCriacao)
.ToListAsync();
return Results.Ok(lista);
}).RequireAuthorization();
// ROTA 2 (POST): Salva novo registro com foto no perfil do usuário logado
app.MapPost("/api/diario", async (HttpRequest request, ClaimsPrincipal user, DiarioDbContext db) =>
{
var usuarioId = int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
var form = await request.ReadFormAsync();
var titulo = form["titulo"].ToString().Trim();
var texto = form["texto"].ToString().Trim();
if (string.IsNullOrWhiteSpace(titulo) || string.IsNullOrWhiteSpace(texto))
{
return Results.BadRequest(new { mensagem = "Título e descrição do dia são obrigatórios." });
}
// Converte a foto do dia em Base64 se enviada
var caminhoFoto = await SalvarImagemAsync(form.Files["foto"]);
// Cria o registro vinculado ao usuário logado (usando UtcNow exigido pelo PostgreSQL)
var novoRegistro = new RegistroDiario
{
Titulo = titulo,
Texto = texto,
CaminhoFoto = caminhoFoto,
DataCriacao = DateTime.UtcNow,
UsuarioId = usuarioId
};
db.Registros.Add(novoRegistro);
await db.SaveChangesAsync();
return Results.Created($"/api/diario/{novoRegistro.Id}", novoRegistro);
}).RequireAuthorization();
// ROTA 3 (DELETE): Exclui registro somente se pertencer ao usuário logado
app.MapDelete("/api/diario/{id:int}", async (int id, ClaimsPrincipal user, DiarioDbContext db) =>
{
var usuarioId = int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
var registro = await db.Registros.FirstOrDefaultAsync(r => r.Id == id && r.UsuarioId == usuarioId);
if (registro == null) return Results.NotFound();
// Remove o registro (e a imagem que está salva nele) do banco
db.Registros.Remove(registro);
await db.SaveChangesAsync();
return Results.NoContent();
}).RequireAuthorization();
// =========================================================================
// ROTA DO CORRETOR ORTOGRÁFICO (PROXY C# -> LANGUAGETOOL PT-BR)
// =========================================================================
// =========================================================================
// ROTA DO CORRETOR ORTOGRÁFICO (PROXY C# -> LANGUAGETOOL PT-BR)
// =========================================================================
app.MapPost("/api/corrigir", async (DadosCorrecao dados, IHttpClientFactory httpClientFactory) =>
{
    if (string.IsNullOrWhiteSpace(dados.Texto))
    {
        // Retorna um array vazio usando colchetes (sintaxe moderna do C# 12/13/14)
        return Results.Ok(new { matches = new object[0] });
    }

    // Cria o cliente HTTP e define o cabeçalho User-Agent
    var cliente = httpClientFactory.CreateClient();
    cliente.DefaultRequestHeaders.Add("User-Agent", "DiarioPessoalCSharp/1.0");

    // Prepara os campos do formulário exigidos pela API LanguageTool (idioma pt-BR e texto)
    var conteudoForm = new FormUrlEncodedContent(new[]
    {
        new KeyValuePair<string, string>("language", "pt-BR"),
        new KeyValuePair<string, string>("text", dados.Texto)
    });

    // Monta o endereço oficial "api.languagetool.org/v2/check" usando UriBuilder
    var construtorUrl = new UriBuilder("https", "api.languagetool.org");
    construtorUrl.Path = "/v2/check";

    // Envia a requisição POST para a API externa e devolve o JSON puro para o frontend
    var resposta = await cliente.PostAsync(construtorUrl.Uri, conteudoForm);
    var jsonResposta = await resposta.Content.ReadAsStringAsync();

    return Results.Content(jsonResposta, "application/json", System.Text.Encoding.UTF8, (int)resposta.StatusCode);
}).RequireAuthorization();

// Configura a porta dinâmica exigida pelo Render (se não houver, usa a porta padrão localmente)
var porta = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(porta))
{
    // Escuta em todas as interfaces de rede na porta fornecida pela hospedagem
    app.Urls.Add($"http://0.0.0:{porta}");
}

// Inicia o servidor web ASP.NET Core
app.Run();
// Records auxiliares para leitura de JSON nas rotas de Login e Recuperação
record DadosLogin(string? Email, string? Senha);
record DadosRecuperacao(string? Email, string? PalavraSeguranca, string? NovaSenha);
record DadosCorrecao(string? Texto);