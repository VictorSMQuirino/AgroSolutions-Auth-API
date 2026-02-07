using AgroSolutions_Auth.Domain.Interfaces.Repositories;
using AgroSolutions_Auth.Domain.Interfaces.Services;
using AgroSolutions_Auth.Tests.Fixtures;
using Microsoft.Extensions.Configuration;
using Moq;

namespace AgroSolutions_Auth.Tests.Services.Auth;

public class AuthServiceTests
{
    protected readonly AuthServiceFixture _serviceFixture;
    protected readonly Mock<IUserRepository> _userRepositoryMock;
    protected readonly Mock<ITokenService> _tokenServiceMock;
    protected readonly Mock<IPasswordService> _passwordServiceMock;
    protected readonly IAuthService _service;
    protected readonly IConfiguration _configuration;

    public AuthServiceTests()
    {
        _serviceFixture = new();
        _userRepositoryMock = AuthServiceFixture.GetUserRepositoryMock();
        _tokenServiceMock = AuthServiceFixture.GetTokenServiceMock();
        _passwordServiceMock = AuthServiceFixture.GetPasswordServiceMock();
        _configuration = AuthServiceFixture.GetConfiguration();
        _service = _serviceFixture.GetService(
            _userRepositoryMock,
            _tokenServiceMock,
            _passwordServiceMock
            );
    }
}