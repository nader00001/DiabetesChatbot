using DiabetesChatbot.Application.Common.Validation;
using DiabetesChatbot.Application.Features.Patients.Commands;
using FluentValidation;

namespace DiabetesChatbot.Application.Features.Patients.Validators;

public class UpdatePatientProfileCommandValidator : AbstractValidator<UpdatePatientProfileCommand>
{
    public UpdatePatientProfileCommandValidator()
    {
        // Un sexe absent signifie « ne pas modifier » (voir Patient.UpdateProfile).
        RuleFor(x => x.Sexe).ValidSexe().When(x => !string.IsNullOrWhiteSpace(x.Sexe));
        RuleFor(x => x.TypeDiabete).IsInEnum();
        RuleFor(x => x.Age).ValidAge();
        RuleFor(x => x.Poids).ValidPoids();
        RuleFor(x => x.Taille).ValidTaille();
        RuleFor(x => x.DateDiagnostic).NotInFuture();
    }
}
