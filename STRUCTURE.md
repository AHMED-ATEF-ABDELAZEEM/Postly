# Postly - Clean Architecture Folder Structure

## Project Structure (Empty - Ready for Implementation)

```
Postly/
├── src/
│   ├── Postly.Domain/
│   │   ├── Entities/          # Domain entities
│   │   └── Interfaces/        # Domain interfaces
│   │
│   ├── Postly.Application/
│   │   ├── Common/
│   │   │   ├── Interfaces/    # Repository & service interfaces
│   │   │   └── Behaviors/     # Cross-cutting concerns
│   │   ├── Posts/
│   │   │   ├── Commands/      # CQRS Commands
│   │   │   └── Queries/       # CQRS Queries
│   │   └── DTOs/              # Data Transfer Objects
│   │
│   ├── Postly.Infrastructure/
│   │   ├── Persistence/       # Database context
│   │   ├── Repositories/      # Repository implementations
│   │   └── Services/          # External services
│   │
│   └── Postly.API/
│       └── Controllers/       # REST API controllers
│
└── Postly.sln
```

## Layer Dependencies

- **Domain**: No dependencies (core)
- **Application**: Depends on Domain
- **Infrastructure**: Depends on Application & Domain
- **API**: Depends on Application & Infrastructure

## Ready to Implement

All folders are created and projects are configured. You can now add code step by step:

1. Start with Domain entities
2. Add Application interfaces and use cases
3. Implement Infrastructure repositories
4. Create API controllers

## Build Status

✅ Solution builds successfully
✅ All NuGet packages installed
✅ Project references configured correctly
