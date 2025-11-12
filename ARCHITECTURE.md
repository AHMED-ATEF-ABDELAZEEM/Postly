# Clean Architecture Visual Overview

## Layer Dependencies

```
┌─────────────────────────────────────────────────────────────────┐
│                         Postly.API                               │
│                    (Presentation Layer)                          │
│  - Controllers                                                   │
│  - Middleware                                                    │
│  - Program.cs, Startup configuration                             │
└───────────────────────┬─────────────────────────────────────────┘
                        │
                        │ depends on
                        ↓
┌─────────────────────────────────────────────────────────────────┐
│                   Postly.Infrastructure                          │
│                   (Infrastructure Layer)                         │
│  - ApplicationDbContext                                          │
│  - Repository Implementations                                    │
│  - External Services                                             │
└───────────────────────┬─────────────────────────────────────────┘
                        │
                        │ depends on
                        ↓
┌─────────────────────────────────────────────────────────────────┐
│                    Postly.Application                            │
│                   (Application Layer)                            │
│  - Use Cases (Commands/Queries)                                  │
│  - Repository Interfaces                                         │
│  - DTOs                                                          │
│  - Business Logic                                                │
└───────────────────────┬─────────────────────────────────────────┘
                        │
                        │ depends on
                        ↓
┌─────────────────────────────────────────────────────────────────┐
│                      Postly.Domain                               │
│                      (Domain Layer)                              │
│  - Entities (Post)                                               │
│  - Domain Exceptions                                             │
│  - Base Classes                                                  │
│  NO EXTERNAL DEPENDENCIES                                        │
└─────────────────────────────────────────────────────────────────┘
```

## Request Flow

```
HTTP Request
     │
     ↓
┌────────────────┐
│   Controller   │  (API Layer)
└────────┬───────┘
         │
         │ Calls
         ↓
┌────────────────┐
│  Use Case/     │  (Application Layer)
│  Service       │
└────────┬───────┘
         │
         │ Uses
         ↓
┌────────────────┐
│  Repository    │  (Infrastructure Layer)
│  Interface     │
└────────┬───────┘
         │
         │ Accesses
         ↓
┌────────────────┐
│   DbContext    │  (Infrastructure Layer)
└────────┬───────┘
         │
         ↓
    Database
```

## Folder Structure Details

### Domain Layer
```
Postly.Domain/
├── Common/
│   └── BaseEntity.cs           # Base class for all entities
├── Entities/
│   └── Post.cs                 # Post entity
└── Exceptions/
    └── DomainException.cs      # Custom domain exceptions
```

### Application Layer
```
Postly.Application/
├── Common/
│   ├── Interfaces/
│   │   ├── IPostRepository.cs  # Repository contract
│   │   └── IUnitOfWork.cs      # Unit of work pattern
│   └── Behaviors/              # Cross-cutting concerns
├── Posts/
│   ├── Commands/
│   │   └── CreatePostCommand.cs
│   └── Queries/
│       └── GetAllPostsQuery.cs
├── DTOs/
│   └── PostDto.cs              # Data transfer object
└── DependencyInjection.cs      # Service registration
```

### Infrastructure Layer
```
Postly.Infrastructure/
├── Persistence/
│   └── ApplicationDbContext.cs # EF Core context
├── Repositories/
│   ├── PostRepository.cs       # Repository implementation
│   └── UnitOfWork.cs           # Unit of work implementation
├── Services/                   # External services
└── DependencyInjection.cs      # Service registration
```

### API Layer
```
Postly.API/
├── Controllers/
│   └── PostsController.cs      # REST endpoints
├── Program.cs                  # Application entry point
├── appsettings.json            # Configuration
└── appsettings.Development.json
```

## Key Principles Applied

1. **Dependency Rule**: Dependencies point inward
   - Domain has no dependencies
   - Application depends only on Domain
   - Infrastructure depends on Application and Domain
   - API depends on Application and Infrastructure

2. **Separation of Concerns**: Each layer has distinct responsibilities
   - Domain: Business entities and rules
   - Application: Use cases and application logic
   - Infrastructure: Data access and external concerns
   - API: HTTP handling and presentation

3. **Dependency Inversion**: High-level modules don't depend on low-level modules
   - Application defines interfaces (IPostRepository)
   - Infrastructure implements these interfaces (PostRepository)

4. **Testability**: Business logic can be tested independently
   - Domain and Application layers have no framework dependencies
   - Infrastructure can be mocked using interfaces
