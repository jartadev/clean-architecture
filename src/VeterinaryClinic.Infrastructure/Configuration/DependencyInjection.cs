using Microsoft.Extensions.DependencyInjection;
using VeterinaryClinic.Application.Interfaces.Repositories;
using VeterinaryClinic.Application.UseCases;
using VeterinaryClinic.Infrastructure.Repositories.InMemory;
using VeterinaryClinic.Domain.Entities;

namespace VeterinaryClinic.Infrastructure.Configuration;

/// <summary>
/// Configuración de inyección de dependencias para la capa de Infrastructure.
/// 
/// Demuestra:
/// 1. Cómo configurar las implementaciones concretas de interfaces
/// 2. El patrón Service Locator integrado con ASP.NET Core DI
/// 3. Separación clara entre configuración e implementación
/// 4. Flexibilidad para cambiar implementaciones (InMemory vs Base de Datos)
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registra todos los servicios de Infrastructure en el contenedor DI.
    /// </summary>
    /// <param name="services">Colección de servicios de ASP.NET Core</param>
    /// <returns>La colección de servicios para chaining</returns>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Registrar repositorios - usando implementaciones en memoria
        // En un proyecto real, esto se podría cambiar por configuración
        services.AddSingleton<IPetRepository, InMemoryPetRepository>();
        services.AddSingleton<IOwnerRepository, InMemoryOwnerRepository>();
        services.AddSingleton<IAppointmentRepository, InMemoryAppointmentRepository>();

        return services;
    }

    /// <summary>
    /// Registra casos de uso de la aplicación.
    /// Se mantienen separados de Infrastructure porque pertenecen a Application.
    /// </summary>
    /// <param name="services">Colección de servicios</param>
    /// <returns>La colección de servicios para chaining</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Registrar casos de uso
        services.AddScoped<RegisterPetUseCase>();
        services.AddScoped<RegisterPetWithValidationsUseCase>();
        services.AddScoped<ScheduleAppointmentUseCase>();
        services.AddScoped<AdvancedScheduleAppointmentUseCase>();

        return services;
    }

    /// <summary>
    /// Configuración específica para repositorios en memoria con datos de prueba.
    /// Útil para desarrollo y demostraciones.
    /// </summary>
    /// <param name="services">Colección de servicios</param>
    /// <param name="seedWithTestData">Si debe inicializar con datos de prueba</param>
    /// <returns>La colección de servicios para chaining</returns>
    public static IServiceCollection AddInMemoryRepositoriesWithTestData(
        this IServiceCollection services, 
        bool seedWithTestData = true)
    {
        // Registrar como Singleton para mantener datos entre requests
        var petRepository = new InMemoryPetRepository();
        var ownerRepository = new InMemoryOwnerRepository();
        var appointmentRepository = new InMemoryAppointmentRepository();

        if (seedWithTestData)
        {
            SeedRepositoriesWithTestData(ownerRepository, petRepository, appointmentRepository);
        }

        services.AddSingleton<IPetRepository>(petRepository);
        services.AddSingleton<IOwnerRepository>(ownerRepository);
        services.AddSingleton<IAppointmentRepository>(appointmentRepository);

        return services;
    }

    /// <summary>
    /// Inicializa los repositorios con datos de prueba.
    /// Demuestra cómo se pueden crear datos iniciales para desarrollo.
    /// </summary>
    private static void SeedRepositoriesWithTestData(
        InMemoryOwnerRepository ownerRepository,
        InMemoryPetRepository petRepository,
        InMemoryAppointmentRepository appointmentRepository)
    {
        // Crear dueños de prueba
        ownerRepository.SeedWithTestData();

        // Crear mascotas de prueba
        var owners = ownerRepository.GetAll().ToList();
        if (owners.Any())
        {
            var owner1 = owners.First();
            
            var pet1 = Pet.Create(
                "Buddy",
                Domain.Enums.Species.Dog,
                DateTime.UtcNow.AddMonths(-24), // 2 años
                owner1.Id,
                "Golden Retriever");

            var pet2 = Pet.Create(
                "Whiskers",
                Domain.Enums.Species.Cat,
                DateTime.UtcNow.AddMonths(-36), // 3 años
                owner1.Id,
                "Siamese");

            petRepository.SaveAsync(pet1).GetAwaiter().GetResult();
            petRepository.SaveAsync(pet2).GetAwaiter().GetResult();

            // Actualizar el dueño con sus mascotas
            owner1.AddPet(pet1.Id);
            owner1.AddPet(pet2.Id);
            ownerRepository.SaveAsync(owner1).GetAwaiter().GetResult();

            // Crear algunas citas de prueba
            var futureAppointment = Appointment.Create(
                pet1.Id,
                Guid.NewGuid(), // VeterinarianId ficticio
                DateTime.UtcNow.AddDays(7).Date.AddHours(10), // Próxima semana a las 10 AM
                TimeSpan.FromMinutes(30),
                "Consulta general y vacunación");

            appointmentRepository.SaveAsync(futureAppointment).GetAwaiter().GetResult();
        }
    }

    // Métodos de extensión para configuraciones futuras

    /// <summary>
    /// Configuración para usar SQL Server (placeholder para futuras implementaciones).
    /// </summary>
    public static IServiceCollection AddSqlServerRepositories(
        this IServiceCollection services, 
        string connectionString)
    {
        // TODO: Implementar cuando se agregue Entity Framework
        // services.AddDbContext<VeterinaryDbContext>(options =>
        //     options.UseSqlServer(connectionString));
        // 
        // services.AddScoped<IPetRepository, EfPetRepository>();
        // services.AddScoped<IOwnerRepository, EfOwnerRepository>();
        // services.AddScoped<IAppointmentRepository, EfAppointmentRepository>();

        throw new NotImplementedException("SQL Server repositories not implemented yet");
    }

    /// <summary>
    /// Configuración para usar MongoDB (placeholder para futuras implementaciones).
    /// </summary>
    public static IServiceCollection AddMongoDbRepositories(
        this IServiceCollection services, 
        string connectionString)
    {
        // TODO: Implementar cuando se agregue soporte para MongoDB
        throw new NotImplementedException("MongoDB repositories not implemented yet");
    }
}