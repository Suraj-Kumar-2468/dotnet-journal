using System.Text.Json;

namespace DocAssistant.Api.Services;

public class OllamaAiService : IAiService
{
    private readonly IHttpClientFactory _httpFactory;
    private readonly string _baseUrl;
    private readonly string _model;

    public OllamaAiService(IHttpClientFactory httpFactory, IConfiguration config)
    {
        _httpFactory = httpFactory;
        _baseUrl = config["Ai:BaseUrl"]!;
        _model = config["Ai:Model"]!;
    }

    public async Task<string> SummarizeAsync(string text)
    {
        var body = new
        {
            model = _model,
            stream = false,
            messages = new[]
            {
                new { role = "user", content = $"Give a detailed explanation about the content of this text in 2 short sentences:\n\n{text}" }
            }
        };

        // 3. Bhejo
        var client = _httpFactory.CreateClient();
        var response = await client.PostAsJsonAsync($"{_baseUrl}/api/chat", body);;
        response.EnsureSuccessStatusCode();

        // 4. Jawab se summary nikaalo
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        var summary = json.GetProperty("message").GetProperty("content").GetString();

        return summary ?? "";
    }

}