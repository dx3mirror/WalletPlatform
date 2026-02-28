using System.Runtime.CompilerServices;
using System.Text;

namespace WalletPlatform.Shared.Infrastructures.Dapper;

/// <summary>
/// Хелпер для построения SQL запросов.
/// Не ORM — просто удобные методы для типовых операций.
/// </summary>
public static class Sql
{
    /// <summary>
    /// SELECT * FROM table WHERE id = @Id
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string SelectById(string table, string idColumn = "id")
        => $"SELECT * FROM {table} WHERE {idColumn} = @Id";

    /// <summary>
    /// SELECT * FROM table ORDER BY column
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string SelectAll(string table, string? orderBy = null)
        => orderBy is null
            ? $"SELECT * FROM {table}"
            : $"SELECT * FROM {table} ORDER BY {orderBy}";

    /// <summary>
    /// SELECT * FROM table WHERE column = @Value
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string SelectWhere(string table, string column, string paramName = "Value")
        => $"SELECT * FROM {table} WHERE {column} = @{paramName}";

    /// <summary>
    /// SELECT COUNT(*) FROM table
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string Count(string table)
        => $"SELECT COUNT(*) FROM {table}";

    /// <summary>
    /// SELECT COUNT(*) FROM table WHERE column = @Value
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string CountWhere(string table, string column, string paramName = "Value")
        => $"SELECT COUNT(*) FROM {table} WHERE {column} = @{paramName}";

    /// <summary>
    /// SELECT EXISTS(SELECT 1 FROM table WHERE column = @Value)
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string Exists(string table, string column, string paramName = "Value")
        => $"SELECT EXISTS(SELECT 1 FROM {table} WHERE {column} = @{paramName})";

    /// <summary>
    /// DELETE FROM table WHERE id = @Id
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string DeleteById(string table, string idColumn = "id")
        => $"DELETE FROM {table} WHERE {idColumn} = @Id";

    /// <summary>
    /// DELETE FROM table WHERE column = @Value
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string DeleteWhere(string table, string column, string paramName = "Value")
        => $"DELETE FROM {table} WHERE {column} = @{paramName}";

    /// <summary>
    /// Создаёт INSERT с RETURNING id.
    /// </summary>
    /// <example>
    /// Sql.Insert("users", "name", "email", "created_at")
    /// // INSERT INTO users (name, email, created_at) VALUES (@Name, @Email, @CreatedAt) RETURNING id
    /// </example>
    public static string Insert(string table, params string[] columns)
    {
        var sb = new StringBuilder(256);
        sb.Append("INSERT INTO ").Append(table).Append(" (");
        
        for (var i = 0; i < columns.Length; i++)
        {
            if (i > 0) sb.Append(", ");
            sb.Append(columns[i]);
        }
        
        sb.Append(") VALUES (");
        
        for (var i = 0; i < columns.Length; i++)
        {
            if (i > 0) sb.Append(", ");
            sb.Append('@').Append(ToPascalCase(columns[i]));
        }
        
        sb.Append(") RETURNING id");
        return sb.ToString();
    }

    /// <summary>
    /// Создаёт INSERT без RETURNING.
    /// </summary>
    public static string InsertNoReturn(string table, params string[] columns)
    {
        var sb = new StringBuilder(256);
        sb.Append("INSERT INTO ").Append(table).Append(" (");
        
        for (var i = 0; i < columns.Length; i++)
        {
            if (i > 0) sb.Append(", ");
            sb.Append(columns[i]);
        }
        
        sb.Append(") VALUES (");
        
        for (var i = 0; i < columns.Length; i++)
        {
            if (i > 0) sb.Append(", ");
            sb.Append('@').Append(ToPascalCase(columns[i]));
        }
        
        sb.Append(')');
        return sb.ToString();
    }

    /// <summary>
    /// Создаёт UPDATE с WHERE id = @Id.
    /// </summary>
    /// <example>
    /// Sql.Update("users", "name", "email")
    /// // UPDATE users SET name = @Name, email = @Email WHERE id = @Id
    /// </example>
    public static string Update(string table, params string[] columns)
    {
        var sb = new StringBuilder(256);
        sb.Append("UPDATE ").Append(table).Append(" SET ");
        
        for (var i = 0; i < columns.Length; i++)
        {
            if (i > 0) sb.Append(", ");
            sb.Append(columns[i]).Append(" = @").Append(ToPascalCase(columns[i]));
        }
        
        sb.Append(" WHERE id = @Id");
        return sb.ToString();
    }

    /// <summary>
    /// Создаёт UPDATE с кастомным WHERE.
    /// </summary>
    public static string UpdateWhere(string table, string whereColumn, string[] columns)
    {
        var sb = new StringBuilder(256);
        sb.Append("UPDATE ").Append(table).Append(" SET ");
        
        for (var i = 0; i < columns.Length; i++)
        {
            if (i > 0) sb.Append(", ");
            sb.Append(columns[i]).Append(" = @").Append(ToPascalCase(columns[i]));
        }
        
        sb.Append(" WHERE ").Append(whereColumn).Append(" = @").Append(ToPascalCase(whereColumn));
        return sb.ToString();
    }

    /// <summary>
    /// snake_case -> PascalCase для параметров Dapper.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string ToPascalCase(string snakeCase)
    {
        if (string.IsNullOrEmpty(snakeCase))
            return snakeCase;

        var sb = new StringBuilder(snakeCase.Length);
        var capitalizeNext = true;

        foreach (var c in snakeCase)
        {
            if (c == '_')
            {
                capitalizeNext = true;
            }
            else
            {
                sb.Append(capitalizeNext ? char.ToUpperInvariant(c) : c);
                capitalizeNext = false;
            }
        }

        return sb.ToString();
    }
}

