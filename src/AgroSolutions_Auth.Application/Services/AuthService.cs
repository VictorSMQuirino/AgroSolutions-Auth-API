using AgroSolutions_Auth.Application.Converters;
using AgroSolutions_Auth.Application.Validators.User;
using AgroSolutions_Auth.Domain.DTO.Auth;
using AgroSolutions_Auth.Domain.DTO.User;
using AgroSolutions_Auth.Domain.Entities;
using AgroSolutions_Auth.Domain.Exceptions;
using AgroSolutions_Auth.Domain.Extensions;
using AgroSolutions_Auth.Domain.Interfaces.Repositories;
using AgroSolutions_Auth.Domain.Interfaces.Services;
using Microsoft.Extensions.Configuration;

namespace AgroSolutions_Auth.Application.Services;

public class AuthService : IAuthService
{
	private readonly IUserRepository _userRepository;
	private readonly ITokenService _tokenService;
	private readonly IPasswordService _passwordService;

	public AuthService(IUserRepository userRepository, ITokenService tokenService, IPasswordService passwordService)
	{
		_userRepository = userRepository;
		_tokenService = tokenService;
		_passwordService = passwordService;
	}

	public async Task<string> Login(LoginDto dto)
	{
		var user = await _userRepository.GetBy(u => u.Email == dto.Email);

		if (user is null || !_passwordService.VerifyHashedPassword(user.Password, dto.Password))
			throw new InvalidCredentialsException();

		return _tokenService.GenerateToken(user);
	}

	public async Task SignUp(CreateUserDto dto, IConfiguration configuration)
	{
		var validationResult = await new CreateUserValidator().ValidateAsync(dto);

		if (!validationResult.IsValid) throw new ValidationErrorException(validationResult.Errors.ToErrorsPropectyDictionary());

		var alreadyExistsUserWithEmail = await _userRepository.ExistsBy(user => user.Email == dto.Email);

		if (alreadyExistsUserWithEmail) throw new DuplicatedEntityException(nameof(User), nameof(dto.Email), dto.Email);

		var hashedPassword = _passwordService.HashPassword(dto.Password);

		var newUser = dto.ToUser(hashedPassword);

		await _userRepository.CreateAsync(newUser);
	}
}
