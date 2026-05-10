# Learning Management System (LMS)

A modern, containerized Learning Management System built with ASP.NET Core and Angular.

## 🚀 CI/CD Status

[![Backend CI](https://github.com/${GITHUB_REPOSITORY}/actions/workflows/backend.yml/badge.svg)](https://github.com/${GITHUB_REPOSITORY}/actions/workflows/backend.yml)
[![Frontend CI](https://github.com/${GITHUB_REPOSITORY}/actions/workflows/frontend.yml/badge.svg)](https://github.com/${GITHUB_REPOSITORY}/actions/workflows/frontend.yml)
[![Deploy](https://github.com/${GITHUB_REPOSITORY}/actions/workflows/deploy.yml/badge.svg)](https://github.com/${GITHUB_REPOSITORY}/actions/workflows/deploy.yml)
[![Docker Backend](https://img.shields.io/docker/v/ghcr.io/${GITHUB_REPOSITORY}/lms-api?label=backend)](https://github.com/${GITHUB_REPOSITORY}/pkgs/container/lms-api)
[![Docker Frontend](https://img.shields.io/docker/v/ghcr.io/${GITHUB_REPOSITORY}/lms-frontend?label=frontend)](https://github.com/${GITHUB_REPOSITORY}/pkgs/container/lms-frontend)

## 🏗️ Architecture

### Backend
- **ASP.NET Core 8.0** Web API
- **C#** with modern language features
- **Swagger/OpenAPI** documentation
- **CORS** configuration for frontend integration
- **Health checks** for monitoring

### Frontend
- **Angular 21** with TypeScript
- **Component-based architecture**
- **Reactive programming** with RxJS
- **Modern testing** with Vitest
- **Code formatting** with Prettier

### Database & Infrastructure
- **Microsoft SQL Server 2022**
- **Docker** containerization
- **Docker Compose** orchestration
- **Nginx** web server for frontend

## 🚀 Quick Start

### Prerequisites
- Docker Desktop installed and running
- Git for cloning the repository

### Running the Application

1. **Clone the repository**
   ```bash
   git clone https://github.com/sannyuntwin/LMS-C--ASP.NET-.git
   cd LMS-C--ASP.NET-
   ```

2. **Start all services with Docker Compose**
   ```bash
   docker-compose up --build
   ```

3. **Access the applications**
   - 🌐 **Frontend**: http://localhost:4200
   - 📚 **API Documentation**: http://localhost:5000/swagger
   - 🔍 **API Health Check**: http://localhost:5000/health
   - 🗄️ **Database**: localhost:1433

## 📁 Project Structure

```
LMS/
├── LMS.Api/                    # ASP.NET Core Web API
│   ├── Controllers/            # API controllers
│   ├── Program.cs             # Application entry point
│   ├── Dockerfile             # API container configuration
│   └── LMS.Api.csproj         # Project file
├── lms-frontend/              # Angular frontend application
│   ├── src/
│   │   ├── app/
│   │   │   ├── core/          # Core services and models
│   │   │   ├── features/      # Feature modules
│   │   │   ├── layout/        # Layout components
│   │   │   └── shared/        # Shared components
│   │   └── ...
│   ├── Dockerfile             # Frontend container configuration
│   ├── nginx.conf             # Nginx configuration
│   └── package.json           # Node.js dependencies
├── docker-compose.yml         # Multi-container orchestration
└── README.md                  # This file
```

## 🛠️ Development

### Backend Development
- **IDE**: Visual Studio 2022 or VS Code
- **Framework**: .NET 8.0 SDK
- **Database**: SQL Server 2022

### Frontend Development
- **IDE**: VS Code with Angular extensions
- **Node.js**: v18+ recommended
- **Angular CLI**: Latest version

### Running Locally (without Docker)

**Backend:**
```bash
cd LMS.Api
dotnet run
```

**Frontend:**
```bash
cd lms-frontend
npm install
ng serve
```

## 📊 API Documentation

Once the application is running, visit http://localhost:5000/swagger to explore the complete API documentation with interactive testing capabilities.

## 🔧 Configuration

### Environment Variables
- `ASPNETCORE_ENVIRONMENT`: Development/Production
- `ASPNETCORE_URLS`: API binding URLs
- `MSSQL_SA_PASSWORD`: Database password (configured in docker-compose.yml)

### CORS Configuration
The API is configured to accept requests from the frontend. In production, update the allowed origins in `appsettings.json`.

## 🗄️ Database

### Connection String
```
Server=localhost,1433;Database=LMS;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=true;
```

### Migrations
Database migrations can be added using Entity Framework Core tools:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## 🐳 Docker Services

### API Container
- **Port**: 5000 (external) → 8080 (internal)
- **Health Check**: /health endpoint
- **Dependencies**: SQL Server

### Frontend Container
- **Port**: 4200 (external) → 80 (internal)
- **Web Server**: Nginx
- **Dependencies**: API

### SQL Server Container
- **Port**: 1433
- **Data Volume**: Persistent storage
- **Password**: YourStrong@Passw0rd

## 🧪 Testing

### Backend Tests
```bash
cd LMS.Api
dotnet test
```

### Frontend Tests
```bash
cd lms-frontend
npm test
```

## 📝 Features

### Implemented
- ✅ Basic project structure and configuration
- ✅ Docker containerization
- ✅ API with Swagger documentation
- ✅ Angular frontend with routing
- ✅ CORS configuration
- ✅ Health checks

### Planned Features
- 🔄 User authentication and authorization
- 🔄 Course management
- 🔄 Student enrollment
- 🔄 Content delivery
- 🔄 Progress tracking
- 🔄 Assessment and grading
- 🔄 Admin dashboard

## 🚀 Deployment

### CI/CD Pipeline

This project uses GitHub Actions for automated CI/CD with the following workflows:

#### Automated Workflows:
- **Backend Pipeline** (`backend.yml`): Tests, builds, and deploys the .NET API
- **Frontend Pipeline** (`frontend.yml`): Tests, builds, and deploys the Angular app
- **Deployment Pipeline** (`deploy.yml`): Handles zero-downtime deployments

#### Triggers:
- **Push to `main`**: → Production deployment
- **Push to `develop`**: → Staging deployment
- **Pull Request**: → Build and test only
- **Manual Dispatch**: → On-demand deployment to any environment

### Environment Setup

#### Required GitHub Secrets:

**Production Environment:**
```yaml
PRODUCTION_HOST: your-production-server.com
PRODUCTION_USERNAME: deploy
PRODUCTION_SSH_KEY: -----BEGIN OPENSSH PRIVATE KEY-----
SQL_SA_PASSWORD: YourStrong@ProductionPassword123
API_URL: https://api.yourdomain.com
SLACK_WEBHOOK: https://hooks.slack.com/services/...
```

**Staging Environment:**
```yaml
STAGING_HOST: your-staging-server.com
STAGING_USERNAME: deploy
STAGING_SSH_KEY: -----BEGIN OPENSSH PRIVATE KEY-----
SQL_SA_PASSWORD: YourStrong@StagingPassword123
API_URL: https://staging-api.yourdomain.com
```

#### Server Setup:

1. **Install Docker and Docker Compose:**
```bash
curl -fsSL https://get.docker.com -o get-docker.sh
sudo sh get-docker.sh
sudo curl -L "https://github.com/docker/compose/releases/latest/download/docker-compose-$(uname -s)-$(uname -m)" -o /usr/local/bin/docker-compose
sudo chmod +x /usr/local/bin/docker-compose
```

2. **Create deployment directory:**
```bash
sudo mkdir -p /opt/lms
sudo chown $USER:$USER /opt/lms
cd /opt/lms
```

3. **Set up environment files:**
```bash
# Copy environment templates
cp .env.production .env
# Edit with your actual values
nano .env
```

### Deployment Methods

#### 1. Automated Deployment (Recommended)

**To Production:**
```bash
git push origin main
```

**To Staging:**
```bash
git push origin develop
```

#### 2. Manual Deployment

**Using GitHub Actions:**
1. Go to Actions tab in GitHub
2. Select "Deploy Application" workflow
3. Click "Run workflow"
4. Choose environment and services
5. Click "Run workflow"

#### 3. Local Deployment

**Development:**
```bash
docker-compose up --build
```

**Production:**
```bash
docker-compose -f docker-compose.prod.yml --env-file .env up -d
```

**Staging:**
```bash
docker-compose -f docker-compose.staging.yml --env-file .env.staging up -d
```

### Monitoring and Health Checks

#### Health Endpoints:
- **Backend**: `GET /health`
- **Frontend**: `GET /` (returns 200 if healthy)
- **Database**: SQL Server health check via connection test

#### Monitoring Commands:
```bash
# Check service status
docker-compose ps

# View logs
docker-compose logs -f api
docker-compose logs -f frontend

# Health check
curl https://yourdomain.com/health
curl https://api.yourdomain.com/health
```

### Rollback Procedures

#### Automatic Rollback:
- Production deployments automatically rollback on health check failures
- Notifications sent to Slack when rollback occurs

#### Manual Rollback:
```bash
cd /opt/lms
docker-compose -f docker-compose.prod.yml rollback
```

### Container Registry

Images are stored in GitHub Container Registry:
- **Backend**: `ghcr.io/your-username/lms/lms-api:latest`
- **Frontend**: `ghcr.io/your-username/lms/lms-frontend:latest`

#### Pull Images:
```bash
docker pull ghcr.io/your-username/lms/lms-api:latest
docker pull ghcr.io/your-username/lms/lms-frontend:latest
```

### Security Considerations

- **Non-root containers** for security
- **Health checks** for monitoring
- **Secrets management** via GitHub Secrets
- **SSL/TLS encryption** in production
- **Rate limiting** on API endpoints
- **Regular security scans** with Trivy

### Troubleshooting

#### Common Issues:

**Build Failures:**
- Check GitHub Actions logs
- Verify environment variables
- Ensure all secrets are correctly configured

**Deployment Failures:**
- Check server connectivity
- Verify Docker is running on target server
- Check disk space and memory

**Health Check Failures:**
- Check application logs: `docker-compose logs api`
- Verify database connectivity
- Check network configuration

#### Useful Commands:
```bash
# Restart services
docker-compose restart

# View resource usage
docker stats

# Clean up unused images
docker system prune -a

# Access container shell
docker exec -it lms-api-prod /bin/bash
```

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add some amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 📞 Support

For questions and support, please open an issue on the GitHub repository.

---

**Built with ❤️ using modern web technologies**
