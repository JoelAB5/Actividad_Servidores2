using System.Net;
using System.Net.Http.Json;
using Api.Tests.Contracts;
using Api.Tests.Factories;
using NUnit.Framework;
using Shouldly;

namespace Api.Tests;

[TestFixture]
public class RegistrarUsuarioTests : IntegrationTestBase
{
    [Test]
    public async Task RegistrarUsuario_DebeGuardarUsuarioEnBaseDeDatos()
    {
        var usuario = UsuarioRequestFactory.CrearRegistroValido();

        var response = await Client.PostAsJsonAsync("/api/usuarios", usuario);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);

        var usuarios = await Client.GetFromJsonAsync<PaginatedListResponse<UsuarioResponse>>("/api/usuarios?pagina=1&tamanoPagina=10");

        usuarios.ShouldNotBeNull();
        usuarios.TotalRegistros.ShouldBe(1);
        usuarios.Items[0].Nombre.ShouldBe(usuario.Nombre);
        usuarios.Items[0].Apellido.ShouldBe(usuario.Apellido);
    }

    [Test]
    public async Task RegistrarUsuario_DebeRetornarUsuarioCreado()
    {
        var usuario = UsuarioRequestFactory.CrearRegistroValido();

        var response = await Client.PostAsJsonAsync("/api/usuarios", usuario);
        var contenido = await response.Content.ReadFromJsonAsync<UsuarioResponse>();

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        contenido.ShouldNotBeNull();
        contenido.Id.ShouldNotBe(Guid.Empty);
        contenido.Nombre.ShouldBe(usuario.Nombre);
        contenido.Apellido.ShouldBe(usuario.Apellido);
    }

    [Test]
    public async Task RegistrarUsuario_DebeLanzarExcepcionSiEmailEsInvalido()
    {
        var usuario = UsuarioRequestFactory.CrearRegistroConEmailInvalido();

        var response = await Client.PostAsJsonAsync("/api/usuarios", usuario);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Test]
    public async Task RegistrarUsuario_DebeLanzarExcepcionSiEmailEstaVacio()
    {
        var usuario = UsuarioRequestFactory.CrearRegistroConEmailVacio();

        var response = await Client.PostAsJsonAsync("/api/usuarios", usuario);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Test]
    public async Task RegistrarUsuario_DebeLanzarExcepcionSiEmailYaExiste()
    {
        var usuario = UsuarioRequestFactory.CrearRegistroValido("duplicado@example.com");

        var primeraRespuesta = await Client.PostAsJsonAsync("/api/usuarios", usuario);
        var segundaRespuesta = await Client.PostAsJsonAsync("/api/usuarios", usuario);

        primeraRespuesta.StatusCode.ShouldBe(HttpStatusCode.Created);
        segundaRespuesta.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Test]
    public async Task RegistrarUsuario_DebeLanzarExcepcionSiEmailDuplicadoTieneMayusculas()
    {
        var email = "normalizado@example.com";
        var primerUsuario = UsuarioRequestFactory.CrearRegistroValido(email);
        var segundoUsuario = UsuarioRequestFactory.CrearRegistroConEmailEnMayusculas(email);

        var primeraRespuesta = await Client.PostAsJsonAsync("/api/usuarios", primerUsuario);
        var segundaRespuesta = await Client.PostAsJsonAsync("/api/usuarios", segundoUsuario);

        primeraRespuesta.StatusCode.ShouldBe(HttpStatusCode.Created);
        segundaRespuesta.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Test]
    public async Task RegistrarUsuario_DebeLanzarExcepcionSiNombreEstaVacio()
    {
        var usuario = UsuarioRequestFactory.CrearRegistroConNombreVacio();

        var response = await Client.PostAsJsonAsync("/api/usuarios", usuario);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Test]
    public async Task RegistrarUsuario_DebeLanzarExcepcionSiApellidoEstaVacio()
    {
        var usuario = UsuarioRequestFactory.CrearRegistroConApellidoVacio();

        var response = await Client.PostAsJsonAsync("/api/usuarios", usuario);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Test]
    public async Task RegistrarUsuario_DebeLanzarExcepcionSiNombreExcedeLongitudMaxima()
    {
        var usuario = UsuarioRequestFactory.CrearRegistroConNombreLargo();

        var response = await Client.PostAsJsonAsync("/api/usuarios", usuario);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Test]
    public async Task RegistrarUsuario_DebeLanzarExcepcionSiApellidoExcedeLongitudMaxima()
    {
        var usuario = UsuarioRequestFactory.CrearRegistroConApellidoLargo();

        var response = await Client.PostAsJsonAsync("/api/usuarios", usuario);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }
}
