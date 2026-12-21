using Microsoft.EntityFrameworkCore;
using APITemplate.Models;

namespace APITemplate.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<UserData> UserData { get; set; }
    public DbSet<UserWeather> UserWeather { get; set; }
}
