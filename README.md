# 🐾 Sistema de Clínica Veterinaria - Proyecto Educativo de Clean Architecture

> **Objetivo**: Demostrar los principios y beneficios de Clean Architecture a través de un ejemplo práctico y completo.

## 📋 Tabla de Contenidos

- [¿Qué es Clean Architecture?](#qué-es-clean-architecture)
- [Estructura del Proyecto](#estructura-del-proyecto)
- [Capas de la Arquitectura](#capas-de-la-arquitectura)
- [Primeros Pasos](#primeros-pasos)
- [Demostraciones Clave](#demostraciones-clave)
- [Tests](#tests)
- [Beneficios Demostrados](#beneficios-demostrados)
- [Recursos de Aprendizaje](#recursos-de-aprendizaje)

## 🎯 ¿Qué es Clean Architecture?

Clean Architecture es un patrón arquitectónico propuesto por Robert C. Martin (Uncle Bob) que organiza el código en **capas concéntricas**, donde las **dependencias apuntan siempre hacia adentro**.

### Principios Fundamentales

1. **Regla de Dependencia**: Las dependencias de código fuente solo pueden apuntar hacia adentro
2. **Independencia de Frameworks**: La lógica de negocio no depende de frameworks externos
3. **Independencia de UI**: La interfaz de usuario puede cambiar sin afectar las reglas de negocio
4. **Independencia de Base de Datos**: Las reglas de negocio no están acopladas a la base de datos
5. **Testabilidad**: Las reglas de negocio pueden ser probadas sin elementos externos

## 🏗️ Estructura del Proyecto

```
VeterinaryClinic.sln
├── src/
│   ├── VeterinaryClinic.Domain/              # 🎯 Capa 1: Enterprise Business Rules
│   │   ├── Entities/                         #    Entidades del dominio
│   │   ├── ValueObjects/                     #    Objetos de valor
│   │   ├── Enums/                           #    Enumeraciones del negocio
│   │   └── Exceptions/                      #    Excepciones del dominio
│   │
│   ├── VeterinaryClinic.Application/         # 📋 Capa 2: Application Business Rules  
│   │   ├── UseCases/                        #    Casos de uso del sistema
│   │   ├── Interfaces/                      #    Interfaces (Puertos)
│   │   └── DTOs/                           #    Objetos de transferencia
│   │
│   ├── VeterinaryClinic.Infrastructure/      # 🔧 Capa 3: Interface Adapters
│   │   ├── Repositories/                    #    Implementaciones de repositorios
│   │   │   └── InMemory/                   #    Repositorios en memoria
│   │   └── Configuration/                   #    Configuración de dependencias
│   │
│   └── VeterinaryClinic.WebAPI/              # 🌐 Capa 4: Frameworks & Drivers
│       ├── Controllers/                     #    Controladores REST
│       └── Middleware/                      #    Middleware personalizado
│
├── tests/
│   ├── VeterinaryClinic.Domain.Tests/       # Tests unitarios del dominio
│   └── VeterinaryClinic.Application.Tests/  # Tests unitarios de aplicación
│
└── docs/                                    # Documentación del proyecto
```

## 🎭 Capas de la Arquitectura

### 🎯 **Capa 1: Domain (Enterprise Business Rules)**
- **Responsabilidad**: Reglas de negocio más generales y de alto nivel
- **Contenido**: Entidades, Value Objects, Enums de dominio
- **Dependencias**: ❌ **NINGUNA** - Es la capa más interna
- **Ejemplo**: `Pet.CanBeVaccinated()` - regla de negocio pura

```csharp
// ✅ CORRECTO: Entidad pura sin dependencias
public class Pet
{
    public bool CanBeVaccinated() => IsActive && AgeInMonths >= 2;
}
```

### 📋 **Capa 2: Application (Application Business Rules)**
- **Responsabilidad**: Casos de uso específicos de la aplicación
- **Contenido**: Use Cases, Interfaces de repositorios, DTOs
- **Dependencias**: → Domain únicamente
- **Ejemplo**: `RegisterPetUseCase` - orquesta la lógica de aplicación

```csharp
// ✅ CORRECTO: Caso de uso que orquesta sin lógica de infraestructura
public class RegisterPetUseCase
{
    private readonly IPetRepository _petRepository; // ← Interface, no implementación
    
    public async Task<RegisterPetResponse> ExecuteAsync(RegisterPetRequest request)
    {
        // Orquesta entidades y repositorios
    }
}
```

### 🔧 **Capa 3: Infrastructure (Interface Adapters)**
- **Responsabilidad**: Adaptadores entre casos de uso y mundo exterior
- **Contenido**: Implementaciones de repositorios, servicios externos
- **Dependencias**: → Application y Domain
- **Ejemplo**: `InMemoryPetRepository` - implementación concreta

```csharp
// ✅ CORRECTO: Implementa interface definida en capa interna
public class InMemoryPetRepository : IPetRepository
{
    public async Task<Pet?> GetByIdAsync(PetId id) 
    {
        // Detalles de implementación
    }
}
```

### 🌐 **Capa 4: WebAPI (Frameworks & Drivers)**
- **Responsabilidad**: Framework web, base de datos, UI
- **Contenido**: Controladores, configuración de framework
- **Dependencias**: → Todas las capas internas
- **Ejemplo**: `PetsController` - adaptador HTTP

```csharp
// ✅ CORRECTO: Controlador delegando a caso de uso
[ApiController]
public class PetsController : ControllerBase
{
    private readonly RegisterPetUseCase _useCase;
    
    [HttpPost]
    public async Task<ActionResult> RegisterPet(RegisterPetRequest request)
    {
        var response = await _useCase.ExecuteAsync(request); // ← Delega la lógica
        return CreatedAtAction(nameof(GetPetById), new { id = response.PetId }, response);
    }
}
```

## 🚀 Primeros Pasos

### Prerrequisitos
- .NET 9.0 SDK
- IDE compatible (Visual Studio, VS Code, Rider)
- Git

### Instalación y Ejecución

```bash
# 1. Clonar el repositorio
git clone <repository-url>
cd clean-architecture

# 2. Restaurar dependencias
dotnet restore

# 3. Ejecutar los tests
dotnet test

# 4. Ejecutar la aplicación
dotnet run --project src/VeterinaryClinic.WebAPI

# 5. Abrir en el navegador
# https://localhost:5001
```

### Primeros Endpoints para Probar

```bash
# Información de la arquitectura
GET https://localhost:5001/

# Registrar un dueño (necesario para mascotas)
# Nota: Ya hay datos de prueba pre-cargados

# Registrar una mascota
POST https://localhost:5001/api/pets
{
  "name": "Buddy",
  "species": 1,
  "dateOfBirth": "2022-01-15",
  "breed": "Golden Retriever", 
  "ownerEmail": "juan.perez@email.com"
}

# Agendar una cita
POST https://localhost:5001/api/appointments
{
  "petId": "<pet-id-from-above>",
  "veterinarianId": "11111111-1111-1111-1111-111111111111",
  "scheduledDateTime": "2024-12-15T10:00:00",
  "reason": "Consulta general"
}
```

## 🎪 Demostraciones Clave

### 1. 🔄 **Independencia de Base de Datos**

```csharp
// El mismo caso de uso funciona con cualquier implementación de repositorio:

// Desarrollo: Repositorio en memoria
services.AddSingleton<IPetRepository, InMemoryPetRepository>();

// Producción: Repositorio SQL Server  
services.AddScoped<IPetRepository, SqlServerPetRepository>();

// Testing: Repositorio mock
Mock.Of<IPetRepository>()
```

### 2. ✅ **Testabilidad Total**

```csharp
[Fact]
public async Task RegisterPet_WithValidData_ShouldRegisterPet()
{
    // Arrange - Solo mocks, no base de datos real
    var mockPetRepository = new Mock<IPetRepository>();
    var mockOwnerRepository = new Mock<IOwnerRepository>();
    var useCase = new RegisterPetUseCase(mockPetRepository.Object, mockOwnerRepository.Object);
    
    // Act - Test que corre en milisegundos
    var result = await useCase.ExecuteAsync(request);
    
    // Assert - Verificar lógica de negocio pura
    Assert.NotNull(result);
}
```

### 3. 🎯 **Reglas de Negocio Protegidas**

```csharp
// Las reglas de negocio están en el dominio, protegidas de cambios externos
public class Pet
{
    public bool CanBeVaccinated()
    {
        if (!IsActive) return false;
        if (AgeInMonths < 2) return false; // ← Regla de negocio
        return true;
    }
}
```

### 4. 🔌 **Independencia de Framework**

```csharp
// El mismo caso de uso puede ser usado por:
// - Controlador REST API
// - Controlador GraphQL  
// - Comando CLI
// - Worker Service
// - SignalR Hub

// Todos llaman al mismo caso de uso:
await _registerPetUseCase.ExecuteAsync(request);
```

## 🧪 Tests

### Ejecutar Tests por Categoría

```bash
# Tests unitarios de dominio (súper rápidos)
dotnet test tests/VeterinaryClinic.Domain.Tests/

# Tests unitarios de aplicación (con mocks)
dotnet test tests/VeterinaryClinic.Application.Tests/

# Todos los tests
dotnet test

# Tests con cobertura
dotnet test --collect:"XPlat Code Coverage"
```

### Estadísticas de Tests
- **47 tests** en total
- **✅ Todos pasan** en ~500ms
- **🚫 Cero dependencias** externas en tests unitarios
- **📊 Alta cobertura** de lógica de negocio

## 🎉 Beneficios Demostrados

| Beneficio | Demostración en el Proyecto | Ubicación en Código |
|-----------|----------------------------|---------------------|
| **🔄 Testabilidad** | Tests unitarios sin BD | `tests/` |
| **🔌 Independencia de Framework** | Mismos casos de uso para REST/CLI | `UseCases/` |
| **💾 Independencia de BD** | Múltiples repositorios intercambiables | `Infrastructure/Repositories/` |
| **🎯 Reglas de Negocio Protegidas** | Lógica en entidades, no en controladores | `Domain/Entities/` |
| **🚀 Mantenibilidad** | Cambios aislados por capas | Toda la estructura |
| **📈 Escalabilidad** | Fácil agregar nuevas características | Patrón establecido |

## 💡 Conceptos Clave Implementados

### 🏛️ **Patrones de Diseño**
- **Repository Pattern**: `IPetRepository`, `InMemoryPetRepository`
- **Use Case Pattern**: `RegisterPetUseCase`, `ScheduleAppointmentUseCase` 
- **Factory Pattern**: `Pet.Create()`, `Owner.Create()`
- **Value Object Pattern**: `PetId`, `Money`, `Email`

### 🔧 **Principios SOLID**
- **S**RP: Cada clase tiene una responsabilidad única
- **O**CP: Abierto para extensión, cerrado para modificación
- **L**SP: Los subtipos son sustituibles por sus tipos base
- **I**SP: Interfaces específicas mejor que generales
- **D**IP: Depender de abstracciones, no de concreciones

### 🎭 **Domain-Driven Design**
- **Entities**: `Pet`, `Owner`, `Appointment`
- **Value Objects**: `PetId`, `Money`, `Email`
- **Domain Services**: Lógica que no pertenece a entidades
- **Repository Pattern**: Abstracción de persistencia

## 📚 Recursos de Aprendizaje

### 📖 **Documentación Adicional**
- [`PLAN_PROYECTO_VETERINARIA.md`](PLAN_PROYECTO_VETERINARIA.md) - Plan completo del proyecto
- `src/*/README.md` - Documentación específica de cada capa
- Comentarios en el código - Explicaciones detalladas

### 🎯 **Próximos Pasos para Aprender**

1. **Explorar el código**: Navega por las capas siguiendo la regla de dependencias
2. **Ejecutar los tests**: Observa cómo se testea sin dependencias externas
3. **Modificar una regla de negocio**: Cambia `Pet.CanBeVaccinated()` y ve el impacto
4. **Agregar un nuevo caso de uso**: Implementa `UpdatePetInformationUseCase`
5. **Cambiar de repositorio**: Modifica `Program.cs` para usar diferentes implementaciones

### 🔍 **Ejercicios Sugeridos**

1. **Fácil**: Agregar un nuevo Value Object `PhoneNumber`
2. **Intermedio**: Implementar `GetPetByIdUseCase` con su test
3. **Avanzado**: Agregar una nueva entidad `Veterinarian` con sus casos de uso
4. **Experto**: Implementar repositorios con Entity Framework

### 📋 **Preguntas para Reflexionar**

- ¿Por qué `Pet` no conoce cómo se persiste?
- ¿Cómo agregarías notificaciones por email sin modificar casos de uso existentes?
- ¿Qué pasa si cambias de ASP.NET Core a Minimal APIs?
- ¿Cómo testearías una regla de negocio compleja?

---

## 👨‍💻 Autor y Propósito

Este proyecto fue creado con fines **exclusivamente educativos** para demostrar Clean Architecture de manera práctica. 

**🎯 Objetivo**: Que cualquier desarrollador pueda entender y aplicar Clean Architecture viendo ejemplos concretos y ejecutables.

**📧 ¿Preguntas?** Abre un issue en este repositorio o contribuye mejorando la documentación.

---

## 🏆 ¿Qué Aprendiste?

Al completar este proyecto, deberías poder:

- ✅ Explicar qué es Clean Architecture y por qué es útil
- ✅ Identificar las 4 capas y sus responsabilidades  
- ✅ Aplicar la Regla de Dependencia en tu código
- ✅ Escribir tests unitarios sin dependencias externas
- ✅ Diseñar un sistema independiente de frameworks y bases de datos
- ✅ Implementar casos de uso que encapsulan lógica de aplicación

**🚀 ¡Felicidades por completar este viaje de aprendizaje!**