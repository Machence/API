using APITemplate.Models;

namespace APITemplate.Interface;

public interface IUserService
{
    Task<List<UserData>> GetUsersAsync(int skip, int limit);
}
