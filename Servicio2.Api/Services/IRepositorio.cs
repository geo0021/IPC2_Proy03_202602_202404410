namespace Servicio2.Api.Services;

// abstracción: lo único que el resto del sistema necesita saber de un repositorio
public interface IRepositorio
{
    void Guardar();
    void Limpiar();
}
