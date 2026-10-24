namespace Servicio2.Api.Services;

// abstracción: lo único que el resto del sistema necesita saber de un repositorio
//ProcesadorService.Inicializar() recorre un arreglo de IRepositorio y llama Limpiar() en cada uno sin importar de qué tipo sea
public interface IRepositorio
{
    void Guardar();
    void Limpiar();
}
