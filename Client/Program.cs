using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Radzen;
using SmartClinic.Client;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.Services.AddRadzenComponents();
builder.Services.AddRadzenCookieThemeService(options =>
{
    options.Name = "SmartClinicTheme";
    options.Duration = TimeSpan.FromDays(365);
});
builder.Services.AddTransient(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<SmartClinic.Client.SmartClinicDBService>();
builder.Services.AddAuthorizationCore();
builder.Services.AddHttpClient("SmartClinic.Server", client => client.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress));
builder.Services.AddTransient(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("SmartClinic.Server"));
builder.Services.AddScoped<SmartClinic.Client.SecurityService>();
builder.Services.AddScoped<AuthenticationStateProvider, SmartClinic.Client.ApplicationAuthenticationStateProvider>();
var host = builder.Build();
await host.RunAsync();