using FluentValidation;
using Zakerly.Application.Features.Authorization.Permissions.RemoveUserPermission;

namespace Zakerly.Application.Features.Authorization.Permissions.RemoveUserPermission;

public class RemoveUserPermissionCommandValidator : AbstractValidator<RemoveUserPermissionCommand>
{
    public RemoveUserPermissionCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required.");

        RuleFor(x => x.PermissionId)
            .NotEmpty().WithMessage("Permission ID is required.");
    }
}