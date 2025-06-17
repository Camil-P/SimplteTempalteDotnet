namespace Tenderr.Domain.Events;

public record UserRegisteredEvent(
    string UserId,
    string Email,
    string FirstName,
    string LastName,
    DateTime RegisteredAt
);