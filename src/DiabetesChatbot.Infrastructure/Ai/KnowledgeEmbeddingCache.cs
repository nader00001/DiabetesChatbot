using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using DiabetesChatbot.Infrastructure.Options;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace DiabetesChatbot.Infrastructure.Ai;

/// <summary>
/// Garde en cache les vecteurs de la base de connaissances, longs à calculer et rarement modifiés.
/// Les questions des patients ne sont jamais mises en cache : ce sont des données de santé.
/// </summary>
public class KnowledgeEmbeddingCache(
    IDistributedCache cache,
    OllamaEmbeddingService embeddingService,
    IOptions<OllamaOptions> options,
    ILogger<KnowledgeEmbeddingCache> logger)
{
    private static readonly DistributedCacheEntryOptions Expiration = new() { SlidingExpiration = TimeSpan.FromDays(7) };

    public async Task<float[][]> GetOrCreateAsync(IReadOnlyList<string> texts, CancellationToken cancellationToken = default)
    {
        var key = BuildKey(texts);

        var cached = await ReadAsync(key, cancellationToken);
        if (cached is not null)
            return cached;

        var embeddings = await embeddingService.GenerateEmbeddingsAsync(texts, cancellationToken);
        await WriteAsync(key, embeddings, cancellationToken);
        return embeddings;
    }

    // La clé dépend du contenu : si une fiche ou le modèle change, les vecteurs sont recalculés automatiquement.
    private string BuildKey(IReadOnlyList<string> texts)
    {
        var content = JsonSerializer.Serialize(new { options.Value.EmbeddingModel, texts });
        return $"embeddings:{Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(content)))}";
    }

    // Si Redis est en panne, le chatbot continue de fonctionner, seulement plus lentement.

    private async Task<float[][]?> ReadAsync(string key, CancellationToken cancellationToken)
    {
        try
        {
            var json = await cache.GetAsync(key, cancellationToken);
            return json is null ? null : JsonSerializer.Deserialize<float[][]>(json);
        }
        catch (Exception ex) when (ex is RedisException or RedisTimeoutException)
        {
            logger.LogWarning(ex, "Lecture du cache Redis impossible.");
            return null;
        }
    }

    private async Task WriteAsync(string key, float[][] embeddings, CancellationToken cancellationToken)
    {
        try
        {
            await cache.SetAsync(key, JsonSerializer.SerializeToUtf8Bytes(embeddings), Expiration, cancellationToken);
        }
        catch (Exception ex) when (ex is RedisException or RedisTimeoutException)
        {
            logger.LogWarning(ex, "Écriture dans le cache Redis impossible.");
        }
    }
}
