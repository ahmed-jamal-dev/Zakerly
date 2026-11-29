using MediatR;

namespace Zakerly.Application.Features.Authorization.Users.GetAllUsers;

public record GetAllUsersQuery(int Page = 1, int PageSize = 20) : IRequest<GetAllUsersResponse>;