namespace DiabetesChatbot.Domain.Entities;

/// <summary>Fiche de la base de connaissances, utilisée comme source par l'assistant.</summary>
public class MedicalKnowledge
{
    // Requis par Entity Framework.
    private MedicalKnowledge() { }

    public MedicalKnowledge(string[] questionPatterns, string response, int page, string[] keywords, bool emergency)
    {
        QuestionPatterns = questionPatterns;
        Response = response;
        Page = page;
        Keywords = keywords;
        Emergency = emergency;
    }

    public int Id { get; private set; }
    public string[] QuestionPatterns { get; private set; } = [];
    public string Response { get; private set; } = string.Empty;

    /// <summary>Page du document médical d'origine.</summary>
    public int Page { get; private set; }
    public string[] Keywords { get; private set; } = [];
    public bool Emergency { get; private set; }
}
