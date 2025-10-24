# TaskFlow – Full-Stack Task Management System

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-316192?logo=postgresql&logoColor=white)](https://www.postgresql.org/)
[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

> A scalable, enterprise-grade RESTful API for managing projects, tasks, and team collaboration.

## 📋 Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Technology Stack](#technology-stack)
- [Architecture](#architecture)
- [Getting Started](#getting-started)
- [Configuration](#configuration)
- [API Documentation](#api-documentation)
- [Security](#security)
- [Testing](#testing)
- [Deployment](#deployment)
- [Contributing](#contributing)

## 🎯 Overview

**TaskFlow** is a comprehensive task management platform designed to help teams organize, track, and manage their daily tasks and projects efficiently. Built with modern best practices, the system provides a robust backend API that supports secure authentication, role-based authorization, and real-time collaboration features.

### Key Objectives

- ✅ Build a scalable RESTful API using **ASP.NET Core 8** and **Entity Framework Core**
- ✅ Implement secure authentication and authorization using **JWT**
- ✅ Ensure data consistency and integrity with **PostgreSQL**
- ✅ Apply clean architecture, dependency injection, and SOLID principles
- ✅ Comprehensive unit testing with **xUnit**, **Moq**, and **FluentAssertions**

## ✨ Features

### 👤 User Management
- User registration and authentication (email/password)
- JWT-based secure session management
- Role-based access control (Admin, User)
- Password hashing with ASP.NET Core Identity

### 📊 Project Management
- Create, read, update, and delete projects
- Project ownership and access control
- Project metadata (title, description, owner, timestamps)
- Admin privileges for managing all projects

### ✅ Task Management
- Comprehensive task CRUD operations
- Task status tracking (ToDo, InProgress, Done)
- Task assignment to users
- Due date management
- Task-level comments and attachments
- Task filtering and pagination

### 💬 Collaboration
- Comment system for tasks
- Author tracking with timestamps
- File attachments support
- Real-time updates capability

### 🔍 Search & Filtering
- Full-text search for projects and tasks
- Advanced filtering (status, due date, assignee)
- Pagination for large datasets
- Optimized database queries

## 🛠️ Technology Stack

### Backend
- **Framework**: ASP.NET Core 8.0 Web API
- **ORM**: Entity Framework Core 8.0
- **Database**: PostgreSQL (Npgsql provider)
- **Authentication**: JWT Bearer Tokens
- **API Documentation**: Swagger/OpenAPI
- **Testing**: xUnit, Moq, FluentAssertions
- **Logging**: Microsoft.Extensions.Logging

### Tools & DevOps
- **Containerization**: Docker support
- **CI/CD**: GitHub Actions ready
- **API Testing**: Postman collections
- **Version Control**: Git

## 🏗️ Architecture

TaskFlow follows **Clean Architecture** principles with clear separation of concerns:

```
TaskFlow/
├── src/
│   ├── TaskFlow.Api/              # Presentation Layer
│   │   ├── Controllers/           # API endpoints
│   │   ├── Middleware/            # Custom middleware
│   │   └── Program.cs             # Application entry point
│   │
│   ├── TaskFlow.Application/      # Application Layer
│   │   ├── Services/              # Business logic
│   │   ├── DTOs/                  # Data transfer objects
│   │   ├── Abstractions/          # Service interfaces
│   │   └── Common/                # Shared utilities
│   │
│   ├── TaskFlow.Domain/           # Domain Layer
│   │   ├── Entities/              # Domain models
│   │   └── Enums/                 # Domain enumerations
│   │
│   └── TaskFlow.Infrastructure/   # Infrastructure Layer
│       ├── Persistence/           # Database context
│       ├── Repositories/          # Data access
│       ├── Services/              # External services
│       └── Configuration/         # Infrastructure config
│
└── tests/
    └── TaskFlow.Tests/            # Unit & Integration tests
```

### Design Patterns
- **Repository Pattern**: Data access abstraction
- **Unit of Work**: Transaction management
- **Dependency Injection**: Loose coupling
- **CQRS**: Command Query Responsibility Segregation (optional)

## 🚀 Getting Started

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [PostgreSQL 12+](https://www.postgresql.org/download/) (or Neon.tech account)
- [Git](https://git-scm.com/)
- (Optional) [Docker Desktop](https://www.docker.com/products/docker-desktop)

### Installation

1. **Clone the repository**
```bash
git clone https://github.com/yourusername/taskflow.git
cd taskflow
```

2. **Restore dependencies**
```bash
dotnet restore
```

3. **Set up user secrets** (see [Configuration](#configuration))

4. **Apply database migrations**
```bash
cd src/TaskFlow.Api
dotnet ef database update
```

5. **Run the application**
```bash
dotnet run
```

6. **Access the API**
- Swagger UI: `https://localhost:7240/swagger`
- API Base URL: `https://localhost:7240/api`

## ⚙️ Configuration

### Local Development (User Secrets)

TaskFlow uses **User Secrets** for local development to keep sensitive data secure.

#### Initialize User Secrets

```bash
cd src/TaskFlow.Api
dotnet user-secrets init
```

#### Configure Database Connection

```bash
dotnet user-secrets set "ConnectionStrings:Database" "Host=localhost;Database=taskflow;Username=postgres;Password=yourpassword"
```

#### Configure JWT Settings

```bash
dotnet user-secrets set "Jwt:SigningKey" "your-super-secure-signing-key-at-least-32-characters-long"
```

#### View All Secrets

```bash
dotnet user-secrets list
```

### Production Configuration

For production deployments, use environment variables or your hosting provider's secret management:

**Environment Variables:**
```bash
ConnectionStrings__Database="your-production-connection-string"
Jwt__SigningKey="your-production-jwt-key"
Jwt__Issuer="TaskFlow"
Jwt__Audience="TaskFlow.Client"
Jwt__ExpirationMinutes=60
```

**Azure App Service:**
Configure in Application Settings via Azure Portal

**Docker:**
```bash
docker run \
  -e ConnectionStrings__Database="..." \
  -e Jwt__SigningKey="..." \
  -p 8080:8080 taskflow-api
```

## 📚 API Documentation

### Available Endpoints

#### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - User login (returns JWT)

#### Users
- `GET /api/users` - Get all users (Admin only)
- `GET /api/users/{id}` - Get user by ID
- `PUT /api/users/{id}` - Update user
- `DELETE /api/users/{id}` - Delete user

#### Projects
- `GET /api/projects` - Get all projects (paginated)
- `GET /api/projects/{id}` - Get project by ID
- `POST /api/projects` - Create new project
- `PUT /api/projects/{id}` - Update project
- `DELETE /api/projects/{id}` - Delete project

#### Tasks
- `GET /api/projects/{projectId}/tasks` - Get tasks (filtered, paginated)
- `GET /api/tasks/{id}` - Get task by ID
- `POST /api/projects/{projectId}/tasks` - Create task
- `PUT /api/tasks/{id}` - Update task
- `DELETE /api/tasks/{id}` - Delete task

#### Comments
- `GET /api/tasks/{taskId}/comments` - Get comments
- `POST /api/tasks/{taskId}/comments` - Add comment
- `DELETE /api/comments/{id}` - Delete comment

#### Attachments
- `GET /api/tasks/{taskId}/attachments` - Get attachments
- `POST /api/tasks/{taskId}/attachments` - Upload attachment
- `DELETE /api/attachments/{id}` - Delete attachment

### Interactive Documentation

Visit `/swagger` endpoint when running the application for interactive API documentation with request/response examples.

## 🔐 Security

### Authentication & Authorization

- **JWT Bearer Tokens**: Secure, stateless authentication
- **Password Hashing**: ASP.NET Core Identity with PBKDF2
- **HTTPS**: All production traffic encrypted
- **CORS**: Configured for specific origins
- **Role-Based Access**: Admin and User roles

### Best Practices

- ✅ Secrets managed via User Secrets (dev) and Environment Variables (prod)
- ✅ SQL injection prevention via parameterized queries (EF Core)
- ✅ Input validation with Data Annotations
- ✅ Global exception handling middleware
- ✅ Rate limiting (recommended for production)

## 🧪 Testing

### Running Tests

```bash
# Run all tests
dotnet test

# Run with coverage
dotnet test /p:CollectCoverage=true /p:CoverageReporter=html
```

### Test Structure

```
tests/TaskFlow.Tests/
├── Unit/
│   ├── Services/          # Service layer tests
│   └── Controllers/       # Controller tests
├── Integration/
│   └── Api/              # API integration tests
└── Common/
    └── Fixtures/         # Test fixtures and helpers
```

### Testing Tools

- **xUnit**: Test framework
- **Moq**: Mocking library
- **FluentAssertions**: Readable assertions
- **WebApplicationFactory**: Integration testing

## 🚢 Deployment

### Docker Deployment

1. **Build Docker image**
```bash
docker build -t taskflow-api .
```

2. **Run container**
```bash
docker run -d -p 8080:8080 \
  -e ConnectionStrings__Database="..." \
  -e Jwt__SigningKey="..." \
  --name taskflow-api \
  taskflow-api
```

### Cloud Deployment

#### Azure App Service
- Compatible with Azure App Service
- Use Application Settings for configuration
- Enable Application Insights for monitoring

#### AWS Elastic Beanstalk
- Deploy as .NET Core application
- Configure environment variables
- Use RDS for PostgreSQL

#### Heroku / Railway
- Use buildpacks for .NET
- Configure add-ons for PostgreSQL
- Set environment variables in dashboard

## 📊 Performance & Scalability

### Performance Metrics
- **Target**: 100+ requests/second
- **Database**: Connection pooling enabled
- **Caching**: Ready for Redis integration
- **Response Time**: < 200ms average

### Scalability Features
- Stateless API design
- Horizontal scaling support
- Database indexing optimized
- Async/await throughout

## 🤝 Contributing

Contributions are welcome! Please follow these steps:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

### Coding Standards
- Follow C# coding conventions
- Write unit tests for new features
- Update documentation as needed
- Use meaningful commit messages

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 👥 Authors

- **Ahmed Hagag** - *Initial work* - [hagag1919](https://github.com/hagag1919)

## 🙏 Acknowledgments

- ASP.NET Core Team for excellent documentation
- Entity Framework Core contributors
- Open source community

## 📞 Support

For support, email hagag1725@gmail.com or open an issue in the GitHub repository.

---

**Built with ❤️ using ASP.NET Core 8.0**
