using System.Net;
using System.Net.Http.Json;
using Api.Tests.Contracts;
using Api.Tests.Factories;
using NUnit.Framework;
using Shouldly;

namespace Api.Tests;

[TestFixture]
public class EliminarUsuarioTests : IntegrationTestBase
{
    [Test]
    public async Task EliminarUsuario_DebeRetornarNoContentSiUsuarioExiste()
    {
        var usuarioCreado = await RegistrarUsuario();

        var response = await Client.DeleteAsync($"/api/usuarios/{usuarioCreado.Id}");

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
    }

    [Test]
    public async Task EliminarUsuario_DebeOcultarUsuarioAlObtenerPorId()
    {
        var usuarioCreado = await RegistrarUsuario();

        await Client.DeleteAsync($"/api/usuarios/{usuarioCreado.Id}");
        var response = await Client.GetAsync($"/api/usuarios/{usuarioCreado.Id}");

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Test]
    public async Task EliminarUsuario_DebeOcultarUsuarioEnListaPaginada()
    {
        var primerUsuario = await RegistrarUsuario();
        var segundoUsuario = await RegistrarUsuario();

        await Client.DeleteAsync($"/api/usuarios/{primerUsuario.Id}");
        var response = await Client.GetFromJsonAsync<PaginatedListResponse<UsuarioResponse>>("/api/usuarios?pagina=1&tamanoPagina=10");

        response.ShouldNotBeNull();
        response.TotalRegistros.ShouldBe(1);
        response.Items.ShouldContain(usuario => usuario.Id == segundoUsuario.Id);
        response.Items.ShouldNotContain(usuario => usuario.Id == primerUsuario.Id);
    }

    [Test]
    public async Task EliminarUsuario_DebeRetornarNotFoundSiUsuarioNoExiste()
    {
        var response = await Client.DeleteAsync($"/api/usuarios/{Guid.NewGuid()}");

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Test]
    public async Task EliminarUsuario_DebeLanzarExcepcionSiIdEsVacio()
    {
        var response = await Client.DeleteAsync($"/api/usuarios/{Guid.Empty}");

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Test]
    public async Task EliminarUsuario_DebeRetornarNotFoundSiSeEliminaDosVeces()
    {
        var usuarioCreado = await RegistrarUsuario();

        var primeraRespuesta = await Client.DeleteAsync($"/api/usuarios/{usuarioCreado.Id}");
        var segundaRespuesta = await Client.DeleteAsync($"/api/usuarios/{usuarioCreado.Id}");

        primeraRespuesta.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        segundaRespuesta.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Test]
    public async Task EliminarUsuario_NoDebePermitirActualizarUsuarioEliminado()
    {
        var usuarioCreado = await RegistrarUsuario();
        var actualizacion = UsuarioRequestFactory.CrearActualizacionValida();

        await Client.DeleteAsync($"/api/usuarios/{usuarioCreado.Id}");
        var response = await Client.PutAsJsonAsync($"/api/usuarios/{usuarioCreado.Id}", actualizacion);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    private async Task<UsuarioResponse> RegistrarUsuario()
    {
        var usuario = UsuarioRequestFactory.CrearRegistroValido();
        var registro = await Client.PostAsJsonAsync("/api/usuarios", usuario);
        var usuarioCreado = await registro.Content.ReadFromJsonAsync<UsuarioResponse>();

        registro.StatusCode.ShouldBe(HttpStatusCode.Created);
        usuarioCreado.ShouldNotBeNull();

        return usuarioCreado;
    }
}
