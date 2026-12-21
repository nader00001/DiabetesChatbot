using MediatR;
using DiabetesChatbot.Application.Common.Interfaces;
using DiabetesChatbot.Application.Common.Models;

namespace DiabetesChatbot.Application.Features.Auth.Commands;

public sealed record LoginCommand(string Telephone, string Password) : IRequest<AuthResult?>;

public sealed class LoginCommandHandler(
    IPatientRepository patients,
    IPasswordService passwords,
    IJwtTokenService jwt) : IRequestHandler<LoginCommand, AuthResult?>
{
    public async Task<AuthResult?> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var patient = await patients.GetByTelephoneAsync(request.Telephone.Trim(), cancellationToken);

        // Same response for "unknown phone" and "wrong password" to avoid account enumeration.
        if (patient is null || !passwords.Verify(request.Password, patient.PasswordHash))
            return null;

        return AuthResultFactory.Create(patient, jwt.CreateToken(patient));
    }
}
