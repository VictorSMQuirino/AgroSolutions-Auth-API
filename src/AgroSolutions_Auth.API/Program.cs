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

builder.Services.ConfigureAuthentication(builder.Configuration);
builder.Services.ConfigureOpenTelemetry(builder.Environment.ApplicationName);
builder.Services.ConfigureSwagger();

builder.Services.AddApiServices();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();

await SeedConfig.SeedDatabase(app.Services, app.Configuration);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<LoggingMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.UseHttpsRedirection();

app.MapApiEndpoints();
app.MapPrometheusScrapingEndpoint();

await app.RunAsync();
