using Backend.Data;
using Backend.DTOs;
using Backend.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class FeedbackController(FeedbackDbContext dbContext) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<FeedbackResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<FeedbackResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var feedback = await dbContext.Feedback
            .AsNoTracking()
            .OrderByDescending(item => item.CreatedAt)
            .ToListAsync(cancellationToken);

        return Ok(feedback.Select(ToResponse).ToArray());
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(FeedbackResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FeedbackResponse>> GetById(string id, CancellationToken cancellationToken)
    {
        var feedback = await dbContext.Feedback
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (feedback is null)
        {
            return NotFound();
        }

        return Ok(ToResponse(feedback));
    }

    [HttpPost]
    [ProducesResponseType(typeof(FeedbackResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<FeedbackResponse>> Create(
        CreateFeedbackRequest request,
        CancellationToken cancellationToken)
    {
        var feedback = new Feedback
        {
            Id = request.Id,
            Username = request.Username,
            Email = request.Email,
            Description = request.Description,
            Rating = request.Rating,
            CreatedAt = DateTime.UtcNow
        };

        dbContext.Feedback.Add(feedback);
        await dbContext.SaveChangesAsync(cancellationToken);

        var response = ToResponse(feedback);
        return CreatedAtAction(nameof(GetById), new { id = feedback.Id }, response);
    }

    private static FeedbackResponse ToResponse(Feedback feedback) =>
        new(
            feedback.Id,
            feedback.Username,
            feedback.Email,
            feedback.Description,
            feedback.Rating,
            feedback.CreatedAt);
}
