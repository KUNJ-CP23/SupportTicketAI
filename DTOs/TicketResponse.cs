namespace SupportTicketAI.DTOs;

public class TicketResponse
{
    public int TicketId { get; set; }

    public string Category { get; set; } = string.Empty;

    public string Priority { get; set; } = string.Empty;

    public string Sentiment { get; set; } = string.Empty;

    public string? SuggestedReply { get; set; }
}