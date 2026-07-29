namespace SupportTicketAI.Models;

public class Ticket
{
    public int TicketId { get; set; }

    // Foreign Key
    public int CustomerId { get; set; }

    // Navigation Property
    public Customer Customer { get; set; } = null!;

    public string Subject { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    // AI Generated
    public string Category { get; set; } = string.Empty;

    public string Sentiment { get; set; } = string.Empty;

    public string Priority { get; set; } = string.Empty;

    public string Tags { get; set; } = string.Empty;

    //this is kept nullable becuz if mesg is abusive, no suggested reply
    public string? SuggestedReply { get; set; }

    public bool IsAbusive { get; set; }

    // System Generated
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}