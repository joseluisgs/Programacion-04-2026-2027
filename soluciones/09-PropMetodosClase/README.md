# 09. Propiedades, métodos y miembros de clase

## Enunciado

Separar lo que pertenece a **cada objeto** de lo que pertenece a **la clase entera**, usando un contador de personas como hilo conductor, más una clase estática de utilidades.

1. **`Persona`**: propiedades de instancia (`Nombre`, `Edad`, `Id`) y miembros estáticos (`ContadorPersonas`, `MensajeCompartido`).
2. **`Utilidades`**: clase `static` con `EsPalindromo()`, `EsPar()` y `EsPrimo()`.

## Conceptos clave

- **Miembro de instancia:** vive en cada objeto (`Nombre`)
- **Miembro estático:** vive en la clase, compartido por todos (`ContadorPersonas`)
- **Contador de instancias:** el constructor incrementa el estático en cada `new`
- **Propiedad estática con `private set`:** solo la clase la modifica
- **Método estático:** se llama sin objeto, `Persona.MostrarContadorPersonas()`
- **Clase estática:** no se instancia; agrupa funciones (`Utilidades`)

## Solución

1. **`Persona.cs`** declara `public static int ContadorPersonas { get; private set; }` y el constructor lo incrementa.
2. `Id` se deriva del contador: cada persona nace con un identificador distinto.
3. **`Program.cs`** crea dos personas, muestra cómo el contador sube de 1 a 2 y cómo `MensajeCompartido` cambia para **todas** a la vez.
4. Llama al método estático `MostrarContadorPersonas()` y a `Utilidades.EsPalindromo("radar")` (devuelve `true`) sin crear ningún objeto.

## Diagrama

```mermaid
flowchart TD
    A[Program] --> B["new Persona() #1<br/>ContadorPersonas = 1"]
    A --> C["new Persona() #2<br/>ContadorPersonas = 2"]
    B --> D["Nombre, Edad, Id<br/>propiedades de instancia"]
    E["Persona.MensajeCompartido<br/>compartido por todas"] --> B
    E --> C
    A --> F["Persona.MostrarContadorPersonas()<br/>método estático"]
    A --> G["Utilidades.EsPalindromo('radar')<br/>clase estática, sin instanciar"]
    style A fill:#2196F3,color:#fff
    style D fill:#4CAF50,color:#fff
    style E fill:#FF9800,color:#fff
    style F fill:#9C27B0,color:#fff
    style G fill:#607D8B,color:#fff
```

> ⚠️ **Advertencia:** Un miembro `static` es **uno solo para todos los objetos**. Si guardas ahí un dato de un usuario concreto, todos los demás lo compartirán sin querer.

> 📌 **Ejemplo real:** El número de usuarios registrados de una app es un contador estático: pertenece a la aplicación entera, no a ningún usuario. En cambio, tu nombre de usuario es de tu objeto y solo tuyo.
