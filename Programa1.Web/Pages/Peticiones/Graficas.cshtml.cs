using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Programa1.Web.Services;
using Proyecto3.Comun;

namespace Programa1.Web.Pages.Peticiones;

public class GraficasModel : PageModel
{
    private readonly ApiClient _api;
    private readonly ReportePdfService _pdf;

    public GraficasModel(ApiClient api, ReportePdfService pdf) { _api = api; _pdf = pdf; }

    [BindProperty(SupportsGet = true)] public string Tipo { get; set; } = "iva";
    [BindProperty(SupportsGet = true)] public string? Fecha { get; set; }
    [BindProperty(SupportsGet = true)] public string? Desde { get; set; }
    [BindProperty(SupportsGet = true)] public string? Hasta { get; set; }
    [BindProperty(SupportsGet = true)] public string Modo { get; set; } = "total";

    public GraficaResultado? Grafica { get; set; }
    public string GraficaJson { get; set; } = "null";
    public string? Error { get; set; }

    private bool Completo => Tipo == "iva"
        ? !string.IsNullOrWhiteSpace(Fecha)
        : !string.IsNullOrWhiteSpace(Desde) && !string.IsNullOrWhiteSpace(Hasta);

    public async Task OnGetAsync()
    {
        if (Completo) await Cargar();
    }

    public async Task<IActionResult> OnGetPdfAsync()
    {
        if (!Completo) return RedirectToPage();
        await Cargar();
        if (Grafica == null) return Page();
        return File(_pdf.Grafica(Grafica), "application/pdf", "grafica.pdf");
    }

    private async Task Cargar()
    {
        try
        {
            Grafica = await _api.GraficaAsync(Tipo, Fecha, Desde, Hasta, Modo);
            // camelCase y con los caracteres < > & escapados (seguro dentro de <script>)
            GraficaJson = JsonSerializer.Serialize(Grafica, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        }
        catch (Exception ex) { Error = "No se pudo consultar el servicio: " + ex.Message; }
    }
}
