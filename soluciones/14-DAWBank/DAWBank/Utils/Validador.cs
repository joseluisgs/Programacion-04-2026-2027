using DAWBank.Enums;
using Serilog;

namespace DAWBank.Services;

/// <summary>
/// Reglas de negocio en forma de métodos estáticos: recibe VALORES sueltos
/// (cantidad, estado, saldo), nunca objetos completos — es una utilidad.
/// Las usa el Banco (antes de empezar) y la propia Cuenta (para garantizar
/// su invariante): doble barrera. Sin inyección de dependencias (no vista aún).
/// </summary>
public static class Validador
{
    /// <summary>La cantidad a operar debe ser mayor que cero.</summary>
    public static void ValidarCantidad(decimal cantidad)
    {
        if (cantidad <= 0)
        {
            Log.Warning("Cantidad no válida: {Cantidad}", cantidad);
            throw new ArgumentOutOfRangeException(nameof(cantidad), "La cantidad debe ser mayor que cero.");
        }
    }

    /// <summary>El estado de la cuenta debe ser Operativa.</summary>
    public static void ValidarOperativa(int id, EstadoCuenta estado)
    {
        if (estado != EstadoCuenta.Operativa)
        {
            Log.Warning("Estado {Estado} rechazado: la cuenta {id} debe estar Operativa", id, estado);
            throw new InvalidOperationException($"La cuenta {id} no está operativa (estado: {estado}).");
        }
    }

    /// <summary>El saldo disponible debe cubrir la cantidad pedida.</summary>
    public static void ValidarSaldoSuficiente(int id, decimal saldo, decimal cantidad)
    {
        if (saldo < cantidad)
        {
            Log.Warning("Saldo insuficiente en la cuenta {id} : hay {Saldo} y se piden {Cantidad}", id, saldo, cantidad);
            throw new InvalidOperationException(
                $"Saldo insuficiente en la cuenta {id}: hay {Formateador.FormatearMoneda(saldo)} y se intenta retirar {Formateador.FormatearMoneda(cantidad)}.");
        }
    }
}
