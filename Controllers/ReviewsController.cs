using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using tourismplaces.Data;
using tourismplaces.Dtos;
using tourismplaces.Models;

namespace tourismplaces.Controllers;

[ApiController]
[Route("api/places/{placeId:int}/reviews")]
[Authorize(Roles = "User")]
public sealed class ReviewsController(TourismDbContext db) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<ReviewDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReviewDto>> CreateReview(int placeId, CreateReviewRequest request, CancellationToken cancellationToken)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Unauthorized();
        }
        if (!await db.Places.AnyAsync(place => place.PlaceId == placeId, cancellationToken))
        {
            return NotFound(new ProblemDetails { Title = "Place was not found." });
        }
        if (await db.Reviews.AnyAsync(review => review.UserId == userId && review.PlaceId == placeId, cancellationToken))
        {
            return Conflict(new ProblemDetails { Title = "You have already reviewed this place." });
        }

        var review = new Review
        {
            UserId = userId,
            PlaceId = placeId,
            Rating = request.Rating,
            Comment = request.Comment.Trim()
        };
        db.Reviews.Add(review);
        await db.SaveChangesAsync(cancellationToken);

        var username = User.FindFirstValue(ClaimTypes.Name) ?? "";
        var response = new ReviewDto(review.ReviewId, username, review.Rating, review.Comment, review.CreatedAt);
        return Created($"/api/places/{placeId}/reviews", response);
    }
}
