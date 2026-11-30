using ParkingLuisVives.Utils;

namespace ParkingLuisVives.Models;

// Ficha.cs
// ----------------------------------------------------------------------------------
// Estructura: Ficha
// Propósito: Representa la ficha de entrada de un vehículo aparcado, con la
// matrícula y la hora de entrada. Es una estructura de valor (struct), como la
// vista en clase: la matriz guarda Ficha? para que las plazas vacías sean null.
// ----------------------------------------------------------------------------------

// como tampoco lo estoy cambiando podria ser un record
public class Vehiculo {
    // Matrícula con formato NNNNLLL (se valida con expresión regular en el programa)
    public required string Matricula { get; init; }

    // Hora de entrada como número (14.30) para poder ordenar las fichas después
    public required double HoraEntrada { get; init; }

    // Usamos el formateador para mostrar la matrícula y la hora en el formato deseado.
    public override string ToString() {
        return $"{Formateador.FormatearMatricula(Matricula)} {Formateador.FormatearHora(HoraEntrada)}";
    }
}