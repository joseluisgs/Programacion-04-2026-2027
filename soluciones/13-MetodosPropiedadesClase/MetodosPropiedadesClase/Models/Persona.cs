namespace MetodosPropiedadesClase.Models;

public class Persona {
    private static int _nextId = 1;
    public static int Otro = 0;
    

    public Persona(string nombre) {
        Id = _nextId++;
        Nombre = nombre;
    }
    
    public int Id { get; }
    public string Nombre { get; set; }
    

    public override string ToString() {
        return $"Id: {Id}, Nombre: {Nombre}, nextId: {_nextId}, otro: {Otro}";
    }
}