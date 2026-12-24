using DiabetesChatbot.Domain.Entities;
using DiabetesChatbot.Domain.Enums;
using DiabetesChatbot.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DiabetesChatbot.UnitTests;

/// <summary>Vérifie le modèle EF Core, sans connexion à une base de données.</summary>
public class PersistenceTests
{
    private static AppDbContext CreateContext() => new(new DbContextOptionsBuilder<AppDbContext>()
        .UseNpgsql("Host=unused")
        .UseLowerCaseNamingConvention()
        .Options);

    [Fact]
    public void Message_added_to_an_existing_conversation_is_inserted()
    {
        using var db = CreateContext();
        var conversation = new Conversation(Guid.NewGuid());
        db.Attach(conversation);

        var message = new Message(conversation.Id, MessageRole.User, "Bonjour");
        conversation.AddMessage(message);
        db.ChangeTracker.DetectChanges();

        Assert.Equal(EntityState.Added, db.Entry(message).State);
    }

    [Fact]
    public void Migrations_are_up_to_date_with_the_model()
    {
        using var db = CreateContext();

        Assert.False(db.Database.HasPendingModelChanges());
    }
}
