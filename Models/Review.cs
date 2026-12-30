namespace tourismplaces.Models;

public sealed class Review
{
    public int ReviewId { get; set; }
    public int UserId { get; set; }
    public int PlaceId { get; set; }
    public byte Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public AppUser User { get; set; } = null!;
    public Place Place { get; set; } = null!;
}
