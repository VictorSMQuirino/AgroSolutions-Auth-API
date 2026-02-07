using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using AgroSolutions_Auth.Tests.Fixtures;
using FluentAssertions;
using Microsoft.IdentityModel.Tokens;

namespace AgroSolutions_Auth.Tests.Services.Token;

[Collection(nameof(TokenServiceCollection))]
public class TokenServiceGetTests : TokenServiceTests
{
    [Fact]
    public Task ValidLogin_GenerateToken_MustGenerateAValidToken()
    {
        //Arrange
        var user = _serviceFixture.GetValidUser();
        var handler = new JwtSecurityTokenHandler();

        //Act
        var token = _service.GenerateToken(user);
        var jwt = handler.ReadJwtToken(token);

        //Assert
        token.Should().NotBeNullOrWhiteSpace();
        jwt.Claims.Should().Contain(
            c => c.Type == JwtRegisteredClaimNames.Sub && c.Value == user.Id.ToString()
        );
        jwt.Claims.Should().Contain(
            c => c.Type == ClaimTypes.NameIdentifier && c.Value == user.Id.ToString()
        );
        jwt.Claims.Should().Contain(
            c => c.Type == ClaimTypes.Name && c.Value == user.Username
        );
        jwt.Claims.Should().Contain(
            c => c.Type == ClaimTypes.Role && c.Value == user.Role.ToString()
        );
        jwt.ValidTo.Should()
            .BeCloseTo(DateTime.UtcNow.AddMinutes(_jwtSettings.ExpireMinutes), precision: TimeSpan.FromSeconds(5));
        jwt.Header.Alg.Should().Be(SecurityAlgorithms.HmacSha256);

        return Task.CompletedTask;
    }
}