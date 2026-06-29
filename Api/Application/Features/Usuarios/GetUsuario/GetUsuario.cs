using Api.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Api.Application.Features.Usuarios.GetUsuario;

// 1. Query
public record GetUsuarioQuery(Guid Id) : IRequest<GetUsuarioResponse?>;

// 2. Response DTO
public record GetUsuarioResponse(
    Guid Id,
    string Nombre,
    string Apellido,
    string Email);

// 3. Handler
public class GetUsuarioQueryHandler : IRequestHandler<GetUsuarioQuery, GetUsuarioResponse?>
{
    private readonly IApplicationDbContext _context;

    public GetUsuarioQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<GetUsuarioResponse?> Handle(GetUsuarioQuery request, CancellationToken cancellationToken)
    {
        var usuario = await _context.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);

        if (usuario == null)
            return null;

        return new GetUsuarioResponse(
            usuario.Id,
            usuario.Nombre,
            usuario.Apellido,
            usuario.Email.Value);
    }
}
