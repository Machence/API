using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APITemplate.Models;

public class UserData
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string? FirstName { get; set; }

    [Required]
    [MaxLength(100)]
    public string? LastName { get; set; }

    [MaxLength(200)]
    public string? Email { get; set; }

    [MaxLength(100)]
    public string? Password { get; set; }

    [Required]
    [MaxLength(100)]
    public string? City { get; set; }

    [Required]
    [MaxLength(100)]
    public string? State { get; set; }

    [Required]
    [Column(TypeName = "decimal(9,6)")]
    public decimal? Latitude { get; set; }

    [Required]
    [Column(TypeName = "decimal(9,6)")]
    public decimal? Longitude { get; set; }

    public ICollection<UserWeather> WeatherRecords { get; } = new List<UserWeather>();
}
