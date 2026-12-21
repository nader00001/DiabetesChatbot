
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DiabetesChatbot.Application.Common.Interfaces;
using DiabetesChatbot.Domain.Entities;

namespace DiabetesChatbot.Infrastructure.Services;

/// <summary>
/// Recherche les connaissances médicales par similarité sémantique
/// grâce aux embeddings du modèle local bge-m3.
/// Ne génère aucune réponse médicale.
/// </summary>
public sealed class MedicalSemanticSearchService
{
    private readonly IMedicalKnowledgeRepository _repository;
    private readonly OllamaEmbeddingService _embeddingService;

    public MedicalSemanticSearchService(
        IMedicalKnowledgeRepository repository,
        OllamaEmbeddingService embeddingService)
    {
        _repository = repository;
        _embeddingService = embeddingService;
    }

    /// <summary>
    /// Recherche les connaissances médicales les plus proches
    /// de la question de l'utilisateur.
    /// </summary>
    public async Task<IReadOnlyList<MedicalSemanticSearchResult>>
        SearchAsync(
            string question,
            int topK = 3,
            CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            throw new ArgumentException(
                "La question ne peut pas être vide.",
                nameof(question));
        }

        if (topK <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(topK));
        }

        // 1. Charger les connaissances depuis PostgreSQL.
        var entries = await _repository.GetAllAsync(
            cancellationToken);

        if (entries is null || entries.Count == 0)
        {
            return Array.Empty<MedicalSemanticSearchResult>();
        }

        // 2. Calculer l'embedding de la question une seule fois.
        var questionEmbedding =
            await _embeddingService.GenerateEmbeddingAsync(
                question.Trim(),
                cancellationToken);

        // 3. Construire les textes qui représentent les connaissances.
        // Les champs proviennent de l'entité existante.
        var indexedEntries = entries
            .Select(entry => new
            {
                Entry = entry,
                Text = BuildKnowledgeText(entry)
            })
            .Where(item => !string.IsNullOrWhiteSpace(item.Text))
            .ToList();

        if (indexedEntries.Count == 0)
        {
            return Array.Empty<MedicalSemanticSearchResult>();
        }

        // 4. Calculer les embeddings des connaissances en une requête.
        // Cette version est fonctionnelle mais recalcule les vecteurs
        // à chaque recherche. Ils devront ensuite être mis en cache
        // ou persistés pour éviter ce coût.
        var texts = indexedEntries
            .Select(item => item.Text)
            .ToArray();

        var embeddings =
            await _embeddingService.GenerateEmbeddingsAsync(
                texts,
                cancellationToken);

        // 5. Classer uniquement selon la similarité cosinus.
        var results = new List<MedicalSemanticSearchResult>(
            indexedEntries.Count);

        for (var i = 0; i < indexedEntries.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var similarity =
                OllamaEmbeddingService.CosineSimilarity(
                    questionEmbedding,
                    embeddings[i]);

            results.Add(
                new MedicalSemanticSearchResult(
                    indexedEntries[i].Entry,
                    similarity));
        }

        // 6. Retourner les meilleures connaissances.
        return results
            .OrderByDescending(result => result.Similarity)
            .Take(topK)
            .ToList();
    }

    /// <summary>
    /// Construit le texte descriptif utilisé pour représenter
    /// chaque connaissance médicale dans l'espace vectoriel.
    /// </summary>
    private static string BuildKnowledgeText(
        MedicalKnowledge entry)
    {
        var parts = new List<string>();

        if (entry.QuestionPatterns is not null)
        {
            parts.AddRange(
                entry.QuestionPatterns.Where(
                    value => !string.IsNullOrWhiteSpace(value)));
        }

        if (entry.Keywords is not null)
        {
            parts.AddRange(
                entry.Keywords.Where(
                    value => !string.IsNullOrWhiteSpace(value)));
        }

        if (!string.IsNullOrWhiteSpace(entry.Response))
        {
            parts.Add(entry.Response);
        }

        return string.Join(Environment.NewLine, parts);
    }
}

/// <summary>
/// Résultat d'une recherche sémantique.
/// Similarity est le score de similarité cosinus, pas une
/// probabilité ni une garantie de pertinence médicale.
/// </summary>
public sealed record MedicalSemanticSearchResult(
    MedicalKnowledge Entry,
    double Similarity);
