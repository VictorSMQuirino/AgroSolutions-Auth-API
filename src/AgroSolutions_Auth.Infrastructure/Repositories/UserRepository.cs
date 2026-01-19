using AgroSolutions_Auth.Domain.Entities;
using AgroSolutions_Auth.Domain.Interfaces.Repositories;
using AgroSolutions_Auth.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgroSolutions_Auth.Infrastructure.Repositories;

public class UserRepository(AgroSolutionsAuthDbContext context, DbSet<User> dbSet) : BaseRepository<User>(context, dbSet), IUserRepository;
