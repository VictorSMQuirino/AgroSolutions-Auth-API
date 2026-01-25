using AgroSolutions_Auth.Application.Services;
using AgroSolutions_Auth.Domain.Interfaces.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace AgroSolutions_Auth.Application;

public static class ApplicationServiceRegistration
{
	public static IServiceCollection AddApplicationServices(this IServiceCollection services)
	{
		services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
		services.AddScoped<IAuthService, AuthService>();
		services.AddScoped<IPasswordService, BcryptService>();
		services.AddScoped<ITokenService, TokenService>();

		return services;
	}
}
