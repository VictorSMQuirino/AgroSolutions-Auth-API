using AgroSolutions_Auth.API;
using AgroSolutions_Auth.API.Config;
using AgroSolutions_Auth.API.Endpoints;
using AgroSolutions_Auth.API.Middlewares;
using AgroSolutions_Auth.Application;
using AgroSolutions_Auth.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ExceptionHandlingMiddleware>();

builder.Services.AddApiServices();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

builder.Services.ConfigureSwagger();

var app = builder.Build();

await SeedConfig.SeedDatabase(app.Services, app.Configuration);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<LoggingMiddleware>();

app.UseAuthentication();

app.UseHttpsRedirection();

app.MapApiEndpoints();

await app.RunAsync();
