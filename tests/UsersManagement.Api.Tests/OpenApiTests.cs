using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using UsersManagement.Api.Tests.Infrastructure;

namespace UsersManagement.Api.Tests;

public sealed class OpenApiTests : ApiTestBase
{
    [Fact]
    public async Task The_OpenAPI_document_describes_every_endpoint()
    {
        // Swagger is only served in the Development environment.
        using var factory = Factory.WithWebHostBuilder(builder => builder.UseEnvironment("Development"));
        using var client = factory.CreateClient();

        using var document = JsonDocument.Parse(await client.GetStringAsync("/swagger/v1/swagger.json"));

        var paths = document.RootElement.GetProperty("paths");
        Assert.Equal(
            new[] { "/api/users", "/api/users/count", "/api/users/{id}" },
            paths.EnumerateObject().Select(path => path.Name).Order(StringComparer.Ordinal));
        var create = paths.GetProperty("/api/users").GetProperty("post");
        Assert.Equal("Creates a user.", create.GetProperty("summary").GetString());
        Assert.True(create.GetProperty("responses").TryGetProperty("409", out _));
    }
}
