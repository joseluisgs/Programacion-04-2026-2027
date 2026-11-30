# 12. Tuplas y objetos anónimos

## Enunciado

Agrupar varios datos en una sola variable sin definir ninguna clase, de dos formas: **tuplas** (con nombres de elemento) y **objetos anónimos**, y usar tuplas como entrada y salida de métodos.

1. **Tupla con nombres:** `(Nombre: "Carlos", Edad: 40, Ciudad: "Madrid")`.
2. **Objeto anónimo:** `new { Nombre = "Ana", Edad = 35, ... }`.
3. **Tupla como salida:** un método que devuelve `(string, int)` y se desempaqueta con `var (nombre, edad) = ...`.
4. **Tupla como parámetro:** `void MostrarInfo((string Nombre, int Edad) persona)`.

## Conceptos clave

- **Tupla:** contenedor de valores de tipos distintos, de valor y con tamaño fijo
- **Nombres de elemento:** `tupla.Nombre` documenta qué es cada campo
- **Deconstruction:** `var (a, b) = tupla` para repartir los valores
- **Objeto anónimo:** tipo inferido por el compilador, de solo lectura
- **Tupla como contrato:** alternativa ligera a crear una clase para devolver varios valores

## Solución

1. **`Program.cs`** crea una tupla nombrada e imprime sus tres elementos por nombre.
2. Crea un objeto anónimo con los mismos datos y lo imprime igual (acceso por nombre, no se puede "convertir" a tupla alegremente).
3. Declara la función local `ObtenerNombreYEdad()` que devuelve `("Luis", 29)` y la desempaqueta.
4. Declara `MostrarInfo((string Nombre, int Edad) persona)` y le pasa una tupla como argumento.

## Diagrama

```mermaid
flowchart TD
    A[Necesitas agrupar datos] --> B{Tupla o anónimo?}
    B --> C["Tupla: valor, se puede devolver,<br/>desempaquetar y usar como parámetro"]
    B --> D["Anónimo: solo lectura,<br/>útil para proyectar datos al vuelo"]
    C --> E["var (nombre, edad) = Obtener...()"]
    style A fill:#2196F3,color:#fff
    style B fill:#FF9800,color:#fff
    style C fill:#4CAF50,color:#fff
    style D fill:#9C27B0,color:#fff
    style E fill:#607D8B,color:#fff
```

> 💡 **Truco:** Si un método necesita devolver **dos cosas**, una tupla te ahorra crear una clase entera: `return (esValido, mensaje);`. Si más adelante el dato crece, ahí sí toca modelarlo como record o clase.

> 📌 **Ejemplo real:** Cuando una API te devuelve `{"lat": 40.4, "lon": -3.7}` no hay clase detrás: es un puñado de pares clave-valor, el equivalente a una tupla con nombres. Las funciones de validación suelen devolver `(bool ok, string error)` con el mismo espíritu.
