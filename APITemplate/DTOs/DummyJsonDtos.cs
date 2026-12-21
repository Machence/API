namespace APITemplate.DTOs;

public class UsersResponseDto
{
    public List<UserDto>? Users { get; set; }
}

public class UserDto
{
    public int Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
    public AddressDto? Address { get; set; }
}

public class AddressDto
{
    public string? City { get; set; }
    public string? State { get; set; }
    public CoordinatesDto? Coordinates { get; set; }
}

public class CoordinatesDto
{
    public decimal? Lat { get; set; }
    public decimal? Lng { get; set; }
}
