using System.Globalization;
using Serilog;

namespace DAWBank.Services;

/// <summary>
/// Utilidad estática de formato: convierte VALORES sueltos a texto con la
/// cultura de España (es-ES). No conoce objetos ni compone fichas completas:
/// solo formatea monedas y fechas. Su campo de cultura es estático e interno.
/// </summary>
public static class Formateador
{
    /// <summary>Cultura compartida: coma decimal y símbolo de euro a la española.</summary>
    internal static readonly CultureInfo CulturaEs = CultureInfo.GetCultureInfo("es-ES");

    /// <summary>Formatea una cantidad como moneda (por ejemplo, 1.250,50 €).</summary>
    public static string FormatearMoneda(decimal valor)
    {
        Log.Debug("Formateando moneda {Valor} con la cultura es-ES", valor);
        return valor.ToString("C2", CulturaEs);
    }

    /// <summary>Formatea una fecha con hora (por ejemplo, 02/12/2026 19:30).</summary>
    public static string FormatearFecha(DateTime fecha) => fecha.ToString("G", CulturaEs);
}
