# 14. DAWBank — banco con cuentas, excepciones y singleton

## Enunciado

Hay que desarrollar una aplicación de consola para gestionar las cuentas de un banco:

- El banco maneja **cinco cuentas de prueba** entre las que el usuario puede operar.
- Cada cuenta tiene **id** (autonumérico), **titular**, **saldo**, **estado** —`Operativa`, `Bloqueada` o `Cancelada`— y **fecha de creación**.
- El usuario elige desde un **menú**: consultar la información de una cuenta por su id, **ingresar** dinero, **retirar** dinero, **transferir** entre dos cuentas y ver el **listado de cuentas ordenado por saldo** de mayor a menor.
- **Reglas de negocio**: solo se puede operar con cuentas en estado `Operativa`; las cantidades deben ser **mayor que cero**; para retirar hace falta **saldo suficiente**; no se puede transferir de una cuenta a sí misma. **Si alguna regla no se cumple, el programa informa del error y sigue funcionando** (no se corta).
- Dos cuentas se consideran **iguales** si tienen el mismo **titular y saldo**, aunque tengan distinto id, fecha o estado; y cada cuenta debe poder **describirse en texto** para mostrarse en pantalla.
- Las **fechas y los importes** se muestran en formato español (coma decimal y `€`), y el sistema debe dejar **registro de actividad** de lo que hace: qué se ha creado, qué operación se ha completado y qué ha fallado, con su motivo.

## Requisitos funcionales

| # | Requisito |
| :--- | :--- |
| **RF-1** | **Consultar información**: mostrar la ficha de la cuenta con un id dado; si no existe, excepción. |
| **RF-2** | **Ingresar**: solo si la cuenta está **Operativa** y la cantidad es **mayor que cero**; si no, excepción. |
| **RF-3** | **Retirar**: solo si está **Operativa**, la cantidad es **mayor que cero** y el saldo es **≥** la cantidad; si no, excepción. |
| **RF-4** | **Transferir**: mueve dinero de una cuenta origen a otra destino; mismo id de origen y destino → excepción; toda la validación ocurre **antes** de tocar el dinero. |
| **RF-5** | **Listado**: devolver las cuentas ordenadas por saldo de **mayor a menor** —el *qué*; el algoritmo impuesto está en **RNF-4**—. |
| **RF-6** | **Ids autonuméricos**: cada cuenta nueva recibe un id distinto (1, 2, 3…) y ese id **no cambia jamás**. |
| **RF-7** | **Igualdad y representación**: dos cuentas son iguales con el mismo **titular y saldo** (no id, fecha ni estado), y cada cuenta debe poder **describirse en texto**. |

## Requisitos de información

Aquí solo se describe **qué datos** guarda el sistema y qué reglas deben cumplir. El **cómo** —qué mecanismo de C# se usa para conseguir cada regla— no es requisito: es decisión de diseño y está en el apartado siguiente.

**Atributos de `Cuenta`:**

| Dato | Tipo | Regla de integridad |
| :--- | :--- | :--- |
| `Id` | `int` | Autonumérico: cada cuenta nueva recibe uno distinto (1, 2, 3…); no cambia después de crearse |
| `Titular` | `string` | No puede estar vacío |
| `Saldo` | `decimal` | **Siempre ≥ 0**: nunca negativo |
| `Estado` | `EstadoCuenta` | `Operativa`, `Bloqueada` o `Cancelada`; solo se fija al crear la cuenta |
| `FechaCreacion` | `DateTime` | Momento **exacto** en el que se crea la cuenta |

**Datos del banco:**

| Dato | Descripción |
| :--- | :--- |
| Cuentas | Las **cinco cuentas de prueba** entre las que se opera: 3 `Operativa`, 1 `Bloqueada`, 1 `Cancelada` |
| Saldos | Cambian con cada ingreso, retirada y transferencia |

## Requisitos no funcionales

Los funcionales dicen **qué** hace el programa; estos dicen **cómo debe ser** y **acotan la solución**: no añaden funciones, pero te cierran la puerta a ciertos caminos.

| # | Requisito no funcional | Qué acota |
| :--- | :--- | :--- |
| **RNF-1** | **Trazabilidad**: registro de actividad completo —arranque, creaciones, operaciones y errores con su motivo— con niveles `Debug`, `Info`, `Warning` y `Error`, usando **Serilog** | La herramienta ya está elegida: no vale cualquier librería de log, ni registrar solo los errores |
| **RNF-2** | **Formato español**: importes y fechas se presentan en la cultura `es-ES` (por ejemplo, `1.250,50 €` y `2/12/2026 13:21`) | Acota la salida: no vale el formato invariante ni el inglés |
| **RNF-3** | **Robustez**: si una operación falla, el programa informa del error y **sigue funcionando** (no se corta) | Acota el flujo: no basta con dejar estallar la excepción; hay que capturarla en la frontera del programa |
| **RNF-4** | **Algoritmo de ordenación**: el listado se ordena con la **burbuja** (repaso de la UD03) | Acota el algoritmo: no vale `Array.Sort` ni LINQ `OrderBy` |

> 📝 **Nota:** eso es exactamente lo que hace un RNF: no te dice qué función programar, pero te limita los caminos. Por eso `Serilog` está **aquí** y no en el diseño: nos lo piden. En cambio, **cómo** lo usamos (qué clase escribe qué nivel) sí es decisión nuestra y está más abajo.

## Cómo lo hemos diseñado, línea a línea

Los requisitos de arriba dicen **qué** pide el programa; este es el desglose de **cómo** lo hemos diseñado: qué decidimos por cada línea del enunciado y por qué. Sin requisitos no hay decisiones que tomar.

| Lo que pide el enunciado | Decisión de diseño | Por qué |
| :--- | :--- | :--- |
| Cinco cuentas de prueba | Clase estática `GeneradorSemillas` que devuelve el array con5 cuentas (3 operativas, 1 bloqueada, 1 cancelada) | Los datos de prueba no se mezclan con la lógica, y tener estados distintos deja ver su efecto sin menús de más |
| Cuenta con id, titular, saldo, estado y fecha | Clase `Cuenta` con **propiedades** (`get`, `init`, `private set`) y `Saldo` con el **`field` de C# 14** | Las propiedades controlan quién escribe (punto 7) y el propio `setter` garantiza el invariante **saldo ≥ 0** por cualquier camino |
| Requisito: `Titular` no vacío | Excepción `ArgumentException` **en el constructor** | El constructor fija el estado inicial y rechaza los datos inválidos: una cuenta sin titular no debería existir (punto 6) |
| Id autonumérico | Contador `static` privado (`++_contadorId`) dentro de `Cuenta` | El contador pertenece a la clase, no a cada cuenta (punto 7) |
| Estado `Operativa` / `Bloqueada` / `Cancelada` | `enum EstadoCuenta` con valores numéricos 0, 1 y 2 | Los enums están en el punto 8; con números se guarda y se compara |
| Fecha de creación | `DateTime.Now` asignado **en el constructor** | El estado inicial lo decide el constructor (punto 6) |
| Igualdad por titular y saldo | `Equals` y `GetHashCode` **siempre juntos**, dejando fuera id, fecha y estado | Regla del punto 5: si van por separado, se rompen las colecciones |
| Describirse en texto | `ToString()` en **una línea** usando las utilidades del `Formateador` | El modelo se describe a sí mismo; la presentación completa la compone el `Banco` |
| Reglas que, al fallar, informan sin cortar el programa | `Validador` **estático** aplicado **dos veces** (el `Banco` antes de tocar dinero y la `Cuenta` dentro de sus métodos: doble barrera); excepciones de la BCL capturadas con un `try/catch` general en cada operación del menú | Las reglas no tienen estado → métodos estáticos (punto 7); aún **no se ha visto herencia**, por eso no inventamos excepciones propias (punto 12); en la frontera del programa lo que importa es el mensaje |
| El banco maneja las cuentas | **Singleton**: propiedad `Instancia` + constructor `private`, con el array fijo de5 | Si cada operación creara un banco nuevo, cada uno tendría sus propias cuentas: estado duplicado y operaciones que no se ven entre sí (punto 11) |
| Listado ordenado por saldo (con burbuja: RNF-4) | Burbuja **sobre una copia** (`Clone()`) | El orden y el algoritmo los pide el ejercicio; **nuestra** decisión es ordenar sobre una copia: el array interno del banco no se expone |
| Menú de consola con entrada y salida | `SistemaBancario`, clase estática **dueña única de la consola** | Separación entre vista y modelo: el resto de las clases no lee ni escribe (MVC, punto 13) |
| Fechas e importes en formato español | `Formateador` con campo `CultureInfo` estático `internal` (`es-ES`) | Utilidad pura compartida: valores sueltos → texto |
| Registro de actividad | Serilog con niveles `Debug`, `Info`, `Warning` y `Error` | Cada clase cuenta su parte: trazas internas, operaciones completadas, rechazos y fallos |

Cada decisión se explica en detalle más abajo: los diagramas, la sección del singleton, la del `Validador` y la de MVC.

## Diagrama entidad-relación

Un banco tiene **muchas** cuentas: una relación uno a muchos.

```mermaid
erDiagram
    BANCO ||--o{ CUENTA : "gestiona"
    BANCO {
        int id "instancia única"
    }
    CUENTA {
        int id PK "autonumérico"
        string titular "no vacío"
        decimal saldo "siempre >= 0"
        int estado "0 Operativa, 1 Bloqueada, 2 Cancelada"
        datetime fechaCreacion "momento del alta"
    }
```

## Diagrama de clases

```mermaid
classDiagram
    class Cuenta {
        -int _contadorId$
        +int Id
        +string Titular
        +decimal Saldo
        +EstadoCuenta Estado
        +DateTime FechaCreacion
        +Ingresar(decimal cantidad)
        +Retirar(decimal cantidad)
        +Equals(object obj)
        +GetHashCode()
        +ToString()
    }
    class Banco {
        -Banco _instancia$
        -Cuenta[] _cuentas
        +Banco Instancia
        +Informacion(int id)
        +Ingresar(int id, decimal cantidad)
        +Retirar(int id, decimal cantidad)
        +Transferir(int origen, int destino, decimal cantidad)
        +Listado()
    }
    class Validador {
        +ValidarCantidad(decimal cantidad)
        +ValidarOperativa(EstadoCuenta estado)
        +ValidarSaldoSuficiente(decimal saldo, decimal cantidad)
    }
    class Formateador {
        +FormatearMoneda(decimal valor)
        +FormatearFecha(DateTime fecha)
    }
    class GeneradorSemillas {
        +Generar()
    }
    class SistemaBancario {
        +Iniciar()
    }
    Banco "1" o-- "*" Cuenta : "contiene"
    SistemaBancario --> Banco : "usa"
    Banco ..> GeneradorSemillas : "siembra"
    Banco ..> Validador : "valida"
    Cuenta ..> Validador : "valida"
    Cuenta ..> Formateador : "formatea"
```

Lectura del diagrama, clase por clase:

- **`Cuenta`**: sus datos (propiedades) y sus acciones (`Ingresar`, `Retirar`); el campo `_contadorId` lleva `$` porque es **estático** (compartido por todas las cuentas).
- **`Banco`**: el único que tiene el array de cuentas; su constructor es `private` y expone `Instancia` (singleton).
- **`Validador`**, **`Formateador`**, **`GeneradorSemillas`**: clases **estáticas** — sin estado y sin `new`.
- **`SistemaBancario`**: la única que habla con la consola; llama al `Banco`.

## Flujo: ingresar dinero

```mermaid
flowchart TD
    A["Menú: opción 2"] --> B["Pedir id y cantidad"]
    B --> C{"¿Existe la cuenta?"}
    C -->|No| X["❌ Excepción"]
    C -->|Sí| D{"¿Cantidad > 0?"}
    D -->|No| X
    D -->|Sí| E{"¿Está operativa?"}
    E -->|No| X
    E -->|Sí| F["Se suma al saldo<br/>(el setter vuelve a validar ≥ 0)"]
    F --> G["✅ Ingreso realizado"]
    X --> H["El catch general muestra<br/>el mensaje en consola"]
    style A fill:#2196F3,color:#fff
    style B fill:#607D8B,color:#fff
    style C fill:#FF9800,color:#fff
    style D fill:#FF9800,color:#fff
    style E fill:#FF9800,color:#fff
    style F fill:#4CAF50,color:#fff
    style G fill:#4CAF50,color:#fff
    style X fill:#f44336,color:#fff
    style H fill:#9C27B0,color:#fff
```

Fíjate en el orden: **primero se valida todo** y solo al final se toca el saldo. Si algo falla en el camino, la excepción sube hasta el `try/catch` del método del menú y el usuario ve el mensaje.

## Flujo: transferir dinero

```mermaid
flowchart TD
    A["Menú: opción 4"] --> B["Pedir origen, destino y cantidad"]
    B --> C{"¿Origen = destino?"}
    C -->|Sí| X["❌ Excepción"]
    C -->|No| D{"¿Las dos cuentas existen<br/>y están operativas?"}
    D -->|No| X
    D -->|Sí| E{"¿El origen tiene<br/>saldo suficiente?"}
    E -->|No| X
    E -->|Sí| F["Validación completa:<br/>NADA se ha tocado aún"]
    F --> G["Retirar del origen<br/>e ingresar en el destino"]
    G --> H["✅ Transferencia realizada"]
    X --> I["El catch general muestra<br/>el mensaje en consola"]
    style A fill:#2196F3,color:#fff
    style B fill:#607D8B,color:#fff
    style C fill:#FF9800,color:#fff
    style D fill:#FF9800,color:#fff
    style E fill:#FF9800,color:#fff
    style F fill:#9C27B0,color:#fff
    style G fill:#4CAF50,color:#fff
    style H fill:#4CAF50,color:#fff
    style X fill:#f44336,color:#fff
    style I fill:#9C27B0,color:#fff
```

## Secuencia de las operaciones: sigue el log

Estos son los caminos que recorre el programa, a **alto nivel** y **con el log real**: lo que ves en cada `Note` es literalmente lo que imprime Serilog. Fíjate en dos cosas que se repiten en todos: siempre se pasa por el **Validador** y siempre se llega hasta el **modelo** (`Cuenta`), que es quien aplica el cambio.

> 📝 **Nota:** Para que los diagramas no se disparen de ancho, las llamadas al `Validador` van sin argumentos; en el código son `ValidarCantidad(cantidad)`, `ValidarOperativa(estado)` y `ValidarSaldoSuficiente(saldo, cantidad)` — **valores sueltos**, nunca la cuenta entera.

### Informar de una cuenta

Informar solo **lee**, así que aquí **no hay Validador**: no se toca dinero, no hay nada que validar. Lo único que puede fallar es que la cuenta no exista.

```mermaid
sequenceDiagram
    participant V as Vista
    participant B as Banco
    participant M as Modelo
    V->>B: Informacion(1)
    B->>M: ObtenerCuenta(1)
    Note over B: DBG Componiendo la ficha de la cuenta 1
    M-->>B: la cuenta encontrada
    B-->>V: ficha formateada
    Note over V: imprime la ficha en pantalla
```

### Ingresar dinero

El **Banco valida primero** y luego la **Cuenta vuelve a validar** dentro: esa es la doble barrera, y el saldo lo aplica el `setter` del modelo.

```mermaid
sequenceDiagram
    participant V as Vista
    participant B as Banco
    participant Val as Validador
    participant M as Modelo
    V->>B: Ingresar(1, 50)
    B->>Val: ValidarCantidad(50)
    B->>Val: ValidarOperativa
    B->>M: Ingresar(50)
    M->>Val: 2.ª barrera
    M->>M: Saldo += 50
    Note over M: DBG Ingreso: 50
    M-->>B: OK
    Note over B: INF Ingreso: 50
    B-->>V: completado
    Note over V: ✅ en pantalla
```

### Retirar dinero

Igual que al ingresar, pero con una regla más: **saldo suficiente**. Se comprueba todo **antes** de restar nada.

```mermaid
sequenceDiagram
    participant V as Vista
    participant B as Banco
    participant Val as Validador
    participant M as Modelo
    V->>B: Retirar(1, 100)
    B->>Val: ValidarCantidad(100)
    B->>Val: ValidarOperativa
    B->>Val: ValidarSaldoSuficiente
    B->>M: Retirar(100)
    M->>Val: 2.ª barrera
    M->>M: Saldo -= 100
    Note over M: DBG Retirada: 100
    M-->>B: OK
    Note over B: INF Retirada: 100
    B-->>V: completado
    Note over V: ✅ en pantalla
```

### Transferir dinero

**Toda la validación va antes de tocar dinero**: si algo falla en cualquier paso, ninguna de las dos cuentas se ha movido.

```mermaid
sequenceDiagram
    participant V as Vista
    participant B as Banco
    participant Val as Validador
    participant M as Modelo
    V->>B: Transferir(1, 2, 50)
    B->>B: ¿origen = destino?
    B->>Val: ValidarCantidad(50)
    B->>Val: ValidarOperativa
    B->>Val: ValidarSaldoSuficiente
    Note over B: NADA tocado aún
    B->>M: origen.Retirar(50)
    B->>M: destino.Ingresar(50)
    Note over B: INF Transferencia
    B-->>V: completado
    Note over V: ✅ en pantalla
```

### El camino del error

Da igual la operación o la regla que se salte (cantidad ≤ 0, cuenta bloqueada, saldo insuficiente, id inexistente): el recorrido es **siempre el mismo**, y el programa **no se corta**.

```mermaid
sequenceDiagram
    participant V as Vista
    participant B as Banco
    participant Val as Validador
    participant M as Modelo
    V->>B: Ingresar(3, 50)
    B->>Val: ValidarOperativa
    Note over Val: WRN Bloqueada
    Val--xB: lanza excepción
    Note over M: saldo intacto
    B--xV: burbujea
    Note over V: catch: ERR + ❌
    Note over V: vuelve al menú
```

En el diagrama pone «lanza excepción» para que quepa; en el código es `throw new InvalidOperationException(...)`. **Quien lanza decide el tipo** (`ArgumentException` si el id no existe, `ArgumentOutOfRangeException` si la cantidad no es positiva…) y el `catch (Exception ex)` general de la vista lo muestra igual a todos.

> 💡 **Consejo:** imprime el programa, elige una operación y **sigue el orden de los bloques `DBG → INF` en la consola**: si los ves aparecer en el mismo orden que en estos diagramas, el programa está bien diseñado — la capa que habla en el log es la capa que hace el trabajo.

## Por qué el `Banco` debe ser singleton

Imagina que **no** lo fuera: cada vez que el menú necesitara el banco haría `new Banco()`. El resultado sería desastroso:

1. **Cada instancia crearía sus propias5 cuentas semilla** con ids nuevos: el "ingreso" que haces en la opción 2 caería en un banco y la "consulta" de la opción 1 iría a **otro banco distinto** con otros datos.
2. **El estado se duplica**: en vez de un juego de5 cuentas, tendrías N juegos de5; los cambios de una operación "se pierden" para las siguientes.
3. **Los ids se dispararían**: el contador es estático, pero las semillas se repetirían en cada instancia y la numeración no tendría sentido.

La solución es el patrón **singleton** de la 11.1: un campo `static readonly` con la instancia, una propiedad `Instancia` para acceder a ella y un **constructor `private`** que impide el `new` desde fuera. Así hay **un solo banco, un solo array y un solo estado** que todas las operaciones comparten.

> 📝 **Nota:** no confundas los dos "únicos": `SistemaBancario` es una clase **`static`** (no tiene instancias: es un espacio de trabajo con el menú), mientras que `Banco` es una clase **normal con instancia única** (singleton: tiene estado —el array— que hay que compartir).

## El `Validador`: dos barreras y por qué es estático

El análisis de diseño, en tres preguntas:

**¿Hace falta un validador?** Sí, pero **estático**: las reglas («la cantidad tiene que ser positiva», «la cuenta tiene que estar operativa») no dependen de ningún estado, así que son **métodos estáticos** (punto 7) que se llaman directamente, sin crear objetos ni **inyectar dependencias** (esa técnica llega más adelante, en el punto 11; aquí solo se menciona).

**¿Dónde se aplica? En los dos sitios, a propósito (doble barrera):**

- **La `Cuenta` se valida a sí misma** dentro de `Ingresar` y `Retirar`: la clase **garantiza su invariante** aunque alguien la llame directamente desde otro sitio (`miCuenta.Ingresar(-5)` reventaría igual).
- **El `Banco` valida antes de empezar** cada operación: falla **antes de tocar dinero** y con contexto de negocio (¿existe el id?, ¿es la misma cuenta origen y destino?, ¿hay saldo para transferir?).

No es redundancia: es **defensa en profundidad**. Sin la validación del `Banco`, una transferencia fallida podría dejar la cuenta origen ya vaciada; sin la de la `Cuenta`, cualquier código podría romper el estado de una cuenta.

**¿Y qué recibe?** Solo **valores sueltos**: `decimal` y `EstadoCuenta`, **nunca la cuenta entera**. Una utilidad no debe depender del modelo —al Validador solo le importan los datos que comprueba—, así que sirve igual para cualquier cuenta y se puede probar sin montar nada.

**¿Por qué excepciones del sistema?** Porque **todavía no se ha visto herencia**, así que no podemos inventar nuestras clases de excepción (`SaldoInsuficienteException`…). Usamos las de la BCL que ya conocemos (punto 12): `ArgumentOutOfRangeException` (cantidad ≤ 0), `ArgumentException` (id inexistente o mismo origen y destino) e `InvalidOperationException` (no operativa o saldo insuficiente).

**¿Y quién las captura?** Cada método del menú envuelve su operación en `try { ... } catch (Exception ex) { RegistrarError(ex); }`: **un solo catch general**, porque en la frontera del programa lo que nos interesa es **el mensaje** de lo que ha fallado para enseñárselo al usuario (y `Log.Error` para el desarrollador). El **tipo** concreto lo decide quien lanza: el `Validador` y la `Cuenta`.

## Formateador y logs: el viaje de la información

- **`Formateador`**: clase estática con un campo `internal static readonly CultureInfo` (`es-ES`) que formatea monedas (`1.250,50 €`) y fechas (`2/12/2026 13:21`). Es una **utilidad pura**: recibe valores sueltos —un `decimal`, un `DateTime`— y devuelve texto; no conoce objetos ni compone fichas completas. Quien compone la ficha es `Banco.Informacion` (con esas utilidades), y el `ToString()` de `Cuenta` se describe a sí mismo en una línea también con ellas.
- **Serilog**: configurado en `Program.cs` con nivel `Debug`. Quién escribe qué:

| Nivel | Quién lo emite | Ejemplo de mensaje |
| :--- | :--- | :--- |
| **Debug** | `GeneradorSemillas`, `Formateador`, `Cuenta` (cada ingreso/retirada), `Banco` (ficha y burbuja) | `Ingreso en cuenta 1: 50. Saldo ahora: 1300.50` |
| **Info** | Arranque, creación del banco y operaciones completadas | `Ingreso de 50 en la cuenta 1. Saldo: 1300.50` |
| **Warning** | Rechazos del `Validador` y búsquedas fallidas | `Cantidad no válida: -5` |
| **Error** | El `catch` general de cada operación del menú | `Operación no completada: La cantidad debe ser mayor que cero...` |

📌 **Ejemplo real:** En la consola verás entrelazados los cuatro niveles: primero los `DBG` de la preparación, luego el `INF` de la operación —o el `WRN`+`ERR` si algo falla—. Ese es exactamente el mapa que un desarrollador mira cuando un banco "no va".

## Estructura del código y guía de lectura

```
14-DAWBank/
├── 14-DAWBank.slnx
├── README.md
└── DAWBank/
    ├── Program.cs                  ← solo configura Serilog y lanza el sistema
    ├── Models/Cuenta.cs            ← la clase con propiedades (C# 14)
    ├── Enums/EstadoCuenta.cs       ← el enum numérico de estados
    └── Services/
        ├── SistemaBancario.cs      ← menú, entradas, salidas y try/catch
        ├── Banco.cs                ← singleton con el array de5 cuentas
        ├── Validador.cs            ← reglas estáticas (doble barrera)
        ├── Formateador.cs          ← es-ES para moneda y fecha
        └── GeneradorSemillas.cs    ← las5 cuentas de prueba
```

Léelo en este orden:

1. **`Program.cs`** (15 líneas): configura el logger y lanza `SistemaBancario.Iniciar()`. Nada más.
2. **`SistemaBancario`**: el "mostrador" del banco. Aquí viven el menú, las lecturas (`LeerEntero`, `LeerDecimal` — que aceptan coma o punto) y la impresión; cada operación tiene su `try/catch` con un solo `catch (Exception ex)`.
3. **`Banco`**: el cerebro. Busca cuentas (`ObtenerCuenta` lanza excepción si no existe), valida con el `Validador`, aplica la operación delegando en la `Cuenta` y ordena con burbuja.
4. **`Cuenta`**: los datos y sus invariantes. Propiedades con `get` (y `init`/`private set`), el `Saldo` con **`field` de C# 14** que impide saldos negativos, `Equals`/`GetHashCode` por titular y saldo, y `ToString` que se describe en una línea con las utilidades del `Formateador`.
5. **`Validador`**, **`Formateador`**, **`GeneradorSemillas`**: clases estáticas, sin estado: reglas, formato y datos de prueba.

## ¿Por qué usamos arquitecturas?

Una **arquitectura** es el **plano del programa**: dice qué va en cada sitio **antes** de escribir una sola línea de código. Igual que un arquitecto decide dónde van la cocina y los baños antes de que el albañil levante un ladrillo, tú decides dónde van los datos, dónde la lógica y dónde se pinta la información.

¿Qué aporta en la práctica? Cinco cosas muy concretas:

- **Orden**: cada archivo tiene un trabajo y lo encuentras sin buscar: ¿los datos? en `Models/`. ¿el menú? en `SistemaBancario`.
- **Cambios seguros**: cambiar el menú no rompe las cuentas; si mañana la consola se convierte en una aplicación gráfica, el modelo ni se entera.
- **Errores localizados**: cuando algo falla, sabes en qué capa está el problema mirando qué clase lo ha lanzado.
- **Trabajo en equipo**: dos personas pueden tocar la vista y el modelo a la vez sin pisarse.
- **Reutilización**: el `Validador` sirve para este programa y para el siguiente, porque no depende de la interfaz.

Y sobre todo esto:

> ⚠️ **Lo importante: el diseño va ANTES del IDE.** La tentación es abrir Rider y empezar a teclear hasta que compile — eso es construir sin plano: al final hasta puede funcionar, pero nadie sabe por qué y el primer cambio lo rompe todo. El camino correcto es siempre el mismo: **Análisis → Diseño → Codificación** (primero el papel, luego el código). En este proyecto el "papel" ya está hecho: los requisitos, los diagramas y el reparto MVC **son** la solución; el IDE solo los convierte en teclas. Cuando tengas un ejercicio delante, escribe primero qué necesitas y cómo se relaciona **antes** de abrir el IDE: es lo que separa resolver de teclear, y es exactamente como se resuelve en el examen.

## MVC: quién hace qué en DAWBank

**MVC** son las siglas de *Model-View-Controller* (Modelo, Vista, Controlador). Es un patrón muy sencillo en el fondo: **repartir el programa en tres partes con trabajos distintos, para que cada cosa viva en su sitio**. La idea en una sola frase: *los datos no hablan directamente con la consola; hay un intermediario que lo ordena todo*.

La analogía del restaurante, que es la más fácil de recordar:

- El **cocinero** (el Modelo) sabe cocinar y conoce los ingredientes: no habla con el cliente.
- El **camarero** (la Vista) es quien atiene al cliente, teclea el pedido y trae el plato: no cocina.
- El **jefe de sala** (el Controlador) recibe el pedido, comprueba si se puede hacer, manda a la cocina y coordina.

Si mezclas los oficios —el cocinero cobrando y el camarero decidiendo el menú—, cualquier cambio se vuelve un desastre. Con MVC, si cambias el camarero (la vista), la cocina ni se entera.

> 📝 **Nota:** Esto es una versión **simplificada del MVC** de las aplicaciones web (en consola no hay ventanas), pero la idea es exactamente la misma: y además es el mismo espíritu de la **separación de capas** del punto 13.

### Cómo se reparte en DAWBank

| Parte MVC | Qué es en este programa | Clases | Su trabajo |
| :--- | :--- | :--- | :--- |
| **Modelo** | Los datos y sus reglas | `Cuenta`, `EstadoCuenta` | Guardar titular, saldo, estado y fecha; garantizar que **nunca** haya datos malos (saldo ≥ 0) |
| **Vista** | Lo que se ve y se teclea | `SistemaBancario` | Pintar el menú, leer el teclado y escribir resultados: la **única** clase que toca la consola |
| **Controlador y servicios** | El intermediario que coordina | `Banco` (controlador); `Validador`, `Formateador`, `GeneradorSemillas` (servicios) | Recibir la petición, validarla, aplicar la operación y devolver los datos ya formateados |

### ¿Por qué así está todo más limpio?

- **Cada clase hace una sola cosa**: `Cuenta` no sabe que existe una consola; `SistemaBancario` no sabe cómo se calcula una transferencia.
- **Puedes cambiar la vista sin tocar el modelo**: si mañana el menú se convierte en una aplicación gráfica, `Cuenta` y `Banco` no se modifican ni una línea.
- **Se puede probar por partes**: el `Validador` se puede llamar desde cualquier sitio, sin montar toda la interfaz.
- **Los errores van a su sitio**: quien **lanza** la excepción (modelo y servicios) decide el mensaje; quien la **captura** (la vista) la enseña en pantalla.

### El MVC en una secuencia

Este es el **mismo camino** del diagrama *Secuencia: una transferencia* de más arriba, pero visto **por capas**: quién empieza, quién manda y quién devuelve el resultado.

```mermaid
sequenceDiagram
    participant V as Vista
    participant C as Controlador
    participant S as Validador
    participant M as Modelo
    V->>C: Ingresar(1, 100)
    C->>S: ¿Válida y operativa?
    S-->>C: Sí
    C->>M: Ingresar(100)
    M->>S: ¿Saldo sigue válido?
    S-->>M: Sí
    M-->>C: Saldo actualizado
    C-->>V: Completada
    Note over V: ✅ en pantalla
```

La traducción a clases es literal: **Vista** = `SistemaBancario`, **Controlador** = `Banco`, **Validador** = servicio, **Modelo** = `Cuenta`. Fíjate en las flechas de vuelta (`-->>`): cada dato sube una capa hasta que la Vista lo escribe en pantalla — **ninguna capa salta a otra por el camino**.

> 💡 **Truco para el examen:** si te preguntan qué es MVC aquí, la respuesta corta es: *el modelo son las cuentas, la vista es el menú de consola, y el Banco con sus servicios hace de controlador entre los dos*.

## Cómo probarlo

Ejecuta el proyecto y sigue este guion —cada línea es lo que escribes y lo que deberías ver:

| Objetivo | Acciones | Qué verás |
| :--- | :--- | :--- |
| Ver una cuenta | `1` → `1` | Ficha de Ana García con `1.250,50 €` |
| Ver el listado | `5` | Las5 cuentas ordenadas de mayor a menor saldo |
| Ingresar OK | `2` → `1` → `50` | `✅ Ingreso realizado` y saldo en `1300,50 €` |
| Cantidad no válida | `2` → `1` → `-5` | `❌ La cantidad debe ser mayor que cero` |
| Cuenta bloqueada | `2` → `3` → `10` | `❌ La cuenta 3 no está operativa (estado: Bloqueada)` |
| Id inexistente | `1` → `99` | `❌ No existe ninguna cuenta con id 99` |
| Misma cuenta | `4` → `1` → `1` → `10` | `❌ La cuenta origen y la destino no pueden ser la misma` |
| Formato raro | `2` → `1` → `abc` | `❌ Formato no válido...` y vuelve a pedir la cantidad |
| Ver los logs | (cualquier operación) | Líneas `DBG`, `INF`, `WRN` y `ERR` de Serilog |

> 💡 **Consejo para el examen:** si te preguntan por qué hay dos validaciones (Banco y Cuenta), la respuesta es *«defensa en profundidad: el Banco falla antes de tocar dinero y la Cuenta garantiza su invariante aunque la llamen directamente»*.
