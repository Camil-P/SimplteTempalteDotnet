using System;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Tenderr.Domain.Entities;

namespace Tenderr.Persistance;

public static class DI
{
    // implement DI for this asembly

    public static void AddPersistance(IServiceCollection services, IConfiguration configuration)
    {
        services.AddTenderrDbContext(configuration);
        services.AddEfIdentity();
    }


    private static IServiceCollection AddTenderrDbContext(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddDbContext<TenderrDbContext>(options
        => options.UseNpgsql(connectionString, npgsqlOptions =>
        {
            // Add connection resiliency
            npgsqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(30),
                errorCodesToAdd: null);

            // Set command timeout
            npgsqlOptions.CommandTimeout(30);

            // Set migrations assembly if needed
            npgsqlOptions.MigrationsAssembly("Tenderr.Persistance");
        })
            .EnableSensitiveDataLogging()
            .LogTo(Console.WriteLine, LogLevel.Information));

        services.AddEfIdentity();


        return services;
    }

    private static IdentityBuilder AddEfIdentity(this IServiceCollection services)
        => services.AddIdentity<User, IdentityRole>(options
            =>
            {
                // Configure password requirements
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;

                // Configure user settings
                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedEmail = false; // Set to true if you want email confirmation
            })
        .AddEntityFrameworkStores<TenderrDbContext>()
        .AddDefaultTokenProviders();
}
