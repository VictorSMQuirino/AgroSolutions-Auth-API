using AgroSolutions_Auth.Domain.Enums;
using System.Net;

namespace AgroSolutions_Auth.Domain.Exceptions;

public class InvalidCredentialsException() : AppException("Invalid credentials provided.", ErrorCode.InvalidCredentialsError, HttpStatusCode.Unauthorized);
