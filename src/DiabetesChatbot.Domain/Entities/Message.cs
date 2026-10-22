using DiabetesChatbot.Domain.Enums;

namespace DiabetesChatbot.Domain.Entities;

public class Message
{
    private Message() { }

    public Message(Guid conversationId, MessageRole role, string content)
    {
        Id = Guid.NewGuid();
        ConversationId = conversationId;
        Role = role;
        Content = content;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid ConversationId { get; private set; }
    public Conversation Conversation { get; private set; } = null!;
    public MessageRole Role { get; private set; }
    public string Content { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
}
