using System.Net.Http.Json;
using System.Text.Json;
using DiabetesChatbot.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace DiabetesChatbot.Infrastructure.Ai;

/// <summary>Transforme des textes en vecteurs (embeddings) avec un modèle Ollama local.</summary>
public class OllamaEmbeddingService(HttpClient http, IOptions<OllamaOptions> options)
{
    /// <summary>Renvoie un vecteur par texte, dans le même ordre que <paramref name="texts"/>.</summary>
    public async Task<float[][]> GenerateEmbeddingsAsync(
        IReadOnlyList<string> texts,
        CancellationToken cancellationToken = default)
    {
        if (texts.Count == 0)
            return [];

        var request = new EmbedRequest(options.Value.EmbeddingModel, texts);
        using var response = await http.PostAsJsonAsync("api/embed", request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<EmbedResponse>(cancellationToken);
        if (result?.Embeddings is null || result.Embeddings.Length != texts.Count)
            throw new JsonException("Ollama n'a pas renvoyé un embedding par texte.");

        return result.Embeddings;
    }

    private record EmbedRequest(string Model, IReadOnlyList<string> Input);

    private record EmbedResponse(float[][]? Embeddings);
}
