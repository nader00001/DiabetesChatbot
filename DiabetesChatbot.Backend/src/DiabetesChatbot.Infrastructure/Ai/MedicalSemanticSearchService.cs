using DiabetesChatbot.Application.Common.Interfaces;
using DiabetesChatbot.Domain.Entities;

namespace DiabetesChatbot.Infrastructure.Ai;

/// <summary>Trouve les connaissances médicales dont le sens est le plus proche d'une question.</summary>
public class MedicalSemanticSearchService(
    IMedicalKnowledgeRepository repository,
    OllamaEmbeddingService embeddingService,
    KnowledgeEmbeddingCache knowledgeEmbeddings)
{
    /// <summary>Renvoie au plus <paramref name="topK"/> connaissances, de la plus proche à la moins proche.</summary>
    public async Task<IReadOnlyList<MedicalSemanticSearchResult>> SearchAsync(
        string question,
        int topK,
        CancellationToken cancellationToken = default)
    {
        var entries = await repository.GetAllAsync(cancellationToken);
        if (entries.Count == 0)
            return [];

        var entryEmbeddings = await knowledgeEmbeddings.GetOrCreateAsync(
            entries.Select(BuildSearchableText).ToList(), cancellationToken);
        var questionEmbedding = (await embeddingService.GenerateEmbeddingsAsync([question], cancellationToken))[0];

        return entries
            .Zip(entryEmbeddings, (entry, embedding) =>
                new MedicalSemanticSearchResult(entry, CosineSimilarity(questionEmbedding, embedding)))
            .OrderByDescending(result => result.Similarity)
            .Take(topK)
            .ToList();
    }

    /// <summary>Similarité entre deux vecteurs : 1 = même sens, 0 = aucun rapport.</summary>
    internal static double CosineSimilarity(float[] first, float[] second)
    {
        if (first.Length != second.Length)
            throw new ArgumentException("Les vecteurs doivent avoir la même dimension.");

        double dotProduct = 0, firstNorm = 0, secondNorm = 0;
        for (var i = 0; i < first.Length; i++)
        {
            dotProduct += first[i] * second[i];
            firstNorm += first[i] * first[i];
            secondNorm += second[i] * second[i];
        }

        if (firstNorm == 0 || secondNorm == 0)
            return 0;

        return dotProduct / (Math.Sqrt(firstNorm) * Math.Sqrt(secondNorm));
    }

    private static string BuildSearchableText(MedicalKnowledge entry)
    {
        string[] parts = [.. entry.QuestionPatterns, .. entry.Keywords, entry.Response];
        return string.Join('\n', parts.Where(part => !string.IsNullOrWhiteSpace(part)));
    }
}

/// <param name="Similarity">Score de similarité cosinus. Ce n'est pas une garantie de pertinence médicale.</param>
public record MedicalSemanticSearchResult(MedicalKnowledge Entry, double Similarity);
