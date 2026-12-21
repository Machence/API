using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APITemplate.Models;

public class UserWeather
{
    [Key]
    public int Id { get; set; }

    public int UserDataId { get; set; }

    [Required]
    [MaxLength(100)]
    public string? FirstName { get; set; }

    [Required]
    [MaxLength(100)]
    public string? LastName { get; set; }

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

    [Required]
    [Column(TypeName = "decimal(5,2)")]
    public decimal? Temperature { get; set; }

    [Required]
    [MaxLength(200)]
    public string? WeatherDescription { get; set; }

    [Required]
    [MaxLength(100)]
    public string? WeatherMain { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime RequestDate { get; set; }
}
