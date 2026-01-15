using AgroSolutions_Auth.Domain.Entities;

namespace AgroSolutions_Auth.Domain.Interfaces.Services;

public interface ITokenService
{
	string GenerateToken(User user);
}
