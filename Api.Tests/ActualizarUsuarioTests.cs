using System.Net;
using System.Net.Http.Json;
using Api.Tests.Contracts;
using Api.Tests.Factories;
using NUnit.Framework;
using Shouldly;

namespace Api.Tests;

[TestFixture]
public class ActualizarUsuarioTests : IntegrationTestBase
{
    [Test]
    public async Task ActualizarUsuario_DebeActualizarUsuarioExistente()
    {
        var usuarioCreado = await RegistrarUsuario();
        var actualizacion = UsuarioRequestFactory.CrearActualizacionValida();

        var response = await Client.PutAsJsonAsync($"/api/usuarios/{usuarioCreado.Id}", actualizacion);
        var contenido = await response.Content.ReadFromJsonAsync<UsuarioResponse>();

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        contenido.ShouldNotBeNull();
        contenido.Id.ShouldBe(usuarioCreado.Id);
        contenido.Nombre.ShouldBe(actualizacion.Nombre);
        contenido.Apellido.ShouldBe(actualizacion.Apellido);
    }

    [Test]
    public async Task ActualizarUsuario_DebePersistirCambiosEnBaseDeDatos()
    {
        var usuarioCreado = await RegistrarUsuario();
        var actualizacion = UsuarioRequestFactory.CrearActualizacionValida();

        await Client.PutAsJsonAsync($"/api/usuarios/{usuarioCreado.Id}", actualizacion);
        var response = await Client.GetFromJsonAsync<UsuarioResponse>($"/api/usuarios/{usuarioCreado.Id}");

        response.ShouldNotBeNull();
        response.Nombre.ShouldBe(actualizacion.Nombre);
        response.Apellido.ShouldBe(actualizacion.Apellido);
    }

    [Test]
    public async Task ActualizarUsuario_DebeRetornarNotFoundSiUsuarioNoExiste()
    {
        var actualizacion = UsuarioRequestFactory.CrearActualizacionValida();

        var response = await Client.PutAsJsonAsync($"/api/usuarios/{Guid.NewGuid()}", actualizacion);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Test]
    public async Task ActualizarUsuario_DebeLanzarExcepcionSiIdEsVacio()
    {
        var actualizacion = UsuarioRequestFactory.CrearActualizacionValida();

        var response = await Client.PutAsJsonAsync($"/api/usuarios/{Guid.Empty}", actualizacion);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Test]
    public async Task ActualizarUsuario_DebeLanzarExcepcionSiEmailEsInvalido()
    {
        var usuarioCreado = await RegistrarUsuario();
        var actualizacion = UsuarioRequestFactory.CrearActualizacionConEmailInvalido();

        var response = await Client.PutAsJsonAsync($"/api/usuarios/{usuarioCreado.Id}", actualizacion);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Test]
    public async Task ActualizarUsuario_DebeLanzarExcepcionSiNombreEstaVacio()
    {
        var usuarioCreado = await RegistrarUsuario();
        var actualizacion = UsuarioRequestFactory.CrearActualizacionConNombreVacio();

        var response = await Client.PutAsJsonAsync($"/api/usuarios/{usuarioCreado.Id}", actualizacion);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Test]
    public async Task ActualizarUsuario_DebeLanzarExcepcionSiApellidoEstaVacio()
    {
        var usuarioCreado = await RegistrarUsuario();
        var actualizacion = UsuarioRequestFactory.CrearActualizacionConApellidoVacio();

        var response = await Client.PutAsJsonAsync($"/api/usuarios/{usuarioCreado.Id}", actualizacion);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Test]
    public async Task ActualizarUsuario_DebeLanzarExcepcionSiNombreExcedeLongitudMaxima()
    {
        var usuarioCreado = await RegistrarUsuario();
        var actualizacion = UsuarioRequestFactory.CrearActualizacionConNombreLargo();

        var response = await Client.PutAsJsonAsync($"/api/usuarios/{usuarioCreado.Id}", actualizacion);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Test]
    public async Task ActualizarUsuario_DebeLanzarExcepcionSiEmailYaExisteEnOtroUsuario()
    {
        var primerUsuario = UsuarioRequestFactory.CrearRegistroValido("primero@example.com");
        var segundoUsuario = UsuarioRequestFactory.CrearRegistroValido("segundo@example.com");
        var primerUsuarioCreado = await RegistrarUsuario(primerUsuario);
        await RegistrarUsuario(segundoUsuario);
        var actualizacion = UsuarioRequestFactory.CrearActualizacionValida(segundoUsuario.Email);

        var response = await Client.PutAsJsonAsync($"/api/usuarios/{primerUsuarioCreado.Id}", actualizacion);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Test]
    public async Task ActualizarUsuario_DebePermitirMantenerElMismoEmail()
    {
        var usuario = UsuarioRequestFactory.CrearRegistroValido("mismo@example.com");
        var usuarioCreado = await RegistrarUsuario(usuario);
        var actualizacion = UsuarioRequestFactory.CrearActualizacionValida(usuario.Email);

        var response = await Client.PutAsJsonAsync($"/api/usuarios/{usuarioCreado.Id}", actualizacion);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    private async Task<UsuarioResponse> RegistrarUsuario(RegistrarUsuarioRequest? request = null)
    {
        var usuario = request ?? UsuarioRequestFactory.CrearRegistroValido();
        var registro = await Client.PostAsJsonAsync("/api/usuarios", usuario);
        var usuarioCreado = await registro.Content.ReadFromJsonAsync<UsuarioResponse>();

        registro.StatusCode.ShouldBe(HttpStatusCode.Created);
        usuarioCreado.ShouldNotBeNull();

        return usuarioCreado;
    }
}
