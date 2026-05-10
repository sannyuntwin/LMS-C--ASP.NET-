# Learning Management System (LMS)

A modern, containerized Learning Management System built with ASP.NET Core and Angular.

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
