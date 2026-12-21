
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace DiabetesChatbot.Infrastructure.Services;

/// <summary>
/// Service indépendant pour générer des embeddings avec le modèle
/// local Ollama bge-m3.
/// Ce service ne modifie pas les données PostgreSQL et ne génère
/// pas de réponses médicales.
/// </summary>
public sealed class OllamaEmbeddingService
{
    private readonly HttpClient _httpClient;
    private readonly string _model;

    public OllamaEmbeddingService(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;

        _model = configuration["Ollama:EmbeddingModel"]
                 ?? "bge-m3";
    }

    /// <summary>
    /// Génère un vecteur pour une seule question ou un texte médical.
    /// </summary>
    public async Task<float[]> GenerateEmbeddingAsync(
        string text,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException(
                "Le texte ne peut pas être vide.",
                nameof(text));

        var request = new EmbedRequest
        {
            Model = _model,
            Input = new[] { text }
        };

        using var response = await _httpClient.PostAsJsonAsync(
            "api/embed",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<EmbedResponse>(
            cancellationToken: cancellationToken);

        if (result?.Embeddings is not { Length: > 0 })
        {
            throw new InvalidOperationException(
                "Ollama n'a retourné aucun embedding.");
        }

        return result.Embeddings[0];
    }

    /// <summary>
    /// Génère les embeddings de plusieurs textes en une requête.
    /// L'ordre des vecteurs correspond à celui des textes envoyés.
    /// </summary>
    public async Task<float[][]> GenerateEmbeddingsAsync(
        IReadOnlyList<string> texts,
        CancellationToken cancellationToken = default)
    {
        if (texts.Count == 0)
            return Array.Empty<float[]>();

        if (texts.Any(string.IsNullOrWhiteSpace))
        {
            throw new ArgumentException(
                "La liste contient un texte vide.",
                nameof(texts));
        }

        var request = new EmbedRequest
        {
            Model = _model,
            Input = texts.ToArray()
        };

        using var response = await _httpClient.PostAsJsonAsync(
            "api/embed",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<EmbedResponse>(
            cancellationToken: cancellationToken);

        if (result?.Embeddings is null ||
            result.Embeddings.Length != texts.Count)
        {
            throw new InvalidOperationException(
                "Le nombre d'embeddings retournés est incorrect.");
        }

        return result.Embeddings;
    }

    /// <summary>
    /// Calcule la similarité cosinus entre deux vecteurs.
    /// Le résultat est compris entre -1 et 1.
    /// </summary>
    public static double CosineSimilarity(
        IReadOnlyList<float> first,
        IReadOnlyList<float> second)
    {
        if (first.Count == 0 || first.Count != second.Count)
            throw new ArgumentException(
                "Les vecteurs doivent avoir la même dimension.");

        double dotProduct = 0;
        double firstNorm = 0;
        double secondNorm = 0;

        for (int i = 0; i < first.Count; i++)
        {
            dotProduct += first[i] * second[i];
            firstNorm += first[i] * first[i];
            secondNorm += second[i] * second[i];
        }

        if (firstNorm == 0 || secondNorm == 0)
            return 0;

        return dotProduct /
               (Math.Sqrt(firstNorm) * Math.Sqrt(secondNorm));
    }

    private sealed class EmbedRequest
    {
        [JsonPropertyName("model")]
        public string Model { get; init; } = string.Empty;

        [JsonPropertyName("input")]
        public string[] Input { get; init; } = Array.Empty<string>();
    }

    private sealed class EmbedResponse
    {
        [JsonPropertyName("embeddings")]
        public float[][]? Embeddings { get; init; }
    }
}
