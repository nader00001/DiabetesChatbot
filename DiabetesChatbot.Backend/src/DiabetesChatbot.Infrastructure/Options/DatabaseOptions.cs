using Npgsql;

namespace DiabetesChatbot.Infrastructure.Options;

/// <summary>Connexion à PostgreSQL. Chaque valeur vient d'une variable d'environnement, par exemple <c>Database__Password</c>.</summary>
public class DatabaseOptions
{
    public const string SectionName = "Database";

    public string Host { get; init; } = "localhost";
    public int Port { get; init; } = 5432;
    public string Name { get; init; } = string.Empty;
    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;

    public bool IsComplete =>
        !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password);

    public string ToConnectionString() => new NpgsqlConnectionStringBuilder
    {
        Host = Host,
        Port = Port,
        Database = Name,
        Username = Username,
        Password = Password
    }.ConnectionString;
}
