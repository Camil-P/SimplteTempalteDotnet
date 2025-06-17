namespace Tenderr.Contracts.Auth;

public record AuthResponse
(
    string UserId,
    string Email,
    string FirstName,
    string LastName,
    string Token
);
