using AutoFixture;

namespace AgroSolutions_Auth.Tests.Fixtures;

public abstract class ServiceFixture
{
    protected readonly Fixture _fixture;

    public ServiceFixture()
    {
        _fixture = new();
    }
}