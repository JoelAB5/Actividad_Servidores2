using System.Text.RegularExpressions;
using Vogen;

namespace Api.Domain.ValueObjects;

[ValueObject(typeof(string), conversions: Conversions.EfCoreValueConverter)]
public readonly partial struct Email
{
    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static string NormalizeInput(string input)
    {
        return input.Trim().ToLowerInvariant();
    }

    private static Validation Validate(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return Validation.Invalid("El correo electronico no puede estar vacio.");
        }

        if (!EmailRegex.IsMatch(input))
        {
            return Validation.Invalid("El formato del correo electronico no es valido.");
        }

        return Validation.Ok;
    }
}
