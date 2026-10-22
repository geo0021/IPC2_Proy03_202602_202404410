using Servicio2.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:5100");

builder.Services.AddControllers();

// Singleton: los repositorios guardan los datos en memoria y en archivos JSON
builder.Services.AddSingleton<RtuRepositorio>();
builder.Services.AddSingleton<FacturaRepositorio>();
builder.Services.AddSingleton<ProcesadorService>();
builder.Services.AddSingleton<ConsultaService>();

var app = builder.Build();
app.MapControllers();
app.Run();
