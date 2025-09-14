using VeterinaryClinic.Domain.Entities;
using VeterinaryClinic.Domain.ValueObjects;

namespace VeterinaryClinic.Application.Interfaces.Repositories;

/// <summary>
/// Interface del repositorio de dueños de mascotas.
/// Sigue los mismos principios de Clean Architecture que IPetRepository.
/// </summary>
public interface IOwnerRepository
{
    /// <summary>
    /// Obtiene un dueño por su ID.
    /// </summary>
    Task<Owner?> GetByIdAsync(OwnerId id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca un dueño por su email (único en el sistema).
    /// </summary>
    Task<Owner?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca dueños por nombre (búsqueda parcial).
    /// </summary>
    Task<IEnumerable<Owner>> SearchByNameAsync(string name, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene todos los dueños activos.
    /// </summary>
    Task<IEnumerable<Owner>> GetActiveAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene dueños que tienen más de X mascotas (consulta de negocio).
    /// </summary>
    Task<IEnumerable<Owner>> GetWithMultiplePetsAsync(int minimumPets = 2, CancellationToken cancellationToken = default);

    /// <summary>
    /// Guarda un dueño (crear o actualizar).
    /// </summary>
    Task SaveAsync(Owner owner, CancellationToken cancellationToken = default);

    /// <summary>
    /// Verifica si existe un dueño con el ID especificado.
    /// </summary>
    Task<bool> ExistsAsync(OwnerId id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Verifica si ya existe un dueño con el email especificado.
    /// Útil para validar unicidad antes de crear.
    /// </summary>
    Task<bool> EmailExistsAsync(Email email, OwnerId? excludeId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene el conteo total de dueños activos.
    /// </summary>
    Task<int> CountActiveAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Elimina un dueño (eliminación física - usar con cuidado).
    /// </summary>
    Task DeleteAsync(OwnerId id, CancellationToken cancellationToken = default);
}