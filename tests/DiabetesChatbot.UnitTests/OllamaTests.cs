using System.Net;
using System.Text;
using System.Text.Json;
using DiabetesChatbot.Application.Common.Interfaces;
using DiabetesChatbot.Domain.Entities;
using DiabetesChatbot.Infrastructure.Ai;
using DiabetesChatbot.Infrastructure.Options;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using StackExchange.Redis;

namespace DiabetesChatbot.UnitTests;

public class OllamaTests
{
    private static readonly MedicalKnowledge Hypoglycemia =
        new(["Que faire en hypoglycémie ?"], "Prendre 15 g de sucre.", 12, ["hypo"], emergency: true);

    private static readonly MedicalKnowledge Sport =
        new(["Puis-je faire du sport ?"], "Oui, régulièrement.", 30, ["sport"], emergency: false);

    private readonly FakeOllama _ollama = new();
    private IDistributedCache _cache =
        new MemoryDistributedCache(Microsoft.Extensions.Options.Options.Create(new MemoryDistributedCacheOptions()));

    [Fact]
    public async Task Answer_uses_only_the_relevant_sources()
    {
        var result = await CreateService().GenerateResponseAsync("Je suis en hypo", TestData.Patient());

        Assert.Equal("Prenez du sucre.", result.Response);
        Assert.True(result.Emergency);
        Assert.Equal(["Base diabète — page 12"], result.Sources);
    }

    [Fact]
    public async Task No_relevant_source_returns_the_fallback()
    {
        _ollama.QuestionVector = "[-1,-1]";

        AssertFallback(await CreateService().GenerateResponseAsync("Quel temps fait-il ?", TestData.Patient()));
    }

    [Fact]
    public async Task Ollama_failure_returns_the_fallback()
    {
        _ollama.IsDown = true;

        AssertFallback(await CreateService().GenerateResponseAsync("Bonjour", TestData.Patient()));
    }

    [Fact]
    public async Task Knowledge_embeddings_are_computed_once_then_read_from_the_cache()
    {
        await CreateService().GenerateResponseAsync("Première question", TestData.Patient());
        await CreateService().GenerateResponseAsync("Deuxième question", TestData.Patient());

        Assert.Equal(1, _ollama.KnowledgeEmbeddingCalls);
    }

    [Fact]
    public async Task Redis_failure_does_not_prevent_an_answer()
    {
        _cache = new BrokenRedisCache();

        var result = await CreateService().GenerateResponseAsync("Je suis en hypo", TestData.Patient());

        Assert.Equal("Prenez du sucre.", result.Response);
    }

    [Fact]
    public void Cosine_similarity_compares_directions()
    {
        Assert.Equal(1, MedicalSemanticSearchService.CosineSimilarity([1, 2], [2, 4]), 5);
        Assert.Equal(0, MedicalSemanticSearchService.CosineSimilarity([1, 0], [0, 1]), 5);
        Assert.Equal(0, MedicalSemanticSearchService.CosineSimilarity([0, 0], [1, 1]), 5);
    }

    private static void AssertFallback(AiChatResult result)
    {
        Assert.Equal(0, result.Confidence);
        Assert.Empty(result.Sources);
    }

    private OllamaChatService CreateService()
    {
        var http = new HttpClient(_ollama) { BaseAddress = new Uri("http://ollama/") };
        var options = Microsoft.Extensions.Options.Options.Create(new OllamaOptions());
        var embeddings = new OllamaEmbeddingService(http, options);
        var search = new MedicalSemanticSearchService(
            new InMemoryMedicalKnowledgeRepository(Hypoglycemia, Sport),
            embeddings,
            new KnowledgeEmbeddingCache(_cache, embeddings, options, NullLogger<KnowledgeEmbeddingCache>.Instance));

        return new OllamaChatService(http, search, options, NullLogger<OllamaChatService>.Instance);
    }

    /// <summary>Simule l'API d'Ollama. Par défaut, la question est proche de Hypoglycemia et sans rapport avec Sport.</summary>
    private class FakeOllama : HttpMessageHandler
    {
        public string QuestionVector { get; set; } = "[1,0]";
        public bool IsDown { get; set; }
        public int KnowledgeEmbeddingCalls { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (IsDown)
                return new HttpResponseMessage(HttpStatusCode.InternalServerError);

            if (request.RequestUri!.AbsolutePath == "/api/chat")
                return Json("""{"message":{"role":"assistant","content":" Prenez du sucre. "}}""");

            using var body = JsonDocument.Parse(await request.Content!.ReadAsStringAsync(cancellationToken));
            if (body.RootElement.GetProperty("input").GetArrayLength() == 1)
                return Json($$"""{"embeddings":[{{QuestionVector}}]}""");

            KnowledgeEmbeddingCalls++;
            return Json("""{"embeddings":[[1,0],[0,1]]}""");
        }

        private static HttpResponseMessage Json(string body) =>
            new(HttpStatusCode.OK) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
    }

    private class BrokenRedisCache : IDistributedCache
    {
        private static RedisConnectionException Error => new(ConnectionFailureType.UnableToConnect, "Redis est arrêté.");

        public byte[]? Get(string key) => throw Error;
        public Task<byte[]?> GetAsync(string key, CancellationToken token = default) => throw Error;
        public void Set(string key, byte[] value, DistributedCacheEntryOptions options) => throw Error;
        public Task SetAsync(string key, byte[] value, DistributedCacheEntryOptions options, CancellationToken token = default) => throw Error;
        public void Refresh(string key) => throw Error;
        public Task RefreshAsync(string key, CancellationToken token = default) => throw Error;
        public void Remove(string key) => throw Error;
        public Task RemoveAsync(string key, CancellationToken token = default) => throw Error;
    }

    private class InMemoryMedicalKnowledgeRepository(params MedicalKnowledge[] items) : IMedicalKnowledgeRepository
    {
        public Task<IReadOnlyList<MedicalKnowledge>> GetAllAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<MedicalKnowledge>>(items);
    }
}
