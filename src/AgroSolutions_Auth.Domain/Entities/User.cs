using AgroSolutions_Auth.Domain.Enums;

namespace AgroSolutions_Auth.Domain.Entities;

public class User : BaseEntity
{
	public required string Username { get; set; }
	public required string Email { get; set; }
	public required string Password { get; set; }
	public UserRole Role { get; set; }
}
