using Api.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Api.Application.Features.Usuarios.GetUsuarios;

// 1. Query
public record GetUsuariosQuery : IRequest<List<GetUsuariosResponse>>;

// 2. Response DTO
public record GetUsuariosResponse(
    Guid Id,
    string Nombre,
    string Apellido,
    string Email);

// 3. Handler
public class GetUsuariosQueryHandler : IRequestHandler<GetUsuariosQuery, List<GetUsuariosResponse>>
{
    private readonly IApplicationDbContext _context;

    public GetUsuariosQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<GetUsuariosResponse>> Handle(GetUsuariosQuery request, CancellationToken cancellationToken)
    {
        return await _context.Usuarios
            .AsNoTracking()
            .Select(usuario => new GetUsuariosResponse(
                usuario.Id,
                usuario.Nombre,
                usuario.Apellido,
                usuario.Email.Value))
            .ToListAsync(cancellationToken);
    }
}
