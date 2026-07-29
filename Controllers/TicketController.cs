using Microsoft.AspNetCore.Mvc;
using SupportTicketAI.DTOs;
using SupportTicketAI.Services;
using SupportTicketAI.Data;
using SupportTicketAI.Models;
using Microsoft.EntityFrameworkCore;

namespace SupportTicketAI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly GeminiService _geminiService;

    public TicketController(
        GeminiService geminiService,
        AppDbContext context)
    {
        _geminiService = geminiService;
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> CreateTicket(CreateTicketRequest request)
    {
        var analysis = await _geminiService.AnalyzeTicket(
            request.Subject,
            request.Message);
        
        // Rule 1: Negative sentiment -> High Priority
        if (analysis.Sentiment.Equals("Negative", StringComparison.OrdinalIgnoreCase))
        {
            analysis.Priority = "High";
        }

        // Rule 2: Abusive message -> No suggested reply
        if (analysis.IsAbusive)
        {
            analysis.SuggestedReply = null;
        }

        // Rule 3: Enterprise customer with 3+ previous tickets
        var customer = await _context.Customers.FindAsync(request.CustomerId);
        if (customer == null)
        {
            return BadRequest("Customer not found.");
        }

        var previousTickets = await _context.Tickets

            .CountAsync(t => t.CustomerId == request.CustomerId);

        if (customer.IsEnterprise && previousTickets >= 3)

        {

            analysis.Priority = "High";

        }

        var ticket = new Ticket

        {

            CustomerId = request.CustomerId,

            Subject = request.Subject,

            Message = request.Message,

            Category = analysis.Category,

            Sentiment = analysis.Sentiment,

            Priority = analysis.Priority,

            Tags = analysis.Tags,

            SuggestedReply = analysis.SuggestedReply,

            IsAbusive = analysis.IsAbusive

        };

        _context.Tickets.Add(ticket);

        await _context.SaveChangesAsync();

        return Ok(ticket);
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetTicketById(int id)
    {
        var ticket = await _context.Tickets.FindAsync(id);

        if (ticket == null)
            return NotFound();

        return Ok(ticket);
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAllTickets()
    {
        var tickets = await _context.Tickets.ToListAsync();

        return Ok(tickets);
    }
    
    [HttpPost("{id}/feedback")]
    public async Task<IActionResult> AddFeedback(int id, FeedbackRequest request)
    {
        var ticket = await _context.Tickets.FindAsync(id);

        if (ticket == null)
            return NotFound("Ticket not found.");

        var feedback = new Feedback
        {
            TicketId = id,
            IsCorrect = request.IsCorrect,
            CorrectCategory = request.CorrectCategory,
            Comments = request.Comments
        };

        _context.Feedbacks.Add(feedback);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            feedback.FeedbackId,
            feedback.TicketId,
            feedback.IsCorrect,
            feedback.CorrectCategory,
            feedback.Comments
        });
    }
}