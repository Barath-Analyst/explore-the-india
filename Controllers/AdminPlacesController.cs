using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using tourismplaces.Data;
using tourismplaces.Dtos;
using tourismplaces.Models;

namespace tourismplaces.Controllers;

[ApiController]
[Route("api/admin/places")]
[Authorize(Roles = "Admin")]
public sealed class AdminPlacesController(TourismDbContext db, IWebHostEnvironment environment) : ControllerBase
{
    private const long MaximumImageSize = 5 * 1024 * 1024;

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<PlaceSummaryDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PlaceSummaryDto>>> GetPlaces(CancellationToken cancellationToken)
    {
        var places = await db.Places.AsNoTracking()
            .OrderBy(place => place.Name)
            .Select(place => new PlaceSummaryDto(
                place.PlaceId, place.Name, place.ImageUrl, place.Description, place.BestTimeToVisit,
                place.EntryFeeInr,
                place.Reviews.Count == 0 ? 0d : place.Reviews.Average(review => (double)review.Rating),
                place.Reviews.Count))
            .ToListAsync(cancellationToken);
        return Ok(places);
    }

    [HttpPost]
    [RequestSizeLimit(5_500_000)]
    [ProducesResponseType<PlaceSummaryDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PlaceSummaryDto>> CreatePlace([FromForm] PlaceSaveRequest request, CancellationToken cancellationToken)
    {
        if (await db.Places.AnyAsync(place => place.Name == request.Name.Trim(), cancellationToken))
        {
            return Conflict(new ProblemDetails { Title = "A place with this name already exists." });
        }

        string? imageUrl;
        try
        {
            imageUrl = request.Image is null ? null : await StoreImageAsync(request.Image, cancellationToken);
        }
        catch (InvalidDataException exception)
        {
            return BadRequest(new ProblemDetails { Title = exception.Message });
        }

        var place = new Place
        {
            Name = request.Name.Trim(),
            ImageUrl = imageUrl,
            Description = request.Description.Trim(),
            BestTimeToVisit = request.BestTimeToVisit.Trim(),
            EntryFeeInr = request.EntryFeeInr,
            RoadRoute = request.RoadRoute.Trim(),
            RailRoute = request.RailRoute.Trim(),
            AirRoute = request.AirRoute.Trim()
        };
        db.Places.Add(place);
        await db.SaveChangesAsync(cancellationToken);
        return Created($"/api/places/{place.PlaceId}", ToSummary(place));
    }

    [HttpPut("{id:int}")]
    [RequestSizeLimit(5_500_000)]
    [ProducesResponseType<PlaceSummaryDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PlaceSummaryDto>> UpdatePlace(int id, [FromForm] PlaceSaveRequest request, CancellationToken cancellationToken)
    {
        var place = await db.Places.SingleOrDefaultAsync(candidate => candidate.PlaceId == id, cancellationToken);
        if (place is null)
        {
            return NotFound(new ProblemDetails { Title = "Place was not found." });
        }
        if (await db.Places.AnyAsync(candidate => candidate.PlaceId != id && candidate.Name == request.Name.Trim(), cancellationToken))
        {
            return Conflict(new ProblemDetails { Title = "A place with this name already exists." });
        }

        string? newImageUrl = null;
        try
        {
            if (request.Image is not null)
            {
                newImageUrl = await StoreImageAsync(request.Image, cancellationToken);
            }
        }
        catch (InvalidDataException exception)
        {
            return BadRequest(new ProblemDetails { Title = exception.Message });
        }

        var oldImageUrl = place.ImageUrl;
        place.Name = request.Name.Trim();
        place.Description = request.Description.Trim();
        place.BestTimeToVisit = request.BestTimeToVisit.Trim();
        place.EntryFeeInr = request.EntryFeeInr;
        place.RoadRoute = request.RoadRoute.Trim();
        place.RailRoute = request.RailRoute.Trim();
        place.AirRoute = request.AirRoute.Trim();
        if (newImageUrl is not null)
        {
            place.ImageUrl = newImageUrl;
        }
        place.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        if (newImageUrl is not null)
        {
            DeleteLocalImage(oldImageUrl);
        }
        return Ok(ToSummary(place));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeletePlace(int id, CancellationToken cancellationToken)
    {
        var place = await db.Places.SingleOrDefaultAsync(candidate => candidate.PlaceId == id, cancellationToken);
        if (place is null)
        {
            return NotFound(new ProblemDetails { Title = "Place was not found." });
        }

        var imageUrl = place.ImageUrl;
        db.Places.Remove(place);
        await db.SaveChangesAsync(cancellationToken);
        DeleteLocalImage(imageUrl);
        return NoContent();
    }

    private async Task<string> StoreImageAsync(IFormFile image, CancellationToken cancellationToken)
    {
        if (image.Length is <= 0 or > MaximumImageSize)
        {
            throw new InvalidDataException("Image must be between 1 byte and 5 MB.");
        }

        var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
        var requiredContentType = extension switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => throw new InvalidDataException("Only JPG, PNG, and WebP images are accepted.")
        };
        if (!string.Equals(image.ContentType, requiredContentType, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidDataException("Image file extension and content type do not match.");
        }

        await using var input = image.OpenReadStream();
        var header = new byte[12];
        var headerLength = await input.ReadAsync(header.AsMemory(0, header.Length), cancellationToken);
        input.Position = 0;
        var validSignature = extension switch
        {
            ".jpg" or ".jpeg" => headerLength >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
            ".png" => headerLength >= 8 && header.AsSpan(0, 8).SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }),
            ".webp" => headerLength >= 12 && header.AsSpan(0, 4).SequenceEqual("RIFF"u8) && header.AsSpan(8, 4).SequenceEqual("WEBP"u8),
            _ => false
        };
        if (!validSignature)
        {
            throw new InvalidDataException("The uploaded file does not contain a valid image signature.");
        }

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var webRoot = environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot");
        var uploadDirectory = Path.Combine(webRoot, "uploads");
        Directory.CreateDirectory(uploadDirectory);
        var destination = Path.Combine(uploadDirectory, fileName);
        await using (var output = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None))
        {
            await input.CopyToAsync(output, cancellationToken);
        }

        return $"{Request.Scheme}://{Request.Host}/uploads/{fileName}";
    }

    private void DeleteLocalImage(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
        {
            return;
        }

        var path = Uri.TryCreate(imageUrl, UriKind.Absolute, out var uri) ? uri.AbsolutePath : imageUrl;
        const string uploadPrefix = "/uploads/";
        if (!path.StartsWith(uploadPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var fileName = Path.GetFileName(path[uploadPrefix.Length..]);
        if (fileName.Length == 0)
        {
            return;
        }

        var webRoot = environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot");
        var filePath = Path.Combine(webRoot, "uploads", fileName);
        if (System.IO.File.Exists(filePath))
        {
            System.IO.File.Delete(filePath);
        }
    }

    private static PlaceSummaryDto ToSummary(Place place) => new(
        place.PlaceId, place.Name, place.ImageUrl, place.Description, place.BestTimeToVisit,
        place.EntryFeeInr, 0, 0);
}
