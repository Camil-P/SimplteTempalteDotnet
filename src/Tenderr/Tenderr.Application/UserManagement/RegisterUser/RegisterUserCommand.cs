using MediatR;
using Tenderr.Application.UserManagement.Auth;

namespace Tenderr.Application.UserManagement.RegisterUser;

public record RegisterUserCommand(
    string Email,
    string Password,
    string ConfirmPassword,
    string FirstName,
    string LastName
) : IRequest<AuthResponse>;
