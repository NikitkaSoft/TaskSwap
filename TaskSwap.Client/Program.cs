using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using TaskSwap.Client;
using TaskSwap.Client.Services;
using Blazored.LocalStorage;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// API client
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("https://localhost:7001/") });
builder.Services.AddScoped<ApiService>();
builder.Services.AddScoped<AuthService>();

// Local storage
builder.Services.AddBlazoredLocalStorage();

await builder.Build().RunAsync();