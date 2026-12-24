using DiabetesChatbot.Application.Common.Interfaces;
using DiabetesChatbot.Infrastructure.Ai;
using DiabetesChatbot.Infrastructure.Options;
using DiabetesChatbot.Infrastructure.Persistence;
using DiabetesChatbot.Infrastructure.Repositories;
using DiabetesChatbot.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DiabetesChatbot.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        AddPersistence(services, configuration);
        AddSecurity(services, configuration);
        AddCache(services, configuration);
        AddAiProvider(services, configuration);

        return services;
    }

    /// <summary>Crée la base si besoin et applique les migrations manquantes.</summary>
    public static async Task MigrateDatabaseAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
    }

    private static void AddPersistence(IServiceCollection services, IConfiguration configuration)
    {
        // Lue ici, et non dans AddDbContext, pour qu'une erreur de configuration bloque le démarrage.
        var connectionString = GetConnectionString(configuration);

        services.AddDbContext<AppDbContext>(options => options
            .UseNpgsql(connectionString)
            .UseLowerCaseNamingConvention());

        services.AddScoped<IPatientRepository, PatientRepository>();
        services.AddScoped<IConversationRepository, ConversationRepository>();
        services.AddScoped<IMedicalKnowledgeRepository, MedicalKnowledgeRepository>();
    }

    /// <summary>
    /// Une chaîne complète (<c>ConnectionStrings:DefaultConnection</c>, pratique avec user-secrets) est prioritaire.
    /// Sinon, la connexion est construite à partir des variables <c>Database__*</c>.
    /// </summary>
    internal static string GetConnectionString(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (!string.IsNullOrWhiteSpace(connectionString))
            return connectionString;

        var database = configuration.GetSection(DatabaseOptions.SectionName).Get<DatabaseOptions>();
        return database is { IsComplete: true }
            ? database.ToConnectionString()
            : throw new InvalidOperationException(
                "Base de données non configurée : définissez Database__Name, Database__Username et Database__Password.");
    }

    private static void AddSecurity(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(o => o.Secret.Length >= 32, "Jwt__Secret doit être défini et contenir au moins 32 caractères.")
            .ValidateOnStart();

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IPasswordService, PasswordService>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
    }

    /// <summary>Redis si <c>ConnectionStrings:Redis</c> est renseigné, sinon un cache en mémoire.</summary>
    private static void AddCache(IServiceCollection services, IConfiguration configuration)
    {
        var redis = configuration.GetConnectionString("Redis");

        if (string.IsNullOrWhiteSpace(redis))
        {
            services.AddDistributedMemoryCache();
            return;
        }

        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = redis;
            options.InstanceName = "diabetes-chatbot:";
        });
    }

    /// <summary>Enregistre le service d'IA choisi par le paramètre <c>Ai:Provider</c>.</summary>
    private static void AddAiProvider(IServiceCollection services, IConfiguration configuration)
    {
        var provider = configuration.GetSection(AiOptions.SectionName).Get<AiOptions>()?.Provider ?? AiProvider.Ollama;

        switch (provider)
        {
            case AiProvider.Ollama:
                AddOllama(services, configuration);
                break;
            case AiProvider.Gemini:
                AddGemini(services, configuration);
                break;
            case AiProvider.Demo:
                services.AddScoped<IAiChatService, PlaceholderAiChatService>();
                break;
            default:
                throw new InvalidOperationException($"Unknown Ai:Provider '{provider}'.");
        }
    }

    private static void AddOllama(IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection(OllamaOptions.SectionName);
        var options = section.Get<OllamaOptions>() ?? new OllamaOptions();
        services.Configure<OllamaOptions>(section);

        services.AddHttpClient<OllamaEmbeddingService>(ConfigureClient);
        services.AddHttpClient<IAiChatService, OllamaChatService>(ConfigureClient);
        services.AddScoped<KnowledgeEmbeddingCache>();
        services.AddScoped<MedicalSemanticSearchService>();

        void ConfigureClient(HttpClient client)
        {
            client.BaseAddress = new Uri(options.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
        }
    }

    private static void AddGemini(IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection(GeminiOptions.SectionName);
        var options = section.Get<GeminiOptions>() ?? new GeminiOptions();

        // Sans clé, l'API reste utilisable avec une réponse de démonstration.
        if (string.IsNullOrWhiteSpace(options.ApiKey))
        {
            services.AddScoped<IAiChatService, PlaceholderAiChatService>();
            return;
        }

        services.Configure<GeminiOptions>(section);
        services.AddHttpClient<IAiChatService, GeminiAiChatService>(client =>
        {
            client.BaseAddress = new Uri(options.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
        });
    }
}
