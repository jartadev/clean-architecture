namespace VeterinaryClinic.Domain.ValueObjects;

/// <summary>
/// Value Object para el identificador de una mascota.
/// Encapsula la lógica de validación y garantiza que siempre sea válido.
/// Ejemplo de Strong Typing para evitar errores comunes de pasar IDs incorrectos.
/// </summary>
public readonly record struct PetId
{
    public Guid Value { get; }

    private PetId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("Pet ID cannot be empty", nameof(value));
        
        Value = value;
    }

    public static PetId Create() => new(Guid.NewGuid());
    
    public static PetId Create(Guid value) => new(value);
    
    public static PetId Create(string value) => new(Guid.Parse(value));

    public override string ToString() => Value.ToString();

    public static implicit operator Guid(PetId petId) => petId.Value;
}