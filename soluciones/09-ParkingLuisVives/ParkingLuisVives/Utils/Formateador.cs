using System.Globalization;

namespace ParkingLuisVives.Utils;

public static class Formateador {
    public static string FormatearHora(double hora) {
        return hora.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ':');
    }

    public static char ObtenerLetraFila(int indice) {
        return (char)('A' + indice);
    }

    public static string FormatearPlaza(int fila, int columna) {
        return $"{ObtenerLetraFila(fila)}:{columna + 1}";
    }

    public static string FormatearMatricula(string matricula) {
        return $"{matricula.Substring(0, 4)}-{matricula.Substring(4)}";
    }
}