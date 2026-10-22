using System.Text;
using Microsoft.AspNetCore.Mvc;
using Servicio2.Api.Services;

namespace Servicio2.Api.Controllers;

[ApiController]
public class ProcesarController : ControllerBase
{
    private readonly ProcesadorService _procesador;

    public ProcesarController(ProcesadorService procesador) => _procesador = procesador;

    //POST /Procesar - recibe el JSON (RTU o autorizaciones) tal cual, sin modificarlo
    [HttpPost("Procesar")]
    public async Task<IActionResult> Procesar()
    {
        using var lector = new StreamReader(Request.Body, Encoding.UTF8);
        string json = await lector.ReadToEndAsync();
        try
        {
            return Ok(_procesador.Procesar(json));
        }
        catch (FormatException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    //POST /Inicializar - devuelve el sistema al estado inicial (sin datos)
    [HttpPost("Inicializar")]
    public IActionResult Inicializar()
    {
        _procesador.Inicializar();
        return Ok(new { mensaje = "Sistema inicializado: no quedan datos almacenados." });
    }
}
