namespace Tenderr.Application.UserManagement.Auth;

public record AuthResponse(
    bool IsSuccess,
    string UserId,
    string Message,
    string? AccessToken = null,
    string? RefreshToken = null,
    DateTime? TokenExpiry = null
);