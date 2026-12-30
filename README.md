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

## Checks

```powershell
Set-Location .\frontend
npm run build
npm test -- --watch=false
```
