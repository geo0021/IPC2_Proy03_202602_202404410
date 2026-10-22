using System.Text.Json.Serialization;

namespace Proyecto3.Comun;

public class RespuestaRtu
{
    [JsonPropertyName("CONTRIBUYENTES_NUEVOS")] public int ContribuyentesNuevos { get; set; }
    [JsonPropertyName("CONTRIBUYENTES_ACTUALIZADOS")] public int ContribuyentesActualizados { get; set; }
    [JsonPropertyName("NITS_INVALIDOS")] public int NitsInvalidos { get; set; }
}

public class DetalleAprobacion
{
    [JsonPropertyName("referencia")] public string Referencia { get; set; } = "";
    [JsonPropertyName("codigoAprobacion")] public long CodigoAprobacion { get; set; }
}

public class ResultadoAutorizaciones
{
    [JsonPropertyName("cantidadAutorizacionesAprobadas")] public int CantidadAutorizacionesAprobadas { get; set; }
    [JsonPropertyName("cantidadAutorizacionesRechazadasPorNitEmisorInexistente")] public int CantidadRechazadasPorNitEmisorInexistente { get; set; }
    [JsonPropertyName("cantidadAutorizacionesRechazadasPorNitReceptorInexistente")] public int CantidadRechazadasPorNitReceptorInexistente { get; set; }
    [JsonPropertyName("detalleAprobaciones")] public List<DetalleAprobacion> DetalleAprobaciones { get; set; } = new();
}

public class RespuestaAutorizaciones
{
    [JsonPropertyName("resultadoAutorizaciones")] public ResultadoAutorizaciones Resultado { get; set; } = new();
}