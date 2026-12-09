# syntax=docker/dockerfile:1

# Etapa de compilación: restaura y publica solo la API y sus proyectos referenciados.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY NuGet.Config Directory.Build.props Directory.Packages.props ./
COPY src/ src/
RUN dotnet publish src/CurlAndMilanesa.Api/CurlAndMilanesa.Api.csproj \
    -c Release -o /app/publish /p:UseAppHost=false

# Etapa final: solo runtime, usuario no root y sin herramientas de compilación.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
# curl se usa solo para el HEALTHCHECK del contenedor.
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:5080 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_RUNNING_IN_CONTAINER=true
# La imagen base trae el usuario "app" (UID 1654); la API nunca corre como root.
# Directorio de claves de Data Protection con dueño "app", para que un volumen nuevo herede el permiso de escritura.
RUN mkdir -p /home/app/.aspnet/DataProtection-Keys && chown -R app:app /home/app/.aspnet
USER app
EXPOSE 5080
HEALTHCHECK --interval=30s --timeout=5s --start-period=20s --retries=3 \
    CMD curl -fsS http://127.0.0.1:5080/health || exit 1
ENTRYPOINT ["dotnet", "CurlAndMilanesa.Api.dll"]
