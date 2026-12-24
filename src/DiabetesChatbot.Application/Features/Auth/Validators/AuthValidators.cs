using DiabetesChatbot.Application.Common.Validation;
using DiabetesChatbot.Application.Features.Auth.Commands;
using FluentValidation;

namespace DiabetesChatbot.Application.Features.Auth.Validators;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Telephone).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Password).NotEmpty();
    }
}

public class RegisterPatientCommandValidator : AbstractValidator<RegisterPatientCommand>
{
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

        RuleFor(x => x.Sexe).ValidSexe();
        RuleFor(x => x.TypeDiabete).IsInEnum();
        RuleFor(x => x.Age).ValidAge();
        RuleFor(x => x.Poids).ValidPoids();
        RuleFor(x => x.Taille).ValidTaille();
        RuleFor(x => x.DateDiagnostic).NotInFuture();
    }
}
