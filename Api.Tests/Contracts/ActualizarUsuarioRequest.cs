namespace Api.Tests.Contracts;

public sealed record ActualizarUsuarioRequest(
    string Nombre,
    string Apellido,
    string Email);
