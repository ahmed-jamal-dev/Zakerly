using FluentValidation;
using Zakerly.Application.Features.Authorization.Users.DeactivateUser;

namespace Zakerly.Application.Features.Authorization.Users.DeactivateUser;

public class DeactivateUserCommandValidator : AbstractValidator<DeactivateUserCommand>
{
    public DeactivateUserCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required.");
    }
}