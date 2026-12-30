using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using tourismplaces.Data;
using tourismplaces.Dtos;
using tourismplaces.Models;

namespace tourismplaces.Controllers;

[ApiController]
[Route("api/favourites")]
[Authorize(Roles = "User")]
public sealed class FavouritesController(TourismDbContext db) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<PlaceSummaryDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PlaceSummaryDto>>> GetFavourites(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var places = await db.Favourites.AsNoTracking()
            .Where(favourite => favourite.UserId == userId)
            .OrderByDescending(favourite => favourite.CreatedAt)
            .Select(favourite => favourite.Place)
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
        return Ok(places);
    }

    [HttpPost("{placeId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AddFavourite(int placeId, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }
        if (!await db.Places.AnyAsync(place => place.PlaceId == placeId, cancellationToken))
        {
            return NotFound(new ProblemDetails { Title = "Place was not found." });
        }
        if (await db.Favourites.AnyAsync(favourite => favourite.UserId == userId && favourite.PlaceId == placeId, cancellationToken))
        {
            return Conflict(new ProblemDetails { Title = "Place is already in favourites." });
        }

        db.Favourites.Add(new Favourite { UserId = userId, PlaceId = placeId });
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{placeId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveFavourite(int placeId, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var favourite = await db.Favourites.SingleOrDefaultAsync(
            item => item.UserId == userId && item.PlaceId == placeId,
            cancellationToken);
        if (favourite is null)
        {
            return NotFound(new ProblemDetails { Title = "Favourite was not found." });
        }

        db.Favourites.Remove(favourite);
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private bool TryGetUserId(out int userId) =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out userId);
}
