using APITemplate.DTOs;

namespace APITemplate.Interface;

public interface IOpenWeatherService
{
    Task<CurrentWeatherDto> GetCurrentWeatherAsync(decimal? latitude, decimal? longitude);
}
