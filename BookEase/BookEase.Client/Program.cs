using BookEase.Client.Services;
using BookEase.Client.Services.ApiServices;
using CountryData.Standard;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddSingleton<CountryHelper>();
builder.Services.AddSingleton<CountryService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddSingleton<ToastService>();

builder.Services.AddHttpClient("HttpClient", client =>
{
    client.BaseAddress = new Uri(builder.Configuration.GetValue<string>("BaseApiUrl") ?? string.Empty);
    client.Timeout = TimeSpan.FromSeconds(30);
});

await builder.Build().RunAsync();
