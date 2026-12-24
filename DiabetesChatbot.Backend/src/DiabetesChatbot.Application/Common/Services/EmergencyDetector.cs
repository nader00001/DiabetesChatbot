using System.Globalization;
using System.Text;

namespace DiabetesChatbot.Application.Common.Services;

/// <summary>
/// Repère par des règles simples les messages décrivant une possible urgence diabétique
/// (glycémie critique, perte de connaissance...). Indépendant de l'IA, il sert de filet de sécurité
/// quand le modèle ne détecte pas l'urgence.
/// </summary>
public static class EmergencyDetector
{
    private static readonly string[] RedFlags =
    [
        "malaise", "evanoui", "perte de connaissance", "inconscient", "convulsion",
        "confus", "tremble", "sueurs", "hypoglycemie severe", "coma",
        "vomissement", "acetone", "cetose", "acidocetose", "douleur thoracique",
        "respire mal", "difficulte a respirer",
        "faint", "unconscious", "seizure", "chest pain", "can't breathe", "ketoacidosis"
    ];

    public static bool IsEmergency(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
            return false;

        var normalized = Normalize(message);
        if (RedFlags.Any(normalized.Contains))
            return true;

        return ContainsCriticalGlucose(normalized);
    }

    /// <summary>
    /// Repère une glycémie hors de la zone sûre, par exemple « 0,5 g/l », « 45 mg/dl » ou « 350 mg/dl ».
    /// </summary>
    private static bool ContainsCriticalGlucose(string text)
    {
        var tokens = text.Split([' ', ';', ':', '\n', '\t'], StringSplitOptions.RemoveEmptyEntries);
        for (var i = 0; i < tokens.Length; i++)
        {
            // « 0,5 » est la notation décimale française ; la ponctuation finale est ignorée.
            var token = tokens[i].TrimEnd(',', '.', '!', '?').Replace(',', '.');
            var unit = i + 1 < tokens.Length ? tokens[i + 1].TrimEnd(',', '.', '!', '?') : string.Empty;

            // La valeur et l'unité peuvent être collées (« 45mg/dl »).
            foreach (var u in new[] { "mg/dl", "g/l" })
            {
                if (token.EndsWith(u, StringComparison.Ordinal))
                {
                    unit = u;
                    token = token[..^u.Length];
                }
            }

            if (!double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
                continue;

            if (unit.StartsWith("mg/dl", StringComparison.Ordinal) && (value < 54 || value > 300))
                return true;
            if (unit.StartsWith("g/l", StringComparison.Ordinal) && (value < 0.54 || value > 3.0))
                return true;
        }

        return false;
    }

    /// <summary>Met en minuscules et retire les accents.</summary>
    private static string Normalize(string input)
    {
        var decomposed = input.ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(decomposed.Length);
        foreach (var c in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                builder.Append(c);
        }
        return builder.ToString().Normalize(NormalizationForm.FormC);
    }
}
