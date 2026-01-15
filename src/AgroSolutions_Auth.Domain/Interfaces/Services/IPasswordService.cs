namespace AgroSolutions_Auth.Domain.Interfaces.Services;

public interface IPasswordService
{
	string HashPassword(string password);
	bool VerifyHashedPassword(string hashedPassword, string providedPassword);
}
