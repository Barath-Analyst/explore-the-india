using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace tourismplaces.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Places",
                columns: table => new
                {
                    PlaceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BestTimeToVisit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EntryFeeInr = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false, defaultValue: 0m),
                    RoadRoute = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    RailRoute = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    AirRoute = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Places", x => x.PlaceId);
                    table.CheckConstraint("CK_Places_EntryFeeInr", "[EntryFeeInr] >= 0");
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false, defaultValue: "User"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                    table.CheckConstraint("CK_Users_Gender", "[Gender] IN (N'Male', N'Female', N'Other', N'Prefer not to say')");
                    table.CheckConstraint("CK_Users_Role", "[Role] IN (N'Admin', N'User')");
                });

            migrationBuilder.CreateTable(
                name: "Favourites",
                columns: table => new
                {
                    FavouriteId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    PlaceId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Favourites", x => x.FavouriteId);
                    table.ForeignKey(
                        name: "FK_Favourites_Places_PlaceId",
                        column: x => x.PlaceId,
                        principalTable: "Places",
                        principalColumn: "PlaceId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Favourites_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    ReviewId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    PlaceId = table.Column<int>(type: "int", nullable: false),
                    Rating = table.Column<byte>(type: "tinyint", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.ReviewId);
                    table.CheckConstraint("CK_Reviews_Comment", "LEN(LTRIM(RTRIM([Comment]))) > 0");
                    table.CheckConstraint("CK_Reviews_Rating", "[Rating] BETWEEN 1 AND 5");
                    table.ForeignKey(
                        name: "FK_Reviews_Places_PlaceId",
                        column: x => x.PlaceId,
                        principalTable: "Places",
                        principalColumn: "PlaceId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reviews_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Places",
                columns: new[] { "PlaceId", "AirRoute", "BestTimeToVisit", "CreatedAt", "Description", "EntryFeeInr", "ImageUrl", "Name", "RailRoute", "RoadRoute", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "Agra Airport has limited service; Delhi Airport is the major international gateway.", "October to March", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A white-marble mausoleum in Agra, celebrated for its Mughal architecture and gardens.", 50m, "https://images.unsplash.com/photo-1564507592333-c60657eea523", "Taj Mahal", "Agra Cantt is the main railway station, with frequent services from Delhi.", "Agra is connected by road to Delhi, Jaipur and Lucknow via national highways.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, "Jaipur International Airport is about 12 km from the city centre.", "October to March", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A historic royal complex of courtyards, museums and ornate halls in the Pink City.", 200m, "https://images.unsplash.com/photo-1599661046827-dacff0c0f09a", "Jaipur City Palace", "Jaipur Junction has regular trains from major Indian cities.", "Jaipur is connected by national highways to Delhi, Agra and other Rajasthan cities.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Places",
                columns: new[] { "PlaceId", "AirRoute", "BestTimeToVisit", "CreatedAt", "Description", "ImageUrl", "Name", "RailRoute", "RoadRoute", "UpdatedAt" },
                values: new object[] { 3, "Cochin International Airport is the nearest major airport for most backwater stays.", "November to February", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A tranquil network of lagoons, canals and lakes lined with villages and coconut palms.", "https://images.unsplash.com/photo-1602216056096-3b40cc0c9944", "Kerala Backwaters", "Alappuzha and Kottayam stations connect the backwater region to the rail network.", "Alappuzha and Kumarakom are reachable by road from Kochi and Kottayam.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.InsertData(
                table: "Places",
                columns: new[] { "PlaceId", "AirRoute", "BestTimeToVisit", "CreatedAt", "Description", "EntryFeeInr", "ImageUrl", "Name", "RailRoute", "RoadRoute", "UpdatedAt" },
                values: new object[] { 4, "Hubballi Airport is the nearest domestic airport; Bengaluru offers more connections.", "October to February", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A UNESCO-listed landscape of Vijayanagara-era temples, boulder hills and ancient ruins.", 40m, "https://images.unsplash.com/photo-1600100397608-f0109c6f8944", "Hampi", "Hosapete Junction is the nearest major station, around 13 km from Hampi.", "Hampi is connected by road to Hospet, Hubballi and Bengaluru.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.InsertData(
                table: "Places",
                columns: new[] { "PlaceId", "AirRoute", "BestTimeToVisit", "CreatedAt", "Description", "ImageUrl", "Name", "RailRoute", "RoadRoute", "UpdatedAt" },
                values: new object[,]
                {
                    { 5, "Lal Bahadur Shastri International Airport has domestic and selected international flights.", "October to March", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Sacred riverside steps along the Ganges, known for sunrise boat rides and living traditions.", "https://images.unsplash.com/photo-1561361513-2d000a50f0dc", "Varanasi Ghats", "Varanasi Junction and Banaras stations serve frequent trains across India.", "Varanasi is accessible by road from Lucknow, Prayagraj and nearby cities.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6, "Dabolim and Manohar International airports serve different parts of Goa.", "November to February", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A western coastline of sandy beaches, fishing villages and Portuguese-influenced heritage.", "https://images.unsplash.com/photo-1512343879784-a960bf40e7f2", "Goa Beaches", "Madgaon and Thivim are major rail stations, connected by the Konkan Railway.", "National highways connect Goa with Mumbai, Pune, Bengaluru and coastal Karnataka.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Favourites_PlaceId",
                table: "Favourites",
                column: "PlaceId");

            migrationBuilder.CreateIndex(
                name: "IX_Favourites_UserId",
                table: "Favourites",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Favourites_UserId_PlaceId",
                table: "Favourites",
                columns: new[] { "UserId", "PlaceId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Places_Name",
                table: "Places",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_PlaceId_CreatedAt",
                table: "Reviews",
                columns: new[] { "PlaceId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_UserId_PlaceId",
                table: "Reviews",
                columns: new[] { "UserId", "PlaceId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Favourites");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "Places");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
