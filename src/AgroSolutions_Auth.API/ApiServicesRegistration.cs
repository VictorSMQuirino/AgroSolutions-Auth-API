using AgroSolutions_Auth.API.Extensions;
using AgroSolutions_Auth.Domain.Interfaces.Services;

namespace AgroSolutions_Auth.API;

public static class ApiServicesRegistration
{
    public static IServiceCollection AddApiServices(this IServiceCollection services)
    {
        services.AddScoped<IApplicationUserService, ApplicationUser>();

        return services;
    }
}
