// ============================================================
// DAWBank — punto de entrada
// ============================================================
// Este fichero NO tiene lógica de negocio: solo configura el
// logger y lanza el SistemaBancario (clase estática), que es
// donde viven el menú, las entradas y las salidas.

using DAWBank.Services;
using Serilog;

// Configuración de Serilog: Debug (traza interna), Info (operaciones)
// y Error (excepciones). Así el alumno ve el paso de información.
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.Console()
    .CreateLogger();

// El SistemaBancario es la única puerta de entrada y, a su vez,
// crea (o mejor: usa) la instancia única del Banco.
SistemaBancario.Iniciar();

Log.CloseAndFlush();
