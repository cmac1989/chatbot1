using System.Net.Http.Json;
using chatbot.shared.Models;

namespace BlazorApp1.Services;

public class ChatClientService
{
    private readonly HttpClient _http;
    
    public ChatClientService(HttpClient http)
    {
        _http = http;
    }

    public async Task<string> SendMessage(string message)
    {
        var response = await _http.PostAsJsonAsync("api/chat", new ChatRequest { Message = message });
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<ChatResponse>();
        return result?.Reply ?? "No Response from Server";
    }
}