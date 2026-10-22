using Servicio2.Api.Models;

namespace Servicio2.Api.Services;

//Facturas recibidas (aprobadas o con errores). Hereda la persistencia de RepositorioJson
public class FacturaRepositorio : RepositorioJson<Factura>
{
    private readonly List<Factura> _lista = new();
    private readonly HashSet<string> _referencias = new();   // búsqueda rápida de duplicados

    public FacturaRepositorio(IWebHostEnvironment env) : base(env, "facturas.json")
    {
        CargarDesdeArchivo();
    }

    public List<Factura> Todas() { lock (Candado) return new List<Factura>(_lista); }

    public bool ExisteReferencia(string referencia) { lock (Candado) return _referencias.Contains(referencia); }

    public int ContarAprobadasDelDia(DateTime dia)
    {
        lock (Candado) return _lista.Count(f => f.Aprobada && f.FechaAutorizacion.Date == dia.Date);
    }

    public void Agregar(Factura f)
    {
        lock (Candado) { _lista.Add(f); _referencias.Add(f.Referencia); }
    }

    protected override IEnumerable<Factura> ObtenerElementos() => _lista;

    protected override void CargarElementos(IEnumerable<Factura> elementos)
    {
        foreach (var f in elementos) { _lista.Add(f); _referencias.Add(f.Referencia); }
    }

    protected override void VaciarMemoria()
    {
        _lista.Clear();
        _referencias.Clear();
    }
}
