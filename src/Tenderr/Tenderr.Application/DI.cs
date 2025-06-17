using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Tenderr.Application.UserManagement.RegisterUser;

namespace Tenderr.Application;

public static class DI
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(RegisterUserCommandValidator).Assembly);
        
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DI).Assembly));

        return services;
    }

}