using Store.Application.Interfaces;
using Store.Domain.Entities;

namespace Store.Application.Services;

public class UserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<User> RegisterUserAsync(string name, string email)
    {
        var existing = await _userRepository.GetByEmailAsync(email);
        if (existing != null)
            throw new Exception("User already exists");

        var user = new User
        {
            Name = name,
            Email = email,
            RegisteredAt = DateTime.UtcNow
        };

        await _userRepository.AddAsync(user);
        return user;
    }

    public async Task<User?> GetUserProfileAsync(int userId)
    {
        return await _userRepository.GetByIdAsync(userId);
    }
}
