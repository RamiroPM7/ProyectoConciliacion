namespace ProyectoConciliacion.Infrastructure.Persistence.Configurations;

internal static class SqlCollations
{
    /// <summary>
    /// Compares text ignoring case and accents: "León", "Leon" and "LEÓN" are the same name,
    /// so unique indexes reject them as duplicates. The text is still stored as written.
    /// </summary>
    public const string CaseAndAccentInsensitive = "Latin1_General_100_CI_AI";
}
