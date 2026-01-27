namespace AgroSolutions_Auth.API.Responses;

public record ErrorResponse(string Code, string Message, object? Details, DateTime Timestamp);