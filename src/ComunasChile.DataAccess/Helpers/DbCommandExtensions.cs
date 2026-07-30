using Microsoft.Data.SqlClient;
using System.Data;

namespace ComunasChile.DataAccess.Helpers;

internal static class DbCommandExtensions
{
    public static SqlParameter AddInputParameter(this SqlCommand command, string name, SqlDbType type, object? value, int? size = null)
    {
        var p = command.CreateParameter();
        p.ParameterName = name;
        p.SqlDbType = type;
        p.Direction = ParameterDirection.Input;
        p.Value = value ?? DBNull.Value;
        if (size.HasValue) p.Size = size.Value;
        command.Parameters.Add(p);
        return p;
    }

    public static SqlParameter AddOutputParameter(this SqlCommand command, string name, SqlDbType type, int? size = null)
    {
        var p = command.CreateParameter();
        p.ParameterName = name;
        p.SqlDbType = type;
        p.Direction = ParameterDirection.Output;
        if (size.HasValue) p.Size = size.Value;
        command.Parameters.Add(p);
        return p;
    }

    public static T? GetOrDefault<T>(this SqlDataReader reader, string columnName)
    {
        int ordinal = reader.GetOrdinal(columnName);
        if (reader.IsDBNull(ordinal)) return default;
        return (T)reader.GetValue(ordinal);
    }
}
