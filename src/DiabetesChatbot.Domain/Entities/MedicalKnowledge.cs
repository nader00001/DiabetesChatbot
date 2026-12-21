
namespace DiabetesChatbot.Domain.Entities;

public sealed class MedicalKnowledge
{
    private MedicalKnowledge()
    {
    }

    public int Id { get; private set; }

    public string[] QuestionPatterns { get; private set; } = [];

    public string Response { get; private set; } = string.Empty;

    public int Page { get; private set; }

    public string[] Keywords { get; private set; } = [];

    public bool Emergency { get; private set; }

    public MedicalKnowledge(
        string[] questionPatterns,
        string response,
        int page,
        string[] keywords,
        bool emergency)
    {
        QuestionPatterns = questionPatterns
            ?? Array.Empty<string>();

        Response = response
            ?? throw new ArgumentNullException(nameof(response));

        Page = page;

        Keywords = keywords
            ?? Array.Empty<string>();

        Emergency = emergency;
    }
}
