using AgroSolutions_Auth.API.Extensions.Converters;
using AgroSolutions_Auth.API.Requests.Auth;
using AgroSolutions_Auth.API.Requests.User;
using AgroSolutions_Auth.API.Responses;
using AgroSolutions_Auth.API.Responses.Auth;
using AgroSolutions_Auth.Domain.Interfaces.Services;

namespace AgroSolutions_Auth.API.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/auth").WithTags("Authentication").WithOpenApi();
        
        group.MapPost("/login", async (LoginRequest request, IAuthService authService) =>
        {
            var dto = request.ToDto();
            var token = await authService.Login(dto);

            return Results.Ok(new TokenResponse(token));
        })
        .Produces<TokenResponse>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized);
        
        group.MapPost("/signup", async (CreateUserRequest request, IAuthService authService, IConfiguration configuration) =>
        {
            var dto = request.ToDto();

            await authService.SignUp(dto, configuration);

            return Results.Created();
        })
        .Produces(StatusCodes.Status201Created)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);
    }
}