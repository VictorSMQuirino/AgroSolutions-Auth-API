using AgroSolutions_Auth.API.Requests.Auth;
using AgroSolutions_Auth.Domain.DTO.Auth;

namespace AgroSolutions_Auth.API.Extensions.Converters;

public static class AuthConverter
{
    public static LoginDto ToDto(this LoginRequest request)
        => new(request.Email, request.Password);
}
