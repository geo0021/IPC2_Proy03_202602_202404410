using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Programa1.Web.Services;
using Proyecto3.Comun;

namespace Programa1.Web.Pages;

// Resultado de enviar un archivo, ya interpretado para mostrarlo con tarjetas y tablas
public class ResultadoEnvio
{
    public string Archivo { get; init; } = "";
    public bool Ok { get; init; }
    public string Contenido { get; init; } = "";        // mensaje enviado (para el detalle desplegable)
    public string RespuestaJson { get; init; } = "";    // respuesta cruda (para el detalle desplegable)
    public RespuestaRtu? Rtu { get; init; }
    public RespuestaAutorizaciones? Autorizaciones { get; init; }
    public string? MensajeError { get; init; }
    public int Descartadas { get; init; }
}

public class EnviarModel : PageModel
{
    private static readonly JsonSerializerOptions Bonito = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };
    private readonly ApiClient _api;

    public EnviarModel(ApiClient api) => _api = api;

    [BindProperty] public List<IFormFile> Archivos { get; set; } = new();
    public List<ResultadoEnvio> Resultados { get; set; } = new();
    public string? Error { get; set; }

    public void OnGet() { }

    public async Task OnPostAsync()
    {
        if (Archivos.Count == 0) { Error = "Selecciona al menos un archivo."; return; }

        // Se leen todos primero para poder enviar el RTU antes que las autorizaciones
        var leidos = new List<(string Nombre, string Texto, bool EsRtu)>();
        foreach (var archivo in Archivos)
        {
            using var lector = new StreamReader(archivo.OpenReadStream(), Encoding.UTF8);
            string texto = await lector.ReadToEndAsync();
            leidos.Add((archivo.FileName, texto, EsRtu(texto)));
        }

        foreach (var a in leidos.OrderBy(x => x.EsRtu ? 0 : 1))   // OrderBy es estable
        {
            try
            {
                var (ok, cuerpo, desc) = await _api.ProcesarAsync(a.Texto);
                Resultados.Add(Construir(a.Nombre, a.Texto, ok, cuerpo, desc));
            }
            catch (HttpRequestException ex)
            {
                Error = $"No se pudo conectar con el servicio: {ex.Message}";
                break;
            }
        }
    }

    private static bool EsRtu(string texto)
    {
        try
        {
            using var doc = JsonDocument.Parse(texto);
            var raiz = doc.RootElement;
            return raiz.ValueKind == JsonValueKind.Array && raiz.GetArrayLength() > 0
                   && raiz[0].ValueKind == JsonValueKind.Object && raiz[0].TryGetProperty("NIT", out _);
        }
        catch (JsonException) { return false; }
    }

    private static ResultadoEnvio Construir(string nombre, string enviado, bool ok, string cuerpo, int descartadas)
    {
        RespuestaRtu? rtu = null;
        RespuestaAutorizaciones? aut = null;
        string? error = null;

        if (ok)
        {
            try
            {
                using var doc = JsonDocument.Parse(cuerpo);
                var raiz = doc.RootElement;
                if (raiz.TryGetProperty("CONTRIBUYENTES_NUEVOS", out _)) rtu = raiz.Deserialize<RespuestaRtu>();
                else if (raiz.TryGetProperty("resultadoAutorizaciones", out _)) aut = raiz.Deserialize<RespuestaAutorizaciones>();
            }
            catch (JsonException) { /* se mostrará solo el JSON crudo */ }
        }
        else
        {
            error = ExtraerError(cuerpo);
        }

        return new ResultadoEnvio
        {
            Archivo = nombre,
            Ok = ok,
            Descartadas = descartadas,
            Contenido = Recortar(enviado),
            RespuestaJson = Formatear(cuerpo),
            Rtu = rtu,
            Autorizaciones = aut,
            MensajeError = error
        };
    }

    private static string ExtraerError(string cuerpo)
    {
        try
        {
            using var doc = JsonDocument.Parse(cuerpo);
            if (doc.RootElement.TryGetProperty("error", out var e)) return e.GetString() ?? cuerpo;
        }
        catch (JsonException) { }
        return cuerpo;
    }

    private static string Recortar(string s) => s.Length <= 6000 ? s : s[..6000] + "\n... (recortado)";

    private static string Formatear(string json)
    {
        try { return JsonSerializer.Serialize(JsonDocument.Parse(json).RootElement, Bonito); }
        catch (JsonException) { return json; }
    }
}