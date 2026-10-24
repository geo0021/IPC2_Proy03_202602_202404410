using System.Globalization;

namespace Servicio2.Api.Services;

//Acepta las fechas en los formatos que puede escribir quien prueba el API (Postman, navegador)
public static class FechaParser
{
    private static readonly string[] Formatos =
    {
        "yyyy-MM-dd", "dd/MM/yyyy", "d/M/yyyy", "yyyy/MM/dd", "dd-MM-yyyy", "d-M-yyyy", "yyyyMMdd"
    };

    public static bool TryParse(string? texto, out DateTime fecha) =>
        DateTime.TryParseExact((texto ?? "").Trim(), Formatos, CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha);
}