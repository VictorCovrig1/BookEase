using BookEase.Client.Models;

namespace BookEase.Client.Services.ApiServices
{
    public interface IAccountService
    {
        Task<bool> LoginAsync(UserLoginData request);
        Task<bool> RegisterAsync(UserRegisterData request);
    }
}
