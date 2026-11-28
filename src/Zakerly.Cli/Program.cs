using System.Text;
using DotNetEnv;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Zakerly.Application;
using Zakerly.Infrastructure;
using Zakerly.Cli.Commands.SuperAdmin;

// Load .env from project root by traversing up from content root
var contentRoot = Directory.GetCurrentDirectory();
var projectRoot = contentRoot;
while (!File.Exists(Path.Combine(projectRoot, ".env")) && Directory.GetParent(projectRoot) != null)
{
    projectRoot = Directory.GetParent(projectRoot)!.FullName;
}
if (File.Exists(Path.Combine(projectRoot, ".env")))
{
    Env.Load(Path.Combine(projectRoot, ".env"));
}

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddLogging(logging =>
{
    logging.AddConsole();
    logging.SetMinimumLevel(LogLevel.Information);
});

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Register CLI commands
builder.Services.AddTransient<SuperAdminBootstrapCommand>();

var host = builder.Build();

using var scope = host.Services.CreateScope();
var services = scope.ServiceProvider;

try
{
    // Parse command line arguments
    var argsList = args.ToList();

    if (argsList.Count == 0)
    {
        ShowHelp();
        return;
    }

    var command = argsList[0].ToLowerInvariant();

    switch (command)
    {
        case "bootstrap-superadmin":
        case "bootstrap":
            await RunBootstrapSuperAdminAsync(services, argsList.Skip(1).ToArray());
            break;

        case "help":
        case "--help":
        case "-h":
            ShowHelp();
            break;

        default:
            Console.Error.WriteLine($"Unknown command: {command}");
            ShowHelp();
            Environment.ExitCode = 1;
            break;
    }
}
catch (Exception ex)
{
    var logger = services.GetRequiredService<ILogger<Program>>();
    logger.LogError(ex, "An error occurred");
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}

static void ShowHelp()
{
    Console.WriteLine("Zakerly CLI - SuperAdmin Bootstrap Wizard");
    Console.WriteLine("=========================================");
    Console.WriteLine();
    Console.WriteLine("Usage: dotnet run --project src/Zakerly.Cli <command> [options]");
    Console.WriteLine();
    Console.WriteLine("Commands:");
    Console.WriteLine("  bootstrap-superadmin    Create the first SuperAdmin account");
    Console.WriteLine("  help                    Show this help message");
    Console.WriteLine();
    Console.WriteLine("Bootstrap Options:");
    Console.WriteLine("  --non-interactive       Run in non-interactive mode (requires --full-name, --email, --password)");
    Console.WriteLine("  --full-name <name>      Full name for the SuperAdmin account");
    Console.WriteLine("  --email <email>         Email for the SuperAdmin account");
    Console.WriteLine("  --password <password>   Password for the SuperAdmin account");
    Console.WriteLine();
    Console.WriteLine("Examples:");
    Console.WriteLine("  dotnet run --project src/Zakerly.Cli bootstrap-superadmin");
    Console.WriteLine("  dotnet run --project src/Zakerly.Cli bootstrap-superadmin --non-interactive --full-name \"Admin\" --email \"admin@example.com\" --password \"SecurePass123!\"");
}

static async Task RunBootstrapSuperAdminAsync(IServiceProvider services, string[] args)
{
    var options = new SuperAdminBootstrapOptions();

    // Parse arguments
    for (int i = 0; i < args.Length; i++)
    {
        switch (args[i].ToLowerInvariant())
        {
            case "--non-interactive":
                options.NonInteractive = true;
                break;
            case "--full-name":
                if (i + 1 < args.Length)
                {
                    options.FullName = args[++i];
                }
                break;
            case "--email":
                if (i + 1 < args.Length)
                {
                    options.Email = args[++i];
                }
                break;
            case "--password":
                if (i + 1 < args.Length)
                {
                    options.Password = args[++i];
                }
                break;
            default:
                Console.Error.WriteLine($"Unknown option: {args[i]}");
                Environment.ExitCode = 1;
                return;
        }
    }

    // Validate non-interactive mode requirements
    if (options.NonInteractive)
    {
        if (string.IsNullOrWhiteSpace(options.FullName))
        {
            Console.Error.WriteLine("Error: --full-name is required in non-interactive mode");
            Environment.ExitCode = 1;
            return;
        }
        if (string.IsNullOrWhiteSpace(options.Email))
        {
            Console.Error.WriteLine("Error: --email is required in non-interactive mode");
            Environment.ExitCode = 1;
            return;
        }
        if (string.IsNullOrWhiteSpace(options.Password))
        {
            Console.Error.WriteLine("Error: --password is required in non-interactive mode");
            Environment.ExitCode = 1;
            return;
        }
    }

    var command = services.GetRequiredService<SuperAdminBootstrapCommand>();
    var result = await command.ExecuteAsync(options);

    if (!result.Success)
    {
        Console.Error.WriteLine($"Bootstrap failed: {result.Message}");
        Environment.ExitCode = 1;
    }
}