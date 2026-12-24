using DiabetesChatbot.Infrastructure;
using Microsoft.Extensions.Configuration;

namespace DiabetesChatbot.UnitTests;

public class ConfigurationTests
{
    [Fact]
    public void Connection_string_is_built_from_the_database_settings()
    {
        var result = GetConnectionString(new()
        {
            ["Database:Host"] = "db",
            ["Database:Name"] = "diabete",
            ["Database:Username"] = "app",
            ["Database:Password"] = "p;wd"
        });

        // Le « ; » du mot de passe doit être protégé pour ne pas couper la chaîne.
        Assert.Equal("Host=db;Port=5432;Database=diabete;Username=app;Password=\"p;wd\"", result);
    }

    [Fact]
    public void Full_connection_string_has_priority()
    {
        var result = GetConnectionString(new()
        {
            ["ConnectionStrings:DefaultConnection"] = "Host=other",
            ["Database:Name"] = "diabete",
            ["Database:Username"] = "app",
            ["Database:Password"] = "secret"
        });

        Assert.Equal("Host=other", result);
    }

    [Fact]
    public void Missing_password_stops_the_application_with_a_clear_message()
    {
        var error = Assert.Throws<InvalidOperationException>(() => GetConnectionString(new()
        {
            ["Database:Name"] = "diabete",
            ["Database:Username"] = "app"
        }));

        Assert.Contains("Database__Password", error.Message);
    }

    private static string GetConnectionString(Dictionary<string, string?> settings) =>
        DependencyInjection.GetConnectionString(new ConfigurationBuilder().AddInMemoryCollection(settings).Build());
}
