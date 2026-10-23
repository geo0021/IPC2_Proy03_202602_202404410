using Proyecto3.Comun;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Programa1.Web.Services;

//Genera los reportes PDF de cada petición (QuestPDF, licencia Community)
public class ReportePdfService
{
    private static string Q(decimal v) => "Q " + v.ToString("N2");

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

    private static void Tabla(ColumnDescriptor col, string[] encabezados, IEnumerable<string[]> filas)
    {
        col.Item().PaddingTop(8).Table(t =>
        {
            t.ColumnsDefinition(c => { foreach (var _ in encabezados) c.RelativeColumn(); });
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
            $"NIT {r.Nit} - {r.Nombre} | Facturas {r.Tipo} | {desde} a {hasta}",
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
        Documento("Resumen de IVA por fecha y NIT", $"Fecha: {r.Fecha}", col =>
        {
            Tabla(col, new[] { "NIT", "Nombre", "IVA emitido", "IVA recibido" },
                r.Items.Select(i => new[] { i.Nit, i.Nombre, Q(i.IvaEmitido), Q(i.IvaRecibido) }));
            col.Item().PaddingTop(8).Text($"Total IVA emitido: {Q(r.TotalEmitido)}   |   Total IVA recibido: {Q(r.TotalRecibido)}").Bold();
        });

    public byte[] Rango(ResumenRangoResultado r) =>
        Documento("Resumen por rango de fechas",
            $"{r.Desde} a {r.Hasta} | Valores {(r.Modo == "sinIva" ? "sin IVA" : "totales")}", col =>
        {
            Tabla(col, new[] { "Fecha", "Valor autorizado" }, r.Items.Select(i => new[] { i.Fecha, Q(i.Valor) }));
            col.Item().PaddingTop(8).Text($"Suma del rango: {Q(r.Suma)}").Bold();
        });

    
}
