using System.ComponentModel.DataAnnotations;
using APITemplate.DTOs;
using APITemplate.Interface;
using APITemplate.Models;

namespace APITemplate.Services;

public class UserService : IUserService
{
    private readonly HttpClient _httpClient;

    public UserService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<UserData>> GetUsersAsync(int skip, int limit)
    {
        var response = await _httpClient.GetFromJsonAsync<UsersResponseDto>($"users?limit={limit}&skip={skip}");

        if (response == null || response.Users == null || response.Users.Count == 0)
        {
            throw new Exception("DummyJSON returned no users.");
        }

        var users = new List<UserData>();

        foreach (var dto in response.Users)
        {
            var user = new UserData
            {
                Id = dto.Id,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Password = dto.Password,
                City = dto.Address?.City,
                State = dto.Address?.State,
                Latitude = dto.Address?.Coordinates?.Lat,
                Longitude = dto.Address?.Coordinates?.Lng
            };

            Validator.ValidateObject(user, new ValidationContext(user), true);

            users.Add(user);
        }

        return users;
    }
}
