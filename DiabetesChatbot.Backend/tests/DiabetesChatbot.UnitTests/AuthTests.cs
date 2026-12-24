using DiabetesChatbot.Application.Common.Exceptions;
using DiabetesChatbot.Application.Features.Auth.Commands;
using DiabetesChatbot.Application.Features.Auth.Validators;
using DiabetesChatbot.Domain.Enums;
using DiabetesChatbot.Infrastructure.Services;

namespace DiabetesChatbot.UnitTests;

public class AuthTests
{
    private readonly InMemoryPatientRepository _patients = new();
    private readonly PasswordService _passwords = new();

    [Fact]
    public void Password_hash_is_salted_and_verifiable()
    {
        var first = _passwords.Hash("Secret123");
        var second = _passwords.Hash("Secret123");

        Assert.NotEqual(first, second);
        Assert.True(_passwords.Verify("Secret123", first));
        Assert.False(_passwords.Verify("Wrong123", first));
        Assert.False(_passwords.Verify("Secret123", "not-a-valid-hash"));
    }

    [Fact]
    public async Task Register_then_login_returns_a_token()
    {
        var jwt = new FakeJwtTokenService();
        var register = new RegisterPatientCommandHandler(_patients, _passwords, jwt);
        var login = new LoginCommandHandler(_patients, _passwords, jwt);

        var created = await register.Handle(
            new RegisterPatientCommand("+216 20 000 000", "Secret123", "femme", DiabetesType.Type2), CancellationToken.None);
        var logged = await login.Handle(new LoginCommand("+216 20 000 000", "Secret123"), CancellationToken.None);

        Assert.Equal(1, _patients.SaveCount);
        Assert.NotNull(logged);
        Assert.Equal(created.PatientId, logged.PatientId);
        Assert.Equal("type2", logged.TypeDiabete);
    }

    [Fact]
    public async Task Register_with_existing_phone_throws_conflict()
    {
        _patients.Items.Add(TestData.Patient("+21620000000"));
        var handler = new RegisterPatientCommandHandler(_patients, _passwords, new FakeJwtTokenService());

        await Assert.ThrowsAsync<ConflictException>(() => handler.Handle(
            new RegisterPatientCommand("+21620000000", "Secret123", "homme", DiabetesType.Type1), CancellationToken.None));
    }

    [Fact]
    public async Task Login_with_wrong_password_returns_null()
    {
        var patient = new Domain.Entities.Patient("+21620000000", _passwords.Hash("Secret123"), "homme", DiabetesType.Type1);
        _patients.Items.Add(patient);
        var handler = new LoginCommandHandler(_patients, _passwords, new FakeJwtTokenService());

        Assert.Null(await handler.Handle(new LoginCommand("+21620000000", "bad-password"), CancellationToken.None));
    }

    [Theory]
    [InlineData("abc", "Secret123", "homme")]          // téléphone invalide
    [InlineData("+21620000000", "short1", "homme")]    // mot de passe trop court
    [InlineData("+21620000000", "NoDigitsHere", "homme")]
    [InlineData("+21620000000", "Secret123", "x")]     // sexe inconnu
    public void Invalid_registration_is_rejected(string telephone, string password, string sexe)
    {
        var result = new RegisterPatientCommandValidator()
            .Validate(new RegisterPatientCommand(telephone, password, sexe, DiabetesType.Type1));

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Valid_registration_passes()
    {
        var result = new RegisterPatientCommandValidator()
            .Validate(new RegisterPatientCommand("+216 20 000 000", "Secret123", "Femme", DiabetesType.Gestational, Age: 28));

        Assert.True(result.IsValid);
    }
}
