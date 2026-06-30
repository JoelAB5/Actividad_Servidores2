using System.Net;
using System.Net.Http.Json;
using Api.Tests.Contracts;
using Api.Tests.Factories;
using NUnit.Framework;
using Shouldly;

namespace Api.Tests;

[TestFixture]
public class UsuarioFeaturesTests : IntegrationTestBase
{
    [Test]
    public async Task UsuarioFeatures_DebeRegistrarYObtenerUsuario()
    {
        var usuario = UsuarioRequestFactory.CrearRegistroValido();

        var registrarResponse = await Client.PostAsJsonAsync("/api/usuarios", usuario);
        var usuarioCreado = await registrarResponse.Content.ReadFromJsonAsync<UsuarioResponse>();
        var obtenerResponse = await Client.GetFromJsonAsync<PaginatedListResponse<UsuarioResponse>>("/api/usuarios?pagina=1&tamanoPagina=10");
        var obtenerPorIdResponse = await Client.GetFromJsonAsync<UsuarioResponse>($"/api/usuarios/{usuarioCreado!.Id}");

        registrarResponse.StatusCode.ShouldBe(HttpStatusCode.Created);
        obtenerResponse.ShouldNotBeNull();
        obtenerResponse.TotalRegistros.ShouldBe(1);
        obtenerPorIdResponse.ShouldNotBeNull();
        obtenerPorIdResponse.Id.ShouldBe(usuarioCreado.Id);
    }

    [Test]
    public async Task UsuarioFeatures_DebeRetornarBadRequestEnValidacionesDeCommandYQuery()
    {
        var registrarResponse = await Client.PostAsJsonAsync("/api/usuarios", UsuarioRequestFactory.CrearRegistroConEmailInvalido());
        var obtenerResponse = await Client.GetAsync("/api/usuarios?pagina=0&tamanoPagina=0");

        registrarResponse.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        obtenerResponse.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }
}
