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

    private static void AddPersistence(IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection must be configured.");

        services.AddDbContext<AppDbContext>(options => options
            .UseNpgsql(connectionString)
            .UseLowerCaseNamingConvention());

        services.AddScoped<IPatientRepository, PatientRepository>();
        services.AddScoped<IConversationRepository, ConversationRepository>();
        services.AddScoped<IMedicalKnowledgeRepository, MedicalKnowledgeRepository>();
    }

    private static void AddSecurity(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(o => o.Secret.Length >= 32, "Jwt:Secret must be at least 32 characters long.")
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
