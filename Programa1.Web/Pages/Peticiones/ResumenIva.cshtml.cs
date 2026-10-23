using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Programa1.Web.Services;
using Proyecto3.Comun;

namespace Programa1.Web.Pages.Peticiones;

public class ResumenIvaModel : PageModel
{
    private readonly ApiClient _api;
    private readonly ReportePdfService _pdf;

    public ResumenIvaModel(ApiClient api, ReportePdfService pdf) { _api = api; _pdf = pdf; }

    [BindProperty(SupportsGet = true)] public string? Fecha { get; set; }

    public ResumenIvaResultado? Resultado { get; set; }
    public string? Error { get; set; }

    public async Task OnGetAsync()
    {
        if (!string.IsNullOrWhiteSpace(Fecha)) await Cargar();
    }

    public async Task<IActionResult> OnGetPdfAsync()
    {
        if (string.IsNullOrWhiteSpace(Fecha)) return RedirectToPage();
        await Cargar();
        if (Resultado == null) return Page();
        return File(_pdf.Iva(Resultado), "application/pdf", "resumen_iva.pdf");
    }

    private async Task Cargar()
    {
        try { Resultado = await _api.ResumenIvaAsync(Fecha!); }
        catch (Exception ex) { Error = "No se pudo consultar el servicio: " + ex.Message; }
    }
}
