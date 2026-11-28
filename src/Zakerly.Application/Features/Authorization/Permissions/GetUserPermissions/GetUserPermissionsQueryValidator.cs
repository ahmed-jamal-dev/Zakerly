using FluentValidation;
using Zakerly.Application.Features.Authorization.Permissions.GetUserPermissions;

namespace Zakerly.Application.Features.Authorization.Permissions.GetUserPermissions;

public class GetUserPermissionsQueryValidator : AbstractValidator<GetUserPermissionsQuery>
{
    public GetUserPermissionsQueryValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required.");
    }
}