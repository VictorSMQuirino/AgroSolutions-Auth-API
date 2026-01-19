using AgroSolutions_Auth.Domain.DTO.Auth;
using AgroSolutions_Auth.Domain.DTO.User;
using Microsoft.Extensions.Configuration;

namespace AgroSolutions_Auth.Domain.Interfaces.Services;

public interface IAuthService
{
	Task SignUp(CreateUserDto dto, IConfiguration configuration);
	Task<string> Login(LoginDto dto);
}
