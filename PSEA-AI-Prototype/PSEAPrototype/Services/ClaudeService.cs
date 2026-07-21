using System.Text;
using System.Text.Json;

namespace PSEAPrototype.Services;

public class ClaudeService : IClaudeService
{
    private const string SystemPrompt =
        "You are a senior .NET developer working on PSEAPrototype, an ASP.NET Core .NET 10 Web API " +
        "that uses Entity Framework Core with SQL Server and a clean architecture layout " +
        "(Controllers, Models, Services, and Data folders). Generated code should follow the " +
        "existing project patterns: interface-backed services injected into controllers, " +
        "result objects instead of exceptions for expected failure cases, and DataAnnotations " +
        "for model validation.";

    private readonly HttpClient _http;
    private readonly string _apiKey;

    public ClaudeService(HttpClient http, IConfiguration configuration)
    {
        _http = http;
        _apiKey = configuration["Claude:ApiKey"]
            ?? throw new InvalidOperationException("Claude:ApiKey is not configured.");
    }

    public async Task<string> GenerateAsync(string prompt)
    {
        var payload = new
        {
            model = "claude-sonnet-5",
            max_tokens = 1000,
            system = SystemPrompt,
            messages = new[] { new { role = "user", content = prompt } }
        };

        var request = new HttpRequestMessage(HttpMethod.Post, "https://api.anthropic.com/v1/messages")
        {
            Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
        };
        request.Headers.Add("x-api-key", _apiKey);
        request.Headers.Add("anthropic-version", "2023-06-01");

        var response = await _http.SendAsync(request);
        var body = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException($"Claude API error {(int)response.StatusCode}: {body}");

        using var doc = JsonDocument.Parse(body);
        return doc.RootElement
            .GetProperty("content")[0]
            .GetProperty("text")
            .GetString() ?? string.Empty;
    }
}
