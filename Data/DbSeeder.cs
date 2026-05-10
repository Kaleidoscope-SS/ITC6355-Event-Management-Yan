using EventManagement.Models;
using EventManagement.Repositories;
using Microsoft.AspNetCore.Identity;

namespace EventManagement.Data;

/// <summary>
/// Seeds a default user on first run so the app is usable out of the box.
/// Default credentials are documented in README.md.
/// </summary>
public static class DbSeeder
{
    public const string DefaultUsername = "admin";
    public const string DefaultPassword = "Admin@123";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var users = services.GetRequiredService<IUserRepository>();
        if (await users.UsernameExistsAsync(DefaultUsername)) return;

        var hasher = services.GetRequiredService<IPasswordHasher<User>>();
        var admin = new User { Username = DefaultUsername };
        admin.PasswordHash = hasher.HashPassword(admin, DefaultPassword);
        await users.AddAsync(admin);
    }
}
