using UserService.Models;

namespace UserService.Services
{
    public interface IUserService
    {
        Task<User?> RegisterAsync(RegisterRequest request);
        Task<string?> LoginAsync(LoginRequest request);
        Task<UserProfileResponse?> GetProfileAsync(string username);
    }
}