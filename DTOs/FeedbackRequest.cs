namespace SupportTicketAI.DTOs;

public class FeedbackRequest
{
    public bool IsCorrect { get; set; }

    public string? CorrectCategory { get; set; }

    public string? Comments { get; set; }
}