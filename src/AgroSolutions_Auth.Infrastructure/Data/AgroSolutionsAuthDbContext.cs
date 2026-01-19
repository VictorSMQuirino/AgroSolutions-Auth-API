using AgroSolutions_Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgroSolutions_Auth.Infrastructure.Data;

public class AgroSolutionsAuthDbContext(DbContextOptions<AgroSolutionsAuthDbContext> options) : DbContext(options)
{
	public DbSet<User> Users { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.ApplyConfigurationsFromAssembly(typeof(AgroSolutionsAuthDbContext).Assembly);

		base.OnModelCreating(modelBuilder);
	}
}
