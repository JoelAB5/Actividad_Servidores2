using Api.Domain.Common;
using Api.Domain.ValueObjects;

namespace Api.Domain.Entities;

public class Usuario : Entity
{
    public string Nombre { get; private set; }
    public string Apellido { get; private set; }
    public Email Email { get; private set; }

    private Usuario() // Requerido por EF Core
    {
        Nombre = string.Empty;
        Apellido = string.Empty;
        Email = null!;
    }

    public Usuario(string nombre, string apellido, Email email)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre es obligatorio.", nameof(nombre));

        if (string.IsNullOrWhiteSpace(apellido))
            throw new ArgumentException("El apellido es obligatorio.", nameof(apellido));

        Nombre = nombre;
        Apellido = apellido;
        Email = email ?? throw new ArgumentNullException(nameof(email));
    }

    public void UpdateDetails(string nombre, string apellido)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre es obligatorio.", nameof(nombre));

        if (string.IsNullOrWhiteSpace(apellido))
            throw new ArgumentException("El apellido es obligatorio.", nameof(apellido));

        Nombre = nombre;
        Apellido = apellido;
    }

    public void UpdateEmail(Email email)
    {
        Email = email ?? throw new ArgumentNullException(nameof(email));
    }
}
