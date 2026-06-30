using Api.Domain.ValueObjects;
using Api.Infrastructure.Data;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Application.Features.Usuario;

[ApiController]
[Route("api/usuarios")]
public class RegistrarUsuarioController : ControllerBase
{
    private readonly ISender _sender;

    public RegistrarUsuarioController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<ActionResult<UsuarioDto>> Registrar(RegistrarUsuarioCommand command)
    {
        var result = await _sender.Send(command);
        return Created("api/usuarios", result);
    }
}

public record RegistrarUsuarioCommand(
    string Nombre,
    string Apellido,
    string Email) : IRequest<UsuarioDto>;

public class RegistrarUsuarioValidator : AbstractValidator<RegistrarUsuarioCommand>
{
    public RegistrarUsuarioValidator()
    {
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

public class RegistrarUsuarioCommandHandler : IRequestHandler<RegistrarUsuarioCommand, UsuarioDto>
{
    private readonly ApplicationDbContext _context;

    public RegistrarUsuarioCommandHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<UsuarioDto> Handle(RegistrarUsuarioCommand request, CancellationToken cancellationToken)
    {
        var email = Email.From(request.Email);
        var existeEmail = await _context.Usuarios
            .AnyAsync(usuario => usuario.Email == email, cancellationToken);

        if (existeEmail)
        {
            throw new ValidationException(new[]
            {
                new FluentValidation.Results.ValidationFailure("Email", "El correo electronico ya esta registrado.")
            });
        }

        var usuario = new Api.Domain.Entities.Usuario(request.Nombre, request.Apellido, email);

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync(cancellationToken);

        return new UsuarioDto(
            usuario.Id,
            usuario.Nombre,
            usuario.Apellido);
    }
}
