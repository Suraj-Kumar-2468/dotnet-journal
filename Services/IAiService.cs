namespace DocAssistant.Api.Services;

public interface IAiService
{
    Task<string> SummarizeAsync(string text);
}