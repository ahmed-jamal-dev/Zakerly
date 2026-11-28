using FluentValidation;
using Zakerly.Application.Features.Authorization.PlatformRoles.RemovePlatformRole;

namespace Zakerly.Application.Features.Authorization.PlatformRoles.RemovePlatformRole;

public class RemovePlatformRoleCommandValidator : AbstractValidator<RemovePlatformRoleCommand>
{
    public RemovePlatformRoleCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required.");

        RuleFor(x => x.PlatformRoleId)
            .GreaterThan(0).WithMessage("Valid Platform Role ID is required.");
    }
}