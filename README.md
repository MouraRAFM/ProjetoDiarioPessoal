Diário Pessoal Full-Stack (C# + SQLite)

Aplicação web Full-Stack de um Diário Pessoal Privado com autenticação multiusuário, persistência em banco de dados relacional SQLite, upload de imagens com pré-visualização instantânea e corretor ortográfico integrado.

Funcionalidades Principais

• Autenticação e Segurança: Cadastro de usuários com foto de perfil, login com sessão protegida por Cookies, criptografia de senhas via IPasswordHasher e redefinição de senha por palavra de segurança.
• Privacidade por Perfil: Isolamento total dos dados no banco SQLite (UsuarioId), garantindo que cada usuário visualize e gerencie apenas suas próprias memórias.
• Gestão de Memórias e Fotos: Criação de registros com título, texto descritivo e upload de fotos (multipart/form-data) com pré-visualização antes do envio e exclusão segura.
• Navegação Interativa: Exibição dos registros em balões flutuantes com setas de navegação (◀ / ▶) e filtro por data específica no calendário.
• Corretor de Vocabulário (pt-BR): Revisão ortográfica e gramatical integrada via backend C# consumindo a API do LanguageTool, com sugestões aplicáveis em um clique.

Tecnologias Utilizadas

• Backend: C# / .NET 10 (ASP.NET Core Minimal APIs), Entity Framework Core, SQLite e Cookie Authentication.
• Frontend: HTML5 semântico, CSS3 (animações, layout responsivo e pré-visualização) e JavaScript (ES6+ com Fetch API e FormData).

Estrutura do Projeto

Mostrar código
Baixar SVG do diagrama

Pré-requisitos

• .NET SDK (versão 10.0 ou superior) instalado na máquina.
• Visual Studio Code (opcional, recomendado para edição e terminal integrado).

Como Executar Localmente

1. Clone este repositório:bash
git clone https://github.com/MouraRAFM/ProjetoDiarioPessoal.git
Use o código com cuidado.
2. Acesse a pasta do projeto:bash
cd ProjetoDiarioPessoal
Use o código com cuidado.
3. Inicie o servidor ASP.NET Core (o arquivo diario.db será criado automaticamente na primeira execução):bash
dotnet run
Use o código com cuidado.
4. Acesse no navegador o endereço exibido no terminal (ex.: http://localhost:5000).
5. Clique em Criar Conta, cadastre seu perfil e comece a registrar suas memórias!