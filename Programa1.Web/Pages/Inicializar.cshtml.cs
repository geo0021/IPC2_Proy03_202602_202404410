using Microsoft.AspNetCore.Mvc.RazorPages;
using Programa1.Web.Services;

namespace Programa1.Web.Pages;

public class InicializarModel : PageModel
{
    private readonly ApiClient _api;
    public InicializarModel(ApiClient api) => _api = api;

    public string? Mensaje { get; set; }
    public bool Ok { get; set; }

    public void OnGet() { }

    public async Task OnPostAsync()
    {
        try
        {
            var (ok, cuerpo) = await _api.InicializarAsync();
            Ok = ok;
            Mensaje = ok ? "Sistema inicializado correctamente." : "El servicio respondió con error: " + cuerpo;
        }
        catch (HttpRequestException ex)
        {
            Mensaje = "No se pudo conectar con el servicio: " + ex.Message;
        }
    }
}
