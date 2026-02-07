using AgroSolutions_Auth.Application.Auth;
using AgroSolutions_Auth.Application.Services;
using AgroSolutions_Auth.Domain.Entities;
using AgroSolutions_Auth.Domain.Interfaces.Services;
using AutoFixture;
using Microsoft.Extensions.Options;

namespace AgroSolutions_Auth.Tests.Fixtures;

[CollectionDefinition(nameof(TokenServiceCollection))]
public class TokenServiceCollection : ICollectionFixture<TokenServiceFixture>;

public class TokenServiceFixture : ServiceFixture
{
    public ITokenService GetService(JwtSettings jwtSettings)
    {
        var options = Options.Create(jwtSettings);

        return new TokenService(options);
    }

    internal static JwtSettings GetJwtSettings() => new()
    {
        Key = "eedf796e-5c49-4888-8844-80160dcce097",
        Issuer = "Issuer_test",
        Audience = "Audience_test",
        ExpireMinutes = 60
    };

    internal User GetValidUser()
        => _fixture.Build<User>().Create();
}
