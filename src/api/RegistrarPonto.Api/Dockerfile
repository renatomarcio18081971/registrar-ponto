# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["src/api/RegistrarPonto.Api.Domain/RegistrarPonto.Api.Domain.csproj", "api/RegistrarPonto.Api.Domain/"]
COPY ["src/api/RegistrarPonto.Api.Application/RegistrarPonto.Api.Application.csproj", "api/RegistrarPonto.Api.Application/"]
COPY ["src/api/RegistrarPonto.Api.Infrastructure/RegistrarPonto.Api.Infrastructure.csproj", "api/RegistrarPonto.Api.Infrastructure/"]
COPY ["src/api/RegistrarPonto.Api/RegistrarPonto.Api.csproj", "api/RegistrarPonto.Api/"]

RUN dotnet restore "api/RegistrarPonto.Api/RegistrarPonto.Api.csproj"

COPY src/api/ ./api/

# Remove controllers/handlers legados de "Usuario" se ainda existirem no contexto de build.
RUN rm -f api/RegistrarPonto.Api/Controllers/UsuarioController.cs \
          api/RegistrarPonto.Api/Authorization/UsuarioAutenticadoHandler.cs \
          api/RegistrarPonto.Api/Authorization/UsuarioAutenticadoRequirement.cs

WORKDIR /src/api/RegistrarPonto.Api
RUN dotnet publish "RegistrarPonto.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage — HTTP interno na porta 8080; HTTPS é terminado pelo Nginx (docker-compose).
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

ENV ASPNETCORE_HTTP_PORTS=8080
ENV ASPNETCORE_ENVIRONMENT=Docker

COPY --from=build /app/publish .

RUN mkdir -p /app/logs \
    && chown -R "$APP_UID" /app

USER $APP_UID

EXPOSE 8080

HEALTHCHECK --interval=30s --timeout=5s --start-period=20s --retries=3 \
  CMD curl -f http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "RegistrarPonto.Api.dll"]
