using Recipe.API.Entities;

namespace Recipe.API.Services
{
    public interface IUserService
    {
        Task<User?> ValidateUserAsync(string username, string password);
        Task<User?> GetUserByUsernameAsync(string username);
        Task<User> CreateUserAsync(string username, string password, string firstName, string lastName, string email, string role = "User");
        string HashPassword(string password);
        bool VerifyPassword(string password, string hash);
    }
}
