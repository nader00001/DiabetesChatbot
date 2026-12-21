using DiabetesChatbot.Application.Common.Services;
using DiabetesChatbot.Infrastructure.Ai;

namespace DiabetesChatbot.UnitTests;

public sealed class EmergencyDetectorTests
{
    [Theory]
    [InlineData("J'ai fait un malaise ce matin")]
    [InlineData("Mon fils a perdu connaissance, il est inconscient")]
    [InlineData("glycémie à 0,45 g/l")]
    [InlineData("Ma glycemie est de 45 mg/dl")]
    [InlineData("glucose 420mg/dl depuis hier")]
    [InlineData("I feel like I'm going to faint")]
    public void Dangerous_messages_are_detected(string message) =>
        Assert.True(EmergencyDetector.IsEmergency(message));

    [Theory]
    [InlineData("")]
    [InlineData("Que puis-je manger au petit déjeuner ?")]
    [InlineData("Ma glycémie à jeun est de 1,05 g/l")]
    [InlineData("glycémie 110 mg/dl après le repas")]
    [InlineData("Je marche 30 minutes par jour")]
    public void Normal_messages_are_not_flagged(string message) =>
        Assert.False(EmergencyDetector.IsEmergency(message));
}

public sealed class GeminiResponseParsingTests
{
    [Fact]
    public void Valid_json_is_mapped_to_the_result()
    {
        var result = GeminiAiChatService.Parse(
            """{"response":"Prenez 15 g de sucre.","intention":"hypoglycemie","confidence":0.92,"emergency":true}""");

        Assert.Equal("Prenez 15 g de sucre.", result.Response);
        Assert.Equal("hypoglycemie", result.Intention);
        Assert.Equal(0.92, result.Confidence, 2);
        Assert.True(result.Emergency);
    }

    [Fact]
    public void Json_wrapped_in_markdown_fence_is_accepted()
    {
        var result = GeminiAiChatService.Parse("```json\n{\"response\":\"Bonjour\",\"intention\":\"general\",\"confidence\":0.5,\"emergency\":false}\n```");

        Assert.Equal("Bonjour", result.Response);
    }

    [Fact]
    public void Unknown_intention_and_out_of_range_confidence_are_normalised()
    {
        var result = GeminiAiChatService.Parse("""{"response":"Ok","intention":"astrologie","confidence":7,"emergency":false}""");

        Assert.Equal("general", result.Intention);
        Assert.Equal(1, result.Confidence);
    }

    [Fact]
    public void Plain_text_answer_is_kept()
    {
        var result = GeminiAiChatService.Parse("Pensez à boire de l'eau.");

        Assert.Equal("Pensez à boire de l'eau.", result.Response);
        Assert.Equal("general", result.Intention);
    }
}
