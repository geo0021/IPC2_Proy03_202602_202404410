using System.Text.Json;

namespace Servicio2.Api.Services;

// herencia: clase base abstracta con la lógica común de persistencia en archivos JSON
// Las clases hijas solo definen como guardan sus elementos en memoria
public abstract class RepositorioJson<T> : IRepositorio
{
    private static readonly JsonSerializerOptions Opciones = new() { WriteIndented = true };
    private readonly string _ruta;

    protected readonly object Candado = new();

    protected RepositorioJson(IWebHostEnvironment env, string nombreArchivo)
    {
        var dir = Path.Combine(env.ContentRootPath, "Data");
        Directory.CreateDirectory(dir);
        _ruta = Path.Combine(dir, nombreArchivo);
    }

    // Cada hijo decide su estructura en memoria (polimorfismo porque los métodos se sobrescriben)
    protected abstract IEnumerable<T> ObtenerElementos();
    protected abstract void CargarElementos(IEnumerable<T> elementos);
    protected abstract void VaciarMemoria();

    //Lo llama el constructor de la clase hija, cuando ya está inicializada
    protected void CargarDesdeArchivo()
    {
        if (!File.Exists(_ruta)) return;
        var lista = JsonSerializer.Deserialize<List<T>>(File.ReadAllText(_ruta));
        if (lista != null) CargarElementos(lista);
    }

    public void Guardar()
    {
        lock (Candado)
            File.WriteAllText(_ruta, JsonSerializer.Serialize(ObtenerElementos().ToList(), Opciones));
    }

    public void Limpiar()
    {
        lock (Candado)
        {
            VaciarMemoria();
            if (File.Exists(_ruta)) File.Delete(_ruta);
        }
    }
}
