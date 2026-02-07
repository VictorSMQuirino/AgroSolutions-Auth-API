using AutoFixture;
using AgroSolutions_Auth.Application.Services;
using AgroSolutions_Auth.Domain.DTO.Auth;
using AgroSolutions_Auth.Domain.DTO.User;
using AgroSolutions_Auth.Domain.Entities;
using AgroSolutions_Auth.Domain.Interfaces.Repositories;
using AgroSolutions_Auth.Domain.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using Moq;

namespace AgroSolutions_Auth.Tests.Fixtures;

[CollectionDefinition(nameof(AuthServiceCollection))]
public class AuthServiceCollection : ICollectionFixture<AuthServiceFixture>;

public class AuthServiceFixture : ServiceFixture
{
    public IAuthService GetService(
        Mock<IUserRepository> userRepositoryMock,
        Mock<ITokenService> tokenServiceMock,
        Mock<IPasswordService> passwordServiceMock
        )
    {
        return new AuthService(
            userRepositoryMock.Object,
            tokenServiceMock.Object,
            passwordServiceMock.Object
            );
    }
    
    internal static Mock<IUserRepository> GetUserRepositoryMock() => new();

    internal static Mock<ITokenService> GetTokenServiceMock() => new();

    internal static Mock<IPasswordService> GetPasswordServiceMock() => new();
    
    internal static IConfiguration GetConfiguration() => new Mock<IConfiguration>().Object;
    
    internal LoginDto GetValidLoginDto()
        => _fixture.Build<LoginDto>().Create();

    internal User GetValidUser()
        => _fixture.Build<User>().Create();

    internal string GetValidToken()
        => _fixture.Build<string>().Create();
    
    internal CreateUserDto GetValidCreateUserDto(
        string userName = "Fulano",
        string email = "fulano@teste.com",
        string password = "Teste@321/"
    )
        => _fixture.Build<CreateUserDto>()
            .With(dto => dto.UserName, userName)
            .With(dto => dto.Email, email)
            .With(dto => dto.Password, password)
            .Create();
}