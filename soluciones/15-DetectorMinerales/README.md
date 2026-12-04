# 15. Detector de minerales 2D

## Enunciado

Simular una sonda espacial que explora un mapa de 10×10 buscando minerales, con movimiento aleatorio, probabilidades y barra de progreso.

- Mapa inicial con mineral en cada casilla al 50% (máximo 20 unidades por casilla).
- La sonda se mueve en dirección aleatoria durante 30 pasos, con probabilidad del 50% de extraer mineral y del 30% de cambiar de dirección.
- Informe final: tiempo empleado, mineral total y posición final.

## Conceptos clave

- **`static class Configuracion`:** todos los parámetros centralizados como `static readonly`
- **Matriz de dominio:** `Mineral[,]` con records ligeros (`Mineral`, `Resultado`)
- **`struct Posicion` y `struct Direccion`:** desplazamientos en la cuadrícula
- **`Random.Shared`:** generador aleatorio compartido y thread-safe
- **Barra de progreso:** se redibuja en la misma línea con `\r`
- **Pausa entre pasos:** `Thread.Sleep(PauseTime)` para que se pueda ver la simulación

## Solución

1. **`Configuracion.cs`** reúne tamaño, probabilidades, pausas y tiempos: cambiar el juego es cambiar una constante.
2. **`SondaEspacialService.cs`** crea el mapa (`CrearMapa`), sortea la posición inicial y recorre los pasos con `IniciarExploracion()`.
3. En cada paso decide dirección (`GetRandomDirection`, `GetAndThinkNewDirection`), comprueba bordes (`IsEndMap`), busca mineral (`BuscarMineral`) y actualiza el progreso.
4. **`Program.cs`** pinta el mapa inicial, lanza la exploración y muestra el `Resultado` (tiempo, cantidad, posición) con el mapa final.

## Diagrama

```mermaid
flowchart TD
    A[Program] --> B[Crear mapa 10x10<br/>50% de mineral]
    B --> C[Sortear posición inicial]
    C --> D{"Paso 1..30"}
    D --> E{¿Borde?}
    E -->|Sí| F[Cambiar dirección]
    E -->|No| G{¿Mineral y 50% suerte?}
    G -->|Sí| H[Extraer 2 unidades]
    G -->|No| I[Avanzar]
    F --> J[Barra de progreso con \r]
    H --> J
    I --> J
    J --> D
    D -->|Fin| K[Resultado: tiempo, cantidad, posición]
    style A fill:#2196F3,color:#fff
    style H fill:#4CAF50,color:#fff
    style K fill:#9C27B0,color:#fff
    style F fill:#FF9800,color:#fff
```

> 💡 **Truco:** Mover una pieza en una matriz es sumar su `Direccion` a su `Posicion` (`Fila + dir.Fila`). Cuando choque con un borde, no la saques del tablero: cámbiale la dirección.

> 📌 **Ejemplo real:** Los robots de limpieza domésticos recorren la casa con esta misma lógica: mapa, posición, dirección, choque con el borde y decisión aleatoria de giro. Tú lo tienes en 150 líneas y una matriz.
