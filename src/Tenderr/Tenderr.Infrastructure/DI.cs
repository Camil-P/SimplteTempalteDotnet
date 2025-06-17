using System;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Tenderr.Application.Auth;
using Tenderr.Domain.Entities;
using Tenderr.Infrastructure.Auth;
using Tenderr.Infrastructure.Auth.Options;

namespace Tenderr.Infrastructure;

public static class DI
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        => services.AddScoped<ITokenService, TokenService>();

        public static IServiceCollection AddAuthServices(
        this IServiceCollection services,
        ConfigurationManager configuration)
        {
            services.AddHttpContextAccessor();

            // JWT Configuration
            JwtSettings jwtSettingsData = new();
            configuration.Bind(JwtSettings.SectionName, jwtSettingsData);
            services.AddSingleton(Options.Create(jwtSettingsData));

            // Authentication
            services.AddAuthentication(defaultScheme: JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options => ConfigureJwtBearerOptions(options, jwtSettingsData));

            return services;
        }

    private static void ConfigureJwtBearerOptions(
        JwtBearerOptions options,
        JwtSettings jwtSettings)
        => options.TokenValidationParameters = new TokenValidationParameters
            {
                RoleClaimType = ClaimTypes.Role,
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSettings.Issuer,
                ValidAudience = jwtSettings.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtSettings.Secret)),
                // Set the NameClaimType to preserve custom claims
                NameClaimType = ClaimTypes.Name,
            };
}
