namespace APITemplate.DTOs;

public class CurrentWeatherDto
{
    public decimal? Temperature { get; set; }
    public string? Main { get; set; }
    public string? Description { get; set; }
}
