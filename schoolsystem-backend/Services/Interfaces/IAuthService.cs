using schoolproject.Models;

namespace schoolproject.Services.Interfaces
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterModel model);
        Task<AuthResponse> LoginAsync(LoginModel model);
    }
}
