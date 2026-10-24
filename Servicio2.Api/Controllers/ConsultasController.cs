using Microsoft.AspNetCore.Mvc;
using Servicio2.Api.Services;

namespace Servicio2.Api.Controllers;

// Endpoints GET. Las fechas se aceptan como yyyy-MM-dd o dd/MM/yyyy
// Si falta o es inválido un parámetro se responde 400 con un mensaje claro
[ApiController]
public class ConsultasController : ControllerBase
{
    private readonly ConsultaService _consultas;

    public ConsultasController(ConsultaService consultas) => _consultas = consultas;

    //GET / - comprobación rápida de que el servicio está arriba
    [HttpGet("/")]
    public IActionResult Raiz() => Ok(new
    {
        servicio = "Servicio 2 - API de autorización de DTE (SAT)",
        endpoints = new[]
        {
            "POST /Procesar", "POST /Inicializar", "GET /ConsultaDatos", "GET /ResumenIva",
            "GET /ResumenRango", "GET /Estadisticas", "GET /Grafica"
        }
    });

    [HttpGet("ConsultaDatos")] //el parametro tipo acepta emitidas/recibidas
    public IActionResult ConsultaDatos([FromQuery] string? nit, [FromQuery] string? desde,
                                       [FromQuery] string? hasta, [FromQuery] string tipo = "emitidas")
    {
        if (string.IsNullOrWhiteSpace(nit)) return BadRequest(new { error = "El parámetro 'nit' es obligatorio." });
        if (!TryFecha(desde, "desde", out var d, out var errorDesde)) return errorDesde!;
        if (!TryFecha(hasta, "hasta", out var h, out var errorHasta)) return errorHasta!;
        if (d > h) return BadRequest(new { error = "El rango de fechas es inválido: 'desde' es mayor que 'hasta'." });

        string tipoNormalizado;
        if (tipo.StartsWith("emit", StringComparison.OrdinalIgnoreCase)) tipoNormalizado = "emitidas";
        else if (tipo.StartsWith("recib", StringComparison.OrdinalIgnoreCase)) tipoNormalizado = "recibidas";
        else return BadRequest(new { error = "El parámetro 'tipo' debe ser 'emitidas' o 'recibidas'." });

        return Ok(_consultas.ConsultarContribuyente(nit, tipoNormalizado, d, h));
    }

    [HttpGet("ResumenIva")]
    public IActionResult ResumenIva([FromQuery] string? fecha)
    {
        if (!TryFecha(fecha, "fecha", out var f, out var error)) return error!;
        return Ok(_consultas.ResumenIva(f));
    }

    [HttpGet("ResumenRango")]
    public IActionResult ResumenRango([FromQuery] string? desde, [FromQuery] string? hasta, [FromQuery] string modo = "total")
    {
        if (!TryFecha(desde, "desde", out var d, out var errorDesde)) return errorDesde!;
        if (!TryFecha(hasta, "hasta", out var h, out var errorHasta)) return errorHasta!;
        if (d > h) return BadRequest(new { error = "El rango de fechas es inválido: 'desde' es mayor que 'hasta'." });
        if (!TryModo(modo, out var modoNormalizado)) return ModoInvalido(); //modo = total o sinIva
        return Ok(_consultas.ResumenRango(d, h, modoNormalizado));
    }

    [HttpGet("Estadisticas")]
    public IActionResult Estadisticas([FromQuery] string? desde, [FromQuery] string? hasta)
    {
        if (!TryFecha(desde, "desde", out var d, out var errorDesde)) return errorDesde!;
        if (!TryFecha(hasta, "hasta", out var h, out var errorHasta)) return errorHasta!;
        if (d > h) return BadRequest(new { error = "El rango de fechas es inválido: 'desde' es mayor que 'hasta'." });
        return Ok(_consultas.Estadisticas(d, h));
    }

    [HttpGet("Grafica")]
    public IActionResult Grafica([FromQuery] string? tipo, [FromQuery] string? fecha, [FromQuery] string? desde,
                                 [FromQuery] string? hasta, [FromQuery] string modo = "total")
    {
        if (!TryModo(modo, out var modoNormalizado)) return ModoInvalido();

        if (string.Equals(tipo, "iva", StringComparison.OrdinalIgnoreCase))
        {
            if (!TryFecha(fecha, "fecha", out var f, out var error)) return error!;
            return Ok(_consultas.Grafica("iva", f, default, default, modoNormalizado));
        }

        if (string.Equals(tipo, "rango", StringComparison.OrdinalIgnoreCase))
        {
            if (!TryFecha(desde, "desde", out var d, out var errorDesde)) return errorDesde!;
            if (!TryFecha(hasta, "hasta", out var h, out var errorHasta)) return errorHasta!;
            if (d > h) return BadRequest(new { error = "El rango de fechas es inválido: 'desde' es mayor que 'hasta'." });
            return Ok(_consultas.Grafica("rango", default, d, h, modoNormalizado));
        }

        return BadRequest(new { error = "El parámetro 'tipo' debe ser 'iva' o 'rango'." });
    }

    // metodos auxiliares
    //TryFecha usa FechaParser y arma el 400 si falla
    private bool TryFecha(string? texto, string nombre, out DateTime fecha, out IActionResult? error)
    {
        if (FechaParser.TryParse(texto, out fecha)) { error = null; return true; }
        error = BadRequest(new { error = $"El parámetro '{nombre}' es obligatorio y debe tener formato yyyy-MM-dd o dd/MM/yyyy." });
        return false;
    }

    //TryModo normaliza total/sinIva, tolerando sin_iva o mayúsculas
    private static bool TryModo(string? modo, out string normalizado)
    {
        string m = (modo ?? "").Trim().Replace("_", "").ToLowerInvariant();
        if (m == "total") { normalizado = "total"; return true; }
        if (m == "siniva") { normalizado = "sinIva"; return true; }
        normalizado = "";
        return false;
    }

    private IActionResult ModoInvalido() => //ModoInvalido también valida que desde no sea mayor que hasta
        BadRequest(new { error = "El parámetro 'modo' debe ser 'total' o 'sinIva'." });
}