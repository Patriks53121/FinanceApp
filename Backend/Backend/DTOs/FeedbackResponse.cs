namespace Backend.DTOs;

public sealed record FeedbackResponse(
    string Id,
    string Username,
    string Email,
    string Description,
    int Rating,
    DateTime CreatedAt);
