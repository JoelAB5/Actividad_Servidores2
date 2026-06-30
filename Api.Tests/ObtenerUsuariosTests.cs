using System.Net;
using System.Net.Http.Json;
using Api.Tests.Contracts;
using Api.Tests.Factories;
using NUnit.Framework;
using Shouldly;

namespace Api.Tests;

[TestFixture]
public class ObtenerUsuariosTests : IntegrationTestBase
{
    [Test]
    public async Task ObtenerUsuarios_Controller_DebeRetornarHttpOk()
    {
        var response = await Client.GetAsync("/api/usuarios?pagina=1&tamanoPagina=10");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Test]
    public async Task ObtenerUsuarios_DebeLanzarExcepcionSiPaginaEsMenorAUno()
    {
        var response = await Client.GetAsync("/api/usuarios?pagina=0&tamanoPagina=10");

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Test]
    public async Task ObtenerUsuarios_DebeLanzarExcepcionSiTamanoPaginaExcedeCien()
    {
        var response = await Client.GetAsync("/api/usuarios?pagina=1&tamanoPagina=101");

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Test]
    public async Task ObtenerUsuarios_DebeLanzarExcepcionSiTamanoPaginaEsCero()
    {
        var response = await Client.GetAsync("/api/usuarios?pagina=1&tamanoPagina=0");

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Test]
    public async Task ObtenerUsuarios_DebeLanzarExcepcionSiTamanoPaginaEsNegativo()
    {
        var response = await Client.GetAsync("/api/usuarios?pagina=1&tamanoPagina=-1");

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Test]
    public async Task ObtenerUsuarios_DebeRetornarListaPaginada()
    {
        var usuarios = UsuarioRequestFactory.CrearRegistrosValidos(3);

        foreach (var usuario in usuarios)
        {
            await Client.PostAsJsonAsync("/api/usuarios", usuario);
        }

        var response = await Client.GetFromJsonAsync<PaginatedListResponse<UsuarioResponse>>("/api/usuarios?pagina=2&tamanoPagina=2");

        response.ShouldNotBeNull();
        response.Items.Count.ShouldBe(1);
        response.TotalRegistros.ShouldBe(3);
        response.Pagina.ShouldBe(2);
        response.TamanoPagina.ShouldBe(2);
        response.TotalPaginas.ShouldBe(2);
    }

    [Test]
    public async Task ObtenerUsuarios_DebeRetornarListaVaciaSiNoHayRegistros()
    {
        var response = await Client.GetFromJsonAsync<PaginatedListResponse<UsuarioResponse>>("/api/usuarios?pagina=1&tamanoPagina=10");

        response.ShouldNotBeNull();
        response.Items.ShouldBeEmpty();
        response.TotalRegistros.ShouldBe(0);
        response.TotalPaginas.ShouldBe(0);
    }

    [Test]
    public async Task ObtenerUsuarios_DebeRetornarListaVaciaSiPaginaNoTieneRegistros()
    {
        var usuario = UsuarioRequestFactory.CrearRegistroValido();
        await Client.PostAsJsonAsync("/api/usuarios", usuario);

        var response = await Client.GetFromJsonAsync<PaginatedListResponse<UsuarioResponse>>("/api/usuarios?pagina=2&tamanoPagina=10");

        response.ShouldNotBeNull();
        response.Items.ShouldBeEmpty();
        response.TotalRegistros.ShouldBe(1);
        response.Pagina.ShouldBe(2);
        response.TotalPaginas.ShouldBe(1);
    }

    [Test]
    public async Task ObtenerUsuarios_DebeAceptarTamanoPaginaEnLimiteSuperior()
    {
        var response = await Client.GetAsync("/api/usuarios?pagina=1&tamanoPagina=100");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Test]
    public async Task ObtenerUsuarios_DebePaginarConTamanoUno()
    {
        var usuarios = UsuarioRequestFactory.CrearRegistrosValidos(3);

        foreach (var usuario in usuarios)
        {
            await Client.PostAsJsonAsync("/api/usuarios", usuario);
        }

        var response = await Client.GetFromJsonAsync<PaginatedListResponse<UsuarioResponse>>("/api/usuarios?pagina=1&tamanoPagina=1");

        response.ShouldNotBeNull();
        response.Items.Count.ShouldBe(1);
        response.TotalRegistros.ShouldBe(3);
        response.TotalPaginas.ShouldBe(3);
    }
}
