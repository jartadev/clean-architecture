using VeterinaryClinic.Domain.Entities;
using VeterinaryClinic.Domain.ValueObjects;

namespace VeterinaryClinic.Application.Interfaces.Repositories;

/// <summary>
/// Interface del repositorio de mascotas definida en la capa de Application.
/// Demuestra el principio de Inversión de Dependencias:
/// - La interface está en una capa interna (Application)
/// - La implementación estará en una capa externa (Infrastructure)
/// - Los casos de uso dependen de esta abstracción, no de la implementación concreta
/// </summary>
public interface IPetRepository
{
    /// <summary>
    /// Obtiene una mascota por su ID.
    /// </summary>
    Task<Pet?> GetByIdAsync(PetId id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene todas las mascotas de un dueño específico.
    /// </summary>
    Task<IEnumerable<Pet>> GetByOwnerIdAsync(OwnerId ownerId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca mascotas por nombre (búsqueda parcial).
    /// </summary>
    Task<IEnumerable<Pet>> SearchByNameAsync(string name, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene todas las mascotas activas.
    /// </summary>
    Task<IEnumerable<Pet>> GetActiveAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene mascotas que requieren vacunación (ejemplo de consulta de negocio).
    /// </summary>
    Task<IEnumerable<Pet>> GetRequiringVaccinationAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Guarda una mascota (crear o actualizar).
    /// </summary>
    Task SaveAsync(Pet pet, CancellationToken cancellationToken = default);

    /// <summary>
    /// Verifica si existe una mascota con el ID especificado.
    /// </summary>
    Task<bool> ExistsAsync(PetId id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene el conteo total de mascotas activas.
    /// </summary>
    Task<int> CountActiveAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Elimina una mascota (eliminación física - usar con cuidado).
    /// En la práctica, es mejor usar Pet.Deactivate() para eliminación lógica.
    /// </summary>
    Task DeleteAsync(PetId id, CancellationToken cancellationToken = default);
}