namespace DocAssistant.Api.Services;

public class FakeAiService : IAiService
{
    public Task<string> SummarizeAsync(string text) => Task.FromResult($"FAKE: this text has {text.Length} characters.");
    
    public Task<float[]> EmbedAsync(string text)
    {
        // Asli model nahi, bas 768 zeros
        return Task.FromResult(new float[768]);
    }
}