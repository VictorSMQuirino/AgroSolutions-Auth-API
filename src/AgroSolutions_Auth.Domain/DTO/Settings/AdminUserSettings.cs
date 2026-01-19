namespace AgroSolutions_Auth.Domain.DTO.Settings;

public class AdminUserSettings
{
	public const string SectionName = "AdminUser";

	public Guid Id { get; set; }
	public required string Username { get; set; }
	public required string Email { get; set; }
	public required string Password { get; set; }
}
