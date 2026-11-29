using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Zakerly.Infrastructure.Persistence;

public class ZakerlyDbContextFactory : IDesignTimeDbContextFactory<ZakerlyDbContext>
{
    public ZakerlyDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddJsonFile("appsettings.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<ZakerlyDbContext>();
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Host=localhost;Port=5433;Database=Zakerly;Username=postgres;Password=postgres";

        optionsBuilder.UseNpgsql(connectionString);

        return new ZakerlyDbContext(optionsBuilder.Options);
    }
}