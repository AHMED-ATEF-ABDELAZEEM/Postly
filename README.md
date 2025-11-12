# Postly - Clean Architecture .NET Project

This project implements Clean Architecture principles for a blog post management system.

## Project Structure

```
Postly/
├── src/
│   ├── Postly.Domain/              # Enterprise Business Rules
│   │   ├── Entities/               # Domain entities
│   │   ├── Common/                 # Base classes and shared domain logic
│   │   └── Exceptions/             # Domain-specific exceptions
│   │
│   ├── Postly.Application/         # Application Business Rules
│   │   ├── Common/
│   │   │   ├── Interfaces/         # Repository and service interfaces
│   │   │   └── Behaviors/          # Cross-cutting concerns (validation, logging)
│   │   ├── Posts/
│   │   │   ├── Commands/           # CQRS Commands
│   │   │   └── Queries/            # CQRS Queries
│   │   └── DTOs/                   # Data Transfer Objects
│   │
│   ├── Postly.Infrastructure/      # External Concerns
│   │   ├── Persistence/            # Database context and configurations
│   │   ├── Repositories/           # Repository implementations
│   │   └── Services/               # External service implementations
│   │
│   └── Postly.API/                 # Presentation Layer
│       └── Controllers/            # REST API controllers
│
└── Postly.sln                      # Solution file
```

## Clean Architecture Layers

### 1. Domain Layer (Core)
- **Purpose**: Contains enterprise business rules and entities
- **Dependencies**: None (innermost layer)
- **Contents**: 
  - Domain entities (Post, etc.)
  - Domain exceptions
  - Base entity classes

### 2. Application Layer
- **Purpose**: Contains application-specific business rules
- **Dependencies**: Domain layer only
- **Contents**:
  - Use cases (Commands and Queries)
  - Repository interfaces
  - DTOs
  - Business logic

### 3. Infrastructure Layer
- **Purpose**: Implements interfaces from Application layer
- **Dependencies**: Application and Domain layers
- **Contents**:
  - Database context (Entity Framework Core)
  - Repository implementations
  - External service implementations

### 4. API/Presentation Layer
- **Purpose**: Handles HTTP requests and responses
- **Dependencies**: Application and Infrastructure layers
- **Contents**:
  - Controllers
  - Middleware
  - API configuration

## Dependency Flow

```
API/Presentation → Infrastructure → Application → Domain
                                                    ↑
                                              (Core - No dependencies)
```

## Getting Started

### Prerequisites
- .NET 9.0 SDK or later
- SQL Server (LocalDB or full instance)

### Setup Instructions

1. **Restore NuGet packages**:
   ```bash
   dotnet restore
   ```

2. **Add required NuGet packages**:

   For Application layer:
   ```bash
   dotnet add src/Postly.Application/Postly.Application.csproj package Microsoft.Extensions.DependencyInjection.Abstractions
   ```

   For Infrastructure layer:
   ```bash
   dotnet add src/Postly.Infrastructure/Postly.Infrastructure.csproj package Microsoft.EntityFrameworkCore
   dotnet add src/Postly.Infrastructure/Postly.Infrastructure.csproj package Microsoft.EntityFrameworkCore.SqlServer
   dotnet add src/Postly.Infrastructure/Postly.Infrastructure.csproj package Microsoft.EntityFrameworkCore.Tools
   ```

   For API layer:
   ```bash
   dotnet add src/Postly.API/Postly.API.csproj package Swashbuckle.AspNetCore
   ```

3. **Update database connection string** in `appsettings.json`

4. **Create and apply migrations**:
   ```bash
   cd src/Postly.Infrastructure
   dotnet ef migrations add InitialCreate --startup-project ../Postly.API/Postly.API.csproj
   dotnet ef database update --startup-project ../Postly.API/Postly.API.csproj
   ```

5. **Run the application**:
   ```bash
   cd src/Postly.API
   dotnet run
   ```

## API Endpoints

- `GET /api/posts` - Get all posts
- `GET /api/posts/{id}` - Get post by ID
- `POST /api/posts` - Create a new post
- `PUT /api/posts/{id}` - Update a post
- `DELETE /api/posts/{id}` - Delete a post

## Key Principles

1. **Dependency Inversion**: High-level modules don't depend on low-level modules. Both depend on abstractions.
2. **Separation of Concerns**: Each layer has a specific responsibility.
3. **Testability**: Business logic is independent of frameworks and UI.
4. **Independence**: Business rules can be tested without external dependencies.

## Optional Enhancements

Consider adding:
- **MediatR** for CQRS pattern implementation
- **FluentValidation** for request validation
- **AutoMapper** for object-to-object mapping
- **Serilog** for structured logging
- **JWT Authentication** for API security

## License

MIT License
