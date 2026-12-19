using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using RpgApp.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
});
builder.Services.AddScoped<GameApiClient>();

await builder.Build().RunAsync();
