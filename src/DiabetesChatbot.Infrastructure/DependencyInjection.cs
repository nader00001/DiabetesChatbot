#pragma warning disable OPENAI001

using DiabetesChatbot.Application.Common.Interfaces;
using DiabetesChatbot.Infrastructure.Ai;
using DiabetesChatbot.Infrastructure.Options;
using DiabetesChatbot.Infrastructure.Persistence;
using DiabetesChatbot.Infrastructure.Repositories;
using DiabetesChatbot.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenAI.Responses;

namespace DiabetesChatbot.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "ConnectionStrings:DefaultConnection must be configured.");

        // PostgreSQL
        services.AddDbContext<AppDbContext>(options =>
            options
                .UseNpgsql(connectionString)
                .UseLowerCaseNamingConvention());

        // Repositories
        services.AddScoped<IPatientRepository, PatientRepository>();
        services.AddScoped<IConversationRepository, ConversationRepository>();
        services.AddSingleton<IPasswordService, PasswordService>();
        services.AddSingleton(TimeProvider.System);

        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(o => o.Secret.Length >= 32, "Jwt:Secret must be at least 32 characters long.")
            .ValidateOnStart();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();

        AddAiProvider(services, configuration);

        return services;
    }

    private static void AddAiProvider(IServiceCollection services, IConfiguration configuration)
    {
        var gemini = configuration.GetSection(GeminiOptions.SectionName);
        services.Configure<GeminiOptions>(gemini);

        if (string.IsNullOrWhiteSpace(gemini["ApiKey"]))
        {
            // No key configured: the API still runs end-to-end with a deterministic offline answer.
            services.AddScoped<IAiChatService, PlaceholderAiChatService>();
            return;
        }

        services.AddHttpClient<IAiChatService, GeminiAiChatService>((sp, client) =>
        {
            var options = gemini.Get<GeminiOptions>() ?? new GeminiOptions();
            client.BaseAddress = new Uri(options.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
        });
    }
}

#pragma warning restore OPENAI001