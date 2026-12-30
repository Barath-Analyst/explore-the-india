# Explore the India — Angular client

Angular 22 standalone SPA for Explore the India. The API runs separately as the .NET 10 project in the solution.

## Run locally

1. Ensure SQL Server Express is running and `ExploreTheIndiaDb` has been created and seeded with `database/001_ExploreTheIndiaDb.sql`.
2. From the solution directory, create a private development JWT key in .NET User Secrets:

   ```powershell
   $jwtKey = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
   dotnet user-secrets set "Jwt:SigningKey" $jwtKey --project .\tourismplaces.csproj
   ```

3. In Visual Studio, set `tourismplaces` as the startup project, choose the `http` profile, and press F5. The API listens at `http://localhost:5195`.
4. From this directory, install packages and start Angular:

   ```powershell
   npm install
   npm start
   ```

5. Browse to `http://localhost:4200`. Angular's development proxy forwards `/api` to `http://localhost:5195`.

The user and admin registration/login screens are at `/register/user`, `/register/admin`, `/login/user`, and `/login/admin`. Favourites and dashboard routes require the corresponding signed-in role. API authorization remains enforced by the backend.

## Verify

```powershell
npm run build
npm test -- --watch=false
npm audit --omit=dev
```

Images are loaded from Unsplash; the Plus Jakarta Sans and Inter fonts are fetched from Google Fonts. For production, configure your deployment's API base URL and ensure the API CORS policy allows the deployed client origin.
