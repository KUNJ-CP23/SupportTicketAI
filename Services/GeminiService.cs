using System.Text;
using System.Text.Json;
using SupportTicketAI.DTOs;
using System.Text.Json.Nodes;

namespace SupportTicketAI.Services;

public class GeminiService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public GeminiService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<GeminiAnalysis> AnalyzeTicket(string subject, string message)
    {
        var apiKey = _configuration["Gemini:ApiKey"];

        var url =
            $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}";

        var prompt = @"You are a customer support AI.

Analyze the following support ticket.

Return ONLY valid JSON in this format:

{
  ""category"": """",
  ""sentiment"": """",
  ""priority"": """",
  ""tags"": """",
  ""suggestedReply"": """",
  ""isAbusive"": false
}

Rules:
- Never include markdown.
- Never include ```json.
- Only return JSON.

Subject:
" + subject + @"

Message:
" + message;

        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new
                        {
                            text = prompt
                        }
                    }
                }
            }
        };

        var json = JsonSerializer.Serialize(requestBody);

        var response = await _httpClient.PostAsync(
            url,
            new StringContent(json, Encoding.UTF8, "application/json"));

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception(result);
        }

        var root = JsonNode.Parse(result);

        var text = root?["candidates"]?[0]?["content"]?["parts"]?[0]?["text"]?.ToString();

        if (string.IsNullOrWhiteSpace(text))
        {
            throw new Exception("Gemini returned an empty response.");
        }

        var analysis = JsonSerializer.Deserialize<GeminiAnalysis>(
            text,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        return analysis!;
    }
}