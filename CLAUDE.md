# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This is an educational Clean Architecture project demonstrating a Veterinary Clinic management system in .NET 9.0/C#. The project strictly follows Clean Architecture principles with clear separation of concerns across four layers.

## Architecture & Layer Structure

### 📁 Project Structure
```
VeterinaryClinic.sln
├── src/
│   ├── VeterinaryClinic.Domain/          # Layer 1: Enterprise Business Rules
│   ├── VeterinaryClinic.Application/     # Layer 2: Application Business Rules  
│   ├── VeterinaryClinic.Infrastructure/  # Layer 3: Interface Adapters
│   └── VeterinaryClinic.WebAPI/          # Layer 4: Frameworks & Drivers
└── tests/
    ├── VeterinaryClinic.Domain.Tests/
    └── VeterinaryClinic.Application.Tests/
```

### 🏛️ Layer Dependencies (Follow Strictly)
- **Domain**: No dependencies (innermost layer)
- **Application**: → Domain only
- **Infrastructure**: → Application + Domain  
- **WebAPI**: → Infrastructure + Application + Domain

**Critical**: Never violate dependency direction. Inner layers cannot reference outer layers.

## Common Development Commands

### Build & Test
```bash
# Restore dependencies
dotnet restore

# Build entire solution
dotnet build

# Run all tests (fast - ~500ms)
dotnet test

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run specific layer tests
dotnet test tests/VeterinaryClinic.Domain.Tests/
dotnet test tests/VeterinaryClinic.Application.Tests/

# Run the API
dotnet run --project src/VeterinaryClinic.WebAPI
```

### Development URLs
- API: https://localhost:5001
- Swagger/OpenAPI: https://localhost:5001/swagger
- Architecture info: https://localhost:5001/

## Key Architectural Patterns

### Domain Layer (src/VeterinaryClinic.Domain/)
- **Entities**: `Pet`, `Owner`, `Appointment` - Rich domain models with business logic
- **Value Objects**: `PetId`, `OwnerId`, `Email` - Immutable values
- **Enums**: `Species`, `AppointmentStatus` - Domain-specific enumerations
- **No External Dependencies**: Pure business logic only

**Example Entity Pattern**:
```csharp
// ✅ GOOD: Rich domain entity with business rules
public class Pet
{
    private Pet() { } // Force factory usage
    
    public static Pet Create(string name, Species species, DateTime dateOfBirth, OwnerId ownerId)
    {
        // Validation and business rules here
        return new Pet(/* ... */);
    }
    
    public bool CanBeVaccinated() => IsActive && AgeInMonths >= 2; // Business rule
}
```

### Application Layer (src/VeterinaryClinic.Application/)
- **Use Cases**: `RegisterPetUseCase`, `ScheduleAppointmentUseCase` - Application-specific business logic
- **Interfaces**: `IPetRepository`, `IOwnerRepository` - Abstract contracts (ports)
- **DTOs**: Request/Response objects for use cases
- **Dependencies**: Domain only

**Example Use Case Pattern**:
```csharp
public class RegisterPetUseCase
{
    private readonly IPetRepository _petRepository;    // ← Interface dependency
    private readonly IOwnerRepository _ownerRepository;
    
    public async Task<RegisterPetResponse> ExecuteAsync(RegisterPetRequest request)
    {
        // Orchestrate domain entities and repositories
        // No infrastructure concerns
    }
}
```

### Infrastructure Layer (src/VeterinaryClinic.Infrastructure/)
- **Repositories**: `InMemoryPetRepository` - Concrete implementations of Application interfaces
- **Configuration**: Dependency injection setup
- **External Services**: Database, file system, web services

### Presentation Layer (src/VeterinaryClinic.WebAPI/)
- **Controllers**: HTTP endpoints that delegate to use cases
- **Program.cs**: Dependency injection configuration
- **Middleware**: Cross-cutting concerns

## Testing Strategy

### Domain Tests (Fast & Isolated)
- Test business rules without external dependencies
- Use factory methods: `Pet.Create()`, `Owner.Create()`
- Validate domain invariants
- Example: `tests/VeterinaryClinic.Domain.Tests/Entities/PetTests.cs`

### Application Tests (With Mocks)  
- Test use cases with mocked repositories
- Use `Mock<IPetRepository>` for isolation
- Verify orchestration logic
- Fast execution (no database/file system)

### Test Execution
- **47 tests** run in ~500ms
- **Zero external dependencies** in unit tests
- Use xUnit framework
- Coverage tools available

## Development Guidelines

### When Adding New Features
1. **Start with Domain**: Add/modify entities, value objects, business rules
2. **Application Layer**: Create use cases that orchestrate domain logic
3. **Infrastructure**: Implement repository interfaces, external service adapters
4. **Presentation**: Add controllers that delegate to use cases
5. **Tests**: Write domain tests first, then application tests

### Dependency Injection Configuration
Located in `src/VeterinaryClinic.Infrastructure/Configuration/`:
- `AddApplication()` - Register use cases
- `AddInfrastructure()` - Register repositories and services
- `AddInMemoryRepositoriesWithTestData()` - Development/testing setup

### Repository Pattern
- Interfaces defined in Application layer
- Implementations in Infrastructure layer
- Current implementation: In-memory with test data
- Easy to swap: `InMemoryPetRepository` ↔ `SqlPetRepository` ↔ `MongoDbPetRepository`

## Sample API Endpoints for Testing

```bash
# Get application info
GET https://localhost:5001/

# Register a pet
POST https://localhost:5001/api/pets
{
  "name": "Buddy",
  "species": 1,
  "dateOfBirth": "2022-01-15",
  "breed": "Golden Retriever", 
  "ownerEmail": "juan.perez@email.com"
}

# Schedule appointment
POST https://localhost:5001/api/appointments
{
  "petId": "<pet-id>",
  "veterinarianId": "11111111-1111-1111-1111-111111111111",
  "scheduledDateTime": "2024-12-15T10:00:00",
  "reason": "Consulta general"
}
```

## Educational Goals

This project demonstrates:
- ✅ Independence from frameworks (same use cases work with Web API, CLI, GraphQL)
- ✅ Database independence (in-memory ↔ SQL Server ↔ MongoDB)
- ✅ High testability (business logic tested without infrastructure)
- ✅ SOLID principles throughout
- ✅ Dependency Inversion Principle (depend on abstractions)

## Common Anti-Patterns to Avoid

### ❌ DON'T
- Reference outer layers from inner layers
- Put business logic in controllers
- Use concrete classes in Application layer constructors
- Add framework dependencies to Domain entities
- Create database-dependent tests for business logic

### ✅ DO
- Keep Domain layer pure (no external references)
- Use factory methods for entity creation
- Define interfaces in Application, implement in Infrastructure
- Write fast, isolated unit tests
- Follow the dependency rule religiously

## Pre-loaded Test Data

Development environment includes test data:
- Sample owners with email addresses
- Veterinarian with ID: `11111111-1111-1111-1111-111111111111`
- Use existing owner emails when creating pets

## Resources

- Main documentation: `README.md` - Comprehensive Clean Architecture guide
- Project plan: `PLAN_PROYECTO_VETERINARIA.md` - Detailed implementation strategy
- Tests provide excellent usage examples
- Code contains extensive educational comments