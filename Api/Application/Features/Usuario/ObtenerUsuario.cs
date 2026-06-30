using Api.Infrastructure.Data;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Application.Features.Usuario;

[ApiController]
[Route("api/usuarios")]
public class ObtenerUsuarioController : ControllerBase
{
    private readonly ISender _sender;

    public ObtenerUsuarioController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UsuarioDto>> GetById(Guid id)
    {
        var result = await _sender.Send(new ObtenerUsuarioQuery(id));

        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }
}

public record ObtenerUsuarioQuery(Guid Id) : IRequest<UsuarioDto?>;

public class ObtenerUsuarioValidator : AbstractValidator<ObtenerUsuarioQuery>
{
    public ObtenerUsuarioValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("El identificador del usuario es obligatorio.");
    }
}

public class ObtenerUsuarioQueryHandler : IRequestHandler<ObtenerUsuarioQuery, UsuarioDto?>
{
    private readonly ApplicationDbContext _context;

    public ObtenerUsuarioQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<UsuarioDto?> Handle(ObtenerUsuarioQuery request, CancellationToken cancellationToken)
    {
        return await _context.Usuarios
            .AsNoTracking()
            .Where(usuario => usuario.Id == request.Id)
            .Select(usuario => new UsuarioDto(
                usuario.Id,
                usuario.Nombre,
                usuario.Apellido))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
