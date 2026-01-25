using AgroSolutions_Auth.Domain.DTO.User;
using AgroSolutions_Auth.Domain.Entities;
using AgroSolutions_Auth.Domain.Enums;

namespace AgroSolutions_Auth.Application.Converters;

public static class UserConverter
{
	public static User ToUser(this CreateUserDto dto, string hashedPassword)
		=> new()
		{
			Username = dto.UserName,
			Email = dto.Email,
			Password = hashedPassword,
			Role = UserRole.Common
		};

	public static UserDto ToDto(this User user)
		=> new(user.Id, user.Username, user.Email);

	public static ICollection<UserDto> ToDtoList(this IEnumerable<User> users)
		=> [.. users.Select(u => u.ToDto())];
}
