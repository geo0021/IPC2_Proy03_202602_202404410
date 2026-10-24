using System.Text.RegularExpressions;

namespace Servicio2.Api.Services;

//Validación de NIT según el algoritmo del enunciado
public static class NitValidador
{
    // Cuerpo: de 1 a 20 dígitos. Último carácter: dígito verificador (0-9 o K)
    private static readonly Regex Formato = new(@"^(\d{1,20})([0-9K])$", RegexOptions.Compiled);

    //quita espacios y pasa a mayúsculas (para aceptar k minúscula)
    public static string Normalizar(string? nit) => (nit ?? "").Trim().ToUpperInvariant(); 

    public static bool EsValido(string? nit)
    {
        var m = Formato.Match(Normalizar(nit));
        if (!m.Success) return false;

        string cuerpo = m.Groups[1].Value;
        char verificador = m.Groups[2].Value[0];

        // El verificador es la posición 1 (se excluye). El dígito más a la derecha del 
        // cuerpo es la posición 2 y el más a la izquierda la posición (largo + 1)
        int suma = 0;
        int posicion = cuerpo.Length + 1;
        foreach (char c in cuerpo)
        {
            suma += (c - '0') * posicion;
            posicion--;
        }

        int resultado = (11 - (suma % 11)) % 11;
        char esperado = resultado == 10 ? 'K' : (char)('0' + resultado);
        return verificador == esperado;
    }
}
