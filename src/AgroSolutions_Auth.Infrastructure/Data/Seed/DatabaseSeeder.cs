using AgroSolutions_Auth.Domain.DTO.Settings;
using AgroSolutions_Auth.Domain.Entities;
using AgroSolutions_Auth.Domain.Enums;
using AgroSolutions_Auth.Domain.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace AgroSolutions_Auth.Infrastructure.Data.Seed;

public class DatabaseSeeder
{
	private readonly AgroSolutionsAuthDbContext _context;
	private readonly IPasswordService _passwordService;
	private readonly AdminUserSettings _adminUserSettings;

	public DatabaseSeeder(AgroSolutionsAuthDbContext context, IPasswordService passwordService, IOptions<AdminUserSettings> adminUserSettings)
	{
		_context = context;
		_passwordService = passwordService;
		_adminUserSettings = adminUserSettings.Value;
	}

	public async Task SeedAsync(IConfiguration configuration)
	{
		if (!await _context.Users.AsNoTracking().AnyAsync(u => u.Id == _adminUserSettings.Id))
		{
			var adminUser = new User
			{
				Id = _adminUserSettings.Id,
				Username = _adminUserSettings.Username,
				Email = _adminUserSettings.Email,
				Password = _passwordService.HashPassword(_adminUserSettings.Password),
				Role = UserRole.Admin,
				CreatedAt = DateTime.UtcNow
			};

			_context.Users.Add(adminUser);
			await _context.SaveChangesAsync();
		}
	}
}
