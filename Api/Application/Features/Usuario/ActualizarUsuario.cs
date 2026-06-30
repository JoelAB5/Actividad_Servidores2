using Api.Domain.ValueObjects;
using Api.Infrastructure.Data;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Application.Features.Usuario;

[ApiController]
[Route("api/usuarios")]
public class ActualizarUsuarioController : ControllerBase
{
    private readonly ISender _sender;

    public ActualizarUsuarioController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<UsuarioDto>> Actualizar(Guid id, ActualizarUsuarioRequest request)
    {
        var result = await _sender.Send(new ActualizarUsuarioCommand(
            id,
            request.Nombre,
            request.Apellido,
            request.Email));

        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }
}

public record ActualizarUsuarioRequest(
    string Nombre,
    string Apellido,
    string Email);

public record ActualizarUsuarioCommand(
    Guid Id,
    string Nombre,
    string Apellido,
    string Email) : IRequest<UsuarioDto?>;

public class ActualizarUsuarioValidator : AbstractValidator<ActualizarUsuarioCommand>
{
    public ActualizarUsuarioValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("El identificador del usuario es obligatorio.");

        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(100).WithMessage("El nombre no debe exceder 100 caracteres.");

        RuleFor(x => x.Apellido)
            .NotEmpty().WithMessage("El apellido es obligatorio.")
            .MaximumLength(100).WithMessage("El apellido no debe exceder 100 caracteres.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El correo electronico es obligatorio.")
            .EmailAddress().WithMessage("El formato del correo electronico no es valido.")
            .MaximumLength(256).WithMessage("El correo no debe exceder 256 caracteres.");
    }
}

public class ActualizarUsuarioCommandHandler : IRequestHandler<ActualizarUsuarioCommand, UsuarioDto?>
{
    private readonly ApplicationDbContext _context;

    public ActualizarUsuarioCommandHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<UsuarioDto?> Handle(ActualizarUsuarioCommand request, CancellationToken cancellationToken)
    {
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(usuario => usuario.Id == request.Id, cancellationToken);

        if (usuario is null)
        {
            return null;
        }

        var email = Email.From(request.Email);
        var existeEmail = await _context.Usuarios
            .AnyAsync(usuario => usuario.Id != request.Id && usuario.Email == email, cancellationToken);

        if (existeEmail)
        {
            throw new ValidationException(new[]
            {
                new FluentValidation.Results.ValidationFailure("Email", "El correo electronico ya esta registrado.")
            });
        }

        usuario.UpdateDetails(request.Nombre, request.Apellido);
        usuario.UpdateEmail(email);

        await _context.SaveChangesAsync(cancellationToken);

        return new UsuarioDto(
            usuario.Id,
            usuario.Nombre,
            usuario.Apellido);
    }
}
