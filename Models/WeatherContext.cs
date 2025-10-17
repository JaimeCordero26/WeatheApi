using Microsoft.EntityFrameworkCore;

namespace WeatherApi.Models
{
    public class WeatherContext : DbContext
    {
        public WeatherContext(DbContextOptions<WeatherContext> options) : base(options) { }
        
        public DbSet<WeatherForecast> WeatherForecasts { get; set; }
    }
}
