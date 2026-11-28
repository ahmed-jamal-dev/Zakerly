using FluentValidation;
using Zakerly.Application.Features.Authorization.PlatformRoles.GetUserPlatformRoles;

namespace Zakerly.Application.Features.Authorization.PlatformRoles.GetUserPlatformRoles;

public class GetUserPlatformRolesQueryValidator : AbstractValidator<GetUserPlatformRolesQuery>
{
    public GetUserPlatformRolesQueryValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required.");
    }
}