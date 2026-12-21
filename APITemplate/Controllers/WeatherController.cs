using Microsoft.AspNetCore.Mvc;
using APITemplate.Interface;
using APITemplate.Models;

namespace APITemplate.Controllers;

[ApiController]
public class WeatherController : ControllerBase
{
    private readonly IWeatherService _weatherService;

    public WeatherController(IWeatherService weatherService)
    {
        _weatherService = weatherService;
    }

    [HttpGet("/REFRESHXXXX")]
    public async Task<ActionResult<List<UserWeather>>> Refresh()
    {
        try
        {
            return await _weatherService.RefreshAsync();
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpGet("/weatherXXXX")]
    public async Task<ActionResult<List<UserWeather>>> GetAll()
    {
        return await _weatherService.GetAllAsync();
    }

    [HttpGet("/weatherXXXX/{id:int}")]
    public async Task<ActionResult<UserWeather>> GetById(int id)
    {
        var weather = await _weatherService.GetByIdAsync(id);

        if (weather == null)
        {
            return NotFound();
        }

        return weather;
    }
}
