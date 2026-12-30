using System.ComponentModel.DataAnnotations;

namespace tourismplaces.Dtos;

public sealed class PlaceSaveRequest
{
    [Required, StringLength(150, MinimumLength = 2)]
    public string Name { get; init; } = string.Empty;

    [Required, StringLength(4000, MinimumLength = 20)]
    public string Description { get; init; } = string.Empty;

    [Required, StringLength(200)]
    public string BestTimeToVisit { get; init; } = string.Empty;

    [Range(typeof(decimal), "0", "99999999.99")]
    public decimal EntryFeeInr { get; init; }

    [Required, StringLength(2000)]
    public string RoadRoute { get; init; } = string.Empty;

    [Required, StringLength(2000)]
    public string RailRoute { get; init; } = string.Empty;

    [Required, StringLength(2000)]
    public string AirRoute { get; init; } = string.Empty;

    public IFormFile? Image { get; init; }
}

public sealed record PlaceSummaryDto(
    int PlaceId,
    string Name,
    string? ImageUrl,
    string Description,
    string BestTimeToVisit,
    decimal EntryFeeInr,
    double AverageRating,
    int ReviewCount);

public sealed record PlaceDetailsDto(
    int PlaceId,
    string Name,
    string? ImageUrl,
    string Description,
    string BestTimeToVisit,
    decimal EntryFeeInr,
    string RoadRoute,
    string RailRoute,
    string AirRoute,
    double AverageRating,
    int ReviewCount,
    IReadOnlyList<ReviewDto> Reviews);
