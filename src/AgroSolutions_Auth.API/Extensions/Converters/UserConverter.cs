using AgroSolutions_Auth.API.Requests.User;
using AgroSolutions_Auth.API.Responses.User;
using AgroSolutions_Auth.Domain.DTO.User;

namespace AgroSolutions_Auth.API.Extensions.Converters;

public static class UserConverter
{
    public static CreateUserDto ToDto(this CreateUserRequest request)
        => new(request.Username, request.Email, request.Password);

    public static GetUserResponse ToResponse(this UserDto dto)
        => new(dto.Id, dto.UserName, dto.Email);

    public static ICollection<GetUserResponse> ToResponse(this ICollection<UserDto> dtoList)
        => [.. dtoList.Select(ToResponse)];
}
