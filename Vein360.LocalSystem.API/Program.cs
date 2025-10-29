using Vein360.LocalSystem.API;
using Vein360.LocalSystem.API.Endpoints;
using Vein360.LocalSystem.Application;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var corsOrigins = builder.Configuration.GetRequiredSection("CorsOrigin").Value!.Split(",");

builder.Services.AddCors();

builder.Services.ConfigureApplication();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseApiKeyMiddleware();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
});

app.MapReplenishmentEndpoints();

app.UseCors(config =>
{
    config.
    WithOrigins(corsOrigins).
    AllowAnyHeader().
    AllowAnyMethod();
});

app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
