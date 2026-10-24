using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using Proyecto3.Comun;
using Servicio2.Api.Models;
using Servicio2.Api.Services.Reglas;

namespace Servicio2.Api.Services;

//Recibe el JSON, detecta si es RTU o autorizaciones, lo procesa y lo almacena. Decide qué es, lo valida y lo guarda
public class ProcesadorService
{
    // Extrae dd/mm/yyyy y hh:mi de textos como "Guatemala, 15/01/2025 15:25 hrs"
    private static readonly Regex RegexFecha =
        new(@"(\d{1,2})/(\d{1,2})/(\d{4})\s+(\d{1,2}):(\d{2})", RegexOptions.Compiled);

    // Tolera comas finales y comentarios por si el JSON de prueba se escribió a mano
    private static readonly JsonDocumentOptions OpcionesJson = new()
    {
        AllowTrailingCommas = true,
        CommentHandling = JsonCommentHandling.Skip
    };

    private readonly RtuRepositorio _rtu;
    private readonly FacturaRepositorio _facturas;
    private readonly object _candado = new();   // un solo procesamiento a la vez (correlativo único)
    private readonly List<ReglaValidacion> _reglas; // polimorfismo: se recorren sin saber cuál es cada una

    public ProcesadorService(RtuRepositorio rtu, FacturaRepositorio facturas)
    {
        _rtu = rtu;
        _facturas = facturas;
        _reglas = new List<ReglaValidacion>
        {
            new NitEmisorInvalidoRegla(),
            new NitEmisorInexistenteRegla(rtu),
            new NitReceptorInvalidoRegla(),
            new NitReceptorInexistenteRegla(rtu),
            new IvaMalCalculadoRegla(),
            new TotalMalCalculadoRegla(),
            new ReferenciaDuplicadaRegla(facturas)
        };
    }

    public object Procesar(string json)
    {
        lock (_candado)
        {
            JsonDocument doc;
            try { doc = JsonDocument.Parse(json, OpcionesJson); }
            catch (JsonException) { throw new FormatException("El mensaje no es un JSON válido."); }

            using (doc)
            {
                var raiz = doc.RootElement;
                if (raiz.ValueKind != JsonValueKind.Array || raiz.GetArrayLength() == 0)
                    throw new FormatException("Se esperaba un arreglo JSON con al menos un elemento.");

                var primero = raiz[0];
                if (primero.ValueKind == JsonValueKind.Object)
                {
                    if (primero.TryGetProperty("NIT", out _)) return ProcesarRtu(raiz);
                    if (primero.TryGetProperty("REFERENCIA", out _)) return ProcesarAutorizaciones(raiz);
                }
                throw new FormatException("Estructura de mensaje no reconocida (ni RTU ni autorizaciones).");
            }
        }
    }

    public void Inicializar()
    {
        lock (_candado)
        {
            // Se trata a ambos repositorios por su interfaz 
            foreach (IRepositorio repo in new IRepositorio[] { _rtu, _facturas })
                repo.Limpiar();
        }
    }

    // RTU
    private RespuestaRtu ProcesarRtu(JsonElement raiz)
    {
        var resp = new RespuestaRtu();
        foreach (var e in raiz.EnumerateArray())
        {
            string nit = NitValidador.Normalizar(LeerTexto(e, "NIT"));
            string nombre = LeerTexto(e, "nombre").Trim();

            if (!NitValidador.EsValido(nit)) { resp.NitsInvalidos++; continue; }

            if (_rtu.Upsert(nit, nombre)) resp.ContribuyentesNuevos++;
            else resp.ContribuyentesActualizados++;
        }
        _rtu.Guardar();
        return resp;
    }

    // Autorizaciones
    private RespuestaAutorizaciones ProcesarAutorizaciones(JsonElement raiz)
    {
        var hoy = DateTime.Now.Date;
        long correlativo = _facturas.ContarAprobadasDelDia(hoy);   // el correlativo reinicia cada día
        var resultado = new ResultadoAutorizaciones();

        foreach (var e in raiz.EnumerateArray())
        {
            if (e.ValueKind != JsonValueKind.Object) continue;

            var fecha = ExtraerFecha(LeerTexto(e, "TIEMPO"));
            if (fecha == null) { resultado.DescartadasPorFormato++; continue; }   // sin fecha utilizable no hay nada que reportar

            var f = new Factura
            {
                Referencia = LeerTexto(e, "REFERENCIA").Trim(),
                Fecha = fecha.Value,
                NitEmisor = NitValidador.Normalizar(LeerTexto(e, "NIT_EMISOR")),
                NitReceptor = NitValidador.Normalizar(LeerTexto(e, "NIT_RECEPTOR")),
                Valor = LeerDecimal(e, "VALOR"),
                Iva = LeerDecimal(e, "IVA"),
                Total = LeerDecimal(e, "TOTAL")
            };

            Validar(f);

            if (f.Aprobada)
            {
                correlativo++;
                long codigo = long.Parse($"{hoy:yyyyMMdd}{correlativo:D8}");
                f.Aprobar(codigo, hoy);
                resultado.CantidadAutorizacionesAprobadas++;
                resultado.DetalleAprobaciones.Add(new DetalleAprobacion
                {
                    Referencia = f.Referencia,
                    CodigoAprobacion = codigo
                });
            }
            if (f.TieneError(TipoError.NitEmisorInexistente)) resultado.CantidadRechazadasPorNitEmisorInexistente++;
            if (f.TieneError(TipoError.NitReceptorInexistente)) resultado.CantidadRechazadasPorNitReceptorInexistente++;

            _facturas.Agregar(f);
        }

        _facturas.Guardar();
        return new RespuestaAutorizaciones { Resultado = resultado };
    }

    private void Validar(Factura f)
    {
        foreach (var regla in _reglas)
            regla.Aplicar(f);
    }

    // Utilidades
    public static DateTime? ExtraerFecha(string texto)
    {
        var m = RegexFecha.Match(texto);
        if (!m.Success) return null;
        try
        {
            int dia = int.Parse(m.Groups[1].Value);
            int mes = int.Parse(m.Groups[2].Value);
            int anio = int.Parse(m.Groups[3].Value);
            int hora = int.Parse(m.Groups[4].Value);
            int min  = int.Parse(m.Groups[5].Value);
            return new DateTime(anio, mes, dia, hora, min, 0);
        }
        catch (ArgumentOutOfRangeException) { return null; }
    }

    private static string LeerTexto(JsonElement e, string campo)
    {
        if (e.ValueKind != JsonValueKind.Object || !e.TryGetProperty(campo, out var p)) return "";
        return p.ValueKind == JsonValueKind.String ? p.GetString() ?? "" : p.ToString();
    }

    private static decimal LeerDecimal(JsonElement e, string campo)
    {
        if (e.ValueKind != JsonValueKind.Object || !e.TryGetProperty(campo, out var p)) return 0m;
        if (p.ValueKind == JsonValueKind.Number && p.TryGetDecimal(out var d)) return d;
        if (p.ValueKind == JsonValueKind.String &&
            decimal.TryParse(p.GetString(), NumberStyles.Number, CultureInfo.InvariantCulture, out var s)) return s;
        return 0m;
    }
}
