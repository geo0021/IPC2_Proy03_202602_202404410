using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Programa1.Web.Services;
using Proyecto3.Comun;

namespace Programa1.Web.Pages.Peticiones;

public class ConsultaModel : PageModel
{
    private readonly ApiClient _api;
    private readonly ReportePdfService _pdf;

    public ConsultaModel(ApiClient api, ReportePdfService pdf) { _api = api; _pdf = pdf; }

    [BindProperty(SupportsGet = true)] public string? Nit { get; set; }
    [BindProperty(SupportsGet = true)] public string Tipo { get; set; } = "emitidas";
    [BindProperty(SupportsGet = true)] public string? Desde { get; set; }
    [BindProperty(SupportsGet = true)] public string? Hasta { get; set; }

    public ConsultaResultado? Resultado { get; set; }
    public string? Error { get; set; }

    private bool Completo => !string.IsNullOrWhiteSpace(Nit) && !string.IsNullOrWhiteSpace(Desde) && !string.IsNullOrWhiteSpace(Hasta);

    public async Task OnGetAsync()
    {
        if (Completo) await Cargar();
    }

    public async Task<IActionResult> OnGetPdfAsync()
    {
        if (!Completo) return RedirectToPage();
        await Cargar();
        if (Resultado == null) return Page();
        return File(_pdf.Consulta(Resultado, Desde!, Hasta!), "application/pdf", "consulta_contribuyente.pdf");
    }

    private async Task Cargar()
    {
        try { Resultado = await _api.ConsultaAsync(Nit!, Tipo, Desde!, Hasta!); }
        catch (Exception ex) { Error = "No se pudo consultar el servicio: " + ex.Message; }
    }
}
