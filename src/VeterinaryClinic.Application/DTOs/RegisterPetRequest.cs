using VeterinaryClinic.Domain.Enums;

namespace VeterinaryClinic.Application.DTOs;

/// <summary>
/// DTO para la solicitud de registro de mascota.
/// Los DTOs en Clean Architecture:
/// - Pertenecen a la capa de Application
/// - Son contratos de entrada/salida para casos de uso
/// - No contienen lógica de negocio
/// - Facilitan la validación y transformación de datos
/// </summary>
public record RegisterPetRequest
{
    public required string Name { get; init; }
    public required Species Species { get; init; }
    public string? Breed { get; init; }
    public required DateTime DateOfBirth { get; init; }
    public required string OwnerEmail { get; init; }
}

/// <summary>
/// DTO para la respuesta del registro de mascota.
/// </summary>
public record RegisterPetResponse
{
    public required Guid PetId { get; init; }
    public required string Name { get; init; }
    public required Species Species { get; init; }
    public string? Breed { get; init; }
    public required DateTime DateOfBirth { get; init; }
    public required Guid OwnerId { get; init; }
    public required string OwnerName { get; init; }
    public required DateTime RegistrationDate { get; init; }
    public required int AgeInMonths { get; init; }
}