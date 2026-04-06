# Setting Up Your Development Environment

## System Requirements

- **Windows 10/11**, **macOS 11+**, or **Ubuntu 20.04+**
- **Docker Desktop** (4.0+)
- **.NET 8.0 SDK**
- **Node.js 18 LTS or 20 LTS**
- **SQL Server 2019+** (provided via Docker)
- **Git**
- **4GB RAM minimum** (8GB recommended)

## Installation Steps

### 1. Install Prerequisites

**Windows:**
```powershell
# Install Chocolatey first if not installed
Set-ExecutionPolicy Bypass -Scope Process -Force; [System.Net.ServicePointManager]::SecurityProtocol = [System.Net.ServicePointManager]::SecurityProtocol -bor 3072; iex ((New-Object System.Net.WebClient).DownloadString('https://community.chocolatey.org/install.ps1'))

# Install tools
choco install docker-desktop dotnet-sdk nodejs-lts git
```

**macOS:**
```bash
# Install Homebrew first
/bin/bash -c "$(curl -fsSL https://raw.githubusercontent.com/Homebrew/install/HEAD/install.sh)"

# Install tools
brew install docker dotnet-sdk node git
brew install --cask docker
```

**Ubuntu/Linux:**
```bash
# Install Docker
curl -fsSL https://get.docker.com -o get-docker.sh
sudo sh get-docker.sh

# Install .NET SDK
wget https://dot.net/v1/dotnet-install.sh -O dotnet-install.sh
chmod +x dotnet-install.sh
./dotnet-install.sh --version latest

# Install Node.js
curl -sL https://deb.nodesource.com/setup_20.x | sudo -E bash -
sudo apt-get install -y nodejs
```

### 2. Clone Repository

```bash
git clone https://github.com/yourusername/AutoBudgetAI.git
cd AutoBudgetAI
```

### 3. Configure Environment

```bash
# Copy example environment file
cp .env.example .env

# Edit .env with your settings (update API keys as needed)
# For local development, defaults are usually fine
```

### 4. Start Development Environment

**Option A: Docker Compose (Easiest)**
```bash
docker-compose up -d
# Wait for all services to be ready (~30 seconds)
```

**Option B: Automated Setup Script**

Windows:
```powershell
.\scripts\setup-dev.bat
```

Linux/Mac:
```bash
chmod +x scripts/setup-dev.sh
./scripts/setup-dev.sh
```

## Verifying Installation

### Check Backend
```bash
# Should return healthy status
curl http://localhost:5000/api/health/check

# Swagger documentation
# Open http://localhost:5000/swagger in browser
```

### Check Frontend
```bash
# Open in browser
# http://localhost:3000
```

### Check Database
```bash
# Connect to SQL Server
# Server: localhost,1433
# User: sa
# Password: AutoBudget@2024
# Database: AutoBudgetDb
```

## Common Setup Issues

### Docker won't start
- Ensure Docker Desktop is installed and running
- On Windows, enable WSL 2: `wsl --install`
- Restart Docker Desktop

### Database connection fails
- Wait 15-20 seconds for SQL Server to initialize
- Check logs: `docker-compose logs sqlserver`
- Verify connection string in `.env`

### Port already in use
- Find process using port: `lsof -i :3000` (macOS/Linux)
- Kill process: `kill -9 <PID>`
- Or change ports in `docker-compose.yml`

### NPM install fails
- Clear npm cache: `npm cache clean --force`
- Delete `node_modules`: `rm -rf frontend/node_modules`
- Reinstall: `npm install` in frontend directory

## Development Workflow

### Starting Services
```bash
# Start everything
docker-compose up -d

# Stop everything
docker-compose down

# View logs
docker-compose logs -f

# Rebuild containers
docker-compose build --no-cache
```

### Backend Development
```bash
# Navigate to backend
cd backend

# Restore packages
dotnet restore

# Build
dotnet build

# Run
dotnet run --project src/AutoBudget.API

# Run tests
dotnet test
```

### Frontend Development
```bash
# Navigate to frontend
cd frontend

# Install dependencies
npm install

# Run development server
npm run dev

# Build for production
npm run build

# Run tests
npm test

# Lint code
npm run lint
```

### Database Migrations
```bash
cd backend

# Create migration
dotnet ef migrations add MigrationName --project src/AutoBudget.Data

# Apply migration
dotnet ef database update --project src/AutoBudget.Data

# Remove last migration
dotnet ef migrations remove --project src/AutoBudget.Data
```

## IDE Setup

### Visual Studio 2022
1. Open `backend/AutoBudget.sln`
2. Build solution (Ctrl+Shift+B)
3. Set `AutoBudget.API` as startup project
4. Press F5 to debug

### VS Code
1. Install extensions:
   - C# Dev Kit
   - Remote Containers
   - ES7+ React/Redux snippets
   - Prettier
   - ESLint

2. Backend debugging:
   - Create `.vscode/launch.json`
   - Configure for `AutoBudget.API` project

3. Frontend debugging:
   - Use VS Code's built-in debugger
   - Debug via Chrome DevTools

## Useful Commands

```bash
# View running containers
docker ps

# SSH into container
docker exec -it container_name /bin/bash

# View container logs
docker logs container_name

# Restart services
docker-compose restart

# Full reset
docker-compose down -v
docker-compose up -d
```

## Performance Tips

- Use `.gitignore` to exclude node_modules and bin/obj
- Enable FastAPI on Windows for faster file sync
- Allocate sufficient Docker resources (CPU: 2+, Memory: 4GB+)
- Use Docker named volumes for better performance

## Next Steps

1. Review [Backend Architecture](../backend/ARCHITECTURE.md)
2. Check [API Documentation](API.md)
3. Read [Contributing Guidelines](CONTRIBUTING.md)
4. Set up your first feature branch

## Support

- Check existing GitHub issues
- Review documentation in `docs/` folder
- Create new issue if stuck
