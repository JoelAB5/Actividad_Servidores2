using Api.Tests.Contracts;
using Bogus;

namespace Api.Tests.Factories;

public static class UsuarioRequestFactory
{
    private static readonly Faker Faker = new("es");

    public static RegistrarUsuarioRequest CrearRegistroValido()
    {
        return new RegistrarUsuarioRequest(
            Faker.Name.FirstName(),
            Faker.Name.LastName(),
            Faker.Internet.Email().ToLowerInvariant());
    }

    public static RegistrarUsuarioRequest CrearRegistroValido(string email)
    {
        return CrearRegistroValido() with
        {
            Email = email
        };
    }

    public static ActualizarUsuarioRequest CrearActualizacionValida()
    {
        return new ActualizarUsuarioRequest(
            Faker.Name.FirstName(),
            Faker.Name.LastName(),
            Faker.Internet.Email().ToLowerInvariant());
    }

    public static ActualizarUsuarioRequest CrearActualizacionValida(string email)
    {
        return CrearActualizacionValida() with
        {
            Email = email
        };
    }

    public static RegistrarUsuarioRequest CrearRegistroConEmailInvalido()
    {
        return CrearRegistroValido() with
        {
            Email = "correo-invalido"
        };
    }

    public static RegistrarUsuarioRequest CrearRegistroConEmailVacio()
    {
        return CrearRegistroValido() with
        {
            Email = string.Empty
        };
    }

    public static RegistrarUsuarioRequest CrearRegistroConNombreVacio()
    {
        return CrearRegistroValido() with
        {
            Nombre = string.Empty
        };
    }

    public static RegistrarUsuarioRequest CrearRegistroConApellidoVacio()
    {
        return CrearRegistroValido() with
        {
            Apellido = string.Empty
        };
    }

    public static RegistrarUsuarioRequest CrearRegistroConNombreLargo()
    {
        return CrearRegistroValido() with
        {
            Nombre = new string('A', 101)
        };
    }

    public static RegistrarUsuarioRequest CrearRegistroConNombreEnLimite()
    {
        return CrearRegistroValido() with
        {
            Nombre = new string('A', 100)
        };
    }

    public static RegistrarUsuarioRequest CrearRegistroConApellidoLargo()
    {
        return CrearRegistroValido() with
        {
            Apellido = new string('B', 101)
        };
    }

    public static ActualizarUsuarioRequest CrearActualizacionConEmailInvalido()
    {
        return CrearActualizacionValida() with
        {
            Email = "correo-invalido"
        };
    }

    public static ActualizarUsuarioRequest CrearActualizacionConNombreVacio()
    {
        return CrearActualizacionValida() with
        {
            Nombre = string.Empty
        };
    }

    public static ActualizarUsuarioRequest CrearActualizacionConApellidoVacio()
    {
        return CrearActualizacionValida() with
        {
            Apellido = string.Empty
        };
    }

    public static ActualizarUsuarioRequest CrearActualizacionConNombreLargo()
    {
        return CrearActualizacionValida() with
        {
            Nombre = new string('A', 101)
        };
    }

    public static RegistrarUsuarioRequest CrearRegistroConEmailEnMayusculas(string email)
    {
        return CrearRegistroValido() with
        {
            Email = email.ToUpperInvariant()
        };
    }

    public static IReadOnlyList<RegistrarUsuarioRequest> CrearRegistrosValidos(int cantidad)
    {
        return Enumerable.Range(0, cantidad)
            .Select(_ => CrearRegistroValido())
            .ToList();
    }
}

