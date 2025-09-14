using VeterinaryClinic.Application.DTOs;
using VeterinaryClinic.Application.Interfaces.Repositories;
using VeterinaryClinic.Domain.Entities;
using VeterinaryClinic.Domain.ValueObjects;

namespace VeterinaryClinic.Application.UseCases;

/// <summary>
/// Caso de uso para registrar una nueva mascota en el sistema.
/// 
/// Demuestra los principios clave de Clean Architecture:
/// 1. Contiene lógica de aplicación (orquestación)
/// 2. Depende de abstracciones (interfaces de repositorios)
/// 3. No depende de detalles de infraestructura
/// 4. Es fácil de testear sin dependencias externas
/// 5. Implementa reglas de negocio de aplicación
/// </summary>
public class RegisterPetUseCase
{
    protected readonly IPetRepository _petRepository;
    protected readonly IOwnerRepository _ownerRepository;

    public RegisterPetUseCase(
        IPetRepository petRepository,
        IOwnerRepository ownerRepository)
    {
        _petRepository = petRepository;
        _ownerRepository = ownerRepository;
    }

    /// <summary>
    /// Ejecuta el caso de uso de registro de mascota.
    /// </summary>
    /// <param name="request">Datos de la mascota a registrar</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Información de la mascota registrada</returns>
    /// <exception cref="ArgumentException">Cuando los datos son inválidos</exception>
    /// <exception cref="InvalidOperationException">Cuando no se puede completar la operación</exception>
    public async Task<RegisterPetResponse> ExecuteAsync(
        RegisterPetRequest request, 
        CancellationToken cancellationToken = default)
    {
        // 1. Validar entrada (reglas de aplicación, no de dominio)
        if (request == null)
            throw new ArgumentNullException(nameof(request));

        // 2. Buscar el dueño por email
        var ownerEmail = Email.Create(request.OwnerEmail);
        var owner = await _ownerRepository.GetByEmailAsync(ownerEmail, cancellationToken);
        
        if (owner == null)
            throw new InvalidOperationException($"Owner with email {request.OwnerEmail} not found");

        if (!owner.IsActive)
            throw new InvalidOperationException("Cannot register pets for inactive owners");

        // 3. Verificar reglas de negocio de aplicación
        if (!owner.CanRegisterMorePets())
            throw new InvalidOperationException("Owner has reached the maximum number of pets");

        // 4. Crear la entidad Pet (aquí se ejecutan las reglas de dominio)
        var pet = Pet.Create(
            request.Name,
            request.Species,
            request.DateOfBirth,
            owner.Id,
            request.Breed);

        // 5. Guardar la mascota
        await _petRepository.SaveAsync(pet, cancellationToken);

        // 6. Actualizar la relación en el dueño (regla de dominio)
        owner.AddPet(pet.Id);
        await _ownerRepository.SaveAsync(owner, cancellationToken);

        // 7. Construir respuesta
        return new RegisterPetResponse
        {
            PetId = pet.Id.Value,
            Name = pet.Name,
            Species = pet.Species,
            Breed = pet.Breed,
            DateOfBirth = pet.DateOfBirth,
            OwnerId = owner.Id.Value,
            OwnerName = owner.FullName,
            RegistrationDate = pet.RegistrationDate,
            AgeInMonths = pet.AgeInMonths
        };
    }
}

/// <summary>
/// Extensión del caso de uso que incluye validaciones adicionales.
/// Demuestra cómo se pueden extender los casos de uso manteniendo responsabilidades claras.
/// </summary>
public class RegisterPetWithValidationsUseCase : RegisterPetUseCase
{
    public RegisterPetWithValidationsUseCase(
        IPetRepository petRepository,
        IOwnerRepository ownerRepository)
        : base(petRepository, ownerRepository)
    {
    }

    /// <summary>
    /// Ejecuta el registro con validaciones adicionales específicas de la aplicación.
    /// </summary>
    public async Task<RegisterPetResponse> ExecuteWithValidationsAsync(
        RegisterPetRequest request,
        CancellationToken cancellationToken = default)
    {
        // Validaciones adicionales de aplicación
        await ValidateBusinessRules(request, cancellationToken);
        
        // Ejecutar el caso de uso base
        return await ExecuteAsync(request, cancellationToken);
    }

    private async Task ValidateBusinessRules(RegisterPetRequest request, CancellationToken cancellationToken)
    {
        // Ejemplo: validar que no haya otra mascota con el mismo nombre para el mismo dueño
        var ownerEmail = Email.Create(request.OwnerEmail);
        var owner = await _ownerRepository.GetByEmailAsync(ownerEmail, cancellationToken);
        
        if (owner != null)
        {
            var existingPets = await _petRepository.GetByOwnerIdAsync(owner.Id, cancellationToken);
            var duplicateName = existingPets.Any(p => 
                p.Name.Equals(request.Name, StringComparison.OrdinalIgnoreCase) && p.IsActive);
                
            if (duplicateName)
                throw new InvalidOperationException(
                    $"Owner already has an active pet named '{request.Name}'");
        }

        // Más validaciones según reglas del negocio...
    }

    // Nota: En proyectos reales, consideraría usar:
    // - Result<T> pattern para manejo de errores más elegante
    // - FluentValidation para validaciones complejas
    // - MediatR para desacoplar controladores de casos de uso
    // - Domain Events para efectos secundarios
}