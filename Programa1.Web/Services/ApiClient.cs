using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Proyecto3.Comun;

namespace Programa1.Web.Services;

//Único punto de comunicación HTTP del frontend con el Servicio 2, es el unico punto donde se llama a la API
public class ApiClient
{
    private static readonly JsonSerializerOptions Opciones = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _http;

    public ApiClient(HttpClient http) => _http = http;

    public async Task<(bool Ok, string Cuerpo, int Descartadas)> ProcesarAsync(string json)
    {
        var resp = await _http.PostAsync("Procesar", new StringContent(json, Encoding.UTF8, "application/json"));
        int desc = resp.Headers.TryGetValues("X-Descartadas-Formato", out var v) && int.TryParse(v.First(), out var n) ? n : 0;
        return (resp.IsSuccessStatusCode, await resp.Content.ReadAsStringAsync(), desc);
    }

    public async Task<(bool Ok, string Cuerpo)> InicializarAsync()
    {
        var resp = await _http.PostAsync("Inicializar", null);
        return (resp.IsSuccessStatusCode, await resp.Content.ReadAsStringAsync());
    }

    private async Task<T?> GetAsync<T>(string url) //hace un GET, lanza HttpRequestException con el detalle si el código no es 2xx, y convierte el JSON a la clase T de Proyecto3.Comun
    {
        var resp = await _http.GetAsync(url);
        if (!resp.IsSuccessStatusCode)
            throw new HttpRequestException($"El servicio respondió {(int)resp.StatusCode}: {await resp.Content.ReadAsStringAsync()}");
        return await resp.Content.ReadFromJsonAsync<T>(Opciones);
    }

    private static string E(string s) => Uri.EscapeDataString(s);
    
    //estos metodos de consulta arman la URL con los parámetros escapados

    public Task<ConsultaResultado?> ConsultaAsync(string nit, string tipo, string desde, string hasta) =>
        GetAsync<ConsultaResultado>($"ConsultaDatos?nit={E(nit)}&tipo={E(tipo)}&desde={E(desde)}&hasta={E(hasta)}");

    public Task<ResumenIvaResultado?> ResumenIvaAsync(string fecha) =>
        GetAsync<ResumenIvaResultado>($"ResumenIva?fecha={E(fecha)}");

    public Task<ResumenRangoResultado?> ResumenRangoAsync(string desde, string hasta, string modo) =>
        GetAsync<ResumenRangoResultado>($"ResumenRango?desde={E(desde)}&hasta={E(hasta)}&modo={E(modo)}");

    public Task<List<EstadisticaFecha>?> EstadisticasAsync(string desde, string hasta) =>
        GetAsync<List<EstadisticaFecha>>($"Estadisticas?desde={E(desde)}&hasta={E(hasta)}");

    public Task<GraficaResultado?> GraficaAsync(string tipo, string? fecha, string? desde, string? hasta, string modo) =>
        GetAsync<GraficaResultado>($"Grafica?tipo={E(tipo)}&fecha={E(fecha ?? "")}&desde={E(desde ?? "")}&hasta={E(hasta ?? "")}&modo={E(modo)}");
}
