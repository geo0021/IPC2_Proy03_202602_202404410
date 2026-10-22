using Microsoft.AspNetCore.Mvc;
using Servicio2.Api.Services;

namespace Servicio2.Api.Controllers;

//Endpoints GET. Las fechas llegan en formato ISO: yyyy-MM-dd
[ApiController]
public class ConsultasController : ControllerBase
{
    private readonly ConsultaService _consultas;

    public ConsultasController(ConsultaService consultas) => _consultas = consultas;

    [HttpGet("ConsultaDatos")]
    public IActionResult ConsultaDatos([FromQuery] string nit, [FromQuery] DateTime desde,
                                       [FromQuery] DateTime hasta, [FromQuery] string tipo = "emitidas")
    {
        if (desde > hasta) return BadRequest(new { error = "El rango de fechas es inválido." });
        return Ok(_consultas.ConsultarContribuyente(nit, tipo, desde, hasta));
    }

    [HttpGet("ResumenIva")]
    public IActionResult ResumenIva([FromQuery] DateTime fecha) => Ok(_consultas.ResumenIva(fecha));

    [HttpGet("ResumenRango")]
    public IActionResult ResumenRango([FromQuery] DateTime desde, [FromQuery] DateTime hasta,
                                      [FromQuery] string modo = "total")
    {
        if (desde > hasta) return BadRequest(new { error = "El rango de fechas es inválido." });
        return Ok(_consultas.ResumenRango(desde, hasta, modo));
    }

    [HttpGet("Estadisticas")]
    public IActionResult Estadisticas([FromQuery] DateTime desde, [FromQuery] DateTime hasta)
    {
        if (desde > hasta) return BadRequest(new { error = "El rango de fechas es inválido." });
        return Ok(_consultas.Estadisticas(desde, hasta));
    }

    [HttpGet("Grafica")]
    public IActionResult Grafica([FromQuery] string tipo, [FromQuery] DateTime? fecha,
                                 [FromQuery] DateTime? desde, [FromQuery] DateTime? hasta,
                                 [FromQuery] string modo = "total")
    {
        if (tipo.Equals("iva", StringComparison.OrdinalIgnoreCase))
        {
            if (fecha == null) return BadRequest(new { error = "Para la gráfica de IVA se requiere 'fecha'." });
        }
        else if (desde == null || hasta == null || desde > hasta)
        {
            return BadRequest(new { error = "Para la gráfica de rango se requiere 'desde' y 'hasta' válidos." });
        }
        return Ok(_consultas.Grafica(tipo, fecha ?? default, desde ?? default, hasta ?? default, modo));
    }
}
