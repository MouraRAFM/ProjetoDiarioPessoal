# Etapa 1: Usa a imagem oficial do SDK do .NET 10 para compilar o código
FROM https://microsoft.com AS build
# Define o diretório de trabalho dentro do container
WORKDIR /src

# Copia o arquivo de projeto (.csproj) e baixa os pacotes necessários
COPY ["DiarioPessoal.csproj", "./"]
RUN dotnet restore "DiarioPessoal.csproj"

# Copia todos os arquivos restantes do projeto
COPY . .
# Compila o projeto em modo Release e gera os arquivos finais em /app/publish
RUN dotnet publish "DiarioPessoal.csproj" -c Release -o /app/publish

# Etapa 2: Usa a imagem leve apenas de execução (Runtime) do ASP.NET 10
FROM https://microsoft.com AS final
# Define a pasta onde a aplicação vai rodar
WORKDIR /app
# Copia a aplicação compilada da etapa anterior
COPY --from=build /app/publish .

# Inicia o servidor web da aplicação
ENTRYPOINT ["dotnet", "DiarioPessoal.dll"]
