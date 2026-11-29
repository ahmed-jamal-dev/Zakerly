# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution and project files
COPY backend/Zakerly.sln backend/
COPY backend/src/Zakerly.API/Zakerly.API.csproj backend/src/Zakerly.API/
COPY backend/src/Zakerly.Application/Zakerly.Application.csproj backend/src/Zakerly.Application/
COPY backend/src/Zakerly.Domain/Zakerly.Domain.csproj backend/src/Zakerly.Domain/
COPY backend/src/Zakerly.Infrastructure/Zakerly.Infrastructure.csproj backend/src/Zakerly.Infrastructure/
COPY backend/src/Zakerly.Cli/Zakerly.Cli.csproj backend/src/Zakerly.Cli/

# Restore dependencies
RUN dotnet restore backend/Zakerly.sln

# Copy source code
COPY backend/src/ backend/src/

# Build and publish
RUN dotnet publish backend/src/Zakerly.API/Zakerly.API.csproj -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Install curl for health checks
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Copy published app
COPY --from=build /app/publish .

# Create non-root user
RUN useradd -m -u 1000 appuser && chown -R appuser:appuser /app
USER appuser

# Expose port
EXPOSE 8080

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=10s --retries=3 \
  CMD curl -f http://localhost:8080/health || exit 1

# Run
ENTRYPOINT ["dotnet", "Zakerly.API.dll"]