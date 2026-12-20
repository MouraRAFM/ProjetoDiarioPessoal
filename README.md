# 📔 Diário Pessoal — Aplicação Web Fullstack (.NET 10)

Aplicação web completa para registro pessoal de memórias, pensamentos e momentos com suporte a múltiplos usuários, anexo de fotos, filtro por calendário e corretor ortográfico integrado em português (`pt-BR`).

🔗 **Acesse o projeto online:** [https://onrender.com](https://onrender.com)  
*(Nota: Por estar hospedado em plano gratuito, o servidor hiberna após 15 minutos de inatividade e leva cerca de 30 a 50 segundos para iniciar no primeiro acesso).*

---

## 🚀 Funcionalidades

- **Autenticação e Segurança:** Cadastro de usuários, login com sessão persistente via **Cookies criptografados**, hash seguro de senhas (`PasswordHasher`) e recuperação de senha por palavra de segurança.
- **Perfil Personalizável:** Upload e atualização de foto de perfil a qualquer momento.
- **Gestão de Registros (CRUD):** Criação, visualização e exclusão de anotações privadas isoladas por usuário.
- **Upload de Fotos Persistentes:** Suporte a imagens nos registros e no perfil, convertidas em **Base64** para armazenamento direto no banco de dados sem perda entre reinicializações do servidor.
- **Filtro por Data:** Pesquisa rápida de registros por dia específico através de calendário.
- **Corretor Ortográfico Integrado:** Proxy no back-end em C# conectado à API pública do **LanguageTool** para revisão gramatical e ortográfica em português (`pt-BR`).

---

## 🛠️ Tecnologias Utilizadas

### Back-end & Banco de Dados
- **C# / ASP.NET Core 10** (Minimal APIs)
- **Entity Framework Core 10**
- **PostgreSQL** (hospedado gratuitamente na nuvem via **Neon**)
- **SQLite** (fallback automático para desenvolvimento local offline)

### Front-end
- **HTML5**, **CSS3** (layout responsivo) e **JavaScript Vanilla** (`fetch API`, `FormData`)

### Infraestrutura & Deploy
- **Docker** (Multi-stage build com SDK e Runtime oficial .NET 10)
- **Render** (Hospedagem gratuita com Deploy Contínuo integrado ao GitHub)

---

## 📂 Estrutura do Projeto

```text
ProjetoDiarioPessoal/
├── Data/
│   └── DiarioDbContext.cs       # Contexto do Entity Framework Core (mapeamento das tabelas)
├── Models/
│   ├── Usuario.cs               # Entidade de usuário (dados cadastrais, hash de senha e avatar)
│   └── RegistroDiario.cs        # Entidade de registro do diário (título, texto, foto e data UTC)
├── wwwroot/                     # Arquivos estáticos do Front-end servidos pelo ASP.NET Core
│   ├── index.html               # Estrutura da interface (telas de acesso e painel do diário)
│   ├── style.css                # Estilização visual e responsividade
│   └── app.js                   # Lógica de interface, consumo da API REST e corretor
├── Dockerfile                   # Configuração de build e execução em container Linux
├── DiarioPessoal.csproj         # Dependências e configuração do projeto .NET 10
├── Program.cs                   # Configuração do servidor, autenticação, rotas API e banco híbrido
└── README.md                    # Documentação do repositório
```

---

## 💻 Como Rodar Localmente

### Pré-requisitos
- [.NET 10 SDK](https://microsoft.com) instalado na máquina.

### Passo a passo
1. **Clone o repositório:**
   ```bash
   git clone https://github.com
   cd ProjetoDiarioPessoal
   ```

2. **Execute a aplicação:**
   ```bash
   dotnet run
   ```
   *(Ao rodar localmente sem a variável `DATABASE_URL`, o sistema cria automaticamente o arquivo `diario.db` em SQLite).*

3. **Acesse no navegador:**
   Abra `http://localhost:5000` (ou a porta exibida no terminal).

---

## ☁️ Arquitetura de Deploy na Nuvem

O projeto utiliza uma configuração híbrida no `Program.cs`:
- **Localmente:** Conecta ao banco **SQLite** (`diario.db`).
- **Em Produção (Render):** Lê a variável de ambiente `DATABASE_URL` e conecta automaticamente ao **PostgreSQL (Neon)**.
- **CI/CD:** Todo `git push` enviado para a branch `main` aciona o rebuild automático do contêiner Docker no Render.
