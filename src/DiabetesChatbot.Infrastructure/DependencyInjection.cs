#pragma warning disable OPENAI001

using DiabetesChatbot.Application.Common.Interfaces;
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
        services.AddScoped<
            IMedicalKnowledgeRepository,
            MedicalKnowledgeRepository>();

        // Services existants
        services.AddScoped<IPasswordService, PasswordService>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<MedicalSemanticSearchService>();

        // Client API
        services.AddHttpClient<OllamaEmbeddingService>(client =>
        {
            var baseUrl = configuration["Ollama:BaseUrl"]
                ?? "http://localhost:11434/";

            client.BaseAddress = new Uri(baseUrl);
            client.Timeout = TimeSpan.FromMinutes(3);
        });

        services.AddHttpClient<IAiChatService, OpenAiChatService>(client =>
        {
            var baseUrl = configuration["Ollama:BaseUrl"]
                ?? "http://localhost:11434/";

            client.BaseAddress = new Uri(baseUrl);
            client.Timeout = TimeSpan.FromMinutes(3);
        });

        return services;
    }
}

#pragma warning restore OPENAI001