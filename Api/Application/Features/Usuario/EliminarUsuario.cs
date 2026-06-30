using Api.Infrastructure.Data;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Application.Features.Usuario;

[ApiController]
[Route("api/usuarios")]
public class EliminarUsuarioController : ControllerBase
{
    private readonly ISender _sender;

    public EliminarUsuarioController(ISender sender)
    {
        _sender = sender;
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Eliminar(Guid id)
    {
        var result = await _sender.Send(new EliminarUsuarioCommand(id));

        if (!result)
        {
            return NotFound();
        }

        return NoContent();
    }
}

public record EliminarUsuarioCommand(Guid Id) : IRequest<bool>;

public class EliminarUsuarioValidator : AbstractValidator<EliminarUsuarioCommand>
{
    public EliminarUsuarioValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("El identificador del usuario es obligatorio.");
    }
}

public class EliminarUsuarioCommandHandler : IRequestHandler<EliminarUsuarioCommand, bool>
{
    private readonly ApplicationDbContext _context;

    public EliminarUsuarioCommandHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(EliminarUsuarioCommand request, CancellationToken cancellationToken)
    {
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(usuario => usuario.Id == request.Id, cancellationToken);

        if (usuario is null)
        {
            return false;
        }

        usuario.SoftDelete();

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
