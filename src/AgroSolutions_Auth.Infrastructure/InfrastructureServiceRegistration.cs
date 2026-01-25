using AgroSolutions_Auth.Domain.Interfaces.Repositories;
using AgroSolutions_Auth.Infrastructure.Data;
using AgroSolutions_Auth.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AgroSolutions_Auth.Infrastructure;

public static class InfrastructureServiceRegistration
{
	public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
	{
		services.AddDbContext<AgroSolutionsAuthDbContext>(options => options.UseNpgsql(
			configuration.GetConnectionString("DefaultConnection")
			));

		services.AddScoped<IUserRepository, UserRepository>();

		return services;
	}
}
