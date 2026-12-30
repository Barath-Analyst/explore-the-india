using System.ComponentModel.DataAnnotations;

namespace tourismplaces.Dtos;

public sealed class CreateReviewRequest
{
    [Range(1, 5)]
    public byte Rating { get; init; }

    [Required, StringLength(2000, MinimumLength = 1)]
    public string Comment { get; init; } = string.Empty;
}

public sealed record ReviewDto(int ReviewId, string Username, byte Rating, string Comment, DateTime CreatedAt);
