FROM + https://microsoft.com +/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["DiarioPessoal.csproj", "./"]
RUN dotnet restore "DiarioPessoal.csproj"

COPY . .
RUN dotnet publish "DiarioPessoal.csproj" -c Release -o /app/publish

FROM + https://microsoft.com +/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "DiarioPessoal.dll"]
