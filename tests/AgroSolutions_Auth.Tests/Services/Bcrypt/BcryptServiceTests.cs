using AgroSolutions_Auth.Domain.Interfaces.Services;
using AgroSolutions_Auth.Tests.Fixtures;

namespace AgroSolutions_Auth.Tests.Services.Bcrypt;

public class BcryptServiceTests
{
    protected readonly BcryptServiceFixture _serviceFixture;
    protected readonly IPasswordService _service;

    public BcryptServiceTests()
    {
        _serviceFixture = new();
        _service = _serviceFixture.GetService();
    }
}
