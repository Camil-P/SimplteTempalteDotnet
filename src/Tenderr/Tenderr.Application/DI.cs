using Microsoft.Extensions.DependencyInjection;

namespace Tenderr.Application;

public static class DI
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services) =>
        // Register your application services here
        // Example:
        // services.AddScoped<IYourService, YourService>();

        services;
}