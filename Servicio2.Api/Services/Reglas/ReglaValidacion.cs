using Servicio2.Api.Models;

namespace Servicio2.Api.Services.Reglas;

// abstracción: una regla de validación de una factura. No dice como se valida, solo el contrato
//cada regla concreta hereda de aquí y sobrescribe Falla() (polimorfismo)
public abstract class ReglaValidacion
{
    public abstract string Codigo { get; }

    protected abstract bool Falla(Factura factura);

    //Método común: si la regla falla, registra el error en la factura
    public void Aplicar(Factura factura)
    {
        if (Falla(factura)) factura.AgregarError(Codigo);
    }
}

//Herencia de varios niveles pq lógica común de "NIT inválido" para emisor y receptor
public abstract class ReglaNitInvalido : ReglaValidacion
{
    protected abstract string ObtenerNit(Factura factura);

    protected override bool Falla(Factura factura) => !NitValidador.EsValido(ObtenerNit(factura));
}

//Lógica común de "NIT inexistente" (solo aplica si el NIT es válido)
public abstract class ReglaNitInexistente : ReglaValidacion
{
    private readonly RtuRepositorio _rtu;

    protected ReglaNitInexistente(RtuRepositorio rtu) => _rtu = rtu;

    protected abstract string ObtenerNit(Factura factura);

    protected override bool Falla(Factura factura)
    {
        string nit = ObtenerNit(factura);
        return NitValidador.EsValido(nit) && !_rtu.Existe(nit);
    }
}
