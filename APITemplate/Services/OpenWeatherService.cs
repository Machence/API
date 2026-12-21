using APITemplate.DTOs;
using APITemplate.Interface;

namespace APITemplate.Services;

public class OpenWeatherService : IOpenWeatherService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public OpenWeatherService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<CurrentWeatherDto> GetCurrentWeatherAsync(decimal? latitude, decimal? longitude)
    {
        var apiKey = _configuration["OpenWeather:ApiKey"];

        var response = await _httpClient.GetFromJsonAsync<WeatherResponseDto>(
            $"weather?lat={latitude}&lon={longitude}&units=metric&appid={apiKey}");

        if (response == null || response.Main?.Temp == null || response.Weather == null || response.Weather.Count == 0)
        {
            throw new Exception("OpenWeatherMap returned incomplete weather data.");
        }

        return new CurrentWeatherDto
        {
            Temperature = response.Main.Temp,
            Main = response.Weather[0].Main,
            Description = response.Weather[0].Description
        };
    }
}
