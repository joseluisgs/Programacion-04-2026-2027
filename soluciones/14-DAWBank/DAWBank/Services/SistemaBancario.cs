using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using DAWBank.Models;
using Serilog;
using static System.Console;

namespace DAWBank.Services;

/// <summary>
/// Sistema bancario (clase estática): la única puerta de entrada y salida
/// del programa. Contiene el menú, la lectura de datos y la impresión; cada
/// operación del menú lleva su propio try/catch con un catch general, porque
/// lo que nos interesa es capturar el mensaje de la excepción y mostrarlo.
/// </summary>
public static class SistemaBancario
{
    // El banco es un singleton: accedemos a su única instancia
    private static readonly Banco _banco = Banco.Instancia;

    /// <summary>Arranca el banco, pinta el menú y atiende al usuario hasta que sale.</summary>
    public static void Iniciar()
    {
        OutputEncoding = Encoding.UTF8;
        // Si la salida está redirigida (CI, tests) no hay consola que limpiar
        if (!IsOutputRedirected) Clear();

        Log.Information("DAWBank arrancado");

        WriteLine("🏦 Bienvenido a DAWBank");
        WriteLine("Gestiona tus cuentas con seguridad: cada error se captura y se explica.\n");

        var salir = false;
        do
        {
            MostrarMenu();
            var opcion = LeerOpcion();

            // El menú NO envuelve nada en try/catch: cada operación se
            // protege dentro de su propio método
            switch (opcion)
            {
                case 1:
                    Informacion();
                    break;
                case 2:
                    Ingresar();
                    break;
                case 3:
                    Retirar();
                    break;
                case 4:
                    Transferir();
                    break;
                case 5:
                    Listado();
                    break;
                case 0:
                    WriteLine("\n👋 ¡Hasta pronto!");
                    salir = true;
                    break;
            }
        } while (!salir);

        Write("\nPresiona ENTER para salir...");
        ReadLine();
    }

    // ----------------------------------------------------------------
    // OPERACIONES DEL MENÚ (cada una con su propio try/catch)
    // ----------------------------------------------------------------

    // 1. Información: pide el id y muestra la ficha de la cuenta
    private static void Informacion()
    {
        try
        {
            var id = LeerEntero("Id de la cuenta: ");
            WriteLine();
            WriteLine(_banco.Informacion(id));
        }
        catch (Exception ex)
        {
            RegistrarError(ex);
        }
    }

    // 2. Ingresar: pide id y cantidad y la ingresa
    private static void Ingresar()
    {
        try
        {
            var id = LeerEntero("Id de la cuenta: ");
            var cantidad = LeerDecimal("Cantidad a ingresar: ");
            _banco.Ingresar(id, cantidad);
            WriteLine("✅ Ingreso realizado.");
        }
        catch (Exception ex)
        {
            RegistrarError(ex);
        }
    }

    // 3. Retirar: pide id y cantidad y la retira
    private static void Retirar()
    {
        try
        {
            var id = LeerEntero("Id de la cuenta: ");
            var cantidad = LeerDecimal("Cantidad a retirar: ");
            _banco.Retirar(id, cantidad);
            WriteLine("✅ Retirada realizada.");
        }
        catch (Exception ex)
        {
            RegistrarError(ex);
        }
    }

    // 4. Transferir: pide las dos cuentas y la cantidad
    private static void Transferir()
    {
        try
        {
            var idOrigen = LeerEntero("Id de la cuenta ORIGEN: ");
            var idDestino = LeerEntero("Id de la cuenta DESTINO: ");
            var cantidad = LeerDecimal("Cantidad a transferir: ");
            _banco.Transferir(idOrigen, idDestino, cantidad);
            WriteLine("✅ Transferencia realizada.");
        }
        catch (Exception ex)
        {
            RegistrarError(ex);
        }
    }

    // 5. Listado: solo lee y ordena, no hay operación que pueda fallar,
    //    así que no necesita try/catch (prevenir antes que reaccionar)
    private static void Listado()
    {
        WriteLine("\n--- LISTADO DE CUENTAS (saldo de mayor a menor) ---");

        var cuentas = _banco.Listado();
        foreach (Cuenta cuenta in cuentas)
            WriteLine(cuenta.ToString());

        WriteLine("-----------------------------------");
    }

    // ----------------------------------------------------------------
    // ENTRADAS Y SALIDAS (solo viven aquí)
    // ----------------------------------------------------------------

    // Pinta el menú en consola
    private static void MostrarMenu()
    {
        WriteLine("--- MENÚ DAWBANK ---");
        WriteLine("1. Información de una cuenta");
        WriteLine("2. Ingresar dinero");
        WriteLine("3. Retirar dinero");
        WriteLine("4. Transferir entre cuentas");
        WriteLine("5. Listado de cuentas (saldo de mayor a menor)");
        WriteLine("0. Salir");
        WriteLine("--------------------");
    }

    // Lee una opción válida del menú (0-5); si no, insiste.
    // Bucle do-while con bandera: se pide al menos una vez y se repite
    // mientras la opción no sea válida (evita el while(true) con return dentro)
    private static int LeerOpcion()
    {
        var opcion = 0;
        var valida = false;

        do
        {
            Write("Elige una opción: ");
            var entrada = (ReadLine() ?? "").Trim();

            if (Regex.IsMatch(entrada, @"^[0-5]$"))
            {
                opcion = int.Parse(entrada);
                valida = true;
            }
            else
            {
                WriteLine("❌ Opción no válida: escribe un número del 0 al 5.");
            }
        } while (!valida);

        return opcion;
    }

    // Lee un entero (admite negativos: quien decide si es válido es el Validador)
    private static int LeerEntero(string mensaje)
    {
        var numero = 0;
        var valido = false;

        do
        {
            Write(mensaje);
            var entrada = (ReadLine() ?? "").Trim();

            if (Regex.IsMatch(entrada, @"^-?\d+$"))
            {
                numero = int.Parse(entrada);
                valido = true;
            }
            else
            {
                WriteLine("❌ Formato no válido: escribe un número entero (por ejemplo, 3).");
            }
        } while (!valido);

        return numero;
    }

    // Lee una cantidad decimal; admite coma o punto (se normaliza al punto)
    private static decimal LeerDecimal(string mensaje)
    {
        var cantidad = 0m;
        var valido = false;

        do
        {
            Write(mensaje);
            var entrada = (ReadLine() ?? "").Trim();

            if (Regex.IsMatch(entrada, @"^-?\d+([.,]\d{1,2})?$"))
            {
                cantidad = decimal.Parse(entrada.Replace(',', '.'), CultureInfo.InvariantCulture);
                valido = true;
            }
            else
            {
                WriteLine("❌ Formato no válido: escribe una cantidad (por ejemplo, 50 o 12,50).");
            }
        } while (!valido);

        return cantidad;
    }

    // Un único catch general en cada operación: lo que nos interesa es
    // el mensaje de la excepción (el tipo concreto lo decide quien lanza:
    // Validador y Cuenta usan ArgumentException, ArgumentOutOfRangeException...)
    private static void RegistrarError(Exception ex)
    {
        Log.Error(ex, "Operación no completada: {Mensaje}", ex.Message);
        WriteLine($"❌ {ex.Message}");
    }
}
