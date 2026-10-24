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
    [JsonIgnore] public int DescartadasPorFormato { get; set; }
}

public class RespuestaAutorizaciones
{
    [JsonPropertyName("resultadoAutorizaciones")] public ResultadoAutorizaciones Resultado { get; set; } = new();
}

// DTOs de consultas (los define el estudiante) 

public class FacturaDto
{
    public string Referencia { get; set; } = "";
    public string Fecha { get; set; } = "";          // dd/MM/yyyy HH:mm
    public string NitEmisor { get; set; } = "";
    public string NitReceptor { get; set; } = "";
    public decimal Valor { get; set; }
    public decimal Iva { get; set; }
    public decimal Total { get; set; }
    public long CodigoAprobacion { get; set; }
}

public class ConsultaFecha
{
    public string Fecha { get; set; } = "";          // dd/MM/yyyy
    public int Cantidad { get; set; }
    public decimal Total { get; set; }
}

public class ConsultaResultado
{
    public string Nit { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string Tipo { get; set; } = "";           // emitidas | recibidas
    public List<ConsultaFecha> Fechas { get; set; } = new();
    public int TotalFacturas { get; set; }
    public decimal TotalFacturado { get; set; }
    public List<FacturaDto> Facturas { get; set; } = new();
}

public class IvaItem
{
    public string Nit { get; set; } = "";
    public string Nombre { get; set; } = "";
    public decimal IvaEmitido { get; set; }
    public decimal IvaRecibido { get; set; }
}

public class ResumenIvaResultado
{
    public string Fecha { get; set; } = "";
    public List<IvaItem> Items { get; set; } = new();
    public decimal TotalEmitido { get; set; }
    public decimal TotalRecibido { get; set; }
}

public class RangoItem
{
    public string Fecha { get; set; } = "";
    public decimal Valor { get; set; }
}

public class ResumenRangoResultado
{
    public string Desde { get; set; } = "";
    public string Hasta { get; set; } = "";
    public string Modo { get; set; } = "total";      // total | sinIva
    public List<RangoItem> Items { get; set; } = new();
    public decimal Suma { get; set; }
}

public class SerieGrafica
{
    public string Nombre { get; set; } = "";
    public List<decimal> Datos { get; set; } = new();
}

public class GraficaResultado
{
    public string Titulo { get; set; } = "";
    public List<string> Etiquetas { get; set; } = new();
    public List<SerieGrafica> Series { get; set; } = new();
}

public class EstadisticaFecha
{
    public string Fecha { get; set; } = "";
    public int TotalRecibidas { get; set; }
    public int NitEmisorInvalido { get; set; }
    public int NitReceptorInvalido { get; set; }
    public int NitEmisorInexistente { get; set; }
    public int NitReceptorInexistente { get; set; }
    public int IvaMalCalculado { get; set; }
    public int TotalMalCalculado { get; set; }
    public int ReferenciaDuplicada { get; set; }
    public int SinErrores { get; set; }
    public int EmisoresDistintos { get; set; }
    public int ReceptoresDistintos { get; set; }
}
