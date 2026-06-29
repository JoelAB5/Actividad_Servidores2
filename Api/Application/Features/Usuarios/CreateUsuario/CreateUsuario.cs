using Api.Application.Common.Interfaces;
using Api.Domain.Entities;
using Api.Domain.ValueObjects;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Api.Application.Features.Usuarios.CreateUsuario;

// 1. Command
public record CreateUsuarioCommand(
    string Nombre,
    string Apellido,
    string Email) : IRequest<CreateUsuarioResponse>;

// 2. Response DTO
public record CreateUsuarioResponse(
    Guid Id,
    string Nombre,
    string Apellido,
    string Email);

// 3. Validator (FluentValidation)
public class CreateUsuarioValidator : AbstractValidator<CreateUsuarioCommand>
{
    public CreateUsuarioValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(100).WithMessage("El nombre no debe exceder 100 caracteres.");

        RuleFor(x => x.Apellido)
            .NotEmpty().WithMessage("El apellido es obligatorio.")
            .MaximumLength(100).WithMessage("El apellido no debe exceder 100 caracteres.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El correo electrónico es obligatorio.")
            .EmailAddress().WithMessage("El formato del correo electrónico no es válido.")
            .MaximumLength(256).WithMessage("El correo no debe exceder 256 caracteres.");
    }
}

// 4. Handler
public class CreateUsuarioCommandHandler : IRequestHandler<CreateUsuarioCommand, CreateUsuarioResponse>
{
    private readonly IApplicationDbContext _context;

    public CreateUsuarioCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CreateUsuarioResponse> Handle(CreateUsuarioCommand request, CancellationToken cancellationToken)
    {
        // Normalizar correo para buscar duplicados
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var emailExists = await _context.Usuarios
            .AnyAsync(u => u.Email == Email.From(normalizedEmail), cancellationToken);

        if (emailExists)
        {
            throw new ValidationException(new[]
            {
                new FluentValidation.Results.ValidationFailure("Email", $"El correo electrónico '{request.Email}' ya está registrado.")
            });
        }

        // Crear la entidad Usuario usando el objeto de valor Email de Vogen
        var email = Email.From(request.Email);
        var usuario = new Usuario(request.Nombre, request.Apellido, email);

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync(cancellationToken);

        return new CreateUsuarioResponse(
            usuario.Id,
            usuario.Nombre,
            usuario.Apellido,
            usuario.Email.Value);
    }
}
