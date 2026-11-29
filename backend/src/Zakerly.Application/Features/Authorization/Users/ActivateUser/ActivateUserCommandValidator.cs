using FluentValidation;
using Zakerly.Application.Features.Authorization.Users.ActivateUser;

namespace Zakerly.Application.Features.Authorization.Users.ActivateUser;

public class ActivateUserCommandValidator : AbstractValidator<ActivateUserCommand>
{
    public ActivateUserCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required.");
    }
}