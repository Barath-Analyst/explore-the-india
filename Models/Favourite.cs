namespace tourismplaces.Models;

public sealed class Favourite
{
    public int FavouriteId { get; set; }
    public int UserId { get; set; }
    public int PlaceId { get; set; }
    public DateTime CreatedAt { get; set; }
    public AppUser User { get; set; } = null!;
    public Place Place { get; set; } = null!;
}
