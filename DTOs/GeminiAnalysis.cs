namespace SupportTicketAI.DTOs;

public class GeminiAnalysis
{
    public string Category { get; set; } = string.Empty;

    public string Sentiment { get; set; } = string.Empty;

    public string Priority { get; set; } = string.Empty;

    public string Tags { get; set; } = string.Empty;

    public string? SuggestedReply { get; set; }

    public bool IsAbusive { get; set; }
}