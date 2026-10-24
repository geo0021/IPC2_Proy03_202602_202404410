//contiene solo clases de datos que describen los mensajes json de respuesta para que el backend y frontend usen los mismos
//nombres de campo, no hay lógica ni comunicación pq la comunicación se hace solo por HTTP 

using System.Text.Json.Serialization;

namespace Proyecto3.Comun;

public class RespuestaRtu //Respuesta a una actualización del RTU
{
    [JsonPropertyName("CONTRIBUYENTES_NUEVOS")] public int ContribuyentesNuevos { get; set; }
    [JsonPropertyName("CONTRIBUYENTES_ACTUALIZADOS")] public int ContribuyentesActualizados { get; set; }
    [JsonPropertyName("NITS_INVALIDOS")] public int NitsInvalidos { get; set; }
}

public class DetalleAprobacion //Una factura aprobada
{
    [JsonPropertyName("referencia")] public string Referencia { get; set; } = "";
    [JsonPropertyName("codigoAprobacion")] public long CodigoAprobacion { get; set; }
}

public class ResultadoAutorizaciones //Resumen del procesamiento de autorizaciones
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

// DTOs de consultas

public class FacturaDto //Una factura aprobada en un listado (referencia, fecha, NIT emisor/receptor, valor, IVA etc)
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

public class ConsultaFecha //Una fila de la consulta de contribuyente: fecha, cantidad de facturas, total
{
    public string Fecha { get; set; } = "";          // dd/MM/yyyy
    public int Cantidad { get; set; }
    public decimal Total { get; set; }
}

public class ConsultaResultado //Resultado completo de /ConsultaDatos: NIT, nombre, tipo, lista de ConsultaFecha etc
{
    public string Nit { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string Tipo { get; set; } = "";           // emitidas | recibidas
    public List<ConsultaFecha> Fechas { get; set; } = new();
    public int TotalFacturas { get; set; }
    public decimal TotalFacturado { get; set; }
    public List<FacturaDto> Facturas { get; set; } = new();
}

public class IvaItem //Una fila del resumen de IVA: NIT, nombre, IVA emitido, IVA recibido
{
    public string Nit { get; set; } = "";
    public string Nombre { get; set; } = "";
    public decimal IvaEmitido { get; set; }
    public decimal IvaRecibido { get; set; }
}

public class ResumenIvaResultado //Resultado de /ResumenIva: fecha, lista de IvaItem, totales
{
    public string Fecha { get; set; } = "";
    public List<IvaItem> Items { get; set; } = new();
    public decimal TotalEmitido { get; set; }
    public decimal TotalRecibido { get; set; }
}

public class RangoItem //Una fila del resumen por rango: fecha y valor
{
    public string Fecha { get; set; } = "";
    public decimal Valor { get; set; }
}

public class ResumenRangoResultado //Resultado de /ResumenRango: desde, hasta, modo (total/sinIva), lista y suma
{
    public string Desde { get; set; } = "";
    public string Hasta { get; set; } = "";
    public string Modo { get; set; } = "total";      // total | sinIva
    public List<RangoItem> Items { get; set; } = new();
    public decimal Suma { get; set; }
}

public class SerieGrafica //Una serie de datos para una gráfica: nombre y lista de valores
{
    public string Nombre { get; set; } = "";
    public List<decimal> Datos { get; set; } = new();
}

public class GraficaResultado //Datos listos para graficar: título, etiquetas y series
{
    public string Titulo { get; set; } = "";
    public List<string> Etiquetas { get; set; } = new();
    public List<SerieGrafica> Series { get; set; } = new();
}

public class EstadisticaFecha //Reporte por fecha: total recibidas, un contador por cada tipo de error, sin errores, emisores y receptores distintos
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
