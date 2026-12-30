using Microsoft.EntityFrameworkCore;
using tourismplaces.Models;

namespace tourismplaces.Data;

public sealed class TourismDbContext(DbContextOptions<TourismDbContext> options) : DbContext(options)
{
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Place> Places => Set<Place>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Favourite> Favourites => Set<Favourite>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.ToTable("Users", table =>
            {
                table.HasCheckConstraint("CK_Users_Gender", "[Gender] IN (N'Male', N'Female', N'Other', N'Prefer not to say')");
                table.HasCheckConstraint("CK_Users_Role", "[Role] IN (N'Admin', N'User')");
            });
            entity.HasKey(user => user.UserId);
            entity.HasIndex(user => user.Username).IsUnique();
            entity.HasIndex(user => user.Email).IsUnique();
            entity.Property(user => user.Username).HasMaxLength(50).IsRequired();
            entity.Property(user => user.Email).HasMaxLength(254).IsRequired();
            entity.Property(user => user.PasswordHash).HasMaxLength(512).IsRequired();
            entity.Property(user => user.Gender).HasMaxLength(32).IsRequired();
            entity.Property(user => user.Role).HasMaxLength(10).HasDefaultValue("User").IsRequired();
            entity.Property(user => user.CreatedAt).HasColumnType("datetime2(0)").HasDefaultValueSql("SYSUTCDATETIME()");
        });

        modelBuilder.Entity<Place>(entity =>
        {
            entity.ToTable("Places", table => table.HasCheckConstraint("CK_Places_EntryFeeInr", "[EntryFeeInr] >= 0"));
            entity.HasKey(place => place.PlaceId);
            entity.HasIndex(place => place.Name).IsUnique();
            entity.Property(place => place.Name).HasMaxLength(150).IsRequired();
            entity.Property(place => place.ImageUrl).HasMaxLength(2048);
            entity.Property(place => place.Description).IsRequired();
            entity.Property(place => place.BestTimeToVisit).HasMaxLength(200).IsRequired();
            entity.Property(place => place.EntryFeeInr).HasPrecision(10, 2).HasDefaultValue(0m);
            entity.Property(place => place.RoadRoute).HasMaxLength(2000).IsRequired();
            entity.Property(place => place.RailRoute).HasMaxLength(2000).IsRequired();
            entity.Property(place => place.AirRoute).HasMaxLength(2000).IsRequired();
            entity.Property(place => place.CreatedAt).HasColumnType("datetime2(0)").HasDefaultValueSql("SYSUTCDATETIME()");
            entity.Property(place => place.UpdatedAt).HasColumnType("datetime2(0)").HasDefaultValueSql("SYSUTCDATETIME()");
        });

        var seedTimestamp = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        modelBuilder.Entity<Place>().HasData(
            new Place { PlaceId = 1, Name = "Taj Mahal", ImageUrl = "https://images.unsplash.com/photo-1564507592333-c60657eea523", Description = "A white-marble mausoleum in Agra, celebrated for its Mughal architecture and gardens.", BestTimeToVisit = "October to March", EntryFeeInr = 50m, RoadRoute = "Agra is connected by road to Delhi, Jaipur and Lucknow via national highways.", RailRoute = "Agra Cantt is the main railway station, with frequent services from Delhi.", AirRoute = "Agra Airport has limited service; Delhi Airport is the major international gateway.", CreatedAt = seedTimestamp, UpdatedAt = seedTimestamp },
            new Place { PlaceId = 2, Name = "Jaipur City Palace", ImageUrl = "https://images.unsplash.com/photo-1599661046827-dacff0c0f09a", Description = "A historic royal complex of courtyards, museums and ornate halls in the Pink City.", BestTimeToVisit = "October to March", EntryFeeInr = 200m, RoadRoute = "Jaipur is connected by national highways to Delhi, Agra and other Rajasthan cities.", RailRoute = "Jaipur Junction has regular trains from major Indian cities.", AirRoute = "Jaipur International Airport is about 12 km from the city centre.", CreatedAt = seedTimestamp, UpdatedAt = seedTimestamp },
            new Place { PlaceId = 3, Name = "Kerala Backwaters", ImageUrl = "https://images.unsplash.com/photo-1602216056096-3b40cc0c9944", Description = "A tranquil network of lagoons, canals and lakes lined with villages and coconut palms.", BestTimeToVisit = "November to February", EntryFeeInr = 0m, RoadRoute = "Alappuzha and Kumarakom are reachable by road from Kochi and Kottayam.", RailRoute = "Alappuzha and Kottayam stations connect the backwater region to the rail network.", AirRoute = "Cochin International Airport is the nearest major airport for most backwater stays.", CreatedAt = seedTimestamp, UpdatedAt = seedTimestamp },
            new Place { PlaceId = 4, Name = "Hampi", ImageUrl = "https://images.unsplash.com/photo-1600100397608-f0109c6f8944", Description = "A UNESCO-listed landscape of Vijayanagara-era temples, boulder hills and ancient ruins.", BestTimeToVisit = "October to February", EntryFeeInr = 40m, RoadRoute = "Hampi is connected by road to Hospet, Hubballi and Bengaluru.", RailRoute = "Hosapete Junction is the nearest major station, around 13 km from Hampi.", AirRoute = "Hubballi Airport is the nearest domestic airport; Bengaluru offers more connections.", CreatedAt = seedTimestamp, UpdatedAt = seedTimestamp },
            new Place { PlaceId = 5, Name = "Varanasi Ghats", ImageUrl = "https://images.unsplash.com/photo-1561361513-2d000a50f0dc", Description = "Sacred riverside steps along the Ganges, known for sunrise boat rides and living traditions.", BestTimeToVisit = "October to March", EntryFeeInr = 0m, RoadRoute = "Varanasi is accessible by road from Lucknow, Prayagraj and nearby cities.", RailRoute = "Varanasi Junction and Banaras stations serve frequent trains across India.", AirRoute = "Lal Bahadur Shastri International Airport has domestic and selected international flights.", CreatedAt = seedTimestamp, UpdatedAt = seedTimestamp },
            new Place { PlaceId = 6, Name = "Goa Beaches", ImageUrl = "https://images.unsplash.com/photo-1512343879784-a960bf40e7f2", Description = "A western coastline of sandy beaches, fishing villages and Portuguese-influenced heritage.", BestTimeToVisit = "November to February", EntryFeeInr = 0m, RoadRoute = "National highways connect Goa with Mumbai, Pune, Bengaluru and coastal Karnataka.", RailRoute = "Madgaon and Thivim are major rail stations, connected by the Konkan Railway.", AirRoute = "Dabolim and Manohar International airports serve different parts of Goa.", CreatedAt = seedTimestamp, UpdatedAt = seedTimestamp });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.ToTable("Reviews", table =>
            {
                table.HasCheckConstraint("CK_Reviews_Rating", "[Rating] BETWEEN 1 AND 5");
                table.HasCheckConstraint("CK_Reviews_Comment", "LEN(LTRIM(RTRIM([Comment]))) > 0");
            });
            entity.HasKey(review => review.ReviewId);
            entity.HasIndex(review => new { review.UserId, review.PlaceId }).IsUnique();
            entity.HasIndex(review => new { review.PlaceId, review.CreatedAt });
            entity.Property(review => review.Comment).HasMaxLength(2000).IsRequired();
            entity.Property(review => review.CreatedAt).HasColumnType("datetime2(0)").HasDefaultValueSql("SYSUTCDATETIME()");
            entity.HasOne(review => review.User).WithMany(user => user.Reviews).HasForeignKey(review => review.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(review => review.Place).WithMany(place => place.Reviews).HasForeignKey(review => review.PlaceId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Favourite>(entity =>
        {
            entity.ToTable("Favourites");
            entity.HasKey(favourite => favourite.FavouriteId);
            entity.HasIndex(favourite => new { favourite.UserId, favourite.PlaceId }).IsUnique();
            entity.HasIndex(favourite => favourite.UserId);
            entity.Property(favourite => favourite.CreatedAt).HasColumnType("datetime2(0)").HasDefaultValueSql("SYSUTCDATETIME()");
            entity.HasOne(favourite => favourite.User).WithMany(user => user.Favourites).HasForeignKey(favourite => favourite.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(favourite => favourite.Place).WithMany(place => place.Favourites).HasForeignKey(favourite => favourite.PlaceId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
