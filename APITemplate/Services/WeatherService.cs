using Microsoft.EntityFrameworkCore;
using APITemplate.Context;
using APITemplate.Interface;
using APITemplate.Models;

namespace APITemplate.Services;

public class WeatherService : IWeatherService
{
    private readonly IUserService _userService;
    private readonly IOpenWeatherService _openWeatherService;
    private readonly AppDbContext _context;

    public WeatherService(
        IUserService userService,
        IOpenWeatherService openWeatherService,
        AppDbContext context)
    {
        _userService = userService;
        _openWeatherService = openWeatherService;
        _context = context;
    }

    public async Task<List<UserWeather>> RefreshAsync()
    {
        var users = await _userService.GetUsersAsync(49, 10);
        users.AddRange(await _userService.GetUsersAsync(194, 10));

        var records = new List<UserWeather>();

        foreach (var user in users)
        {
            var weather = await _openWeatherService.GetCurrentWeatherAsync(user.Latitude, user.Longitude);

            var record = new UserWeather
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                City = user.City,
                State = user.State,
                Latitude = user.Latitude,
                Longitude = user.Longitude,
                Temperature = weather.Temperature,
                WeatherDescription = weather.Description,
                WeatherMain = weather.Main,
                RequestDate = DateTime.UtcNow
            };

            user.WeatherRecords.Add(record);
            records.Add(record);

            if (await _context.UserData.AnyAsync(u => u.Id == user.Id))
            {
                _context.UserData.Update(user);
            }
            else
            {
                _context.UserData.Add(user);
            }
        }

        await _context.SaveChangesAsync();

        return records;
    }

    public async Task<List<UserWeather>> GetAllAsync()
    {
        return await _context.UserWeather.ToListAsync();
    }

    public async Task<UserWeather?> GetByIdAsync(int id)
    {
        return await _context.UserWeather.FindAsync(id);
    }
}
