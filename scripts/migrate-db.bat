@echo off
REM Database Migration Script for AutoBudget AI (Windows)

echo Starting database migration...

cd backend

echo Installing EF Core CLI globally...
dotnet tool install --global dotnet-ef

echo Adding initial migration...
dotnet ef migrations add InitialCreate ^
  --project src/AutoBudget.Data/AutoBudget.Data.csproj ^
  --startup-project src/AutoBudget.API/AutoBudget.API.csproj

echo Applying migration to database...
dotnet ef database update ^
  --project src/AutoBudget.Data/AutoBudget.Data.csproj ^
  --startup-project src/AutoBudget.API/AutoBudget.API.csproj

echo Database migration completed successfully!
pause
