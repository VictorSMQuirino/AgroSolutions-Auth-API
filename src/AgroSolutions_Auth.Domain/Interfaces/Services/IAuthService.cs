using Microsoft.Extensions.Configuration;

namespace AgroSolutions_Auth.Domain.Interfaces.Services;

public interface IAuthService
{
	Task SignUp(CreateUserDto dto, IConfiguration configuration);
	Task<string> Login(LoginDto dto);
}
