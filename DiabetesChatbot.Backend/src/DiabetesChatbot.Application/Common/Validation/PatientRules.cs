using FluentValidation;

namespace DiabetesChatbot.Application.Common.Validation;

/// <summary>Règles du profil médical, partagées entre l'inscription et la mise à jour du profil.</summary>
public static class PatientRules
{
    private static readonly string[] AllowedSexes = ["homme", "femme", "male", "female"];

    public static IRuleBuilderOptions<T, string?> ValidSexe<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(sexe => sexe is not null && AllowedSexes.Contains(sexe.Trim().ToLowerInvariant()))
            .WithMessage("Valeurs acceptées : homme, femme.");

    // FluentValidation ignore les valeurs null pour les règles ci-dessous : ces champs restent facultatifs.

    public static IRuleBuilderOptions<T, int?> ValidAge<T>(this IRuleBuilder<T, int?> rule) =>
        rule.InclusiveBetween(0, 120);

    public static IRuleBuilderOptions<T, decimal?> ValidPoids<T>(this IRuleBuilder<T, decimal?> rule) =>
        rule.InclusiveBetween(1m, 400m);

    public static IRuleBuilderOptions<T, decimal?> ValidTaille<T>(this IRuleBuilder<T, decimal?> rule) =>
        rule.InclusiveBetween(30m, 250m);

    public static IRuleBuilderOptions<T, DateTime?> NotInFuture<T>(this IRuleBuilder<T, DateTime?> rule) =>
        rule.Must(date => date is null || date <= DateTime.UtcNow)
            .WithMessage("La date de diagnostic ne peut pas être dans le futur.");
}
