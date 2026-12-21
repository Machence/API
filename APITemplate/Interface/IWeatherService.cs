using APITemplate.Models;

namespace APITemplate.Interface;

public interface IWeatherService
{
    Task<List<UserWeather>> RefreshAsync();
    Task<List<UserWeather>> GetAllAsync();
    Task<UserWeather?> GetByIdAsync(int id);
}
