using WeatherApi.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Servicios para Swagger y API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configurar DbContext con SQLite
builder.Services.AddDbContext<WeatherContext>(options =>
    options.UseSqlite("Data Source=weather.db"));

var app = builder.Build();

// Middleware de Swagger
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

// CRUD Endpoints

// GET - Obtener todos los pronósticos
app.MapGet("/weatherforecast", async (WeatherContext db) =>
{
    return await db.WeatherForecasts.ToListAsync();
})
.WithName("GetWeatherForecasts");

// GET - Obtener un pronóstico por ID
app.MapGet("/weatherforecast/{id}", async (int id, WeatherContext db) =>
{
    var forecast = await db.WeatherForecasts.FindAsync(id);
    return forecast is not null ? Results.Ok(forecast) : Results.NotFound();
})
.WithName("GetWeatherForecastById");

// POST - Crear un nuevo pronóstico
app.MapPost("/weatherforecast", async (WeatherForecast forecast, WeatherContext db) =>
{
    db.WeatherForecasts.Add(forecast);
    await db.SaveChangesAsync();
    return Results.Created($"/weatherforecast/{forecast.Id}", forecast);
})
.WithName("CreateWeatherForecast");

// PUT - Actualizar un pronóstico existente
app.MapPut("/weatherforecast/{id}", async (int id, WeatherForecast updatedForecast, WeatherContext db) =>
{
    var forecast = await db.WeatherForecasts.FindAsync(id);
    if (forecast is null) return Results.NotFound();
    
    forecast.Date = updatedForecast.Date;
    forecast.TemperatureC = updatedForecast.TemperatureC;
    forecast.Summary = updatedForecast.Summary;
    
    await db.SaveChangesAsync();
    return Results.NoContent();
})
.WithName("UpdateWeatherForecast");

// DELETE - Eliminar un pronóstico
app.MapDelete("/weatherforecast/{id}", async (int id, WeatherContext db) =>
{
    var forecast = await db.WeatherForecasts.FindAsync(id);
    if (forecast is null) return Results.NotFound();
    
    db.WeatherForecasts.Remove(forecast);
    await db.SaveChangesAsync();
    return Results.NoContent();
})
.WithName("DeleteWeatherForecast");

app.Run();
