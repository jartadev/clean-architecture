namespace VeterinaryClinic.Domain.ValueObjects;

/// <summary>
/// Value Object para el identificador de un dueño.
/// Demuestra el patrón de Strong Typing en Clean Architecture.
/// </summary>
public readonly record struct OwnerId
{
    public Guid Value { get; }

    private OwnerId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("Owner ID cannot be empty", nameof(value));
        
        Value = value;
    }

    public static OwnerId Create() => new(Guid.NewGuid());
    
    public static OwnerId Create(Guid value) => new(value);
    
    public static OwnerId Create(string value) => new(Guid.Parse(value));

    public override string ToString() => Value.ToString();

    public static implicit operator Guid(OwnerId ownerId) => ownerId.Value;
}