using AgroSolutions_Auth.Application.Services;
using AgroSolutions_Auth.Domain.Interfaces.Services;

namespace AgroSolutions_Auth.Tests.Fixtures;

[CollectionDefinition(nameof(BcryptServiceCollection))]
public class BcryptServiceCollection : ICollectionFixture<BcryptServiceFixture>;

public class BcryptServiceFixture : ServiceFixture
{
    public IPasswordService GetService() => new BcryptService();

    public string GetValidPassword() => "Teste@321/";
}