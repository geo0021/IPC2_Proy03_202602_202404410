using Servicio2.Api.Models;

namespace Servicio2.Api.Services.Reglas;

public class NitEmisorInvalidoRegla : ReglaNitInvalido //hereda de ReglaNitInvalido, falla cuando el NIT emisor no cumple regex/dígito verificador
{
    public override string Codigo => TipoError.NitEmisorInvalido;
    protected override string ObtenerNit(Factura f) => f.NitEmisor;
}

public class NitReceptorInvalidoRegla : ReglaNitInvalido //falla cuando el NIT receptor no lo cumple
{
    public override string Codigo => TipoError.NitReceptorInvalido;
    protected override string ObtenerNit(Factura f) => f.NitReceptor;
}

public class NitEmisorInexistenteRegla : ReglaNitInexistente //falla cuando el NIT emisor es válido pero no está en el RTU
{
    public NitEmisorInexistenteRegla(RtuRepositorio rtu) : base(rtu) { }
    public override string Codigo => TipoError.NitEmisorInexistente;
    protected override string ObtenerNit(Factura f) => f.NitEmisor;
}

public class NitReceptorInexistenteRegla : ReglaNitInexistente //falla cuando el NIT receptor es válido pero no está en el RTU
{
    public NitReceptorInexistenteRegla(RtuRepositorio rtu) : base(rtu) { }
    public override string Codigo => TipoError.NitReceptorInexistente;
    protected override string ObtenerNit(Factura f) => f.NitReceptor;
}

public class IvaMalCalculadoRegla : ReglaValidacion //falla cuando Iva ≠ Math.Round(Valor * 0.12m, 2, MidpointRounding.AwayFromZero)
{
    public override string Codigo => TipoError.IvaMalCalculado;

    protected override bool Falla(Factura f)
    {
        decimal esperado = Math.Round(f.Valor * 0.12m, 2, MidpointRounding.AwayFromZero);
        return f.Iva != esperado;
    }
}

public class TotalMalCalculadoRegla : ReglaValidacion //falla cuando Total ≠ Valor + Iva
{
    public override string Codigo => TipoError.TotalMalCalculado;
    protected override bool Falla(Factura f) => f.Total != f.Valor + f.Iva;
}

public class ReferenciaDuplicadaRegla : ReglaValidacion //falla cuando la referencia ya existe en FacturaRepositorio
{
    private readonly FacturaRepositorio _facturas;

    public ReferenciaDuplicadaRegla(FacturaRepositorio facturas) => _facturas = facturas;

    public override string Codigo => TipoError.ReferenciaDuplicada;
    protected override bool Falla(Factura f) => _facturas.ExisteReferencia(f.Referencia);
}
