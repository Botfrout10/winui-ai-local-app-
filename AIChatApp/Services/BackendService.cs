using System.Net.Http.Json;
using System.Text.Json;

namespace AIChatApp.Services;

public interface IBackendService
{
    Task<List<Models.Conversation>> GetConversationsAsync();
    Task<Models.Conversation> CreateConversationAsync(string title, string model = "default");
    Task<List<Models.Message>> GetMessagesAsync(Guid conversationId);
    Task<IAsyncEnumerable<string>> SendMessageAsync(Guid conversationId, string content);
    Task DeleteConversationAsync(Guid conversationId);
}

public class BackendService : IBackendService
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;

    public BackendService()
    {
        _httpClient = new HttpClient();
        _baseUrl = "http://localhost:5000/api";
    }

    public async Task<List<Models.Conversation>> GetConversationsAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/conversations");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Models.Conversation>>(json) ?? new();
        }
        catch (Exception)
        {
            return new();
        }
    }

    public async Task<Models.Conversation> CreateConversationAsync(string title, string model = "default")
    {
        var request = new { title, model };
        var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/conversations", request);
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<Models.Conversation>(json) ?? new();
    }

    public async Task<List<Models.Message>> GetMessagesAsync(Guid conversationId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/conversations/{conversationId}/messages");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Models.Message>>(json) ?? new();
        }
        catch (Exception)
        {
            return new();
        }
    }

    public async Task<IAsyncEnumerable<string>> SendMessageAsync(Guid conversationId, string content)
    {
        var request = new { content };
        var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/conversations/{conversationId}/messages/send", request);
        response.EnsureSuccessStatusCode();

        return StreamResponseAsync(await response.Content.ReadAsStreamAsync());
    }

    private async IAsyncEnumerable<string> StreamResponseAsync(Stream stream)
    {
        using var reader = new StreamReader(stream);
        string? line;

        while ((line = await reader.ReadLineAsync()) != null)
        {
            if (!string.IsNullOrWhiteSpace(line))
            {
                yield return line;
            }
        }
    }

    public async Task DeleteConversationAsync(Guid conversationId)
    {
        var response = await _httpClient.DeleteAsync($"{_baseUrl}/conversations/{conversationId}");
        response.EnsureSuccessStatusCode();
    }
}

