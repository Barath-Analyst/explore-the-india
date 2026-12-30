namespace tourismplaces.Models;

public sealed class Place
{
    public int PlaceId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public string Description { get; set; } = string.Empty;
    public string BestTimeToVisit { get; set; } = string.Empty;
    public decimal EntryFeeInr { get; set; }
    public string RoadRoute { get; set; } = string.Empty;
    public string RailRoute { get; set; } = string.Empty;
    public string AirRoute { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<Favourite> Favourites { get; set; } = new List<Favourite>();
}
