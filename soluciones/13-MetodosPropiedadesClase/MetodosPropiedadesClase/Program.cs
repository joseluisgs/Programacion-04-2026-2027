using MetodosPropiedadesClase.Models;

var p1 = new Persona("Ana");
var p2 = new Persona("Fernando");
var p3 = new Persona("Alfonso");


Console.WriteLine(p1);
Console.WriteLine(p2);
Console.WriteLine(p3);

Persona.Otro = 99;

Console.WriteLine(p1);
Console.WriteLine(p2);
Console.WriteLine(p3);
