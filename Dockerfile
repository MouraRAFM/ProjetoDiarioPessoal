FROM https://microsoft.com AS build
WORKDIR /src

COPY ["DiarioPessoal.csproj", "./"]
RUN dotnet restore "DiarioPessoal.csproj"

COPY . .
RUN dotnet publish "DiarioPessoal.csproj" -c Release -o /app/publish

FROM https://microsoft.com AS final
WORKDIR /app
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "DiarioPessoal.dll"]
