using FluentValidation;
using Zakerly.Application.Features.Authentication.RevokeToken;

namespace Zakerly.Application.Features.Authentication.RevokeToken;

public class RevokeTokenCommandValidator : AbstractValidator<RevokeTokenCommand>
{
    public RevokeTokenCommandValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty()
            .When(x => !x.RevokeAll)
            .WithMessage("Refresh token is required when RevokeAll is false.");
    }
}