using System.Text;
using ParkingLuisVives.Utils;

namespace ParkingLuisVives.Models;

public class Instituto(
    int numFils = 2,
    int numColumnas = 4
) {
    private readonly Vehiculo?[,] _aparcamiento = new Vehiculo?[numFils, numColumnas];

    public bool PrimeraLibre(out int fila, out int columna) {
        for (var f = 0; f < _aparcamiento.GetLength(0); f++)
            for (var c = 0; c < _aparcamiento.GetLength(1); c++)
                if (_aparcamiento[f, c] == null) {
                    fila = f;
                    columna = c;
                    return true;
                }

        // Solo se llega aquí si el parking está completo.
        fila = -1;
        columna = -1;
        return false;
    }

    public bool BuscarMatricula(string matricula, out int fila, out int columna) {
        for (var f = 0; f < _aparcamiento.GetLength(0); f++)
            for (var c = 0; c < _aparcamiento.GetLength(1); c++)
                // 'is { }' solo es true si la plaza no es null, así evitamos .Value a ciegas.
                if (_aparcamiento[f, c] is { } ficha && ficha.Matricula == matricula) {
                    fila = f;
                    columna = c;
                    return true;
                }

        fila = -1;
        columna = -1;
        return false;
    }

    // Comprueba si el parking no tiene ningún vehículo.
    public bool EstaVacio() {
        foreach (var vehiculo in _aparcamiento)
            if (vehiculo != null)
                return false;

        return true;
    }

    public string EstacionarVehiculo(Vehiculo vehiculo, int fila, int columna) {
        _aparcamiento[fila, columna] = vehiculo;
        return Formateador.FormatearPlaza(fila, columna);
    }

    public void QuitarVehiculo(int fila, int columna) {
        _aparcamiento[fila, columna] = null;
    }


    public string MostrarEstado() {
        var res = new StringBuilder();
        res.Append("Estado del parking");
        res.AppendLine();

        // Encabezado con los números de columna (1 a 4).
        res.Append("    ");
        for (var c = 0; c < _aparcamiento.GetLength(1); c++)
            res.Append((c + 1).ToString().PadLeft(18));
        res.AppendLine();

        for (var f = 0; f < _aparcamiento.GetLength(0); f++) {
            // Letra de fila con el truco de los char.
            res.Append(" " + Formateador.ObtenerLetraFila(f) + "  ");

            for (var c = 0; c < _aparcamiento.GetLength(1); c++) {
                // Cada plaza en el formato que pide el enunciado:
                // ocupada [1234-ABC 14:30] y libre [LIBRE].
                var celda = _aparcamiento[f, c] is { } ficha
                    ? $"[{ficha}]"
                    : "[LIBRE]";
                res.Append(celda.PadRight(18));
            }

            res.AppendLine();
        }

        return res.ToString();
    }

    private void OrdenarPorHoraDesc(Vehiculo[] vector) {
        for (var i = 0; i < vector.Length - 1; i++)
            for (var j = 0; j < vector.Length - 1 - i; j++)
                if (vector[j].HoraEntrada < vector[j + 1].HoraEntrada)
                    // Swap de tuplas: (a, b) = (b, a)
                    (vector[j], vector[j + 1]) = (vector[j + 1], vector[j]);
    }

    public Vehiculo[] ListadoAparcamiento() {
        // Primero contamos las plazas ocupadas: el vector debe ser del tamaño exacto.
        var contador = 0;
        foreach (var ficha in _aparcamiento)
            if (ficha != null)
                contador++;


        // Copiamos solo las fichas no nulas, recorriendo la matriz igual que antes.
        var vector = new Vehiculo[contador];
        var indice = 0;
        for (var f = 0; f < _aparcamiento.GetLength(0); f++)
            for (var c = 0; c < _aparcamiento.GetLength(1); c++)
                if (_aparcamiento[f, c] is { } ficha)
                    vector[indice++] = ficha;

        // Ordenación propia, sin tocar las bibliotecas de ordenación de C#.
        OrdenarPorHoraDesc(vector);
        return vector;
    }
}