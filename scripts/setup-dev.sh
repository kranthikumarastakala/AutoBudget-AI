#!/bin/bash
# Setup script for development environment

echo "🚀 Setting up AutoBudget AI Development Environment..."

# Check prerequisites
echo "✓ Checking prerequisites..."

if ! command -v docker &> /dev/null; then
  echo "❌ Docker is not installed. Please install Docker Desktop."
  exit 1
fi

if ! command -v dotnet &> /dev/null; then
  echo "❌ .NET is not installed. Please install .NET 8.0 SDK."
  exit 1
fi

if ! command -v node &> /dev/null; then
  echo "❌ Node.js is not installed. Please install Node.js 18+."
  exit 1
fi

echo "✓ All prerequisites are installed"

# Start Docker containers
echo "📦 Starting Docker containers..."
docker-compose up -d

# Wait for SQL Server to be ready
echo "⏳ Waiting for SQL Server to be ready..."
sleep 15

# Setup backend database
echo "🗄️  Setting up database..."
cd backend
dotnet ef database update --project src/AutoBudget.Data
cd ..

# Install frontend dependencies
echo "📥 Installing frontend dependencies..."
cd frontend
npm install
cd ..

echo "✅ Setup complete! Run 'docker-compose up' to start the application."
echo "Frontend: http://localhost:3000"
echo "Backend: http://localhost:5000"
echo "API Docs: http://localhost:5000/swagger"
