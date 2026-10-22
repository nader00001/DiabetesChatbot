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
        var patient = await patients.GetByTelephoneAsync(request.Telephone, cancellationToken);
        if (patient is null || !passwords.Verify(request.Password, patient.PasswordHash))
            return null;

        return new AuthResult(
            patient.Id,
            patient.Telephone,
            patient.TypeDiabete.ToString().ToLowerInvariant(),
            patient.Role.ToString().ToLowerInvariant(),
            jwt.CreateToken(patient));
    }
}
