using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using DiabetesChatbot.Application.Common.Interfaces;
using DiabetesChatbot.Domain.Entities;
using DiabetesChatbot.Infrastructure.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DiabetesChatbot.Infrastructure.Ai;

/// <summary>
/// Google Gemini implementation of <see cref="IAiChatService"/>.
/// The model receives the patient's profile as context and must answer with a strict JSON contract,
/// which is parsed into an <see cref="AiChatResult"/>. Any provider failure degrades gracefully.
/// </summary>
public sealed class GeminiAiChatService(
    HttpClient http,
    IOptions<GeminiOptions> options,
    ILogger<GeminiAiChatService> logger) : IAiChatService
{
    private static readonly string[] AllowedIntentions =
        ["general", "nutrition", "traitement", "hypoglycemie", "hyperglycemie", "activite_physique", "urgence"];

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly GeminiOptions _options = options.Value;

    public async Task<AiChatResult> GenerateResponseAsync(string question, Patient patient, CancellationToken cancellationToken = default)
    {
        var request = new GeminiRequest(
            SystemInstruction: new GeminiContent(null, [new GeminiPart(BuildSystemPrompt(patient))]),
            Contents: [new GeminiContent("user", [new GeminiPart(question)])],
            GenerationConfig: new GeminiGenerationConfig(Temperature: 0.3, ResponseMimeType: "application/json"));

        try
        {
            var url = $"models/{_options.Model}:generateContent?key={_options.ApiKey}";
            using var response = await http.PostAsJsonAsync(url, request, JsonOptions, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("Gemini returned HTTP {StatusCode}", (int)response.StatusCode);
                return Fallback();
            }

            var payload = await response.Content.ReadFromJsonAsync<GeminiResponse>(JsonOptions, cancellationToken);
            var text = payload?.Candidates?.FirstOrDefault()?.Content?.Parts?.FirstOrDefault()?.Text;

            return string.IsNullOrWhiteSpace(text) ? Fallback() : Parse(text);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            if (cancellationToken.IsCancellationRequested)
                throw;

            logger.LogError(ex, "Gemini call failed");
            return Fallback();
        }
    }

    internal static AiChatResult Parse(string modelOutput)
    {
        try
        {
            var json = modelOutput.Trim();
            if (json.StartsWith("```", StringComparison.Ordinal))
                json = json.Trim('`').Replace("json", string.Empty, StringComparison.OrdinalIgnoreCase).Trim();

            var answer = JsonSerializer.Deserialize<ModelAnswer>(json, JsonOptions);
            if (answer is null || string.IsNullOrWhiteSpace(answer.Response))
                return new AiChatResult(modelOutput, "general", 0.5, false, ["Google Gemini"]);

            var intention = AllowedIntentions.Contains(answer.Intention?.ToLowerInvariant())
                ? answer.Intention!.ToLowerInvariant()
                : "general";

            return new AiChatResult(
                answer.Response.Trim(),
                intention,
                Math.Clamp(answer.Confidence, 0, 1),
                answer.Emergency,
                ["Google Gemini"]);
        }
        catch (JsonException)
        {
            // The model answered in plain text: keep the text rather than losing the answer.
            return new AiChatResult(modelOutput.Trim(), "general", 0.5, false, ["Google Gemini"]);
        }
    }

    private static string BuildSystemPrompt(Patient patient)
    {
        var profile = new StringBuilder()
            .Append("Type de diabète : ").AppendLine(patient.TypeDiabete.ToString())
            .Append("Sexe : ").AppendLine(patient.Sexe);
        if (patient.Age is { } age) profile.Append("Âge : ").AppendLine(age.ToString());
        if (patient.Poids is { } poids) profile.Append("Poids (kg) : ").AppendLine(poids.ToString("0.#"));
        if (patient.Taille is { } taille) profile.Append("Taille (cm) : ").AppendLine(taille.ToString("0.#"));

        return $$"""
            Tu es un assistant d'éducation thérapeutique pour les personnes diabétiques.
            Réponds en français, de façon claire, bienveillante et concise (5 phrases maximum).
            Tu ne poses jamais de diagnostic et tu ne modifies jamais un traitement : tu renvoies vers le médecin si nécessaire.
            Si le message décrit des signes d'urgence (malaise, perte de connaissance, glycémie très basse ou très haute),
            mets "emergency" à true et donne les gestes immédiats.

            Profil du patient :
            {{profile}}
            Réponds UNIQUEMENT avec un objet JSON de la forme :
            {"response": "...", "intention": "general|nutrition|traitement|hypoglycemie|hyperglycemie|activite_physique|urgence", "confidence": 0.0, "emergency": false}
            """;
    }

    private static AiChatResult Fallback() => new(
        "Le service d'IA est momentanément indisponible. Réessayez dans quelques instants ; en cas d'urgence, contactez le SAMU.",
        "general",
        0,
        false,
        ["Service indisponible"]);

    internal sealed record ModelAnswer(string Response, string? Intention, double Confidence, bool Emergency);

    internal sealed record GeminiRequest(
        [property: JsonPropertyName("system_instruction")] GeminiContent SystemInstruction,
        GeminiContent[] Contents,
        GeminiGenerationConfig GenerationConfig);

    internal sealed record GeminiContent(
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Role,
        GeminiPart[] Parts);

    internal sealed record GeminiPart(string Text);

    internal sealed record GeminiGenerationConfig(double Temperature, string ResponseMimeType);

    internal sealed record GeminiResponse(GeminiCandidate[]? Candidates);

    internal sealed record GeminiCandidate(GeminiContent? Content);
}
