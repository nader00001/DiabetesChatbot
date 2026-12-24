namespace DiabetesChatbot.Domain.Entities;

public class Conversation
{
    // Requis par Entity Framework.
    private Conversation() { }

    public Conversation(Guid patientId)
    {
        Id = Guid.NewGuid();
        PatientId = patientId;
        CreatedAt = DateTime.UtcNow;
        Messages = new List<Message>();
    }

    public Guid Id { get; private set; }
    public Guid PatientId { get; private set; }
    public Patient Patient { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public ICollection<Message> Messages { get; private set; } = new List<Message>();

    public void AddMessage(Message message) => Messages.Add(message);
}
