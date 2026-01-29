using E_Commerce_Simple_.Models;

namespace E_Commerce_Simple_.Interfaces
{
    public interface IAuthService
    {
        string GenerateJwtToken(User user);
        string HashPassword(string password);
        bool VerifyPassword(string password, string hash);
    }
}
