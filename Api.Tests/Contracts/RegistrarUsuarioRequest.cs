namespace Api.Tests.Contracts;

public sealed record RegistrarUsuarioRequest(
    string Nombre,
    string Apellido,
    string Email);

