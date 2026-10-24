using System.Text;
using Microsoft.AspNetCore.Mvc;
using Servicio2.Api.Services;

namespace Servicio2.Api.Controllers;

[ApiController]
public class ProcesarController : ControllerBase
{
    private readonly ProcesadorService _procesador;

    public ProcesarController(ProcesadorService procesador) => _procesador = procesador;

    // POST /Procesar - recibe el JSON (RTU o autorizaciones) sin modificarlo.
    // Acepta Postman en cualquiera de estas formas: Body raw (JSON o texto), binary (archivo),
    // o form-data con un archivo (o con un campo de texto que contenga el JSON).
    [HttpPost("Procesar")]
    public async Task<IActionResult> Procesar()
    {
        string? json;
        try
        {
            json = await LeerMensajeAsync();
        }
        catch (InvalidDataException)
        {
            return BadRequest(new { error = "No se pudo leer el formulario enviado." });
        }

        if (string.IsNullOrWhiteSpace(json))
            return BadRequest(new { error = "El cuerpo de la petición está vacío. Envía el JSON en Body → raw (JSON), binary o form-data (archivo)." });

        try
        {
            var respuesta = _procesador.Procesar(json);
            if (respuesta is Proyecto3.Comun.RespuestaAutorizaciones a)
                Response.Headers["X-Descartadas-Formato"] = a.Resultado.DescartadasPorFormato.ToString();
            return Ok(respuesta);
        }
        catch (FormatException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>POST /Inicializar - devuelve el sistema al estado inicial (sin datos).</summary>
    [HttpPost("Inicializar")]
    public IActionResult Inicializar()
    {
        _procesador.Inicializar();
        return Ok(new { mensaje = "Sistema inicializado: no quedan datos almacenados." });
    }

    private async Task<string?> LeerMensajeAsync()
    {
        if (Request.HasFormContentType)
        {
            var form = await Request.ReadFormAsync();

            var archivo = form.Files.FirstOrDefault();
            if (archivo != null)
            {
                using var lectorArchivo = new StreamReader(archivo.OpenReadStream(), Encoding.UTF8);
                return await lectorArchivo.ReadToEndAsync();
            }

            foreach (var campo in form)
            {
                string valor = campo.Value.ToString();
                if (valor.TrimStart().StartsWith('[')) return valor;
            }
            return null;
        }

        using var lector = new StreamReader(Request.Body, Encoding.UTF8);
        return await lector.ReadToEndAsync();
    }
}