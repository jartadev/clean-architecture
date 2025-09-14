using VeterinaryClinic.Domain.Enums;
using VeterinaryClinic.Domain.ValueObjects;

namespace VeterinaryClinic.Domain.Entities;

/// <summary>
/// Entidad Pet que representa una mascota en el sistema.
/// Demuestra los principios de Clean Architecture:
/// - Sin dependencias externas (sin atributos de EF, JSON, etc.)
/// - Encapsula reglas de negocio
/// - Estado inmutable desde el exterior
/// - Métodos que expresan el lenguaje del negocio
/// </summary>
public class Pet
{
    // Propiedades privadas para mantener encapsulamiento
    private readonly List<string> _vaccinations;
    private readonly List<string> _medicalHistory;

    public PetId Id { get; private set; }
    public string Name { get; private set; }
    public Species Species { get; private set; }
    public string? Breed { get; private set; }
    public DateTime DateOfBirth { get; private set; }
    public OwnerId OwnerId { get; private set; }
    public DateTime RegistrationDate { get; private set; }
    public bool IsActive { get; private set; }
    
    // Propiedades calculadas (reglas de negocio)
    public int AgeInMonths => (int)((DateTime.UtcNow - DateOfBirth).TotalDays / 30.44);
    public bool IsYoung => AgeInMonths < 12;
    public bool IsSenior => AgeInMonths > (Species == Species.Dog ? 84 : 96); // 7 años perros, 8 años gatos

    // Colecciones readonly para el exterior
    public IReadOnlyList<string> Vaccinations => _vaccinations.AsReadOnly();
    public IReadOnlyList<string> MedicalHistory => _medicalHistory.AsReadOnly();

    // Constructor privado para forzar el uso del factory method
    private Pet(
        PetId id, 
        string name, 
        Species species, 
        DateTime dateOfBirth, 
        OwnerId ownerId,
        string? breed = null)
    {
        Id = id;
        Name = name;
        Species = species;
        Breed = breed;
        DateOfBirth = dateOfBirth;
        OwnerId = ownerId;
        RegistrationDate = DateTime.UtcNow;
        IsActive = true;
        _vaccinations = new List<string>();
        _medicalHistory = new List<string>();
    }

    /// <summary>
    /// Factory method para crear una nueva mascota.
    /// Encapsula las reglas de validación y creación.
    /// </summary>
    public static Pet Create(
        string name,
        Species species,
        DateTime dateOfBirth,
        OwnerId ownerId,
        string? breed = null)
    {
        // Validaciones de negocio
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Pet name cannot be empty", nameof(name));
        
        if (name.Length < 2 || name.Length > 50)
            throw new ArgumentException("Pet name must be between 2 and 50 characters", nameof(name));
        
        if (dateOfBirth > DateTime.UtcNow)
            throw new ArgumentException("Date of birth cannot be in the future", nameof(dateOfBirth));
        
        if (dateOfBirth < DateTime.UtcNow.AddYears(-30))
            throw new ArgumentException("Pet cannot be older than 30 years", nameof(dateOfBirth));

        return new Pet(PetId.Create(), name.Trim(), species, dateOfBirth, ownerId, breed?.Trim());
    }

    /// <summary>
    /// Factory method para reconstruir desde persistencia.
    /// Usado por los repositorios para reconstruir entidades.
    /// </summary>
    public static Pet Restore(
        PetId id,
        string name,
        Species species,
        DateTime dateOfBirth,
        OwnerId ownerId,
        DateTime registrationDate,
        bool isActive,
        string? breed = null,
        List<string>? vaccinations = null,
        List<string>? medicalHistory = null)
    {
        var pet = new Pet(id, name, species, dateOfBirth, ownerId, breed)
        {
            RegistrationDate = registrationDate,
            IsActive = isActive
        };

        if (vaccinations != null)
            pet._vaccinations.AddRange(vaccinations);
        
        if (medicalHistory != null)
            pet._medicalHistory.AddRange(medicalHistory);

        return pet;
    }

    /// <summary>
    /// Regla de negocio: determina si la mascota puede ser vacunada.
    /// </summary>
    public bool CanBeVaccinated()
    {
        if (!IsActive) return false;
        if (AgeInMonths < 2) return false; // Muy joven para vacunar
        return true;
    }

    /// <summary>
    /// Regla de negocio: agregar vacunación con validaciones.
    /// </summary>
    public void AddVaccination(string vaccineName, DateTime administrationDate)
    {
        if (!CanBeVaccinated())
            throw new InvalidOperationException("Pet cannot be vaccinated at this time");
        
        if (string.IsNullOrWhiteSpace(vaccineName))
            throw new ArgumentException("Vaccine name cannot be empty");
        
        if (administrationDate > DateTime.UtcNow)
            throw new ArgumentException("Administration date cannot be in the future");

        var vaccinationRecord = $"{vaccineName} - {administrationDate:yyyy-MM-dd}";
        _vaccinations.Add(vaccinationRecord);
    }

    /// <summary>
    /// Regla de negocio: agregar entrada al historial médico.
    /// </summary>
    public void AddMedicalEntry(string entry)
    {
        if (string.IsNullOrWhiteSpace(entry))
            throw new ArgumentException("Medical entry cannot be empty");

        var medicalEntry = $"{DateTime.UtcNow:yyyy-MM-dd HH:mm} - {entry}";
        _medicalHistory.Add(medicalEntry);
    }

    /// <summary>
    /// Regla de negocio: determinar si requiere atención de urgencia.
    /// </summary>
    public bool RequiresEmergencyCare(string symptoms)
    {
        if (!IsActive) return false;
        
        var emergencyKeywords = new[] { "sangre", "vómito", "diarrea severa", "convulsión", "fractura" };
        return emergencyKeywords.Any(keyword => 
            symptoms.Contains(keyword, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Cambiar información básica con validaciones.
    /// </summary>
    public void UpdateInformation(string name, string? breed = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Pet name cannot be empty");
        
        if (name.Length < 2 || name.Length > 50)
            throw new ArgumentException("Pet name must be between 2 and 50 characters");

        Name = name.Trim();
        Breed = breed?.Trim();
    }

    /// <summary>
    /// Marcar como inactiva (no eliminar, preservar historial).
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
    }

    /// <summary>
    /// Reactivar mascota.
    /// </summary>
    public void Reactivate()
    {
        IsActive = true;
    }

    public override string ToString() => $"{Name} ({Species}) - {AgeInMonths} months";
}