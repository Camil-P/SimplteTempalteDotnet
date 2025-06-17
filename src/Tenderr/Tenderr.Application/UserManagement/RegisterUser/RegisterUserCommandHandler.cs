using MediatR;
using Microsoft.AspNetCore.Identity;
using Tenderr.Application.Auth;
using Tenderr.Application.UserManagement.Auth;
using Tenderr.Domain.Entities;

namespace Tenderr.Application.UserManagement.RegisterUser;

public class RegisterUserCommandHandler(
    UserManager<User> userManager,
    ITokenService tokenService) : IRequestHandler<RegisterUserCommand, AuthResponse>
    {
    public async Task<AuthResponse> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            // First, let's check if a user with this email already exists
            var existingUser = await userManager.FindByEmailAsync(request.Email);
            if (existingUser != null)
            {
                return new AuthResponse(
                    IsSuccess: false,
                    UserId: string.Empty,
                    Message: "A user with this email already exists."
                );
            }

            // Create the new user entity
            var user = new User
            {
                UserName = request.Email, // Using email as username
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                CreatedAt = DateTime.UtcNow,
                EmailConfirmed = false // You might want email confirmation
            };

            // Attempt to create the user with the provided password
            var result = await userManager.CreateAsync(user, request.Password);
            
            if (!result.Succeeded)
            {
                // If creation failed, return the errors
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                return new AuthResponse(
                    IsSuccess: false,
                    UserId: string.Empty,
                    Message: $"Registration failed: {errors}"
                );
            }

            // Generate JWT tokens for the newly registered user
            var accessToken = await tokenService.GenerateAccessTokenAsync(user);
            var refreshToken = tokenService.GenerateRefreshToken(user);

            return new AuthResponse(
                IsSuccess: true,
                UserId: user.Id,
                Message: "User registered successfully.",
                AccessToken: accessToken.Token,
                RefreshToken: refreshToken.Token,
                TokenExpiry: accessToken.ExpiryDate
            );
        }
    }