# Explore the India

Responsive tourism discovery app built with Angular 22, ASP.NET Core 10, EF Core, JWT authentication, and SQL Server Express.

## Solution layout

- `database/001_ExploreTheIndiaDb.sql` — SQL Server schema and six-place seed script.
- `Data/`, `Models/`, `Dtos/`, `Services/`, `Controllers/` — .NET API, EF Core model/migration, authentication, places, reviews, favourites, and admin APIs.
- `frontend/` — Angular SPA for visitors, travellers, and admins.

## Local setup

1. Run `database/001_ExploreTheIndiaDb.sql` in SQL Server Management Studio against `localhost\SQLEXPRESS` using Windows Authentication.
2. Set a local JWT signing key using User Secrets:

   ```powershell
   $jwtKey = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
   dotnet user-secrets set "Jwt:SigningKey" $jwtKey --project .\tourismplaces.csproj
   ```

3. Configure the admin registration code locally (not in Angular or tracked configuration):

   ```powershell
   $adminCode = Read-Host "Admin registration code"
   dotnet user-secrets set "Authentication:AdminRegistrationCode" $adminCode --project .\tourismplaces.csproj
   Remove-Variable adminCode
   ```

4. In Visual Studio, run the `tourismplaces` project with the `http` launch profile (`http://localhost:5195`).
5. In another terminal, run the client:

   ```powershell
   Set-Location .\frontend
   npm install
   npm start
   ```

6. Open `http://localhost:4200`. The Angular development proxy forwards `/api` requests to the API.

## Vercel frontend deployment

The root `vercel.json` builds the Angular app from `frontend/`, publishes its browser output, and rewrites SPA routes to `index.html`. You can set the Vercel Project Root Directory to the repository root or `frontend/`; the matching Vercel configuration in that directory provides the appropriate build/output paths. After changing project settings or pushing a configuration change, trigger a fresh Vercel deployment from the `main` branch.

Vercel hosts the Angular frontend only. The ASP.NET API and SQL Server database must also be deployed to internet-accessible hosting before authentication, place data, reviews, favourites, and image uploads work for visitors. The local Angular proxy is development-only. When the API is deployed, point the frontend API requests at its HTTPS address and configure API CORS to allow `https://explore-the-india.vercel.app`.

## Checks

```powershell
Set-Location .\frontend
npm run build
npm test -- --watch=false
```
