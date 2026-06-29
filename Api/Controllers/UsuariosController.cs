using Api.Application.Features.Usuarios.CreateUsuario;
using Api.Application.Features.Usuarios.GetUsuario;
using Api.Application.Features.Usuarios.GetUsuarios;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

public class UsuariosController : ApiControllerBase
{
    [HttpPost]
    public async Task<ActionResult<CreateUsuarioResponse>> Create(CreateUsuarioCommand command)
    {
        var result = await Mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GetUsuarioResponse>> GetById(Guid id)
    {
        var result = await Mediator.Send(new GetUsuarioQuery(id));
        if (result == null)
        {
            return NotFound();
        }
        return Ok(result);
    }

    [HttpGet]
    public async Task<ActionResult<List<GetUsuariosResponse>>> GetAll()
    {
        var result = await Mediator.Send(new GetUsuariosQuery());
        return Ok(result);
    }
}
