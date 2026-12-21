namespace APITemplate.DTOs;

public class WeatherResponseDto
{
    public List<WeatherInfoDto>? Weather { get; set; }
    public MainDto? Main { get; set; }
}

public class WeatherInfoDto
{
    public string? Main { get; set; }
    public string? Description { get; set; }
}

public class MainDto
{
    public decimal? Temp { get; set; }
}
