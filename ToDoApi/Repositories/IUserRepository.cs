using ToDoApi.Models;

namespace ToDoApi.Repositories
{
    public interface IUserRepository
    {
        Task<int> SignupAsync(User user);
        Task<User?> LoginAsync(string usernameOrEmail, string password);
    }
}
