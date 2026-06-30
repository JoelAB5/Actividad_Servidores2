using Api.Infrastructure.Data;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Application.Features.Usuario;

[ApiController]
[Route("api/usuarios")]
public class ObtenerUsuariosController : ControllerBase
{
    private readonly ISender _sender;

    public ObtenerUsuariosController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<ActionResult<PaginatedList<UsuarioDto>>> GetAll(
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanoPagina = 10)
    {
        var result = await _sender.Send(new ObtenerUsuariosQuery(pagina, tamanoPagina));
        return Ok(result);
    }
}

public record ObtenerUsuariosQuery(
    int Pagina,
    int TamanoPagina) : IRequest<PaginatedList<UsuarioDto>>;

public record PaginatedList<T>(
    IReadOnlyList<T> Items,
    int Pagina,
    int TamanoPagina,
    int TotalRegistros,
    int TotalPaginas);

public record UsuarioDto(
    Guid Id,
    string Nombre,
    string Apellido);

public class ObtenerUsuariosValidator : AbstractValidator<ObtenerUsuariosQuery>
{
    public ObtenerUsuariosValidator()
    {
        RuleFor(x => x.Pagina)
            .GreaterThanOrEqualTo(1).WithMessage("La pagina debe ser mayor o igual a 1.");

        RuleFor(x => x.TamanoPagina)
            .InclusiveBetween(1, 100).WithMessage("El tamano de pagina debe estar entre 1 y 100.");
    }
}

public class ObtenerUsuariosQueryHandler : IRequestHandler<ObtenerUsuariosQuery, PaginatedList<UsuarioDto>>
{
    private readonly ApplicationDbContext _context;

    public ObtenerUsuariosQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PaginatedList<UsuarioDto>> Handle(ObtenerUsuariosQuery request, CancellationToken cancellationToken)
    {
        var totalRegistros = await _context.Usuarios.CountAsync(cancellationToken);
        var totalPaginas = (int)Math.Ceiling(totalRegistros / (double)request.TamanoPagina);

        var usuarios = await _context.Usuarios
            .AsNoTracking()
            .OrderBy(usuario => usuario.Nombre)
            .ThenBy(usuario => usuario.Apellido)
            .Skip((request.Pagina - 1) * request.TamanoPagina)
            .Take(request.TamanoPagina)
            .Select(usuario => new UsuarioDto(
                usuario.Id,
                usuario.Nombre,
                usuario.Apellido))
            .ToListAsync(cancellationToken);

        return new PaginatedList<UsuarioDto>(
            usuarios,
            request.Pagina,
            request.TamanoPagina,
            totalRegistros,
            totalPaginas);
    }
}
