# Deployment Guide

## Overview

This guide covers deploying AutoBudget AI to production environments.

## Pre-Deployment Checklist

- [ ] All tests passing
- [ ] Code reviewed and approved
- [ ] Environment variables configured
- [ ] Database backups created
- [ ] Security audit completed
- [ ] Performance testing done
- [ ] Documentation updated

## Deployment Options

### Option 1: Azure Container Instances (Recommended)

#### Prerequisites
- Azure subscription
- Azure CLI installed
- Docker images pushed to Azure Container Registry

#### Steps

```bash
# Login to Azure
az login

# Create resource group
az group create --name autobudget-rg --location eastus

# Create container registry
az acr create --name autobudgetregistry --resource-group autobudget-rg --sku Basic

# Build and push images
az acr build --registry autobudgetregistry \
  --image autobudget-api:latest \
  --file docker/Dockerfile.backend .

az acr build --registry autobudgetregistry \
  --image autobudget-web:latest \
  --file docker/Dockerfile.frontend .

# Deploy container instances
az container create \
  --resource-group autobudget-rg \
  --name autobudget-api \
  --image autobudgetregistry.azurecr.io/autobudget-api:latest \
  --cpu 1 --memory 1 \
  --port 5000 \
  --environment-variables \
    ASPNETCORE_ENVIRONMENT=Production \
    ConnectionStrings__DefaultConnection="<CONNECTION_STRING>"

az container create \
  --resource-group autobudget-rg \
  --name autobudget-web \
  --image autobudgetregistry.azurecr.io/autobudget-web:latest \
  --cpu 1 --memory 1 \
  --port 3000 \
  --environment-variables \
    NEXT_PUBLIC_API_URL=https://autobudget-api.azurewebsites.net
```

### Option 2: Docker Swarm

```bash
# Initialize Swarm (on one node)
docker swarm init

# Deploy stack
docker stack deploy -c docker-compose.yml autobudget
```

### Option 3: Kubernetes

Create deployment manifests in `k8s/` directory:

```bash
# Create namespace
kubectl create namespace autobudget

# Apply configurations
kubectl apply -f k8s/database/
kubectl apply -f k8s/api/
kubectl apply -f k8s/web/

# Check deployment
kubectl get pods -n autobudget
```

## Database Deployment

### First-Time Setup
```bash
# Run migrations
dotnet ef database update \
  --startup-project src/AutoBudget.API/ \
  --project src/AutoBudget.Data/ \
  --configuration Release

# Seed initial data
dotnet run --project scripts/SeedDatabase.csproj
```

### Backup Before Deployment
```sql
-- Create backup
BACKUP DATABASE [AutoBudgetDb] 
TO DISK = '/var/opt/mssql/backup/AutoBudgetDb_2024-04-03.bak'

-- Restore from backup
RESTORE DATABASE [AutoBudgetDb] 
FROM DISK = '/var/opt/mssql/backup/AutoBudgetDb_2024-04-03.bak'
```

## SSL/TLS Configuration

### Using Let's Encrypt with Nginx

```nginx
server {
    listen 443 ssl http2;
    server_name api.autobudget.ai;

    ssl_certificate /etc/letsencrypt/live/api.autobudget.ai/fullchain.pem;
    ssl_certificate_key /etc/letsencrypt/live/api.autobudget.ai/privkey.pem;

    location / {
        proxy_pass http://localhost:5000;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}

server {
    listen 80;
    server_name api.autobudget.ai;
    return 301 https://$server_name$request_uri;
}
```

## Monitoring & Logging

### Application Insights (Azure)

```csharp
// In Program.cs
builder.Services.AddApplicationInsightsTelemetry();
```

### Serilog Configuration

```json
{
  "Serilog": {
    "MinimumLevel": "Information",
    "WriteTo": [
      {
        "Name": "ApplicationInsights",
        "Args": {
          "instrumentationKey": "YOUR_KEY"
        }
      }
    ]
  }
}
```

### Health Checks

```bash
# Monitor endpoint health
curl -f https://api.autobudget.ai/api/health/check || alert
```

## Performance Tuning

### Database
```sql
-- Create indexes for common queries
CREATE INDEX idx_transactions_userid_date 
ON Transactions(UserId, TransactionDate DESC);

CREATE INDEX idx_transactions_category 
ON Transactions(Category) 
WHERE IsDeleted = 0;
```

### Caching
```csharp
// Redis caching
services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = configuration.GetConnectionString("Redis");
});
```

## Rollback Procedure

```bash
# If deployment fails, rollback
docker service update --image autobudget-api:previous autobudget_api

# Or with Kubernetes
kubectl rollout undo deployment/autobudget-api -n autobudget
```

## Post-Deployment Verification

```bash
# Check API health
curl https://api.autobudget.ai/api/health/check
# Should return: {"status":"healthy","timestamp":"..."}

# Check frontend
curl https://autobudget.ai/
# Should return status 200

# Check database connection
curl https://api.autobudget.ai/api/auth/login -X POST
# Should return 400 (bad request) not 500
```

## Monitoring Commands

```bash
# View container logs
docker logs autobudget-api

# Monitor resources
docker stats

# Check network
netstat -an | grep 5000

# Database queries
sp_who2

# Disk space
df -h
```

## Scaling

### Horizontal Scaling
```bash
# With Docker Compose
docker-compose up -d --scale api=3 --scale web=2

# With Kubernetes
kubectl scale deployment autobudget-api --replicas=3 -n autobudget
```

### Load Balancing
Use Nginx or Azure Load Balancer to distribute traffic.

## Security Hardening

- [ ] Enable HTTPS only
- [ ] Set strong database password
- [ ] Rotate JWT secret
- [ ] Enable WAF (Web Application Firewall)
- [ ] Implement rate limiting
- [ ] Set up DDoS protection
- [ ] Configure CORS properly
- [ ] Enable logging and monitoring
- [ ] Regular security audits
- [ ] Keep dependencies updated

## Troubleshooting

### Container won't start
```bash
docker logs container_id
docker inspect container_id
```

### Database connection fails
- Check connection string
- Verify database is running
- Check firewall rules
- Test connectivity: `telnet host port`

### High memory usage
- Check for memory leaks
- Monitor with Application Insights
- Consider vertical scaling

### Performance issues
- Check database indexes
- Monitor query performance
- Enable caching
- Consider horizontal scaling

## Maintenance

### Regular Tasks
- Weekly: Check logs and alerts
- Monthly: Database maintenance
- Quarterly: Security audit
- Yearly: Disaster recovery test

### Updates
```bash
# Update dependencies
dotnet outdated
npm outdated

# Update packages
dotnet upgrade
npm update
```

## Disaster Recovery

### Backup Strategy
- Daily automated backups
- Test restore procedures monthly
- Keep backups in multiple locations

### RTO/RPO Targets
- Recovery Time Objective: 2 hours
- Recovery Point Objective: 1 hour

---

For more help, contact DevOps team or check Azure documentation.
