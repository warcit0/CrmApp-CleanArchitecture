using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using CrmFrontend;
using CrmFrontend.Services;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5175/api/";
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(apiBaseUrl) });

builder.Services.AddScoped<IEmpresaService, EmpresaService>();
builder.Services.AddScoped<IContactoService, ContactoService>();
builder.Services.AddScoped<IActividadService, ActividadService>();
builder.Services.AddMudServices();

await builder.Build().RunAsync();
