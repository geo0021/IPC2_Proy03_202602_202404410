namespace Servicio2.Api.Models;

//Registro del RTU (Registro Tributario Unificado), solo hay dos propiedades nit y nombre xd
public class Contribuyente
{
    public string Nit { get; set; } = "";
    public string Nombre { get; set; } = "";
}
