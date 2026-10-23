using Programa1.Web.Services;
using QuestPDF.Infrastructure;

QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5200");

builder.Services.AddRazorPages();

// Cliente HTTP tipado hacia el Servicio 2 (API)
builder.Services.AddHttpClient<ApiClient>(c =>
{
    c.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]!.TrimEnd('/') + "/");
    c.Timeout = TimeSpan.FromMinutes(5);
});
builder.Services.AddSingleton<ReportePdfService>();

var app = builder.Build();
app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();
app.Run();
