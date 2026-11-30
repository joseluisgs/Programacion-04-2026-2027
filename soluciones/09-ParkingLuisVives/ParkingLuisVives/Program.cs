using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using ParkingLuisVives.Enums;
using ParkingLuisVives.Models;
using ParkingLuisVives.Utils;
using static System.Console;

// ============================================================================
// PARKING DEL LUIS VIVES — Control de vehículos (Pregunta 3 del examen)
// ----------------------------------------------------------------------------
// Top-Level Statements (C# 14). El programa se organiza con un menú y una
// operación por módulo. Estilo: las soluciones de ejemplo de la unidad
// (ver especialmente 10-Cine, con el truco de los char para las letras de fila).
// ============================================================================

// --- Constantes del sistema ---
// const int TamFilas = 2; // Filas A y B
// const int TamColumnas = 4; // Columnas 1 a 4
// Matrícula NNNNLLL: cuatro dígitos seguidos de tres letras (la usa la salida).
const string RegexMatricula = @"^\d{4}[A-Za-z]{3}$";
// Ficha completa NNNNLLL-NN.NN: matrícula, guion y hora con dos decimales.
const string RegexFicha = @"^\d{4}[A-Za-z]{3}-\d{1,2}\.\d{2}$";

// --- Preparación de la consola ---
OutputEncoding = Encoding.UTF8;
// Clear() solo funciona con una consola real: si la salida va redirigida
// (por ejemplo, en un test automatizado) lanzaría una excepción, por eso
// comprobamos antes de limpiar.
if (!IsOutputRedirected)
    Clear();

// Defino el instituto
var instituto = new Instituto();

var opcion = -1;

// --- Menú principal ---
do {
    WriteLine("=== PARKING DEL LUIS VIVES ===");
    WriteLine($"{(int)MenuOpcion.Entrada}. Entrada de vehículo");
    WriteLine($"{(int)MenuOpcion.Salida}. Salida de vehículo");
    WriteLine($"{(int)MenuOpcion.Estado}. Estado del parking");
    WriteLine($"{(int)MenuOpcion.Listado}. Listado de vehículos");
    WriteLine($"{(int)MenuOpcion.Salir}. Salir");
    Write("Opción: ");

    var entrada = (ReadLine() ?? string.Empty).Trim();
    // Si no es un número, la opción queda en -1 y cae en el aviso por defecto.
    if (!int.TryParse(entrada, out opcion))
        opcion = -1;

    switch (opcion) {
        case (int)MenuOpcion.Entrada:
            EntradaVehiculo(instituto);
            break;
        case (int)MenuOpcion.Salida:
            SalidaVehiculo(instituto);
            break;
        case (int)MenuOpcion.Estado:
            MostrarEstado(instituto);
            break;
        case (int)MenuOpcion.Listado:
            ListadoVehiculos(instituto);
            break;
        case (int)MenuOpcion.Salir:
            WriteLine("Hasta luego.");
            break;
        default:
            WriteLine("Opción no válida, prueba otra vez.");
            break;
    }

    WriteLine();
} while (opcion != (int)MenuOpcion.Salir);

return;

// ----------------------------------------------------------------------------
// FIN DEL PROGRAMA PRINCIPAL. A partir de aquí van los módulos del programa.
// ----------------------------------------------------------------------------

// Recorre toda la matriz buscando una matrícula. Devuelve su posición si está.


// Pide la ficha completa en un solo campo (NNNNLLL-NN.NN) con expresión regular:
// matrícula, guion y hora de entrada con dos decimales.
Vehiculo LeerFichaVehiculo() {
    while (true) {
        Write("Ficha del vehículo (formato NNNNLLL-NN.NN, por ejemplo 1234ABC-14.30): ");
        var entrada = (ReadLine() ?? string.Empty).Trim();

        if (Regex.IsMatch(entrada, RegexFicha)) {
            // La expresión regular ya garantiza las dos partes: se separan por el guion.
            // La hora se guarda como número para poder ordenar después; con la
            // cultura invariante el punto se interpreta como decimal (en español,
            // Parse daría 1430 en lugar de 14.30).
            var partes = entrada.Split('-');
            return new Vehiculo {
                Matricula = partes[0].ToUpperInvariant(),
                HoraEntrada = double.Parse(partes[1], CultureInfo.InvariantCulture)
            };
        }

        WriteLine("Formato incorrecto: cuatro dígitos, tres letras, guion y hora con dos decimales (1234ABC-14.30).");
    }
}

// Pide una matrícula válida (NNNNLLL) usando una expresión regular.
string LeerMatricula(string mensaje) {
    while (true) {
        Write(mensaje);
        var entrada = (ReadLine() ?? string.Empty).Trim().ToUpperInvariant();

        if (Regex.IsMatch(entrada, RegexMatricula))
            return entrada;

        WriteLine("Formato incorrecto: cuatro dígitos y tres letras (por ejemplo, 1234ABC).");
    }
}


// 1) Entrada de vehículo: lee la ficha completa, comprueba que el vehículo no
//    esté ya aparcado y lo coloca en la primera plaza libre.
void EntradaVehiculo(Instituto ins) {
    // Primero miramos si queda sitio: si no, no tiene sentido pedir datos.
    if (!ins.PrimeraLibre(out var fila, out var columna)) {
        WriteLine("No queda ninguna plaza libre: el parking está lleno.");
        return;
    }

    // Un solo campo con la matrícula y la hora, validado con expresión regular.
    var ficha = LeerFichaVehiculo();

    // Un vehículo no puede estar aparcado dos veces.
    if (ins.BuscarMatricula(ficha.Matricula, out _, out _)) {
        WriteLine($"El vehículo {ficha.Matricula} ya está aparcado: no se inserta.");
        return;
    }

    var posicion = ins.EstacionarVehiculo(ficha, fila, columna);

    WriteLine($"Vehículo aparcado en la plaza {posicion}.");
}

// 2) Salida de vehículo: busca la matrícula y libera su plaza.
void SalidaVehiculo(Instituto ins) {
    if (ins.EstaVacio()) {
        WriteLine("El parking está vacío: no hay ningún vehículo que pueda salir.");
        return;
    }

    var matricula = LeerMatricula("Matrícula que sale (NNNNLLL): ");

    if (ins.BuscarMatricula(matricula, out var fila, out var columna)) {
        // null vuelve a marcar la plaza como libre.
        ins.QuitarVehiculo(fila, columna);
        WriteLine($"El vehículo {matricula} ha salido de la plaza {Formateador.FormatearPlaza(fila, columna)}.");
    }
    else {
        WriteLine($"El vehículo {matricula} no está en el parking.");
    }
}

// 3) Estado del parking: recorre filas y columnas en formato humano.
void MostrarEstado(Instituto ins) {
    var res = ins.MostrarEstado();
    WriteLine(res);
}

// 4) Listado de vehículos: copia las fichas ocupadas en un vector del tamaño
//    exacto y lo ordena del más reciente al más antiguo.
void ListadoVehiculos(Instituto ins) {
    var vector = ins.ListadoAparcamiento();
    if (vector.Length == 0) {
        WriteLine("No hay vehículos aparcados: no hay nada que listar.");
        return;
    }

    WriteLine("Listado de vehículos (del más reciente al más antiguo)");
    WriteLine();
    foreach (var vehiculo in vector)
        WriteLine(vehiculo);
    WriteLine();
}