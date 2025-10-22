using BookEase.Client.Models;
using System.Text;
using System.Text.Json;

namespace BookEase.Client.Services.ApiServices
{
    public class AccountService(HttpClient httpClient) : IAccountService
    {
        public async Task<bool> LoginAsync(UserLoginData request)
        {
            var jsonRequest = JsonSerializer.Serialize(request);
            using var jsonContent = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

            return (await httpClient.PostAsync("login", jsonContent)).IsSuccessStatusCode;
        }

        public async Task<bool> RegisterAsync(UserRegisterData request)
        {
            var jsonRequest = JsonSerializer.Serialize(request);
            using var jsonContent = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

            return (await httpClient.PostAsync("register", jsonContent)).IsSuccessStatusCode;
        }
    }
}
