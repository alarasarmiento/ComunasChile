namespace ComunasChile.DataAccess.Configuration;

public sealed class DataAccessOptions
{
    public const string SectionName = "DataAccess";

    public string ConnectionString { get; set; } = string.Empty;
    public int CommandTimeoutSeconds { get; set; } = 30;
}
