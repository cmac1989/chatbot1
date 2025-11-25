using System.Text;
using System.Text.Json;

namespace chatbot1.Services;
public class ChatService
{
    private readonly HttpClient _http;
    private readonly IConfiguration _config;
    
    public ChatService(HttpClient http, IConfiguration config)
    {
        _http = http;
        _config = config;
    }

    public async Task<string> AskAsync(string userMessage)
    {
        var requestBody = new
        {
            model = "gpt-4o-mini",
            messages = new []
            {
                new { role = "user", content = userMessage }
            }
        };
        var requestJson = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
        var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");
        request.Headers.Add("Authorization", $"Bearer {_config["OpenAI:ApiKey"]}");
        request.Content = requestJson;
        
        var response = await _http.SendAsync(request);
        
        if (!response.IsSuccessStatusCode)
        {
            var errorText = await response.Content.ReadAsStringAsync();
            Console.WriteLine("OpenAI API error: " + errorText);
            throw new InvalidOperationException($"OpenAI API returned {response.StatusCode}: {errorText}");
        }
        
        response.EnsureSuccessStatusCode();
        
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        return json.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
    }
}