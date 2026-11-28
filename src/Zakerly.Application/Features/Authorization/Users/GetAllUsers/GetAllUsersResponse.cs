namespace Zakerly.Application.Features.Authorization.Users.GetAllUsers;

public record GetAllUsersResponse(List<UserDto> Users, int TotalCount, int Page, int PageSize);

public record UserDto(
    Guid Id,
    string Email,
    string FullName,
    bool IsActive,
    DateTime CreatedAt,
    List<string> PlatformRoles);