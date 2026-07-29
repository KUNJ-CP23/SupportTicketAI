namespace SupportTicketAI.Models;

public class Feedback
{
    public int FeedbackId { get; set; }

    public int TicketId { get; set; }

    public Ticket Ticket { get; set; } = null!;

    public bool IsCorrect { get; set; }

    public string? CorrectCategory { get; set; }

    public string? Comments { get; set; }
}