using MediatR;

namespace Zakerly.Application.Features.Authorization.Users.DeactivateUser;

public record DeactivateUserCommand(Guid UserId) : IRequest<DeactivateUserResponse>;