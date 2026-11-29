using MediatR;

namespace Zakerly.Application.Features.Authorization.Users.ActivateUser;

public record ActivateUserCommand(Guid UserId) : IRequest<ActivateUserResponse>;