namespace DocAssistant.Api.Services;

public class FakeAiService : IAiService
{
    public Task<string> SummarizeAsync(string text) => Task.FromResult($"FAKE: this text has {text.Length} characters.");
}