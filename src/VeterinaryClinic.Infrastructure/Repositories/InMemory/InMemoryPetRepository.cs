using System.Collections.Concurrent;
using VeterinaryClinic.Application.Interfaces.Repositories;
using VeterinaryClinic.Domain.Entities;
using VeterinaryClinic.Domain.ValueObjects;

namespace VeterinaryClinic.Infrastructure.Repositories.InMemory;

/// <summary>
/// Implementación en memoria del repositorio de mascotas.
/// 
/// Esta implementación demuestra:
/// 1. Cómo se implementa una interface definida en capas internas
/// 2. El patrón Repository sin dependencias de base de datos
/// 3. Ideal para testing y desarrollo temprano
/// 4. Thread-safe usando ConcurrentDictionary
/// 5. Simula operaciones asíncronas para mantener la interface consistente
/// </summary>
public class InMemoryPetRepository : IPetRepository
{
    // Thread-safe dictionary para almacenar las mascotas
    private readonly ConcurrentDictionary<Guid, Pet> _pets = new();

    /// <summary>
    /// Constructor que puede inicializar con datos de prueba.
    /// </summary>
    public InMemoryPetRepository()
    {
        // Se pueden agregar datos de prueba aquí si es necesario
    }

    public Task<Pet?> GetByIdAsync(PetId id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        _pets.TryGetValue(id.Value, out var pet);
        return Task.FromResult(pet);
    }

    public Task<IEnumerable<Pet>> GetByOwnerIdAsync(OwnerId ownerId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        var pets = _pets.Values
            .Where(pet => pet.OwnerId == ownerId)
            .ToList();
            
        return Task.FromResult<IEnumerable<Pet>>(pets);
    }

    public Task<IEnumerable<Pet>> SearchByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        if (string.IsNullOrWhiteSpace(name))
            return Task.FromResult(Enumerable.Empty<Pet>());

        var pets = _pets.Values
            .Where(pet => pet.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
            .ToList();
            
        return Task.FromResult<IEnumerable<Pet>>(pets);
    }

    public Task<IEnumerable<Pet>> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        var activePets = _pets.Values
            .Where(pet => pet.IsActive)
            .ToList();
            
        return Task.FromResult<IEnumerable<Pet>>(activePets);
    }

    public Task<IEnumerable<Pet>> GetRequiringVaccinationAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        var pets = _pets.Values
            .Where(pet => pet.IsActive && pet.CanBeVaccinated())
            .ToList();
            
        return Task.FromResult<IEnumerable<Pet>>(pets);
    }

    public Task SaveAsync(Pet pet, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        if (pet == null)
            throw new ArgumentNullException(nameof(pet));

        // Simular operación asíncrona
        _pets.AddOrUpdate(pet.Id.Value, pet, (key, oldValue) => pet);
        
        return Task.CompletedTask;
    }

    public Task<bool> ExistsAsync(PetId id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        var exists = _pets.ContainsKey(id.Value);
        return Task.FromResult(exists);
    }

    public Task<int> CountActiveAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        var count = _pets.Values.Count(pet => pet.IsActive);
        return Task.FromResult(count);
    }

    public Task DeleteAsync(PetId id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        _pets.TryRemove(id.Value, out _);
        return Task.CompletedTask;
    }

    // Métodos auxiliares para testing y desarrollo
    
    /// <summary>
    /// Limpia todos los datos (útil para tests).
    /// </summary>
    public void Clear()
    {
        _pets.Clear();
    }

    /// <summary>
    /// Obtiene el count total de mascotas (útil para debugging).
    /// </summary>
    public int Count => _pets.Count;

    /// <summary>
    /// Obtiene todas las mascotas (útil para debugging).
    /// </summary>
    public IEnumerable<Pet> GetAll() => _pets.Values.ToList();

    /// <summary>
    /// Inicializa con datos de prueba para desarrollo.
    /// </summary>
    public void SeedWithTestData()
    {
        if (_pets.Any()) return; // Ya tiene datos
        
        // Crear algunos datos de prueba
        // Nota: Esto requeriría tener dueños también, por simplicidad se omite
        // En un escenario real, esto se haría en un seeder separado
    }
}