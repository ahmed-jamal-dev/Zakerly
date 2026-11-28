using FluentValidation;
using Zakerly.Application.Features.Authorization.Users.GetUserById;

namespace Zakerly.Application.Features.Authorization.Users.GetUserById;

public class GetUserByIdQueryValidator : AbstractValidator<GetUserByIdQuery>
{
    public GetUserByIdQueryValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required.");
    }
}