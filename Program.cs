using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Seguros;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://segurosapi20260503175218-f9dvayh3hkg7auda.canadacentral-01.azurewebsites.net/") // <--- PON AQUÍ TU PUERTO DE LA API
});
await builder.Build().RunAsync();
