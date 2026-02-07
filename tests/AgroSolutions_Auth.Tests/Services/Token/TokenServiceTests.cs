using AgroSolutions_Auth.Application.Auth;
using AgroSolutions_Auth.Domain.Interfaces.Services;
using AgroSolutions_Auth.Tests.Fixtures;

namespace AgroSolutions_Auth.Tests.Services.Token;

public class TokenServiceTests
{
    protected readonly TokenServiceFixture _serviceFixture;
    protected readonly JwtSettings _jwtSettings;
    protected readonly ITokenService _service;

    public TokenServiceTests()
    {
        _serviceFixture = new();
        _jwtSettings = TokenServiceFixture.GetJwtSettings();
        _service = _serviceFixture.GetService(_jwtSettings);
    }
}