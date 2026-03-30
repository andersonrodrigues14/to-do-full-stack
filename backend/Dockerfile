# Imagem base para runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

# Imagem para build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copia apenas o csproj e restaura dependências
COPY TodoApp.Api/TodoApp.Api.csproj TodoApp.Api/
RUN dotnet restore TodoApp.Api/TodoApp.Api.csproj

# Copia o resto do código
COPY . .
RUN dotnet publish TodoApp.Api/TodoApp.Api.csproj -c Release -o /app

# Imagem final
FROM base AS final
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "TodoApp.Api.dll"]