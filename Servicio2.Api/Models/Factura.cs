using System.Text.Json.Serialization;

namespace Servicio2.Api.Models;

//Códigos de error que puede tener una factura recibida
public static class TipoError
{
    public const string NitEmisorInvalido = "NIT_EMISOR_INVALIDO";
    public const string NitReceptorInvalido = "NIT_RECEPTOR_INVALIDO";
    public const string NitEmisorInexistente = "NIT_EMISOR_INEXISTENTE";
    public const string NitReceptorInexistente = "NIT_RECEPTOR_INEXISTENTE";
    public const string IvaMalCalculado = "IVA_MAL_CALCULADO";
    public const string TotalMalCalculado = "TOTAL_MAL_CALCULADO";
    public const string ReferenciaDuplicada = "REFERENCIA_DUPLICADA";
}

// Factura (DTE) recibida. Solo se guarda la información útil.
// encapsulamiento: los errores, el código de aprobación y la fecha de autorización no se pueden modificar desde fuera, solo mediante AgregarError() y Aprobar()
public class Factura
{
    private List<string> _errores = new();

    public string Referencia { get; set; } = "";
    public DateTime Fecha { get; set; }                 // fecha/hora de la factura (TIEMPO)
    public string NitEmisor { get; set; } = "";
    public string NitReceptor { get; set; } = "";
    public decimal Valor { get; set; }
    public decimal Iva { get; set; }
    public decimal Total { get; set; }

    // Solo lectura hacia afuera (el setter privado lo usa únicamente el deserializador JSON)
    [JsonInclude]
    public IReadOnlyList<string> Errores
    {
        get => _errores;
        private set => _errores = value.ToList();
    }

    [JsonInclude] public long? CodigoAprobacion { get; private set; }
    [JsonInclude] public DateTime FechaAutorizacion { get; private set; }   // día en que se autorizó

    [JsonIgnore] public bool Aprobada => _errores.Count == 0;

    public bool TieneError(string codigo) => _errores.Contains(codigo);

    public void AgregarError(string codigo)
    {
        if (!_errores.Contains(codigo)) _errores.Add(codigo);
    }

    public void Aprobar(long codigo, DateTime diaAutorizacion)
    {
        CodigoAprobacion = codigo;
        FechaAutorizacion = diaAutorizacion;
    }
}
