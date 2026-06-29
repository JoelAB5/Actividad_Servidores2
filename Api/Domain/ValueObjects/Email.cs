using System.Text.RegularExpressions;
using Api.Domain.Common;

namespace Api.Domain.ValueObjects;

public class Email : ValueObject
{
    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public string Value { get; }

    private Email() // Requerido por EF Core
    {
        Value = string.Empty;
    }

    public Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("El correo electrónico no puede estar vacío.", nameof(value));
        }

        var normalizedValue = value.Trim().ToLowerInvariant();

        if (!EmailRegex.IsMatch(normalizedValue))
        {
            throw new ArgumentException("El formato del correo electrónico no es válido.", nameof(value));
        }

        Value = normalizedValue;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;

    // Conversión implícita/explícita para conveniencia
    public static implicit operator string(Email email) => email.Value;
    public static explicit operator Email(string email) => new(email);
}
