using DAWBank.Enums;
using DAWBank.Models;
using Serilog;

namespace DAWBank.Services;

/// <summary>
/// Generador estático de cuentas de prueba: produce5 cuentas en un array,
/// con saldos variados y dos estados distintos (bloqueada y cancelada)
/// para poder ver el efecto del estado en las operaciones.
/// </summary>
public static class GeneradorSemillas
{
    /// <summary>Crea las5 cuentas semilla con las que arranca el banco.</summary>
    public static Cuenta[] Generar()
    {
        Log.Debug("Generando cuentas semilla...");

        var semillas = new Cuenta[]
        {
            new("Ana García", 1250.50m),
            new("Luis Torres", 300m),
            new("Marta Ruiz", 0m, EstadoCuenta.Bloqueada),
            new("Jorge Díaz", 75.25m),
            new("Elena Sanz", 2000m, EstadoCuenta.Cancelada)
        };

        Log.Information("Semillas listas: {Num} cuentas generadas.", semillas.Length);
        return semillas;
    }
}
