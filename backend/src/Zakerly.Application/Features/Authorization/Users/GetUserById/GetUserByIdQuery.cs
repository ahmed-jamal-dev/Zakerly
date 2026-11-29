using MediatR;

namespace Zakerly.Application.Features.Authorization.Users.GetUserById;

public record GetUserByIdQuery(Guid UserId) : IRequest<GetUserByIdResponse>;