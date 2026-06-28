using System.Text;
using System.Text.Json;

namespace AIChatBackend.Services;

public interface ILMStudioClient
{
    Task<IAsyncEnumerable<string>> ChatAsync(string model, List<ChatMessage> messages);
}

public class LMStudioClient : ILMStudioClient
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;

    public LMStudioClient(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _baseUrl = configuration["LMStudio:ApiUrl"] ?? "http://localhost:1234/v1";
    }

    public async Task<IAsyncEnumerable<string>> ChatAsync(string model, List<ChatMessage> messages)
    {
        var request = new LMStudioRequest
        {
            Model = model,
            Messages = messages,
            Stream = true
        };

        var content = new StringContent(
            JsonSerializer.Serialize(request),
            Encoding.UTF8,
            "application/json");

        var response = await _httpClient.PostAsync($"{_baseUrl}/chat/completions", content);
        response.EnsureSuccessStatusCode();

        return ParseStreamAsync(await response.Content.ReadAsStreamAsync());
    }

    private async IAsyncEnumerable<string> ParseStreamAsync(Stream stream)
    {
        using var reader = new StreamReader(stream);
        string? line;

        while ((line = await reader.ReadLineAsync()) != null)
        {
            if (string.IsNullOrWhiteSpace(line) || !line.StartsWith("data: "))
                continue;

            var jsonStr = line.Substring(6);
            if (jsonStr == "[DONE]")
                break;

            LMStudioResponse? response = null;
            try
            {
                response = JsonSerializer.Deserialize<LMStudioResponse>(jsonStr);
            }
            catch (JsonException)
            {
                // Skip parsing errors
                continue;
            }

            if (response?.Choices.Count > 0 && response.Choices[0].Delta?.Content is not null)
            {
                yield return response.Choices[0].Delta.Content;
            }
        }
    }
}

