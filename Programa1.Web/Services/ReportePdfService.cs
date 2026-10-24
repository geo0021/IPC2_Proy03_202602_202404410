using System.Globalization;
using Proyecto3.Comun;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Programa1.Web.Services;

//Genera los reportes PDF de cada petición 
public class ReportePdfService
{
    private static string Q(decimal v) => "Q " + v.ToString("N2");

    // Convierte yyyy-MM-dd a dd/MM/yyyy; si ya viene en otro formato lo deja igual
    private static string Fmt(string fecha) =>
        DateTime.TryParseExact(fecha, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)
            ? d.ToString("dd/MM/yyyy")
            : fecha;

    private static byte[] Documento(string titulo, string subtitulo, Action<ColumnDescriptor> contenido, bool horizontal = false) =>
        Document.Create(d => d.Page(p =>
        {
            p.Size(horizontal ? PageSizes.Letter.Landscape() : PageSizes.Letter);
            p.Margin(36);
            p.DefaultTextStyle(x => x.FontSize(10));
            p.Header().Column(c =>
            {
                c.Item().Text(titulo).FontSize(16).Bold();
                c.Item().Text(subtitulo).FontColor(Colors.Grey.Darken1);
            });
            p.Content().PaddingVertical(10).Column(contenido);
            p.Footer().AlignCenter().Text(t =>
            {
                t.Span("Página ");
                t.CurrentPageNumber();
                t.Span(" de ");
                t.TotalPages();
            });
        })).GeneratePdf();

    // anchoPrimeraColumna: proporción de la primera columna respecto a las demás (1 = igual)
    private static void Tabla(ColumnDescriptor col, string[] encabezados, IEnumerable<string[]> filas, float anchoPrimeraColumna = 1f)
    {
        col.Item().PaddingTop(8).Table(t =>
        {
            t.ColumnsDefinition(c =>
            {
                for (int i = 0; i < encabezados.Length; i++)
                    c.RelativeColumn(i == 0 ? anchoPrimeraColumna : 1f);
            });
            t.Header(h =>
            {
                foreach (var e in encabezados)
                    h.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text(e).Bold();
            });
            foreach (var fila in filas)
                foreach (var v in fila)
                    t.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).Padding(4).Text(v);
        });
    }

    public byte[] Consulta(ConsultaResultado r, string desde, string hasta) =>
        Documento("Consulta de contribuyente",
            $"NIT {r.Nit} - {r.Nombre} | Facturas {r.Tipo} | {Fmt(desde)} a {Fmt(hasta)}",
            col =>
            {
                Tabla(col, new[] { "Fecha", "Facturas autorizadas", "Monto total" },
                    r.Fechas.Select(f => new[] { f.Fecha, f.Cantidad.ToString(), Q(f.Total) }));
                col.Item().PaddingTop(8).Text($"Total de facturas: {r.TotalFacturas}   |   Total facturado: {Q(r.TotalFacturado)}").Bold();
                col.Item().PaddingTop(14).Text("Listado de facturas").FontSize(12).Bold();
                Tabla(col, new[] { "Referencia", "Fecha", "Emisor", "Receptor", "Total", "Autorización" },
                    r.Facturas.Select(f => new[] { f.Referencia, f.Fecha, f.NitEmisor, f.NitReceptor, Q(f.Total), f.CodigoAprobacion.ToString() }));
            }, horizontal: true);

    public byte[] Iva(ResumenIvaResultado r) =>
        Documento("Resumen de IVA por fecha y NIT", $"Fecha: {Fmt(r.Fecha)}", col =>
        {
            Tabla(col, new[] { "NIT", "Nombre", "IVA emitido", "IVA recibido" },
                r.Items.Select(i => new[] { i.Nit, i.Nombre, Q(i.IvaEmitido), Q(i.IvaRecibido) }));
            col.Item().PaddingTop(8).Text($"Total IVA emitido: {Q(r.TotalEmitido)}   |   Total IVA recibido: {Q(r.TotalRecibido)}").Bold();
        });

    public byte[] Rango(ResumenRangoResultado r) =>
        Documento("Resumen por rango de fechas",
            $"{Fmt(r.Desde)} a {Fmt(r.Hasta)} | Valores {(r.Modo == "sinIva" ? "sin IVA" : "totales")}", col =>
        {
            Tabla(col, new[] { "Fecha", "Valor autorizado" }, r.Items.Select(i => new[] { i.Fecha, Q(i.Valor) }));
            col.Item().PaddingTop(8).Text($"Suma del rango: {Q(r.Suma)}").Bold();
        });

    public byte[] Estadisticas(List<EstadisticaFecha> lista, string desde, string hasta) =>
        Documento("Reporte de facturas recibidas y errores", $"{Fmt(desde)} a {Fmt(hasta)}", col =>
        {
            Tabla(col,
                new[] { "Fecha", "Recibidas", "Emisor inv.", "Receptor inv.", "Emisor inex.", "Receptor inex.", "IVA mal", "Total mal", "Ref. dup.", "Sin errores", "Emisores", "Receptores" },
                lista.Select(e => new[]
                {
                    e.Fecha, e.TotalRecibidas.ToString(), e.NitEmisorInvalido.ToString(), e.NitReceptorInvalido.ToString(),
                    e.NitEmisorInexistente.ToString(), e.NitReceptorInexistente.ToString(), e.IvaMalCalculado.ToString(),
                    e.TotalMalCalculado.ToString(), e.ReferenciaDuplicada.ToString(), e.SinErrores.ToString(),
                    e.EmisoresDistintos.ToString(), e.ReceptoresDistintos.ToString()
                }),
                anchoPrimeraColumna: 2f);   // evita que la fecha se parta en dos líneas
        }, horizontal: true);

    //Gráfica de barras horizontales dibujada con contenedores de QuestPDF
    public byte[] Grafica(GraficaResultado g) =>
        Documento("Gráfica", g.Titulo, col =>
        {
            string[] colores = { Colors.Blue.Medium, Colors.Orange.Medium, Colors.Green.Medium };
            decimal max = g.Series.SelectMany(s => s.Datos).DefaultIfEmpty(0).Max();

            for (int s = 0; s < g.Series.Count; s++)
                col.Item().PaddingTop(4).Text($"■ {g.Series[s].Nombre}").FontColor(colores[s % colores.Length]).Bold();

            for (int i = 0; i < g.Etiquetas.Count; i++)
            {
                col.Item().PaddingTop(8).Text(g.Etiquetas[i]).Bold();
                for (int s = 0; s < g.Series.Count; s++)
                {
                    decimal valor = g.Series[s].Datos[i];
                    float ancho = max > 0 ? (float)(valor / max) : 0f;
                    string color = colores[s % colores.Length];
                    col.Item().Row(fila =>
                    {
                        fila.RelativeItem().Row(barra =>
                        {
                            if (ancho > 0) barra.RelativeItem(ancho).Height(10).Background(color);
                            if (ancho < 1) barra.RelativeItem(1 - ancho).Height(10);
                        });
                        fila.ConstantItem(90).AlignRight().Text(Q(valor));
                    });
                }
            }
        });
}