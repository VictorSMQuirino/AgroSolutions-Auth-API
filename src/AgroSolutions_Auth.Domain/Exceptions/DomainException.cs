using AgroSolutions_Auth.Domain.Enums;
using System.Net;

namespace AgroSolutions_Auth.Domain.Exceptions;

public class DomainException(
	string message,
	string? entityName = null,
	string? propertyName = null,
	object? attemptedValue = null,
	HttpStatusCode httpStatusCode = HttpStatusCode.BadRequest
	) : AppException(message, ErrorCode.DomainError, httpStatusCode)
{
	public string EntityName { get; } = entityName ?? string.Empty;
	public string PropertyName { get; } = propertyName ?? string.Empty;
	public object? AttemptedValue { get; } = attemptedValue;
}
