@echo off
REM Setup script for development environment (Windows)

echo 🚀 Setting up AutoBudget AI Development Environment...

REM Check prerequisites
echo ✓ Checking prerequisites...

where docker >nul 2>nul
if %errorlevel% neq 0 (
  echo ❌ Docker is not installed. Please install Docker Desktop.
  exit /b 1
)

where dotnet >nul 2>nul
if %errorlevel% neq 0 (
  echo ❌ .NET is not installed. Please install .NET 8.0 SDK.
  exit /b 1
)

where node >nul 2>nul
if %errorlevel% neq 0 (
  echo ❌ Node.js is not installed. Please install Node.js 18+.
  exit /b 1
)

echo ✓ All prerequisites are installed

REM Start Docker containers
echo 📦 Starting Docker containers...
docker-compose up -d

REM Wait for SQL Server to be ready
echo ⏳ Waiting for SQL Server to be ready...
timeout /t 15 /nobreak

REM Setup backend database
echo 🗄️  Setting up database...
cd backend
dotnet ef database update --project src/AutoBudget.Data
cd ..

REM Install frontend dependencies
echo 📥 Installing frontend dependencies...
cd frontend
call npm install
cd ..

echo ✅ Setup complete! Run 'docker-compose up' to start the application.
echo Frontend: http://localhost:3000
echo Backend: http://localhost:5000
echo API Docs: http://localhost:5000/swagger
pause
