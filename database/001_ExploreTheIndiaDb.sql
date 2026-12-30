IF DB_ID(N'ExploreTheIndiaDb') IS NULL
BEGIN
	CREATE DATABASE [ExploreTheIndiaDb];
END;
GO

USE [ExploreTheIndiaDb];
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.Users
	(
		UserId       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
		Username     NVARCHAR(50) NOT NULL,
		Email        NVARCHAR(254) NOT NULL,
		PasswordHash NVARCHAR(512) NOT NULL,
		Gender       NVARCHAR(32) NOT NULL,
		Role         NVARCHAR(10) NOT NULL CONSTRAINT DF_Users_Role DEFAULT (N'User'),
		CreatedAt    DATETIME2(0) NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT (SYSUTCDATETIME()),
		CONSTRAINT UQ_Users_Username UNIQUE (Username),
		CONSTRAINT UQ_Users_Email UNIQUE (Email),
		CONSTRAINT CK_Users_Gender CHECK (Gender IN (N'Male', N'Female', N'Other', N'Prefer not to say')),
		CONSTRAINT CK_Users_Role CHECK (Role IN (N'Admin', N'User'))
	);
END;
GO

IF OBJECT_ID(N'dbo.Places', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.Places
	(
		PlaceId       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Places PRIMARY KEY,
		Name          NVARCHAR(150) NOT NULL,
		ImageUrl      NVARCHAR(2048) NULL,
		Description   NVARCHAR(MAX) NOT NULL,
		BestTimeToVisit NVARCHAR(200) NOT NULL,
		EntryFeeInr   DECIMAL(10,2) NOT NULL CONSTRAINT DF_Places_EntryFeeInr DEFAULT (0),
		RoadRoute     NVARCHAR(2000) NOT NULL,
		RailRoute     NVARCHAR(2000) NOT NULL,
		AirRoute      NVARCHAR(2000) NOT NULL,
		CreatedAt     DATETIME2(0) NOT NULL CONSTRAINT DF_Places_CreatedAt DEFAULT (SYSUTCDATETIME()),
		UpdatedAt     DATETIME2(0) NOT NULL CONSTRAINT DF_Places_UpdatedAt DEFAULT (SYSUTCDATETIME()),
		CONSTRAINT UQ_Places_Name UNIQUE (Name),
		CONSTRAINT CK_Places_EntryFeeInr CHECK (EntryFeeInr >= 0)
	);
END;
GO

IF OBJECT_ID(N'dbo.Reviews', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.Reviews
	(
		ReviewId  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Reviews PRIMARY KEY,
		UserId    INT NOT NULL,
		PlaceId   INT NOT NULL,
		Rating    TINYINT NOT NULL,
		Comment   NVARCHAR(2000) NOT NULL,
		CreatedAt DATETIME2(0) NOT NULL CONSTRAINT DF_Reviews_CreatedAt DEFAULT (SYSUTCDATETIME()),
		CONSTRAINT FK_Reviews_Users FOREIGN KEY (UserId) REFERENCES dbo.Users (UserId) ON DELETE CASCADE,
		CONSTRAINT FK_Reviews_Places FOREIGN KEY (PlaceId) REFERENCES dbo.Places (PlaceId) ON DELETE CASCADE,
		CONSTRAINT UQ_Reviews_User_Place UNIQUE (UserId, PlaceId),
		CONSTRAINT CK_Reviews_Rating CHECK (Rating BETWEEN 1 AND 5),
		CONSTRAINT CK_Reviews_Comment CHECK (LEN(LTRIM(RTRIM(Comment))) > 0)
	);
END;
GO

IF OBJECT_ID(N'dbo.Favourites', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.Favourites
	(
		FavouriteId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Favourites PRIMARY KEY,
		UserId      INT NOT NULL,
		PlaceId     INT NOT NULL,
		CreatedAt   DATETIME2(0) NOT NULL CONSTRAINT DF_Favourites_CreatedAt DEFAULT (SYSUTCDATETIME()),
		CONSTRAINT FK_Favourites_Users FOREIGN KEY (UserId) REFERENCES dbo.Users (UserId) ON DELETE CASCADE,
		CONSTRAINT FK_Favourites_Places FOREIGN KEY (PlaceId) REFERENCES dbo.Places (PlaceId) ON DELETE CASCADE,
		CONSTRAINT UQ_Favourites_User_Place UNIQUE (UserId, PlaceId)
	);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Reviews_PlaceId_CreatedAt' AND object_id = OBJECT_ID(N'dbo.Reviews'))
BEGIN
	CREATE INDEX IX_Reviews_PlaceId_CreatedAt ON dbo.Reviews (PlaceId, CreatedAt DESC);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Favourites_UserId' AND object_id = OBJECT_ID(N'dbo.Favourites'))
BEGIN
	CREATE INDEX IX_Favourites_UserId ON dbo.Favourites (UserId);
END;
GO

INSERT INTO dbo.Places
	(Name, ImageUrl, Description, BestTimeToVisit, EntryFeeInr, RoadRoute, RailRoute, AirRoute)
SELECT seed.Name, seed.ImageUrl, seed.Description, seed.BestTimeToVisit, seed.EntryFeeInr,
	   seed.RoadRoute, seed.RailRoute, seed.AirRoute
FROM (VALUES
	(N'Taj Mahal', N'https://images.unsplash.com/photo-1564507592333-c60657eea523', N'A white-marble mausoleum in Agra, celebrated for its Mughal architecture and gardens.', N'October to March', CAST(50.00 AS DECIMAL(10,2)), N'Agra is connected by road to Delhi, Jaipur and Lucknow via national highways.', N'Agra Cantt is the main railway station, with frequent services from Delhi.', N'Agra Airport has limited service; Delhi Airport is the major international gateway.'),
	(N'Jaipur City Palace', N'https://images.unsplash.com/photo-1599661046827-dacff0c0f09a', N'A historic royal complex of courtyards, museums and ornate halls in the Pink City.', N'October to March', CAST(200.00 AS DECIMAL(10,2)), N'Jaipur is connected by national highways to Delhi, Agra and other Rajasthan cities.', N'Jaipur Junction has regular trains from major Indian cities.', N'Jaipur International Airport is about 12 km from the city centre.'),
	(N'Kerala Backwaters', N'https://images.unsplash.com/photo-1602216056096-3b40cc0c9944', N'A tranquil network of lagoons, canals and lakes lined with villages and coconut palms.', N'November to February', CAST(0.00 AS DECIMAL(10,2)), N'Alappuzha and Kumarakom are reachable by road from Kochi and Kottayam.', N'Alappuzha and Kottayam stations connect the backwater region to the rail network.', N'Cochin International Airport is the nearest major airport for most backwater stays.'),
	(N'Hampi', N'https://images.unsplash.com/photo-1600100397608-f0109c6f8944', N'A UNESCO-listed landscape of Vijayanagara-era temples, boulder hills and ancient ruins.', N'October to February', CAST(40.00 AS DECIMAL(10,2)), N'Hampi is connected by road to Hospet, Hubballi and Bengaluru.', N'Hosapete Junction is the nearest major station, around 13 km from Hampi.', N'Hubballi Airport is the nearest domestic airport; Bengaluru offers more connections.'),
	(N'Varanasi Ghats', N'https://images.unsplash.com/photo-1561361513-2d000a50f0dc', N'Sacred riverside steps along the Ganges, known for sunrise boat rides and living traditions.', N'October to March', CAST(0.00 AS DECIMAL(10,2)), N'Varanasi is accessible by road from Lucknow, Prayagraj and nearby cities.', N'Varanasi Junction and Banaras stations serve frequent trains across India.', N'Lal Bahadur Shastri International Airport has domestic and selected international flights.'),
	(N'Goa Beaches', N'https://images.unsplash.com/photo-1512343879784-a960bf40e7f2', N'A western coastline of sandy beaches, fishing villages and Portuguese-influenced heritage.', N'November to February', CAST(0.00 AS DECIMAL(10,2)), N'National highways connect Goa with Mumbai, Pune, Bengaluru and coastal Karnataka.', N'Madgaon and Thivim are major rail stations, connected by the Konkan Railway.', N'Dabolim and Manohar International airports serve different parts of Goa.')
) AS seed (Name, ImageUrl, Description, BestTimeToVisit, EntryFeeInr, RoadRoute, RailRoute, AirRoute)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Places AS existing WHERE existing.Name = seed.Name);
GO
