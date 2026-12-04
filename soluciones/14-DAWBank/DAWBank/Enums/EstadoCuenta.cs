namespace DAWBank.Enums;

/// <summary>
/// Estado de una cuenta bancaria. Los valores numéricos son explícitos
/// (Operativa = 0, Bloqueada = 1, Cancelada = 2) porque así se pueden
/// guardar y comparar como números.
/// </summary>
public enum EstadoCuenta
{
    /// <summary>La cuenta admite ingresos y retiradas.</summary>
    Operativa = 0,

    /// <summary>La cuenta no admite operaciones hasta que se reactive.</summary>
    Bloqueada = 1,

    /// <summary>Cuenta cerrada: no admitirá más operaciones.</summary>
    Cancelada = 2
}
