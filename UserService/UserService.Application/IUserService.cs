using UserService.Domain;

namespace UserService.Application;

public interface IUserService
{
    Task<User> CreateUserAsync(User user);
    Task<User?> GetUserAsync(Guid id);
}