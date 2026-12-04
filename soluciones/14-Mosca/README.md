# 14. Cazar la mosca con matrices

## Enunciado

Juego de consola: una mosca se esconde en un tablero cuadrado y el jugador tiene un número limitado de intentos para cazarla.

- Configuración por argumentos: `jugador:X tam:Y mosca:Z` (vidas del jugador, tamaño del tablero, vidas de la mosca), validada con regex; si falla, se pide por teclado.
- Cada golpe se clasifica en **Acertado**, **Fallado** o **Casi** (casilla adyacente).
- Ganas si la mosca se queda sin vidas; pierdes si se agotan tus intentos.

## Conceptos clave

- **Matriz NxN** como tablero de juego
- **`struct Configuracion` y `struct Posicion`** con `required`/`init`
- **Enum `Golpeo`:** acertado, fallado, casi
- **Modelo `Mosca`:** vidas, estado derivado (`EstadoActual`) y método `Golpear()`
- **Validación de argumentos:** `Split(':')` + `int.TryParse` + regex de repuesto
- **Primary constructor:** `JuegoMoscaService(configuracion)` recibe la config al crear el servicio

## Solución

1. **`Program.cs`** valida los argumentos (`ValidarArgumentosEntrada`) o pide la configuración (`PedirConfiguracion`) con un bucle y regex hasta que la entrada sea correcta.
2. Crea el `JuegoMoscaService` con la configuración y ejecuta `JugarCazarMosca()`.
3. **`JuegoMoscaService.cs`** sortea la posición de la mosca, pide posiciones válidas al jugador, analiza cada golpe (adyacencias incluidas) y descuenta vidas a la mosca.
4. Al terminar, muestra si has ganado y **dibuja el tablero final** con la posición de la mosca.
5. **`Mosca.cs`** encapsula las vidas: `Golpear()` solo descuenta si `Vida > 0`.

## Diagrama

```mermaid
flowchart TD
    A[Program] --> B{Argumentos válidos?}
    B -->|No| C[PedirConfiguracion<br/>bucle con regex]
    B -->|Sí| D[JuegoMoscaService]
    C --> D
    D --> E[Sortear posición de la mosca]
    E --> F{"¿Golpe del jugador"}
    F -->|Acertado| G[Resta vida a la mosca]
    F -->|Casi| H[Feedback: estaba al lado]
    F -->|Fallado| I[Feedback: ni de cerca]
    G --> J{¿Vidas mosca = 0?}
    J -->|Sí| K[¡Has ganado!]
    J -->|No| F
    style A fill:#2196F3,color:#fff
    style G fill:#4CAF50,color:#fff
    style K fill:#4CAF50,color:#fff
    style H fill:#FF9800,color:#fff
    style I fill:#f44336,color:#fff
```

> 💡 **Consejo:** Fíjate en que **validas la entrada dos veces**: una con `TryParse` por argumentos y otra con regex en el teclado. Nunca confíes en lo que llegue de fuera, ni siquiera de tu propia línea de comandos.

> 📌 **Ejemplo real:** El "modo difícil" de muchos juegos de precisión funciona igual: el impacto se clasifica en acertado, cerca o fallo, y con esa información decides el siguiente movimiento. Aquí lo haces con la matriz y la enumeración `Golpeo`.
