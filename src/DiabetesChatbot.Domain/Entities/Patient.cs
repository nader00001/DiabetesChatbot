using DiabetesChatbot.Domain.Enums;

namespace DiabetesChatbot.Domain.Entities;

public class Patient
{
    private Patient() { }

    public Patient(
        string telephone,
        string passwordHash,
        string sexe,
        DiabetesType typeDiabete,
        int? age = null,
        DateTime? dateDiagnostic = null,
        decimal? poids = null,
        decimal? taille = null)
    {
        Id = Guid.NewGuid();
        Telephone = telephone.Trim();
        PasswordHash = passwordHash;
        Sexe = sexe;
        TypeDiabete = typeDiabete;
        Age = age;
        DateDiagnostic = dateDiagnostic;
        Poids = poids;
        Taille = taille;
        Role = UserRole.Patient;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public string Telephone { get; private set; } = null!;
    public string? Email { get; private set; }
    public string PasswordHash { get; private set; } = null!;
    public int? Age { get; private set; }
    public string Sexe { get; private set; } = null!;
    public DiabetesType TypeDiabete { get; private set; }
    public DateTime? DateDiagnostic { get; private set; }
    public decimal? Poids { get; private set; }
    public decimal? Taille { get; private set; }
    public UserRole Role { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public ICollection<Conversation> Conversations { get; private set; } = new List<Conversation>();
    public ICollection<Treatment> Treatments { get; private set; } = new List<Treatment>();

    public void UpdateProfile(int? age, string? sexe, DiabetesType? typeDiabete, DateTime? dateDiagnostic, decimal? poids, decimal? taille)
    {
        Age = age;
        if (!string.IsNullOrWhiteSpace(sexe)) Sexe = sexe;
        if (typeDiabete.HasValue) TypeDiabete = typeDiabete.Value;
        DateDiagnostic = dateDiagnostic;
        Poids = poids;
        Taille = taille;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ChangePassword(string passwordHash)
    {
        PasswordHash = passwordHash;
        UpdatedAt = DateTime.UtcNow;
    }
}
