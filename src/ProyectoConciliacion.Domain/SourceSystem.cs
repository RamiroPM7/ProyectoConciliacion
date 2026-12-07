namespace ProyectoConciliacion.Domain;

/// <summary>The external systems whose information is reconciled.</summary>
public enum SourceSystem
{
    /// <summary>The accounting ledger.</summary>
    Erp = 1,

    /// <summary>The core banking system.</summary>
    Core = 2,

    /// <summary>The card processor.</summary>
    Cards = 3,
}
