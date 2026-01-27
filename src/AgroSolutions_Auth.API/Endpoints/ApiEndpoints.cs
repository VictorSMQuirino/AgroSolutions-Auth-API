namespace AgroSolutions_Auth.API.Endpoints;

public static class ApiEndpoints
{
    public static void MapApiEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapAuthEndpoints();
    }
}