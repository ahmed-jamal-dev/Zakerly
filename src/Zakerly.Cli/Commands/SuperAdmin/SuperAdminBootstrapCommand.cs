using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Spectre.Console;
using Zakerly.Domain.Entities;
using Zakerly.Domain.Entities.Authorization;
using Zakerly.Domain.Enums;
using Zakerly.Domain.Interfaces.Repositories;
using Zakerly.Domain.Interfaces.Security;
using Zakerly.Application.Common.Interfaces;

namespace Zakerly.Cli.Commands.SuperAdmin;

public record SuperAdminBootstrapResult(bool Success, string Message, Guid? UserId = null);

public sealed class SuperAdminBootstrapOptions
{
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
    public bool NonInteractive { get; set; }
}

public class SuperAdminBootstrapCommand
{
    private readonly IServiceProvider _services;
    private readonly ILogger<SuperAdminBootstrapCommand> _logger;

    public SuperAdminBootstrapCommand(IServiceProvider services, ILogger<SuperAdminBootstrapCommand> logger)
    {
        _services = services;
        _logger = logger;
    }

    public async Task<SuperAdminBootstrapResult> ExecuteAsync(
        SuperAdminBootstrapOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        options ??= new SuperAdminBootstrapOptions();

        using var scope = _services.CreateScope();
        var scopedServices = scope.ServiceProvider;

        var userRepository = scopedServices.GetRequiredService<IUserRepository>();
        var userPlatformRoleRepository = scopedServices.GetRequiredService<IUserPlatformRoleRepository>();
        var platformRoleRepository = scopedServices.GetRequiredService<IPlatformRoleRepository>();
        var passwordHasher = scopedServices.GetRequiredService<IPasswordHasher>();
        var auditLogService = scopedServices.GetRequiredService<IAuditLogService>();

        // Check if SuperAdmin already exists
        var existingSuperAdmins = await userPlatformRoleRepository.GetUserIdsByRoleIdAsync(1, cancellationToken);
        if (existingSuperAdmins.Count > 0)
        {
            _logger.LogWarning("SuperAdmin bootstrap attempted but SuperAdmin already exists");
            return new SuperAdminBootstrapResult(false, "SuperAdmin already exists. Cannot bootstrap.");
        }

        string fullName;
        string email;
        string password;

        if (options.NonInteractive)
        {
            // Non-interactive mode: require all arguments
            fullName = options.FullName ?? throw new ArgumentException("Full name is required in non-interactive mode.");
            email = options.Email ?? throw new ArgumentException("Email is required in non-interactive mode.");
            password = options.Password ?? throw new ArgumentException("Password is required in non-interactive mode.");
        }
        else
        {
            // Interactive mode
            AnsiConsole.MarkupLine("[bold blue]Zakerly SuperAdmin Bootstrap Wizard[/]");
            AnsiConsole.MarkupLine("[blue]==================================[/]");
            AnsiConsole.MarkupLine("");

            fullName = options.FullName ?? AnsiConsole.Ask<string>("[green]Full Name:[/]");
            email = options.Email ?? AnsiConsole.Ask<string>("[green]Email:[/]");

            password = options.Password ?? AnsiConsole.Prompt(
                new TextPrompt<string>("[green]Password:[/]")
                    .PromptStyle("green")
                    .Secret());

            // Confirm password (only in interactive mode)
            if (options.Password == null)
            {
                var confirmPassword = AnsiConsole.Prompt(
                    new TextPrompt<string>("[green]Confirm Password:[/]")
                        .PromptStyle("green")
                        .Secret());

                if (password != confirmPassword)
                {
                    return new SuperAdminBootstrapResult(false, "Passwords do not match.");
                }
            }
        }

        // Validate inputs
        if (string.IsNullOrWhiteSpace(fullName))
        {
            return new SuperAdminBootstrapResult(false, "Full name is required.");
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            return new SuperAdminBootstrapResult(false, "Email is required.");
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            return new SuperAdminBootstrapResult(false, "Password is required.");
        }

        // Check if email already exists
        var emailExists = await userRepository.ExistsByEmailAsync(email, cancellationToken);
        if (emailExists)
        {
            return new SuperAdminBootstrapResult(false, "A user with this email already exists.");
        }

        // Check if SuperAdmin role exists
        var superAdminRole = await platformRoleRepository.GetByIdAsync(1, cancellationToken);
        if (superAdminRole == null)
        {
            return new SuperAdminBootstrapResult(false, "SuperAdmin role not found in database.");
        }

        // Hash password
        var passwordHash = passwordHasher.Hash(password);

        // Create user
        var user = new User(fullName, email, passwordHash, UserRole.Student);
        await userRepository.AddAsync(user, cancellationToken);

        // Assign SuperAdmin role (user assigns to themselves during bootstrap)
        var userPlatformRole = new UserPlatformRole(user.Id, 1, user.Id);
        await userPlatformRoleRepository.AddAsync(userPlatformRole, cancellationToken);

        // Increment permission version
        user.IncrementPermissionVersion();
        await userRepository.UpdateAsync(user, cancellationToken);

        // Log audit event
        await auditLogService.LogAsync(
            actorUserId: user.Id,
            action: "BootstrapSuperAdmin",
            resourceType: "UserPlatformRole",
            resourceId: userPlatformRole.Id,
            targetUserId: user.Id,
            metadata: new { platformRoleId = 1, platformRoleName = "SuperAdmin" },
            result: "Success",
            cancellationToken: cancellationToken);

        if (!options.NonInteractive)
        {
            AnsiConsole.MarkupLine("");
            AnsiConsole.MarkupLine("[bold green]✓ SuperAdmin created successfully![/]");
            AnsiConsole.MarkupLine($"[green]User ID: {user.Id}[/]");
            AnsiConsole.MarkupLine($"[green]Email: {email}[/]");
            AnsiConsole.MarkupLine($"[green]Full Name: {fullName}[/]");
            AnsiConsole.MarkupLine("");
        }

        return new SuperAdminBootstrapResult(true, "SuperAdmin bootstrapped successfully.", user.Id);
    }
}