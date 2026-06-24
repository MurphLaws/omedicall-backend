namespace Omedicall.Api.Features.Auth;

public sealed record LoginRequest(string Email, string Password);
public sealed record UserDto(Guid Id, string Email, string FullName, string[] Roles);
public sealed record LoginResponse(string AccessToken, DateTime ExpiresAt, UserDto User);
