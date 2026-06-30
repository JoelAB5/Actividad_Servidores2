using System.Net;
using System.Net.Http.Json;
using Api.Tests.Contracts;
using Api.Tests.Factories;
using NUnit.Framework;
using Shouldly;

namespace Api.Tests;

[TestFixture]
public class ObtenerUsuarioTests : IntegrationTestBase
{
    [Test]
    public async Task ObtenerUsuario_DebeRetornarHttpOkSiUsuarioExiste()
    {
        var usuario = UsuarioRequestFactory.CrearRegistroValido();
        var registro = await Client.PostAsJsonAsync("/api/usuarios", usuario);
        var usuarioCreado = await registro.Content.ReadFromJsonAsync<UsuarioResponse>();

        var response = await Client.GetAsync($"/api/usuarios/{usuarioCreado!.Id}");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Test]
    public async Task ObtenerUsuario_DebeRetornarUsuarioPorId()
    {
        var usuario = UsuarioRequestFactory.CrearRegistroValido();
        var registro = await Client.PostAsJsonAsync("/api/usuarios", usuario);
        var usuarioCreado = await registro.Content.ReadFromJsonAsync<UsuarioResponse>();

        var response = await Client.GetFromJsonAsync<UsuarioResponse>($"/api/usuarios/{usuarioCreado!.Id}");

        response.ShouldNotBeNull();
        response.Id.ShouldBe(usuarioCreado.Id);
        response.Nombre.ShouldBe(usuario.Nombre);
        response.Apellido.ShouldBe(usuario.Apellido);
    }

    [Test]
    public async Task ObtenerUsuario_DebeRetornarNotFoundSiUsuarioNoExiste()
    {
        var response = await Client.GetAsync($"/api/usuarios/{Guid.NewGuid()}");

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Test]
    public async Task ObtenerUsuario_DebeLanzarExcepcionSiIdEsVacio()
    {
        var response = await Client.GetAsync($"/api/usuarios/{Guid.Empty}");

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }
}
