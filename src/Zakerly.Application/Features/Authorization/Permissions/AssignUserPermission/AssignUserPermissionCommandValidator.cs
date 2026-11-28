using FluentValidation;
using Zakerly.Application.Features.Authorization.Permissions.AssignUserPermission;

namespace Zakerly.Application.Features.Authorization.Permissions.AssignUserPermission;

public class AssignUserPermissionCommandValidator : AbstractValidator<AssignUserPermissionCommand>
{
    public AssignUserPermissionCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required.");

        RuleFor(x => x.PermissionId)
            .NotEmpty().WithMessage("Permission ID is required.");
    }
}