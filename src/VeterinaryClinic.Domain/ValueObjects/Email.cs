using System.Text.RegularExpressions;

namespace VeterinaryClinic.Domain.ValueObjects;

/// <summary>
/// Value Object para email que encapsula la validación.
/// Demuestra cómo las reglas de negocio se mantienen en el dominio,
/// no en capas externas como controllers o base de datos.
/// </summary>
public readonly record struct Email
{
    private static readonly Regex EmailRegex = new(
        @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public string Value { get; }

    private Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Email cannot be empty", nameof(value));
        
        if (!EmailRegex.IsMatch(value))
            throw new ArgumentException("Invalid email format", nameof(value));
        
        Value = value.Trim().ToLowerInvariant();
    }

    public static Email Create(string value) => new(value);

    public override string ToString() => Value;

    public static implicit operator string(Email email) => email.Value;
}