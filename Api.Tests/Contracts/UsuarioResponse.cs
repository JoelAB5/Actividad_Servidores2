namespace Api.Tests.Contracts;

public sealed record UsuarioResponse(
    Guid Id,
    string Nombre,
    string Apellido);

