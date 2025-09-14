using System.Collections.Concurrent;
using VeterinaryClinic.Application.Interfaces.Repositories;
using VeterinaryClinic.Domain.Entities;
using VeterinaryClinic.Domain.ValueObjects;

namespace VeterinaryClinic.Infrastructure.Repositories.InMemory;

/// <summary>
/// Implementación en memoria del repositorio de dueños.
/// Demuestra las mismas características que InMemoryPetRepository.
/// </summary>
public class InMemoryOwnerRepository : IOwnerRepository
{
    private readonly ConcurrentDictionary<Guid, Owner> _owners = new();

    public Task<Owner?> GetByIdAsync(OwnerId id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        _owners.TryGetValue(id.Value, out var owner);
        return Task.FromResult(owner);
    }

    public Task<Owner?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        var owner = _owners.Values
            .FirstOrDefault(o => o.Email.Value.Equals(email.Value, StringComparison.OrdinalIgnoreCase));
            
        return Task.FromResult(owner);
    }

    public Task<IEnumerable<Owner>> SearchByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        if (string.IsNullOrWhiteSpace(name))
            return Task.FromResult(Enumerable.Empty<Owner>());

        var owners = _owners.Values
            .Where(owner => 
                owner.FullName.Contains(name, StringComparison.OrdinalIgnoreCase) ||
                owner.FirstName.Contains(name, StringComparison.OrdinalIgnoreCase) ||
                owner.LastName.Contains(name, StringComparison.OrdinalIgnoreCase))
            .ToList();
            
        return Task.FromResult<IEnumerable<Owner>>(owners);
    }

    public Task<IEnumerable<Owner>> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        var activeOwners = _owners.Values
            .Where(owner => owner.IsActive)
            .ToList();
            
        return Task.FromResult<IEnumerable<Owner>>(activeOwners);
    }

    public Task<IEnumerable<Owner>> GetWithMultiplePetsAsync(int minimumPets = 2, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        var owners = _owners.Values
            .Where(owner => owner.IsActive && owner.PetIds.Count >= minimumPets)
            .ToList();
            
        return Task.FromResult<IEnumerable<Owner>>(owners);
    }

    public Task SaveAsync(Owner owner, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        if (owner == null)
            throw new ArgumentNullException(nameof(owner));

        _owners.AddOrUpdate(owner.Id.Value, owner, (key, oldValue) => owner);
        
        return Task.CompletedTask;
    }

    public Task<bool> ExistsAsync(OwnerId id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        var exists = _owners.ContainsKey(id.Value);
        return Task.FromResult(exists);
    }

    public Task<bool> EmailExistsAsync(Email email, OwnerId? excludeId = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        var exists = _owners.Values
            .Where(owner => excludeId == null || owner.Id != excludeId.Value)
            .Any(owner => owner.Email.Value.Equals(email.Value, StringComparison.OrdinalIgnoreCase));
            
        return Task.FromResult(exists);
    }

    public Task<int> CountActiveAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        var count = _owners.Values.Count(owner => owner.IsActive);
        return Task.FromResult(count);
    }

    public Task DeleteAsync(OwnerId id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        _owners.TryRemove(id.Value, out _);
        return Task.CompletedTask;
    }

    // Métodos auxiliares para testing y desarrollo

    public void Clear()
    {
        _owners.Clear();
    }

    public int Count => _owners.Count;

    public IEnumerable<Owner> GetAll() => _owners.Values.ToList();

    public void SeedWithTestData()
    {
        if (_owners.Any()) return;

        var testOwners = new[]
        {
            Owner.Create(
                "Juan", 
                "Pérez", 
                "juan.perez@email.com", 
                "1234567890", 
                "Calle Principal 123"),
            Owner.Create(
                "María", 
                "García", 
                "maria.garcia@email.com", 
                "0987654321", 
                "Avenida Secundaria 456"),
            Owner.Create(
                "Carlos", 
                "López", 
                "carlos.lopez@email.com", 
                "1122334455", 
                "Calle Tercera 789")
        };

        foreach (var owner in testOwners)
        {
            _owners.TryAdd(owner.Id.Value, owner);
        }
    }
}