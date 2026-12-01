using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs;

public sealed class CreateFeedbackRequest
{
    [Required]
    [StringLength(36, MinimumLength = 36)]
    public string Id { get; init; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Username { get; init; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(254)]
    public string Email { get; init; } = string.Empty;

    [Required]
    public string Description { get; init; } = string.Empty;

    [Range(1, 5)]
    public int Rating { get; init; }
}
