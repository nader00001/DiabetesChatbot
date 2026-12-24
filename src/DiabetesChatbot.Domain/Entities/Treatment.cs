using DiabetesChatbot.Domain.Enums;

namespace DiabetesChatbot.Domain.Entities;

public class Treatment
{
    // Requis par Entity Framework.
    private Treatment() { }

    public Treatment(Guid patientId, TreatmentType type, string medicamentNom, string dosage, string uniteDosage, string frequence, DateTime dateDebut)
    {
        Id = Guid.NewGuid();
        PatientId = patientId;
        Type = type;
        MedicamentNom = medicamentNom;
        Dosage = dosage;
        UniteDosage = uniteDosage;
        Frequence = frequence;
        DateDebut = dateDebut;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid PatientId { get; private set; }
    public Patient Patient { get; private set; } = null!;
    public TreatmentType Type { get; private set; }
    public string MedicamentNom { get; private set; } = null!;
    public string MedicamentType => Type.ToString().ToLowerInvariant();
    public string Dosage { get; private set; } = null!;
    public string UniteDosage { get; private set; } = null!;
    public string Frequence { get; private set; } = null!;
    public string? HeuresPrises { get; private set; }
    public DateTime DateDebut { get; private set; }
    public DateTime? DateFin { get; private set; }
    public string? Prescripteur { get; private set; }
    public string? Notes { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public bool EstActif => !DateFin.HasValue || DateFin.Value > DateTime.UtcNow;

    public void Update(string? dosage, string? uniteDosage, string? frequence, string? heuresPrises, DateTime? dateFin, string? prescripteur, string? notes)
    {
        if (dosage is not null) Dosage = dosage;
        if (uniteDosage is not null) UniteDosage = uniteDosage;
        if (frequence is not null) Frequence = frequence;
        HeuresPrises = heuresPrises;
        DateFin = dateFin;
        Prescripteur = prescripteur;
        Notes = notes;
        UpdatedAt = DateTime.UtcNow;
    }
}
