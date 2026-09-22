# Detailly API — build context is Detailly.Backend/ (see docker-compose.yml)

# ---- Build ----
FROM mcr.microsoft.com/dotnet/sdk:8.0.425-bookworm-slim AS build
WORKDIR /src

# Project files first, so `dotnet restore` stays cached until a dependency changes
COPY Detailly.API/Detailly.API.csproj Detailly.API/
COPY Detailly.Application/Detailly.Application.csproj Detailly.Application/
COPY Detailly.Infrastructure/Detailly.Infrastructure.csproj Detailly.Infrastructure/
COPY Detailly.Domain/Detailly.Domain.csproj Detailly.Domain/
COPY Detailly.Shared/Detailly.Shared.csproj Detailly.Shared/
RUN dotnet restore Detailly.API/Detailly.API.csproj

COPY . .
RUN dotnet publish Detailly.API/Detailly.API.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

# ---- Runtime ----
FROM mcr.microsoft.com/dotnet/aspnet:8.0.31-bookworm-slim AS runtime

WORKDIR /app
COPY --from=build /app/publish .

# Runtime-written folders the non-root app user needs to own:
# Logs/ (Serilog file sink) and Sentry/ (Sentry SDK installation-id cache)
RUN mkdir -p /app/Logs /app/Sentry && chown "$APP_UID" /app/Logs /app/Sentry
USER $APP_UID

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Detailly.API.dll"]
