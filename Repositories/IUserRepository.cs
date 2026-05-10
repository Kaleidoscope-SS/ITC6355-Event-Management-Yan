using EventManagement.Models;

namespace EventManagement.Repositories;

public interface IUserRepository
{
    Task<User?> FindByUsernameAsync(string username);
    Task<User?> FindByIdAsync(int id);
    Task<bool> UsernameExistsAsync(string username);
    Task AddAsync(User user);
}
