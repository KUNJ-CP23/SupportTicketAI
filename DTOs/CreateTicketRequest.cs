namespace SupportTicketAI.DTOs;

public class CreateTicketRequest
{
    //jetlu client ne mokalvanu atluj, no (category, priority, suggestedreply)
    public int CustomerId { get; set; }

    public string Subject { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;
}