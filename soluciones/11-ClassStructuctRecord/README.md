# 11. `class`, `struct` y `record`

## Enunciado

Comparar los tres tipos de referencia/valor de C# con la misma persona modelada de tres formas, y aplicarlo a un dominio real (naves y manifiestos).

1. **`PersonaClass`** (heap, pasa por referencia, mutable).
2. **`PersonaStruct`** (stack, pasa por valor, con `init`).
3. **`PersonaRecord`** (igualdad sintáctica, inmutable, con `with`).
4. **`Nave`**: clase con enum anidado, constructor validado con regex y un `Manifiesto` (struct) como entidad débil.

## Conceptos clave

- **`class`:** pasa por referencia; `p1 == p2` compara direcciones (por defecto)
- **`struct`:** pasa por valor; no aplica `ReferenceEquals`, se compara por contenido
- **`record`:** igualdad **sintáctica** por valores: `r1 == r2` es `true` con los mismos datos
- **`with`:** `r1 with { Nombre = "Bob" }` crea una copia modificada (los records son inmutables)
- **Enum anidado:** `Nave.Tipo` da contexto al enumerado
- **Entidad débil:** el `Manifiesto` solo existe si la nave es de carga (se valida en el setter con `field`)

## Solución

1. **`PersonaClass.cs` / `PersonaStruct.cs` / `PersonaRecord.cs`** implementan la misma información con sus semánticas.
2. **`Program.cs`** muestra las comparaciones: `==` de class (`false` entre iguales), `Equals` de struct (`true`), `==` de record (`true`) y `ReferenceEquals` de record (`false`).
3. Demuestra la inmutabilidad: `s1.Nombre = ...` **no compila**; en el record se usa `with`.
4. **`Nave.cs`** construye una nave con validación de id (`^[A-Z]{3}[0-9]{3}[A-Z]$`), reglas de manifiesto por tipo y un enum `Tipo` anidado.
5. **`Manifiesto.cs`** formatea peso y valor con la cultura `es-ES`.

## Diagrama

```mermaid
flowchart TD
    A[Tu dato] --> B[class<br/>referencia, mutable]
    A --> C[struct<br/>valor, init]
    A --> D[record<br/>valores, con with]
    B --> E["== compara dirección"]
    C --> F["Equals compara contenido"]
    D --> G["== compara igualdad sintáctica"]
    style A fill:#2196F3,color:#fff
    style B fill:#FF9800,color:#fff
    style C fill:#607D8B,color:#fff
    style D fill:#9C27B0,color:#fff
    style E fill:#f44336,color:#fff
    style F fill:#4CAF50,color:#fff
    style G fill:#4CAF50,color:#fff
```

> 💡 **Consejo:** **Record** para datos que se comparan por valor (DTOs, informes, mensajes), **struct** para valores pequeños e inmutables (posiciones, manifiestos), **class** para entidades con identidad y comportamiento (naves, usuarios).

> 📌 **Ejemplo real:** Dos billetes de tren con mismo origen, destino y fecha son "iguales" (record) pero son dos billetes distintos que alguien puede cancelar por separado: identidad y igualdad conviven, cada uno en su concepto.
