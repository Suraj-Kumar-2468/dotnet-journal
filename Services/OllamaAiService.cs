using System.Text.Json;

namespace DocAssistant.Api.Services;

public class OllamaAiService : IAiService
{
    private readonly IHttpClientFactory _httpFactory;
    private readonly string _baseUrl;
    private readonly string _model;
    private readonly string _embedModel;


    public OllamaAiService(IHttpClientFactory httpFactory, IConfiguration config)
    {
        _httpFactory = httpFactory;
        _baseUrl = config["Ai:BaseUrl"]!;
        _model = config["Ai:Model"]!;
        _embedModel = config["Ai:EmbedModel"]!;
        
    }

        public async Task<float[]> EmbedAsync(string text)
    {
        var body = new
        {
            model = _embedModel,
            input = text
        };

        // 3. Bhejo
        var client = _httpFactory.CreateClient();
        var response = await client.PostAsJsonAsync($"{_baseUrl}/api/embed", body);;
        response.EnsureSuccessStatusCode();

        // 4. Jawab se summary nikaalo
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
         var vector = json.GetProperty("embeddings")[0]
                     .EnumerateArray()
                     .Select(n => n.GetSingle())
                     .ToArray();

        return vector;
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