using VeterinaryClinic.Domain.ValueObjects;

namespace VeterinaryClinic.Domain.Entities;

/// <summary>
/// Entidad Owner que representa al dueño de las mascotas.
/// Demuestra:
/// - Encapsulamiento de reglas de negocio
/// - Uso de Value Objects
/// - Invariantes del dominio
/// - Operaciones que reflejan el lenguaje del negocio
/// </summary>
public class Owner
{
    private readonly List<PetId> _petIds;

    public OwnerId Id { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public Email Email { get; private set; }
    public string PhoneNumber { get; private set; }
    public string Address { get; private set; }
    public DateTime RegistrationDate { get; private set; }
    public bool IsActive { get; private set; }

    // Propiedades calculadas
    public string FullName => $"{FirstName} {LastName}";
    public IReadOnlyList<PetId> PetIds => _petIds.AsReadOnly();

    private Owner(
        OwnerId id,
        string firstName,
        string lastName,
        Email email,
        string phoneNumber,
        string address)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        Address = address;
        RegistrationDate = DateTime.UtcNow;
        IsActive = true;
        _petIds = new List<PetId>();
    }

    /// <summary>
    /// Factory method para crear un nuevo dueño.
    /// </summary>
    public static Owner Create(
        string firstName,
        string lastName,
        string email,
        string phoneNumber,
        string address)
    {
        // Validaciones de negocio
        ValidateName(firstName, nameof(firstName));
        ValidateName(lastName, nameof(lastName));
        ValidatePhoneNumber(phoneNumber);
        ValidateAddress(address);

        var emailVO = Email.Create(email);

        return new Owner(
            OwnerId.Create(), 
            firstName.Trim(), 
            lastName.Trim(), 
            emailVO,
            phoneNumber.Trim(), 
            address.Trim());
    }

    /// <summary>
    /// Factory method para restaurar desde persistencia.
    /// </summary>
    public static Owner Restore(
        OwnerId id,
        string firstName,
        string lastName,
        string email,
        string phoneNumber,
        string address,
        DateTime registrationDate,
        bool isActive,
        List<PetId>? petIds = null)
    {
        var owner = new Owner(id, firstName, lastName, Email.Create(email), phoneNumber, address)
        {
            RegistrationDate = registrationDate,
            IsActive = isActive
        };

        if (petIds != null)
            owner._petIds.AddRange(petIds);

        return owner;
    }

    /// <summary>
    /// Regla de negocio: agregar una mascota al dueño.
    /// </summary>
    public void AddPet(PetId petId)
    {
        if (!IsActive)
            throw new InvalidOperationException("Cannot add pets to inactive owner");

        if (_petIds.Contains(petId))
            return; // Ya está agregada

        const int maxPets = 10; // Regla de negocio: máximo 10 mascotas por dueño
        if (_petIds.Count >= maxPets)
            throw new InvalidOperationException($"Owner cannot have more than {maxPets} pets");

        _petIds.Add(petId);
    }

    /// <summary>
    /// Regla de negocio: remover una mascota del dueño.
    /// </summary>
    public void RemovePet(PetId petId)
    {
        _petIds.Remove(petId);
    }

    /// <summary>
    /// Regla de negocio: determinar si puede registrar más mascotas.
    /// </summary>
    public bool CanRegisterMorePets()
    {
        const int maxPets = 10;
        return IsActive && _petIds.Count < maxPets;
    }

    /// <summary>
    /// Actualizar información de contacto.
    /// </summary>
    public void UpdateContactInformation(
        string email,
        string phoneNumber,
        string address)
    {
        Email = Email.Create(email);
        ValidatePhoneNumber(phoneNumber);
        ValidateAddress(address);
        
        PhoneNumber = phoneNumber.Trim();
        Address = address.Trim();
    }

    /// <summary>
    /// Actualizar nombre.
    /// </summary>
    public void UpdateName(string firstName, string lastName)
    {
        ValidateName(firstName, nameof(firstName));
        ValidateName(lastName, nameof(lastName));
        
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
    }

    /// <summary>
    /// Desactivar dueño.
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
    }

    /// <summary>
    /// Reactivar dueño.
    /// </summary>
    public void Reactivate()
    {
        IsActive = true;
    }

    // Métodos de validación privados
    private static void ValidateName(string name, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException($"{parameterName} cannot be empty");
        
        if (name.Length < 2 || name.Length > 50)
            throw new ArgumentException($"{parameterName} must be between 2 and 50 characters");
        
        if (!name.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
            throw new ArgumentException($"{parameterName} can only contain letters and spaces");
    }

    private static void ValidatePhoneNumber(string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            throw new ArgumentException("Phone number cannot be empty");
        
        // Regla simple: al menos 10 dígitos
        var digitsOnly = new string(phoneNumber.Where(char.IsDigit).ToArray());
        if (digitsOnly.Length < 10)
            throw new ArgumentException("Phone number must have at least 10 digits");
    }

    private static void ValidateAddress(string address)
    {
        if (string.IsNullOrWhiteSpace(address))
            throw new ArgumentException("Address cannot be empty");
        
        if (address.Length < 10 || address.Length > 200)
            throw new ArgumentException("Address must be between 10 and 200 characters");
    }

    public override string ToString() => $"{FullName} ({Email}) - {_petIds.Count} pets";
}