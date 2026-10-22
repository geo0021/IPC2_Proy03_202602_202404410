using Servicio2.Api.Models;

namespace Servicio2.Api.Services.Reglas;

public class NitEmisorInvalidoRegla : ReglaNitInvalido
{
    public override string Codigo => TipoError.NitEmisorInvalido;
    protected override string ObtenerNit(Factura f) => f.NitEmisor;
}

public class NitReceptorInvalidoRegla : ReglaNitInvalido
{
    public override string Codigo => TipoError.NitReceptorInvalido;
    protected override string ObtenerNit(Factura f) => f.NitReceptor;
}

public class NitEmisorInexistenteRegla : ReglaNitInexistente
{
    public NitEmisorInexistenteRegla(RtuRepositorio rtu) : base(rtu) { }
    public override string Codigo => TipoError.NitEmisorInexistente;
    protected override string ObtenerNit(Factura f) => f.NitEmisor;
}

public class NitReceptorInexistenteRegla : ReglaNitInexistente
{
    public NitReceptorInexistenteRegla(RtuRepositorio rtu) : base(rtu) { }
    public override string Codigo => TipoError.NitReceptorInexistente;
    protected override string ObtenerNit(Factura f) => f.NitReceptor;
}

public class IvaMalCalculadoRegla : ReglaValidacion
{
    public override string Codigo => TipoError.IvaMalCalculado;

    protected override bool Falla(Factura f)
    {
        decimal esperado = Math.Round(f.Valor * 0.12m, 2, MidpointRounding.AwayFromZero);
        return f.Iva != esperado;
    }
}

public class TotalMalCalculadoRegla : ReglaValidacion
{
    public override string Codigo => TipoError.TotalMalCalculado;
    protected override bool Falla(Factura f) => f.Total != f.Valor + f.Iva;
}

public class ReferenciaDuplicadaRegla : ReglaValidacion
{
    private readonly FacturaRepositorio _facturas;

    public ReferenciaDuplicadaRegla(FacturaRepositorio facturas) => _facturas = facturas;

    public override string Codigo => TipoError.ReferenciaDuplicada;
    protected override bool Falla(Factura f) => _facturas.ExisteReferencia(f.Referencia);
}
