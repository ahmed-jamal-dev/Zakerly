# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution and project files
COPY Zakerly.sln .
COPY src/Zakerly.API/Zakerly.API.csproj src/Zakerly.API/
COPY src/Zakerly.Application/Zakerly.Application.csproj src/Zakerly.Application/
COPY src/Zakerly.Domain/Zakerly.Domain.csproj src/Zakerly.Domain/
COPY src/Zakerly.Infrastructure/Zakerly.Infrastructure.csproj src/Zakerly.Infrastructure/
COPY src/Zakerly.Cli/Zakerly.Cli.csproj src/Zakerly.Cli/

# Restore dependencies
RUN dotnet restore Zakerly.sln

# Copy source code
COPY src/ src/

# Build and publish
RUN dotnet publish src/Zakerly.API/Zakerly.API.csproj -c Release -o /app/publish --no-restore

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