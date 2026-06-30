using Api.Tests.Infrastructure;
using NUnit.Framework;

namespace Api.Tests;

public abstract class IntegrationTestBase
{
    protected HttpClient Client { get; private set; } = null!;

    private ApiWebApplicationFactory _factory = null!;

    [SetUp]
    public async Task SetUp()
    {
        _factory = new ApiWebApplicationFactory();
        await _factory.ResetDatabaseAsync();
        Client = _factory.CreateClient();
    }

    [TearDown]
    public void TearDown()
    {
        Client.Dispose();
        _factory.Dispose();
    }
}

