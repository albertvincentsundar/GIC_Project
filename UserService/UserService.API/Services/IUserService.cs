using UserService.Domain;

namespace UserService.Application;

public interface IUserService
{
    IEnumerable<User> GetAll();
    User? GetById(Guid id);
    Task<User> Create(User user);
  
}