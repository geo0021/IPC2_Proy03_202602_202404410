using System.Globalization;
using Proyecto3.Comun;
using Servicio2.Api.Models;

namespace Servicio2.Api.Services;

//Arma los reportes y consultas a partir de las facturas almacenadas
public class ConsultaService
{
    private readonly FacturaRepositorio _facturas;
    private readonly RtuRepositorio _rtu;

    public ConsultaService(FacturaRepositorio facturas, RtuRepositorio rtu)
    {
        _facturas = facturas;
        _rtu = rtu;
    }

    private static string Fmt(DateTime d) => d.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

    private IEnumerable<Factura> Aprobadas(DateTime desde, DateTime hasta) =>
        _facturas.Todas().Where(f => f.Aprobada && f.Fecha.Date >= desde.Date && f.Fecha.Date <= hasta.Date);

    // Consultar contribuyente: emitidas / recibidas por NIT en un rango
    public ConsultaResultado ConsultarContribuyente(string nit, string tipo, DateTime desde, DateTime hasta)
    {
        nit = NitValidador.Normalizar(nit);
        bool emitidas = tipo.Equals("emitidas", StringComparison.OrdinalIgnoreCase);

        var lista = Aprobadas(desde, hasta)
            .Where(f => emitidas ? f.NitEmisor == nit : f.NitReceptor == nit)
            .OrderBy(f => f.Fecha).ToList();

        var res = new ConsultaResultado
        {
            Nit = nit,
            Nombre = _rtu.Obtener(nit)?.Nombre ?? "(no registrado en el RTU)",
            Tipo = emitidas ? "emitidas" : "recibidas",
            TotalFacturas = lista.Count,
            TotalFacturado = lista.Sum(f => f.Total)
        };

        foreach (var g in lista.GroupBy(f => f.Fecha.Date).OrderBy(g => g.Key))
            res.Fechas.Add(new ConsultaFecha { Fecha = Fmt(g.Key), Cantidad = g.Count(), Total = g.Sum(f => f.Total) });

        res.Facturas = lista.Select(f => new FacturaDto
        {
            Referencia = f.Referencia,
            Fecha = f.Fecha.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture),
            NitEmisor = f.NitEmisor,
            NitReceptor = f.NitReceptor,
            Valor = f.Valor,
            Iva = f.Iva,
            Total = f.Total,
            CodigoAprobacion = f.CodigoAprobacion ?? 0
        }).ToList();

        return res;
    }

    // Resumen de IVA por fecha y NIT
    public ResumenIvaResultado ResumenIva(DateTime fecha)
    {
        var lista = Aprobadas(fecha, fecha).ToList();
        var nits = lista.Select(f => f.NitEmisor)
            .Concat(lista.Select(f => f.NitReceptor))
            .Distinct().OrderBy(n => n, StringComparer.Ordinal);

        var res = new ResumenIvaResultado { Fecha = Fmt(fecha) };
        foreach (var nit in nits)
        {
            res.Items.Add(new IvaItem
            {
                Nit = nit,
                Nombre = _rtu.Obtener(nit)?.Nombre ?? "",
                IvaEmitido = lista.Where(f => f.NitEmisor == nit).Sum(f => f.Iva),
                IvaRecibido = lista.Where(f => f.NitReceptor == nit).Sum(f => f.Iva)
            });
        }
        res.TotalEmitido = res.Items.Sum(i => i.IvaEmitido);
        res.TotalRecibido = res.Items.Sum(i => i.IvaRecibido);
        return res;
    }

    // Resumen por rango de fechas (valor total o sin IVA)
    public ResumenRangoResultado ResumenRango(DateTime desde, DateTime hasta, string modo)
    {
        bool sinIva = modo.Equals("sinIva", StringComparison.OrdinalIgnoreCase);
        var res = new ResumenRangoResultado
        {
            Desde = Fmt(desde),
            Hasta = Fmt(hasta),
            Modo = sinIva ? "sinIva" : "total"
        };

        foreach (var g in Aprobadas(desde, hasta).GroupBy(f => f.Fecha.Date).OrderBy(g => g.Key))
            res.Items.Add(new RangoItem { Fecha = Fmt(g.Key), Valor = sinIva ? g.Sum(f => f.Valor) : g.Sum(f => f.Total) });

        res.Suma = res.Items.Sum(i => i.Valor);
        return res;
    }

    // Estadísticas / reporte de errores por fecha
    public List<EstadisticaFecha> Estadisticas(DateTime desde, DateTime hasta)
    {
        var todas = _facturas.Todas().Where(f => f.Fecha.Date >= desde.Date && f.Fecha.Date <= hasta.Date);
        var resultado = new List<EstadisticaFecha>();

        foreach (var g in todas.GroupBy(f => f.Fecha.Date).OrderBy(g => g.Key))
        {
            resultado.Add(new EstadisticaFecha
            {
                Fecha = Fmt(g.Key),
                TotalRecibidas = g.Count(),
                NitEmisorInvalido = g.Count(f => f.Errores.Contains(TipoError.NitEmisorInvalido)),
                NitReceptorInvalido = g.Count(f => f.Errores.Contains(TipoError.NitReceptorInvalido)),
                NitEmisorInexistente = g.Count(f => f.Errores.Contains(TipoError.NitEmisorInexistente)),
                NitReceptorInexistente = g.Count(f => f.Errores.Contains(TipoError.NitReceptorInexistente)),
                IvaMalCalculado = g.Count(f => f.Errores.Contains(TipoError.IvaMalCalculado)),
                TotalMalCalculado = g.Count(f => f.Errores.Contains(TipoError.TotalMalCalculado)),
                ReferenciaDuplicada = g.Count(f => f.Errores.Contains(TipoError.ReferenciaDuplicada)),
                SinErrores = g.Count(f => f.Aprobada),
                EmisoresDistintos = g.Select(f => f.NitEmisor).Distinct().Count(),
                ReceptoresDistintos = g.Select(f => f.NitReceptor).Distinct().Count()
            });
        }
        return resultado;
    }

    // Datos listos para graficar
    public GraficaResultado Grafica(string tipo, DateTime fecha, DateTime desde, DateTime hasta, string modo)
    {
        if (tipo.Equals("iva", StringComparison.OrdinalIgnoreCase))
        {
            var r = ResumenIva(fecha);
            return new GraficaResultado
            {
                Titulo = $"IVA emitido y recibido por NIT - {r.Fecha}",
                Etiquetas = r.Items.Select(i => i.Nit).ToList(),
                Series =
                {
                    new SerieGrafica { Nombre = "IVA emitido", Datos = r.Items.Select(i => i.IvaEmitido).ToList() },
                    new SerieGrafica { Nombre = "IVA recibido", Datos = r.Items.Select(i => i.IvaRecibido).ToList() }
                }
            };
        }

        var rg = ResumenRango(desde, hasta, modo);
        return new GraficaResultado
        {
            Titulo = $"Valor autorizado ({(rg.Modo == "sinIva" ? "sin IVA" : "total")}) del {rg.Desde} al {rg.Hasta}",
            Etiquetas = rg.Items.Select(i => i.Fecha).ToList(),
            Series = { new SerieGrafica { Nombre = rg.Modo == "sinIva" ? "Valor sin IVA" : "Valor total", Datos = rg.Items.Select(i => i.Valor).ToList() } }
        };
    }
}
