# Plan: Proyecto Didáctico de Clean Architecture - Sistema de Clínica Veterinaria

## 🐾 **Sistema de Gestión de Clínica Veterinaria** - Proyecto Educativo en .NET/C#

### 🎯 **Objetivo Principal**
Crear un proyecto educativo completo que demuestre todos los aspectos y beneficios de Clean Architecture, implementado en .NET/C# de manera progresiva y didáctica.

## 📂 **Estructura del Proyecto .NET**

### **Solución con Múltiples Proyectos**
```
VeterinaryClinic.sln
├── src/
│   ├── VeterinaryClinic.Domain/              # Capa 1: Enterprise Business Rules
│   │   ├── Entities/
│   │   ├── ValueObjects/
│   │   └── Exceptions/
│   │
│   ├── VeterinaryClinic.Application/         # Capa 2: Application Business Rules
│   │   ├── UseCases/
│   │   ├── Interfaces/
│   │   └── DTOs/
│   │
│   ├── VeterinaryClinic.Infrastructure/      # Capa 3 & 4: Interface Adapters + Frameworks
│   │   ├── Repositories/
│   │   │   ├── InMemory/
│   │   │   ├── Dapper/
│   │   │   └── EntityFramework/
│   │   ├── ExternalServices/
│   │   └── Mappers/
│   │
│   ├── VeterinaryClinic.WebAPI/              # Capa 4: Frameworks & Drivers
│   │   ├── Controllers/
│   │   ├── Presenters/
│   │   └── Middleware/
│   │
│   └── VeterinaryClinic.CLI/                 # Interfaz alternativa CLI
│
├── tests/
│   ├── VeterinaryClinic.Domain.Tests/
│   ├── VeterinaryClinic.Application.Tests/
│   ├── VeterinaryClinic.Infrastructure.Tests/
│   └── VeterinaryClinic.IntegrationTests/
│
├── docs/
│   ├── tutorials/
│   ├── exercises/
│   └── diagrams/
│
└── examples/
```

## 🏗️ **Implementación Progresiva**

### **Fase 1: Fundamentos (Sin Entity Framework)**
#### Semana 1: Core del Dominio
- **Entidades Puras del Dominio**
  - `Pet`: Mascota con reglas de negocio
  - `Owner`: Dueño con validaciones
  - `Veterinarian`: Veterinario con especialidades
  - `Appointment`: Citas con lógica de programación
  - `MedicalRecord`: Historial médico

- **Value Objects**
  - `PetId`, `OwnerId`: Identificadores tipados
  - `Money`: Manejo de dinero
  - `TimeSlot`: Franjas horarias
  - `Email`, `PhoneNumber`: Validaciones

- **Casos de Uso Básicos**
  - `RegisterPetUseCase`
  - `ScheduleAppointmentUseCase`
  - `RegisterOwnerUseCase`

- **Repositorios en Memoria**
  - Implementación simple para testing
  - Sin dependencias externas

### **Fase 2: Persistencia Real (Sin ORM)**
#### Semana 2: Integración con Base de Datos
- **ADO.NET Puro**
  - Implementación manual de repositorios
  - SQL directo con SqlCommand
  - Manejo de transacciones

- **Dapper**
  - Micro-ORM minimalista
  - Mapeo simple
  - Queries SQL explícitos

- **Demostración**
  - Cambio entre InMemory → ADO.NET → Dapper
  - Sin modificar casos de uso

### **Fase 3: Realidad Empresarial**
#### Semana 3: Entity Framework (Con Compromisos)
- **Modelos de Persistencia Separados**
  ```csharp
  // Entidad del Dominio (pura)
  public class Pet { ... }
  
  // Modelo de EF (infraestructura)
  public class PetEntity { ... }
  
  // Mapper entre ambos
  public class PetMapper { ... }
  ```

- **Comparación de Enfoques**
  - Ventajas y desventajas de cada approach
  - Trade-offs en proyectos reales

### **Fase 4: Características Avanzadas**
#### Semana 4: Producción
- **Múltiples Interfaces**
  - REST API con ASP.NET Core
  - GraphQL con HotChocolate
  - CLI con System.CommandLine

- **Servicios Externos**
  - Email (SendGrid/SMTP)
  - SMS (Twilio)
  - Storage (Azure Blob/S3)

- **Patrones Avanzados**
  - CQRS
  - Event Sourcing (básico)
  - Domain Events

## 📚 **Contenido Educativo**

### **Tutoriales Paso a Paso**
1. **Tutorial 1**: Creando tu primera entidad con reglas de negocio
2. **Tutorial 2**: Implementando un caso de uso desde cero
3. **Tutorial 3**: Agregando un repositorio sin romper nada
4. **Tutorial 4**: Migrando de InMemory a SQL Server
5. **Tutorial 5**: Testing sin base de datos
6. **Tutorial 6**: Agregando Entity Framework sin violar Clean Architecture

### **Ejercicios Prácticos**
1. Agregar entidad `Surgery` con reglas complejas
2. Implementar sistema de urgencias 24/7
3. Crear repositorio para Redis Cache
4. Agregar notificaciones por WhatsApp
5. Implementar auditoría de cambios
6. Migrar de SQL Server a PostgreSQL

### **Demostraciones Interactivas**
- **Demo 1**: Cambiar BD en tiempo de ejecución
- **Demo 2**: Agregar nueva UI sin tocar lógica
- **Demo 3**: Test 100% sin dependencias
- **Demo 4**: Refactoring de reglas de negocio

## 🛠️ **Stack Tecnológico**

### **Core**
- .NET 8
- C# 12
- Nullable Reference Types habilitado

### **Testing**
- xUnit
- FluentAssertions
- Moq/NSubstitute
- TestContainers (integration tests)

### **Bases de Datos**
- SQL Server (desarrollo)
- PostgreSQL (alternativa)
- MongoDB (NoSQL example)
- Redis (cache)

### **APIs**
- ASP.NET Core Web API
- Minimal APIs
- GraphQL (HotChocolate)
- gRPC (ejemplo adicional)

### **Herramientas**
- Docker & Docker Compose
- GitHub Actions (CI/CD)
- SonarQube (calidad de código)
- Swagger/OpenAPI

## 🎓 **Objetivos de Aprendizaje**

Al completar este proyecto, los estudiantes comprenderán:

1. ✅ **Regla de Dependencia**: Por qué las dependencias apuntan hacia adentro
2. ✅ **Testabilidad Total**: Cómo testear sin infraestructura
3. ✅ **Independencia de Frameworks**: Cambiar tecnologías sin reescribir
4. ✅ **Domain-Driven Design**: Modelar según el negocio
5. ✅ **SOLID Principles**: Aplicados en cada capa
6. ✅ **Patrones de Diseño**: Repository, Factory, Strategy, etc.
7. ✅ **Trade-offs Reales**: Cuándo ser pragmático vs purista
8. ✅ **Entity Framework**: Cómo integrarlo correctamente
9. ✅ **Inyección de Dependencias**: Configuración y mejores prácticas
10. ✅ **Evolución Arquitectónica**: Cómo migrar y escalar

## 📊 **Métricas de Éxito**

- Tests unitarios sin dependencias externas
- Cambio de BD en < 5 minutos
- Agregar nueva UI sin modificar core
- 90%+ cobertura en lógica de negocio
- Cero referencias de infraestructura en Domain
- Complejidad ciclomática < 10

## 🚀 **Scripts y Comandos**

```bash
# Desarrollo
dotnet run --project src/VeterinaryClinic.WebAPI -- --db memory
dotnet run --project src/VeterinaryClinic.WebAPI -- --db sqlserver
dotnet run --project src/VeterinaryClinic.WebAPI -- --db postgres

# Testing
dotnet test --filter Category=Unit
dotnet test --filter Category=Integration
dotnet test --collect:"XPlat Code Coverage"

# Análisis
dotnet build /p:TreatWarningsAsErrors=true
dotnet format --verify-no-changes
```

## 📝 **Notas Importantes**

### **Sobre Entity Framework**
- Se introduce en la Fase 3 como "realidad empresarial"
- Se muestra con modelos separados para no violar Clean Architecture
- Se compara con implementaciones "puras" para entender trade-offs
- Se explican las razones de los compromisos necesarios

### **Progresión del Aprendizaje**
1. Primero: Conceptos puros sin frameworks
2. Segundo: Implementación manual (ADO.NET/Dapper)
3. Tercero: ORMs y sus compromisos
4. Cuarto: Soluciones empresariales completas

### **Énfasis en**
- Comprensión profunda sobre uso de herramientas
- Decisiones arquitectónicas conscientes
- Balance entre pureza y pragmatismo
- Preparación para proyectos reales

## ✅ **Entregables Finales**

1. Código fuente completo con todas las fases
2. Documentación exhaustiva
3. Suite de tests completa
4. Tutoriales interactivos
5. Videos demostrativos de conceptos clave
6. Ejercicios con soluciones
7. Guía de migración entre tecnologías
8. Análisis de trade-offs documentado

---

**Este plan asegura que los estudiantes comprendan Clean Architecture desde sus fundamentos puros hasta su aplicación pragmática en proyectos empresariales reales.**