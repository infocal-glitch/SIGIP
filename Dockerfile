# ============================================================
# Dockerfile de SIGIP.API — build multi-etapa para produccion
# ============================================================

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiamos solo los .csproj primero (aprovecha el cache de Docker si el codigo cambia pero no las dependencias)
COPY src/SIGIP.Domain/SIGIP.Domain.csproj src/SIGIP.Domain/
COPY src/SIGIP.Application/SIGIP.Application.csproj src/SIGIP.Application/
COPY src/SIGIP.Infrastructure/SIGIP.Infrastructure.csproj src/SIGIP.Infrastructure/
COPY src/SIGIP.API/SIGIP.API.csproj src/SIGIP.API/
RUN dotnet restore src/SIGIP.API/SIGIP.API.csproj

# Copiamos el resto del codigo y compilamos
COPY src/SIGIP.Domain/ src/SIGIP.Domain/
COPY src/SIGIP.Application/ src/SIGIP.Application/
COPY src/SIGIP.Infrastructure/ src/SIGIP.Infrastructure/
COPY src/SIGIP.API/ src/SIGIP.API/

RUN dotnet publish src/SIGIP.API/SIGIP.API.csproj -c Release -o /app/publish

# ===== Imagen final, liviana, solo con el runtime =====
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Render asigna el puerto via la variable de entorno PORT; si no existe, usamos 8080
EXPOSE 8080
ENTRYPOINT ["sh", "-c", "ASPNETCORE_URLS=http://+:${PORT:-8080} dotnet SIGIP.API.dll"]
