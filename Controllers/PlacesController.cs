using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using tourismplaces.Data;
using tourismplaces.Dtos;

namespace tourismplaces.Controllers;

[ApiController]
[Route("api/places")]
[AllowAnonymous]
public sealed class PlacesController(TourismDbContext db) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<PlaceSummaryDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PlaceSummaryDto>>> GetPlaces(
        [FromQuery] string? search,
        [FromQuery] string? bestTimeToVisit,
        CancellationToken cancellationToken)
    {
        var query = db.Places.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(place => place.Name.Contains(term) || place.Description.Contains(term));
        }
        if (!string.IsNullOrWhiteSpace(bestTimeToVisit))
        {
            var season = bestTimeToVisit.Trim();
            query = query.Where(place => place.BestTimeToVisit.Contains(season));
        }

        var results = await query.OrderBy(place => place.Name)
            .Select(place => new PlaceSummaryDto(
                place.PlaceId,
                place.Name,
                place.ImageUrl,
                place.Description,
                place.BestTimeToVisit,
                place.EntryFeeInr,
                place.Reviews.Count == 0 ? 0d : place.Reviews.Average(review => (double)review.Rating),
                place.Reviews.Count))
            .ToListAsync(cancellationToken);
        return Ok(results);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<PlaceDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PlaceDetailsDto>> GetPlace(int id, CancellationToken cancellationToken)
    {
        var place = await db.Places.AsNoTracking()
            .Where(candidate => candidate.PlaceId == id)
            .Select(candidate => new
            {
                candidate.PlaceId,
                candidate.Name,
                candidate.ImageUrl,
                candidate.Description,
                candidate.BestTimeToVisit,
                candidate.EntryFeeInr,
                candidate.RoadRoute,
                candidate.RailRoute,
                candidate.AirRoute,
                AverageRating = candidate.Reviews.Count == 0 ? 0d : candidate.Reviews.Average(review => (double)review.Rating),
                ReviewCount = candidate.Reviews.Count
            })
            .SingleOrDefaultAsync(cancellationToken);
        if (place is null)
        {
            return NotFound();
        }

        var reviews = await db.Reviews.AsNoTracking()
            .Where(review => review.PlaceId == id)
            .OrderByDescending(review => review.CreatedAt)
            .Select(review => new ReviewDto(review.ReviewId, review.User.Username, review.Rating, review.Comment, review.CreatedAt))
            .ToListAsync(cancellationToken);
        return Ok(new PlaceDetailsDto(
            place.PlaceId, place.Name, place.ImageUrl, place.Description, place.BestTimeToVisit,
            place.EntryFeeInr, place.RoadRoute, place.RailRoute, place.AirRoute,
            place.AverageRating, place.ReviewCount, reviews));
    }

    [HttpGet("{id:int}/reviews")]
    [ProducesResponseType<IReadOnlyList<ReviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<ReviewDto>>> GetReviews(int id, CancellationToken cancellationToken)
    {
        if (!await db.Places.AnyAsync(place => place.PlaceId == id, cancellationToken))
        {
            return NotFound();
        }

        var reviews = await db.Reviews.AsNoTracking()
            .Where(review => review.PlaceId == id)
            .OrderByDescending(review => review.CreatedAt)
            .Select(review => new ReviewDto(review.ReviewId, review.User.Username, review.Rating, review.Comment, review.CreatedAt))
            .ToListAsync(cancellationToken);
        return Ok(reviews);
    }
}
