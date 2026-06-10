using Npgsql;

namespace GestionEmploiTemps.Data;

/// <summary>
/// Crée la base PostgreSQL si elle n'existe pas encore (connexion sur la base d'administration <c>postgres</c>).
/// </summary>
public static class PostgreSqlDatabaseInitializer
{
    public static async Task EnsureDatabaseExistsAsync(
        string connectionString,
        CancellationToken cancellationToken = default)
    {
        var adminBuilder = new NpgsqlConnectionStringBuilder(connectionString);
        var database = adminBuilder.Database;
        if (string.IsNullOrWhiteSpace(database))
        {
            throw new InvalidOperationException(
                "La chaîne de connexion doit inclure Database=... (ex. Database=EmploiTemps).");
        }

        ValidateDatabaseName(database);

        adminBuilder.Database = "postgres";

        await using var connection = new NpgsqlConnection(adminBuilder.ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using (var existsCmd = new NpgsqlCommand(
            "SELECT 1 FROM pg_database WHERE datname = @name",
            connection))
        {
            existsCmd.Parameters.AddWithValue("name", database);
            var exists = await existsCmd.ExecuteScalarAsync(cancellationToken) is not null;
            if (exists)
            {
                return;
            }
        }

        var escaped = database.Replace("\"", "\"\"", StringComparison.Ordinal);
        await using var createCmd = new NpgsqlCommand(
            $"CREATE DATABASE \"{escaped}\"",
            connection);
        await createCmd.ExecuteNonQueryAsync(cancellationToken);
    }

    private static void ValidateDatabaseName(string name)
    {
        if (name.Length is < 1 or > 63)
        {
            throw new InvalidOperationException("Le nom de base PostgreSQL doit faire entre 1 et 63 caractères.");
        }

        foreach (var c in name)
        {
            if (!(char.IsLetterOrDigit(c) || c == '_'))
            {
                throw new InvalidOperationException(
                    $"Le nom de base '{name}' contient des caractères non autorisés pour une création automatique.");
            }
        }
    }
}
