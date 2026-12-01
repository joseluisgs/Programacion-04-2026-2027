# 10. Patrón Singleton

## Enunciado

Garantizar que una clase tenga **una sola instancia** durante toda la ejecución, comparando el enfoque "normal" con las dos versiones del patrón.

1. **`NonSingleton`**: cualquiera puede hacer `new` y el contador se dispara: no hay control.
2. **`SingletonA`**: constructor `private` + método estático `Instancia()` con `??=` (creación bajo demanda).
3. **`SingletonB`**: constructor `private` + instancia estática creada al cargar la clase (eager) y expuesta como propiedad.

## Conceptos clave

- **Singleton:** patrón que controla la creación de una única instancia
- **Constructor `private`:** nadie puede hacer `new` desde fuera
- **`??=`:** asigna solo si aún es `null` (creación perezosa, thread-safe por el operador)
- **Propiedad estática `Instancia`:** acceso sin paréntesis (estilo B)
- **Eager vs lazy:** crear al arrancar vs crear al primer uso

## Solución

1. **`NonSingleton.cs`** hace `new` dos veces: el contador llega a 2 (demuestra el problema).
2. **`SingletonA.cs`** encapsula `private static SingletonA? _instancia` y lo devuelve con `Instancia()` usando `_instancia ??= new SingletonA();`.
3. **`SingletonB.cs`** usa `private static readonly SingletonB _instancia = new();` y lo expone con `public static SingletonB Instancia => _instancia;`.
4. **`Program.cs`** pide la instancia dos veces en ambos casos: los dos objetos devueltos son **el mismo** y el contador queda en 1.

## Diagrama

```mermaid
flowchart TD
    A[Program] --> B["SingletonA.Instancia()"]
    A --> C["SingletonA.Instancia()"]
    B --> D["_instancia ??= new SingletonA()<br/>solo la primera vez crea"]
    C --> D
    D --> E["Mismo objeto, contador = 1"]
    F["new NonSingleton() x2<br/>sin control"] --> G["Dos objetos, contador = 2"]
    style A fill:#2196F3,color:#fff
    style D fill:#4CAF50,color:#fff
    style E fill:#4CAF50,color:#fff
    style F fill:#f44336,color:#fff
    style G fill:#f44336,color:#fff
```

> 💡 **Consejo:** Elige `SingletonA` (lazy) cuando la creación sea costosa y quizá no se use; `SingletonB` (eager) cuando sea barata y necesites la instancia garantizada desde el primer milisegundo. El de CineService que verás más adelante usa el estilo A.

> 📌 **Ejemplo real:** El gestor de logs de una aplicación es Singleton: todos los módulos escriben en el **mismo** logger con la misma configuración. Si cada módulo hiciera `new Logger`, tendrías diez ficheros de log distintos.
