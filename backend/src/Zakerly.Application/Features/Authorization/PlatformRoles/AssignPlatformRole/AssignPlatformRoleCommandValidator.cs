using FluentValidation;
using Zakerly.Application.Features.Authorization.PlatformRoles.AssignPlatformRole;

namespace Zakerly.Application.Features.Authorization.PlatformRoles.AssignPlatformRole;

public class AssignPlatformRoleCommandValidator : AbstractValidator<AssignPlatformRoleCommand>
{
    public AssignPlatformRoleCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required.");

        RuleFor(x => x.PlatformRoleId)
            .GreaterThan(0).WithMessage("Valid Platform Role ID is required.");
    }
}