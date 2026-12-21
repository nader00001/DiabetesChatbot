using DiabetesChatbot.Application.Features.Auth.Commands;
using FluentValidation;

namespace DiabetesChatbot.Application.Features.Auth.Validators;

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Telephone).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Password).NotEmpty();
    }
}

public sealed class RegisterPatientCommandValidator : AbstractValidator<RegisterPatientCommand>
{
    private static readonly string[] AllowedSexes = ["homme", "femme", "male", "female"];

    public RegisterPatientCommandValidator()
    {
        RuleFor(x => x.Telephone)
            .NotEmpty()
            .Matches(@"^\+?[0-9 ]{8,20}$").WithMessage("Numéro de téléphone invalide.");

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8).WithMessage("Le mot de passe doit contenir au moins 8 caractères.")
            .Matches("[A-Za-z]").WithMessage("Le mot de passe doit contenir au moins une lettre.")
            .Matches("[0-9]").WithMessage("Le mot de passe doit contenir au moins un chiffre.");

        RuleFor(x => x.Sexe)
            .NotEmpty()
            .Must(s => s is not null && AllowedSexes.Contains(s.Trim().ToLowerInvariant()))
            .WithMessage("Valeurs acceptées : homme, femme.");

        RuleFor(x => x.TypeDiabete).IsInEnum();
        RuleFor(x => x.Age).InclusiveBetween(0, 120).When(x => x.Age.HasValue);
        RuleFor(x => x.Poids).InclusiveBetween(1m, 400m).When(x => x.Poids.HasValue);
        RuleFor(x => x.Taille).InclusiveBetween(30m, 250m).When(x => x.Taille.HasValue);
        RuleFor(x => x.DateDiagnostic)
            .LessThanOrEqualTo(_ => DateTime.UtcNow)
            .When(x => x.DateDiagnostic.HasValue)
            .WithMessage("La date de diagnostic ne peut pas être dans le futur.");
    }
}
