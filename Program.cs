using WeatherApi.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Servicios para Swagger y API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configurar DbContext con SQLite
builder.Services.AddDbContext<WeatherContext>(options =>
    options.UseSqlite("Data Source=weather.db"));

// Agregar CORS para desarrollo
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Middleware de Swagger
app.UseSwagger();
app.UseSwaggerUI();

// COMENTAR o QUITAR la redirección HTTPS cuando uses HTTP
// app.UseHttpsRedirection();

// Habilitar CORS
app.UseCors();

// CRUD Endpoints

// GET - Obtener todos los pronósticos
app.MapGet("/weatherforecast", async (WeatherContext db) =>
{
    return await db.WeatherForecasts.ToListAsync();
})
.WithName("GetWeatherForecasts")
.WithOpenApi();

// GET - Obtener un pronóstico por ID
app.MapGet("/weatherforecast/{id}", async (int id, WeatherContext db) =>
{
    var forecast = await db.WeatherForecasts.FindAsync(id);
    return forecast is not null ? Results.Ok(forecast) : Results.NotFound();
})
.WithName("GetWeatherForecastById")
.WithOpenApi();

// POST - Crear un nuevo pronóstico
app.MapPost("/weatherforecast", async (WeatherForecast forecast, WeatherContext db) =>
{
    db.WeatherForecasts.Add(forecast);
    await db.SaveChangesAsync();
    return Results.Created($"/weatherforecast/{forecast.Id}", forecast);
})
.WithName("CreateWeatherForecast")
.WithOpenApi();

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
.WithName("UpdateWeatherForecast")
.WithOpenApi();

// DELETE - Eliminar un pronóstico
app.MapDelete("/weatherforecast/{id}", async (int id, WeatherContext db) =>
{
    var forecast = await db.WeatherForecasts.FindAsync(id);
    if (forecast is null) return Results.NotFound();
    
    db.WeatherForecasts.Remove(forecast);
    await db.SaveChangesAsync();
    return Results.NoContent();
})
.WithName("DeleteWeatherForecast")
.WithOpenApi();

app.Run();
