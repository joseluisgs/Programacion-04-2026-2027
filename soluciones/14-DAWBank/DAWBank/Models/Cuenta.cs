using System.Data;
using System.Runtime.InteropServices.JavaScript;
using DAWBank.Enums;
using DAWBank.Services;
using Serilog;

namespace DAWBank.Models;

/// <summary>
/// Cuenta bancaria con id autonumérico, titular, saldo, estado y fecha de creación.
/// Es una CLASE con PROPIEDADES (C# 14): el saldo se valida en su propio setter,
/// de modo que la cuenta nunca guarda un estado inconsistente.
/// </summary>
public class Cuenta
{
    // Contador estático privado: el id se autonumera para TODAS las cuentas
    private static int _contadorId;

    /// <summary>Identificador autonumérico e inmutable (1, 2, 3...).</summary>
    public int Id { get; }

    /// <summary>Titular de la cuenta.</summary>
    public string Titular { get; }

    /// <summary>Momento exacto en el que se crea la cuenta.</summary>
    public DateTime FechaCreacion { get; }

    /// <summary>Estado de la cuenta; solo se fija al crearla (init).</summary>
    public EstadoCuenta Estado { get; init; }

    /// <summary>
    /// Saldo actual. C# 14: el backing field <c>field</c> garantiza en el
    /// propio setter que el saldo nunca sea negativo (invariante de la clase).
    /// </summary>
    public decimal Saldo
    {
        get;
        private set => field = value >= 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "El saldo no puede ser negativo.");
    }

    /// <summary>Crea la cuenta con su id autonumérico y su fecha de creación (ahora mismo).</summary>
    public Cuenta(string titular, decimal saldoInicial = 0m, EstadoCuenta estado = EstadoCuenta.Operativa)
    {
        if (string.IsNullOrWhiteSpace(titular))
            throw new ArgumentException("El titular no puede estar vacío.", nameof(titular));

        Id = ++_contadorId;
        Titular = titular;
        Saldo = saldoInicial;   // pasa por el setter: si es negativo, estalla aquí
        Estado = estado;
        FechaCreacion = DateTime.UtcNow;

        Log.Debug("Cuenta {Id} creada para {Titular} con saldo {Saldo} ({Estado})",
            Id, Titular, Saldo, Estado);
    }

    /// <summary>
    /// Ingresa dinero en la cuenta. Excepción si la cantidad no es positiva
    /// o si la cuenta no está operativa (reglas del Validador).
    /// </summary>
    public void Ingresar(decimal cantidad)
    {
        Validador.ValidarCantidad(cantidad);
        Validador.ValidarOperativa(Id, Estado);

        Saldo += cantidad;   // vuelve a pasar por el setter validador
        Log.Debug("Ingreso en cuenta {Id}: {Importe}. Saldo ahora: {Saldo}", Id, cantidad, Saldo);
    }

    /// <summary>
    /// Retira dinero de la cuenta. Excepción si la cantidad no es positiva,
    /// la cuenta no está operativa o no hay saldo suficiente.
    /// </summary>
    public void Retirar(decimal cantidad)
    {
        Validador.ValidarCantidad(cantidad);
        Validador.ValidarOperativa(Id, Estado);
        Validador.ValidarSaldoSuficiente(Id, Saldo, cantidad);

        Saldo -= cantidad;   // vuelve a pasar por el setter validador
        Log.Debug("Retirada en cuenta {Id}: {Importe}. Saldo ahora: {Saldo}", Id, cantidad, Saldo);
    }

    /// <summary>Dos cuentas son iguales si coinciden TITULAR y SALDO (no id, fecha ni estado).</summary>
    public override bool Equals(object? obj) =>
        obj is Cuenta otra &&
        Titular == otra.Titular &&
        Saldo == otra.Saldo;

    /// <summary>Hash coherente con Equals: se calcula con titular y saldo.</summary>
    public override int GetHashCode() => HashCode.Combine(Titular, Saldo);

    /// <summary>Representación en una línea, con las utilidades del Formateador.</summary>
    public override string ToString() =>
        $"Cuenta #{Id} · {Titular} · {Formateador.FormatearMoneda(Saldo)} · {Estado} · {Formateador.FormatearFecha(FechaCreacion)}";
}
