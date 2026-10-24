using Servicio2.Api.Models;

namespace Servicio2.Api.Services;

//RTU en memoria (diccionario por NIT). Hereda la persistencia de RepositorioJson
public class RtuRepositorio : RepositorioJson<Contribuyente>
{
    //Guarda el RTU en un Dictionary<string, Contribuyente> (la llave es el NIT, así buscar es inmediato)
    private readonly Dictionary<string, Contribuyente> _datos = new();

    public RtuRepositorio(IWebHostEnvironment env) : base(env, "rtu.json")
    {
        CargarDesdeArchivo();
    }

    //verifica si existe, si está el nit en el rtu
    public bool Existe(string nit) { lock (Candado) return _datos.ContainsKey(nit); }

    public Contribuyente? Obtener(string nit) //devuelve el contribuyente o null
    {
        lock (Candado) return _datos.TryGetValue(nit, out var c) ? c : null;
    }

    // crea o actualiza, true si el contribuyente es nuevo, false si se actualizó
    public bool Upsert(string nit, string nombre)
    {
        lock (Candado)
        {
            bool nuevo = !_datos.ContainsKey(nit);
            _datos[nit] = new Contribuyente { Nit = nit, Nombre = nombre };
            return nuevo;
        }
    }

    protected override IEnumerable<Contribuyente> ObtenerElementos() => _datos.Values;

    protected override void CargarElementos(IEnumerable<Contribuyente> elementos)
    {
        foreach (var c in elementos) _datos[c.Nit] = c;
    }

    protected override void VaciarMemoria() => _datos.Clear();
}
