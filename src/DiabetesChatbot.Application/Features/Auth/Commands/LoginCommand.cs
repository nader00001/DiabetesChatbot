using MediatR;
using DiabetesChatbot.Application.Common.Interfaces;
using DiabetesChatbot.Application.Common.Models;

namespace DiabetesChatbot.Application.Features.Auth.Commands;

public record LoginCommand(string Telephone, string Password) : IRequest<AuthResult?>;

public class LoginCommandHandler(
    IPatientRepository patients,
    IPasswordService passwords,
    IJwtTokenService jwt) : IRequestHandler<LoginCommand, AuthResult?>
{
    public async Task<AuthResult?> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var patient = await patients.GetByTelephoneAsync(request.Telephone.Trim(), cancellationToken);

        // Même réponse pour « téléphone inconnu » et « mauvais mot de passe » :
        // on ne révèle pas quels numéros ont un compte.
        if (patient is null || !passwords.Verify(request.Password, patient.PasswordHash))
            return null;

        return AuthResultFactory.Create(patient, jwt.CreateToken(patient));
    }
}
