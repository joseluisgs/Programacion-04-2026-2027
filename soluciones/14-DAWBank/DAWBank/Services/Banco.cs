using DAWBank.Models;
using Serilog;

namespace DAWBank.Services;

/// <summary>
/// El banco: singleton con instancia única (patrón de la 11.1) que maneja
/// el array fijo de5 cuentas relleno con las semillas. No toca la consola:
/// devuelve datos y lanza excepciones; el formateo es del Formateador y
/// la impresión, del SistemaBancario.
/// </summary>
public class Banco
{
    // Singleton: única instancia, creada en el primer acceso (inicialización directa)
    private static readonly Banco _instancia = new Banco();

    /// <summary>Instancia única del banco: todos acceden al mismo estado.</summary>
    public static Banco Instancia => _instancia;

    /// <summary>Array fijo de5 cuentas; no se puede ampliar (tamaño estático).</summary>
    private readonly Cuenta[] _cuentas;

    // Constructor privado: nadie puede hacer new Banco() desde fuera
    private Banco()
    {
        _cuentas = GeneradorSemillas.Generar();
        Log.Information("Banco (singleton) inicializado con {Num} cuentas.", _cuentas.Length);
    }

    /// <summary>Devuelve la ficha de la cuenta con ese id; si no existe, excepción.</summary>
    public string Informacion(int id)
    {
        var cuenta = ObtenerCuenta(id);
        Log.Debug("Componiendo la ficha de la cuenta {Id}", id);

        // La presentación (la ficha) se compone aquí, con las utilidades del Formateador
        return string.Join(Environment.NewLine,
            "-----------------------------------",
            $"👤 ID:      {cuenta.Id}",
            $"📛 Titular: {cuenta.Titular}",
            $"💶 Saldo:   {Formateador.FormatearMoneda(cuenta.Saldo)}",
            $"📅 Creada:  {Formateador.FormatearFecha(cuenta.FechaCreacion)}",
            $"📌 Estado:  {cuenta.Estado}",
            "-----------------------------------");
    }

    /// <summary>
    /// Ingresa una cantidad en la cuenta indicada.
    /// Doble barrera: el Banco valida antes de tocar nada y la Cuenta
    /// vuelve a validar dentro (nadie puede saltársela).
    /// </summary>
    public void Ingresar(int id, decimal cantidad)
    {
        var cuenta = ObtenerCuenta(id);
        Validador.ValidarCantidad(cantidad);
        Validador.ValidarOperativa(id, cuenta.Estado);

        cuenta.Ingresar(cantidad);   // la Cuenta vuelve a validar y aplicar
        Log.Information("Ingreso de {Importe} en la cuenta {Id}. Saldo: {Saldo}",
            cantidad, id, cuenta.Saldo);
    }

    /// <summary>Retira una cantidad de la cuenta indicada (doble barrera, como al ingresar).</summary>
    public void Retirar(int id, decimal cantidad)
    {
        var cuenta = ObtenerCuenta(id);
        Validador.ValidarCantidad(cantidad);
        Validador.ValidarOperativa(id, cuenta.Estado);
        Validador.ValidarSaldoSuficiente(id, cuenta.Saldo, cantidad);

        cuenta.Retirar(cantidad);   // la Cuenta vuelve a validar y aplicar
        Log.Information("Retirada de {Importe} en la cuenta {Id}. Saldo: {Saldo}",
            cantidad, id, cuenta.Saldo);
    }

    /// <summary>
    /// Transfiere una cantidad de la cuenta origen a la destino.
    /// Toda la validación es ANTES de tocar dinero: si algo falla, ninguna
    /// de las dos cuentas se ha movido (no quedan transferencias a medias).
    /// </summary>
    public void Transferir(int idOrigen, int idDestino, decimal cantidad)
    {
        if (idOrigen == idDestino)
            throw new ArgumentException("La cuenta origen y la destino no pueden ser la misma.", nameof(idOrigen));

        var origen = ObtenerCuenta(idOrigen);
        var destino = ObtenerCuenta(idDestino);

        Validador.ValidarCantidad(cantidad);
        Validador.ValidarOperativa(idOrigen, origen.Estado);
        Validador.ValidarOperativa(idDestino, destino.Estado);
        Validador.ValidarSaldoSuficiente(idOrigen, origen.Saldo, cantidad);

        origen.Retirar(cantidad);
        destino.Ingresar(cantidad);

        Log.Information("Transferencia de {Importe}: cuenta {Origen} -> cuenta {Destino}. Saldo origen: {Saldo}",
            cantidad, idOrigen, idDestino, origen.Saldo);
    }

    /// <summary>Copia de las cuentas ordenadas por saldo de mayor a menor (burbuja de la UD03).</summary>
    public Cuenta[] Listado()
    {
        // Copiamos el array para no exponer el interior del banco al exterior
        var copia = (Cuenta[])_cuentas.Clone();
        Log.Debug("Ordenando {Num} cuentas por saldo (burbuja descendente)...", copia.Length);

        for (var i = 0; i < copia.Length - 1; i++)
            for (var j = 0; j < copia.Length - 1 - i; j++)
                if (copia[j].Saldo < copia[j + 1].Saldo)
                    (copia[j], copia[j + 1]) = (copia[j + 1], copia[j]);   // swap con tuplas

        Log.Debug("Ordenación finalizada.");
        return copia;
    }

    // Busca la cuenta por id; si no existe, lanza excepción (la recoge el menú)
    private Cuenta ObtenerCuenta(int id)
    {
        foreach (var cuenta in _cuentas)
            if (cuenta.Id == id)
                return cuenta;

        Log.Warning("Cuenta {Id} no encontrada.", id);
        throw new ArgumentException($"No existe ninguna cuenta con id {id}.");
    }
}
