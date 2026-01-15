using AgroSolutions_Auth.Domain.Enums;
using System.Net;

namespace AgroSolutions_Auth.Domain.Exceptions;

public abstract class AppException(string message, ErrorCode errorCode, HttpStatusCode statusCode = HttpStatusCode.BadRequest) : Exception(message)
{
	public ErrorCode ErrorCode { get; } = errorCode;
	public HttpStatusCode StatusCode { get; } = statusCode;
}
